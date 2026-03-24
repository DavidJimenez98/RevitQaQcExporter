using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class LinksExtractor : IDataExtractor<LinkSnapshotDto>
    {
        public string GetOutputFileName() => "link_snapshot.csv";

        public IEnumerable<LinkSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<LinkSnapshotDto>();

            try
            {
                var rvtLinks = new FilteredElementCollector(document)
                    .OfClass(typeof(RevitLinkInstance))
                    .Cast<RevitLinkInstance>();

                foreach (var rvtLink in rvtLinks)
                {
                    try
                    {
                        var dto = new LinkSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.LinkElementId = rvtLink.Id.IntegerValue;
                        dto.LinkType = "RVT";
                        dto.LinkName = rvtLink.Name;
                        dto.CategoryName = rvtLink.Category?.Name ?? "Revit Links";
                        dto.FileExtension = ".rvt";

                        var linkType = document.GetElement(rvtLink.GetTypeId()) as RevitLinkType;
                        if (linkType != null)
                        {
                            dto.LinkPath = ModelPathUtils.ConvertModelPathToUserVisiblePath(linkType.GetExternalFileReference().GetPath());
                            dto.IsLoaded = linkType.GetLinkedFileStatus() == LinkedFileStatus.Loaded;
                            dto.LinkStatus = linkType.GetLinkedFileStatus().ToString();
                        }

                        dto.IsImported = false;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract RVT link {rvtLink.Id}: {ex.Message}");
                    }
                }

                var importInstances = new FilteredElementCollector(document)
                    .OfClass(typeof(ImportInstance))
                    .Cast<ImportInstance>();

                foreach (var import in importInstances)
                {
                    try
                    {
                        var dto = new LinkSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.LinkElementId = import.Id.IntegerValue;
                        dto.LinkName = import.Category?.Name ?? "Unknown Import";
                        dto.CategoryName = import.Category?.Name ?? "Unknown";
                        dto.IsImported = import.IsLinked == false;
                        dto.IsLoaded = true;
                        dto.LinkStatus = import.IsLinked ? "Linked" : "Imported";

                        var cadLinkType = document.GetElement(import.GetTypeId()) as CADLinkType;
                        if (cadLinkType != null)
                        {
                            var refPath = cadLinkType.GetExternalFileReference().GetPath();
                            dto.LinkPath = ModelPathUtils.ConvertModelPathToUserVisiblePath(refPath);
                            
                            var extension = Path.GetExtension(dto.LinkPath)?.ToLower() ?? string.Empty;
                            dto.FileExtension = extension;

                            if (extension == ".dwg" || extension == ".dwf")
                            {
                                dto.LinkType = "DWG";
                            }
                            else if (extension == ".pdf")
                            {
                                dto.LinkType = "PDF";
                            }
                            else if (extension == ".jpg" || extension == ".png" || extension == ".bmp")
                            {
                                dto.LinkType = "Image";
                            }
                            else
                            {
                                dto.LinkType = "CAD";
                            }
                        }

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract import instance {import.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} links");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract links", ex);
            }

            return results;
        }
    }
}
