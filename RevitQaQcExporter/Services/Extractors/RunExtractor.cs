using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class RunExtractor : IDataExtractor<RunDto>
    {
        public string GetOutputFileName() => "run.csv";

        public IEnumerable<RunDto> Extract(Document document, ExportContext context)
        {
            try
            {
                var dto = new RunDto
                {
                    RunId = context.RunId,
                    ProjectCode = context.Configuration.ProjectCode,
                    Discipline = context.Configuration.Discipline,
                    ModelName = context.ModelName,
                    ModelPath = context.ModelPath,
                    ExportedAtUtc = context.ExportedAtUtc,
                    ExportedAtLocal = context.ExportedAtLocal,
                    RevitVersion = context.RevitVersion,
                    UserName = context.UserName,
                    MachineName = context.MachineName,
                    PluginVersion = context.PluginVersion,
                    RulesVersion = context.Configuration.RulesVersion,
                    IsWorkshared = document.IsWorkshared,
                    CentralPath = context.CentralPath
                };

                return new List<RunDto> { dto };
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract run data", ex);
                return new List<RunDto>();
            }
        }
    }
}
