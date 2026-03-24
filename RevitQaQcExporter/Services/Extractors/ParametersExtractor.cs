using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ParametersExtractor : IDataExtractor<ParamValueSnapshotDto>
    {
        public string GetOutputFileName() => "paramvalue_snapshot.csv";

        /// <summary>
        /// Streams parameter values using yield return.
        /// No element list is built — each element's parameters are yielded
        /// immediately and discarded, keeping RAM usage near-constant.
        /// </summary>
        public IEnumerable<ParamValueSnapshotDto> Extract(Document document, ExportContext context)
        {
            // Pre-build classification sets once (avoid repeated LINQ inside the loop)
            var ndiParams     = new HashSet<string>(context.Configuration.NDIParameters);
            var generalParams = new HashSet<string>(context.Configuration.GeneralParameters);
            var budgetParams  = new HashSet<string>(context.Configuration.BudgetParameters);

            FilteredElementCollector collector = null;
            Exception setupEx = null;
            try
            {
                collector = new FilteredElementCollector(document).WhereElementIsNotElementType();
                context.LogInfo("Streaming parameters...");
            }
            catch (Exception ex) { setupEx = ex; }

            if (setupEx != null)
            {
                context.LogError("Failed to create parameter collector", setupEx);
                yield break;
            }

            int count = 0;
            foreach (var element in collector)
            {
                if (element.Category == null) continue;

                ParameterSet parameters = null;
                Exception elemEx = null;
                try { parameters = element.Parameters; }
                catch (Exception ex) { elemEx = ex; }

                if (elemEx != null)
                {
                    context.LogWarning($"Failed to access parameters of element {element.Id}: {elemEx.Message}");
                    continue;
                }

                foreach (Parameter param in parameters)
                {
                    ParamValueSnapshotDto dto = null;
                    Exception paramEx = null;
                    try
                    {
                        dto = new ParamValueSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.ElementId      = element.Id.IntegerValue;
                        dto.UniqueId       = element.UniqueId;
                        dto.ParameterName  = param.Definition?.Name ?? "Unknown";
                        dto.ParameterGuid  = param.IsShared ? param.GUID.ToString() : string.Empty;

#if REVIT2025_OR_GREATER
                        dto.ParameterGroup = param.Definition?.GetGroupTypeId().TypeId ?? "Unknown";
#else
                        dto.ParameterGroup = param.Definition?.ParameterGroup.ToString() ?? "Unknown";
#endif
                        dto.StorageType  = param.StorageType.ToString();
                        dto.IsShared     = param.IsShared;
                        dto.IsBuiltIn    = param.Definition is InternalDefinition id &&
                                           id.BuiltInParameter != BuiltInParameter.INVALID;
                        dto.HasValue     = param.HasValue;

                        if (param.HasValue)
                        {
                            switch (param.StorageType)
                            {
                                case StorageType.String:
                                    dto.ValueAsString = param.AsString() ?? string.Empty;
                                    break;
                                case StorageType.Double:
                                    dto.ValueAsDouble = param.AsDouble();
                                    dto.ValueAsString  = param.AsValueString() ?? string.Empty;
                                    break;
                                case StorageType.Integer:
                                    dto.ValueAsInteger = param.AsInteger();
                                    dto.ValueAsString  = param.AsValueString() ?? string.Empty;
                                    break;
                                case StorageType.ElementId:
                                    dto.ValueAsElementId = param.AsElementId().IntegerValue;
                                    dto.ValueAsString    = document.GetElement(param.AsElementId())?.Name
                                                           ?? param.AsValueString() ?? string.Empty;
                                    break;
                            }
                        }

                        dto.ParameterClassification =
                            ndiParams.Contains(dto.ParameterName)     ? "NDI"     :
                            generalParams.Contains(dto.ParameterName) ? "General" :
                            budgetParams.Contains(dto.ParameterName)  ? "Budget"  : "Other";

#if REVIT2025_OR_GREATER
                        dto.ScopeType = param.Definition?.GetDataType().TypeId ?? "Unknown";
#else
                        dto.ScopeType = param.Definition?.ParameterType.ToString() ?? "Unknown";
#endif
                    }
                    catch (Exception ex) { paramEx = ex; }

                    if (paramEx != null)
                        context.LogWarning($"Failed to extract param {param.Definition?.Name} on {element.Id}: {paramEx.Message}");
                    else if (dto != null)
                    {
                        count++;
                        yield return dto;   // ← one DTO at a time, immediately written to CSV
                    }
                }
            }

            context.LogInfo($"Streamed {count} parameter values");
        }
    }
}
