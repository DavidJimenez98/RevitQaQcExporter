using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Mechanical;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ElementsExtractor : IDataExtractor<ElementSnapshotDto>
    {
        public string GetOutputFileName() => "element_snapshot.csv";

        /// <summary>
        /// Streams elements one by one using yield return.
        /// The FilteredElementCollector is never materialised into a List,
        /// so peak RAM equals one DTO at a time instead of the full model.
        /// </summary>
        public IEnumerable<ElementSnapshotDto> Extract(Document document, ExportContext context)
        {
            FilteredElementCollector collector = null;
            Exception setupEx = null;
            try
            {
                collector = new FilteredElementCollector(document).WhereElementIsNotElementType();
                context.LogInfo("Streaming elements...");
            }
            catch (Exception ex) { setupEx = ex; }

            if (setupEx != null)
            {
                context.LogError("Failed to create element collector", setupEx);
                yield break;
            }

            int count = 0;
            foreach (var element in collector)
            {
                if (element.Category == null) continue;

                ElementSnapshotDto dto = null;
                Exception elemEx = null;
                try
                {
                    dto = new ElementSnapshotDto();
                    context.PopulateBaseFields(dto);

                    dto.ElementId    = element.Id.IntegerValue;
                    dto.UniqueId     = element.UniqueId;
                    dto.CategoryName = element.Category.Name;
                    dto.CategoryId   = element.Category.Id.IntegerValue;
                    dto.ClassName    = element.GetType().Name;
                    dto.IsElementType = false;
                    dto.IsPinned     = element.Pinned;

                    var typeId      = element.GetTypeId();
                    dto.TypeId      = typeId.IntegerValue;
                    var elementType = document.GetElement(typeId) as ElementType;
                    dto.TypeName    = elementType?.Name    ?? "N/A";
                    dto.FamilyName  = elementType?.FamilyName ?? "N/A";
                    dto.FamilyId    = elementType?.Id.IntegerValue ?? -1;

                    if (document.IsWorkshared)
                    {
                        try
                        {
                            var wsId    = element.WorksetId;
                            dto.WorksetId   = wsId.IntegerValue;
                            var workset     = document.GetWorksetTable().GetWorkset(wsId);
                            dto.WorksetName = workset?.Name ?? "Unknown";
                        }
                        catch { dto.WorksetId = -1; dto.WorksetName = "N/A"; }
                    }

                    var levelParam = element.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM) ??
                                     element.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
                    if (levelParam != null && levelParam.HasValue)
                    {
                        dto.LevelId   = levelParam.AsElementId().IntegerValue;
                        dto.LevelName = document.GetElement(levelParam.AsElementId())?.Name ?? "Unknown";
                    }

                    var phaseCreated = element.get_Parameter(BuiltInParameter.PHASE_CREATED);
                    dto.PhaseCreated = phaseCreated != null && phaseCreated.HasValue
                        ? document.GetElement(phaseCreated.AsElementId())?.Name ?? string.Empty
                        : string.Empty;

                    var phaseDemolished = element.get_Parameter(BuiltInParameter.PHASE_DEMOLISHED);
                    dto.PhaseDemolished = phaseDemolished != null && phaseDemolished.HasValue
                        ? document.GetElement(phaseDemolished.AsElementId())?.Name ?? string.Empty
                        : string.Empty;

                    dto.IsViewSpecific = element.ViewSpecific;

                    if (element.GroupId != null && element.GroupId != ElementId.InvalidElementId)
                        dto.GroupId = element.GroupId.IntegerValue;

                    if (element is FamilyInstance fi)
                    {
                        if (fi.Host != null)    dto.HostElementId = fi.Host.Id.IntegerValue;
                        var room = fi.Room;
                        if (room != null)
                        { dto.RoomId = room.Id.IntegerValue; dto.RoomName = room.Name; dto.RoomNumber = room.Number; }
                        var space = fi.Space;
                        if (space != null)
                        { dto.SpaceId = space.Id.IntegerValue; dto.SpaceName = space.Name; dto.SpaceNumber = space.Number; }
                    }

                    if (element is MEPCurve mepCurve)
                    {
                        var sys = mepCurve.MEPSystem;
                        if (sys != null)
                        { dto.SystemId = sys.Id.IntegerValue; dto.SystemName = sys.Name; dto.SystemClassification = sys.GetType().Name; }
                    }
                }
                catch (Exception ex) { elemEx = ex; }

                if (elemEx != null)
                    context.LogWarning($"Failed to extract element {element.Id}: {elemEx.Message}");
                else if (dto != null)
                {
                    count++;
                    yield return dto;   // ← only ONE dto in memory at a time
                }
            }

            context.LogInfo($"Streamed {count} elements");
        }
    }
}
