using System;
using System.IO;
using System.Text.Json;
using RevitQaQcExporter.Models.Configuration;

namespace RevitQaQcExporter.Services.Configuration
{
    /// <summary>
    /// Service for loading and managing external configuration.
    /// </summary>
    public class ConfigurationService
    {
        private const string DefaultConfigFileName = "export_config.json";

        public ExportConfiguration LoadConfiguration()
        {
            var assemblyPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            var assemblyDirectory = Path.GetDirectoryName(assemblyPath);
            var configPath = Path.Combine(assemblyDirectory, DefaultConfigFileName);

            return LoadConfiguration(configPath);
        }

        public ExportConfiguration LoadConfiguration(string configPath)
        {
            try
            {
                if (!File.Exists(configPath))
                {
                    var defaultConfig = CreateDefaultConfiguration();
                    SaveConfiguration(defaultConfig, configPath);
                    return defaultConfig;
                }

                var json = File.ReadAllText(configPath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };

                var config = JsonSerializer.Deserialize<ExportConfiguration>(json, options);
                
                if (config == null)
                    throw new InvalidOperationException("Failed to deserialize configuration");

                return config;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load configuration from {configPath}", ex);
            }
        }

        public void SaveConfiguration(ExportConfiguration config, string configPath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var json = JsonSerializer.Serialize(config, options);
                File.WriteAllText(configPath, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save configuration to {configPath}", ex);
            }
        }

        private ExportConfiguration CreateDefaultConfiguration()
        {
            return new ExportConfiguration
            {
                ProjectCode = "PRJ001",
                Discipline = "Architecture",
                RulesVersion = "1.0",
                OutputBasePath = @"C:\RevitQAExports",
                
                NDIParameters = new System.Collections.Generic.List<string>
                {
                    "NDI_Status",
                    "NDI_Classification",
                    "NDI_Code"
                },
                
                GeneralParameters = new System.Collections.Generic.List<string>
                {
                    "Comments",
                    "Mark",
                    "Description"
                },
                
                BudgetParameters = new System.Collections.Generic.List<string>
                {
                    "Cost",
                    "Budget_Code",
                    "Unit_Price"
                },
                
                BrowserPrintGroupNames = new System.Collections.Generic.List<string>
                {
                    "01 - PRINT SHEETS",
                    "02 - CONSTRUCTION DOCUMENTS",
                    "PRINT"
                },
                
                OfficialLevels = new System.Collections.Generic.List<string>
                {
                    "Level 1",
                    "Level 2",
                    "Level 3",
                    "Roof"
                },
                
                OfficialGrids = new System.Collections.Generic.List<string>
                {
                    "A", "B", "C", "D",
                    "1", "2", "3", "4"
                },
                
                OfficialWorksets = new System.Collections.Generic.List<string>
                {
                    "A-Architectural",
                    "S-Structure",
                    "M-Mechanical",
                    "E-Electrical",
                    "P-Plumbing",
                    "Shared Levels and Grids"
                },
                
                RequiredScopeBoxes = new System.Collections.Generic.List<string>
                {
                    "Building A",
                    "Building B",
                    "Site"
                },
                
                RequiredSheetParameters = new System.Collections.Generic.List<string>
                {
                    "Sheet Number",
                    "Sheet Name",
                    "Drawn By",
                    "Checked By",
                    "Sheet Issue Date"
                },
                
                CriticalWarningIds = new System.Collections.Generic.List<string>
                {
                    "e9f48c5f-7474-4d8f-b7e6-d3c6e3b5e5f3",
                    "d4e6f8a2-1234-5678-90ab-cdef12345678"
                }
            };
        }
    }
}
