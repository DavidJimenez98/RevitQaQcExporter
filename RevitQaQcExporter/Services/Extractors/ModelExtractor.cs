using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ModelExtractor : IDataExtractor<ModelDto>
    {
        public string GetOutputFileName() => "model.csv";

        public IEnumerable<ModelDto> Extract(Document document, ExportContext context)
        {
            try
            {
                var dto = new ModelDto();
                context.PopulateBaseFields(dto);

                dto.ModelPath = context.ModelPath;
                dto.CentralPath = context.CentralPath;
                dto.IsWorkshared = document.IsWorkshared;

                var projectInfo = document.ProjectInformation;
                if (projectInfo != null)
                {
                    dto.ProjectInformation_Name = GetParameterValue(projectInfo, BuiltInParameter.PROJECT_NAME);
                    dto.ProjectInformation_Number = GetParameterValue(projectInfo, BuiltInParameter.PROJECT_NUMBER);
                    dto.ProjectAddress = GetParameterValue(projectInfo, BuiltInParameter.PROJECT_ADDRESS);
                    dto.ClientName = GetParameterValue(projectInfo, BuiltInParameter.CLIENT_NAME);
                    dto.BuildingName = GetParameterValue(projectInfo, BuiltInParameter.PROJECT_BUILDING_NAME);
                }

                if (document.IsWorkshared)
                {
                    try
                    {
                        var activeWorksetId = document.GetWorksetTable().GetActiveWorksetId();
                        var activeWorkset = document.GetWorksetTable().GetWorkset(activeWorksetId);
                        dto.ActiveWorksetName = activeWorkset?.Name ?? "Unknown";
                    }
                    catch
                    {
                        dto.ActiveWorksetName = "N/A";
                    }
                }

                dto.FileSizeMB = GetFileSizeMB(context.ModelPath);

                return new List<ModelDto> { dto };
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract model data", ex);
                return new List<ModelDto>();
            }
        }

        private string GetParameterValue(Element element, BuiltInParameter builtInParam)
        {
            try
            {
                var param = element.get_Parameter(builtInParam);
                return param?.AsString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private double GetFileSizeMB(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                    return 0;

                var fileInfo = new FileInfo(filePath);
                return fileInfo.Length / (1024.0 * 1024.0);
            }
            catch
            {
                return 0;
            }
        }
    }
}
