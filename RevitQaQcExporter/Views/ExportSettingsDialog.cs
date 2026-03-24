using System;
using System.IO;
using System.Drawing;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using Control = System.Windows.Forms.Control;
using Form = System.Windows.Forms.Form;
using Panel = System.Windows.Forms.Panel;
using System.Windows.Forms;

namespace RevitQaQcExporter.Views
{
    /// <summary>
    /// Dialog for selecting models folder and output folder before exporting.
    /// </summary>
    public class ExportSettingsDialog : Form
    {
        private Label _titleLabel;
        private Label _subtitleLabel;
        private Panel _separatorTop;

        private Label _modelsLabel;
        private Label _modelsDescLabel;
        private TextBox _modelsPathTextBox;
        private Button _browseModelsButton;

        private Label _outputLabel;
        private Label _outputDescLabel;
        private TextBox _outputPathTextBox;
        private Button _browseOutputButton;

        private Panel _separatorBottom;
        private Button _exportButton;
        private Button _cancelButton;

        public string ModelsFolder => _modelsPathTextBox.Text.Trim();
        public string OutputFolder => _outputPathTextBox.Text.Trim();

        public ExportSettingsDialog(string defaultModelsFolder, string defaultOutputFolder)
        {
            InitializeComponent();
            _modelsPathTextBox.Text = defaultModelsFolder;
            _outputPathTextBox.Text = defaultOutputFolder;
        }

        private void InitializeComponent()
        {
            // ── Form ──────────────────────────────────────────────────────────
            Text = "QA/QC Export Settings";
            Size = new Size(560, 340);
            MinimumSize = new Size(480, 320);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9f);

            // ── Title ─────────────────────────────────────────────────────────
            _titleLabel = new Label
            {
                Text = "Revit QA/QC Exporter",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                Location = new Point(20, 16),
                AutoSize = true
            };

            _subtitleLabel = new Label
            {
                Text = "Select the models folder and the output folder for the export.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.Gray,
                Location = new Point(20, 44),
                AutoSize = true
            };

            _separatorTop = new Panel
            {
                BackColor = Color.FromArgb(220, 220, 220),
                Location = new Point(0, 70),
                Size = new Size(560, 1)
            };

            // ── Models folder ─────────────────────────────────────────────────
            _modelsLabel = new Label
            {
                Text = "Models Folder",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                Location = new Point(20, 88),
                AutoSize = true
            };

            _modelsDescLabel = new Label
            {
                Text = "Folder containing the .rvt models to export",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.Gray,
                Location = new Point(20, 108),
                AutoSize = true
            };

            _modelsPathTextBox = new TextBox
            {
                Location = new Point(20, 128),
                Size = new Size(420, 24),
                Font = new Font("Segoe UI", 9f),
                BorderStyle = BorderStyle.FixedSingle
            };

            _browseModelsButton = new Button
            {
                Text = "Browse...",
                Location = new Point(448, 127),
                Size = new Size(84, 26),
                FlatStyle = FlatStyle.System
            };
            _browseModelsButton.Click += BrowseModels_Click;

            // ── Output folder ─────────────────────────────────────────────────
            _outputLabel = new Label
            {
                Text = "Output Folder",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                Location = new Point(20, 168),
                AutoSize = true
            };

            _outputDescLabel = new Label
            {
                Text = "Folder where the exported data (CSV/JSON) will be saved",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.Gray,
                Location = new Point(20, 188),
                AutoSize = true
            };

            _outputPathTextBox = new TextBox
            {
                Location = new Point(20, 208),
                Size = new Size(420, 24),
                Font = new Font("Segoe UI", 9f),
                BorderStyle = BorderStyle.FixedSingle
            };

            _browseOutputButton = new Button
            {
                Text = "Browse...",
                Location = new Point(448, 207),
                Size = new Size(84, 26),
                FlatStyle = FlatStyle.System
            };
            _browseOutputButton.Click += BrowseOutput_Click;

            // ── Buttons ───────────────────────────────────────────────────────
            _separatorBottom = new Panel
            {
                BackColor = Color.FromArgb(220, 220, 220),
                Location = new Point(0, 252),
                Size = new Size(560, 1)
            };

            _exportButton = new Button
            {
                Text = "Export",
                Location = new Point(358, 264),
                Size = new Size(84, 32),
                Font = new Font("Segoe UI", 9f),
                FlatStyle = FlatStyle.System,
                DialogResult = DialogResult.OK
            };
            _exportButton.Click += ExportButton_Click;

            _cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(450, 264),
                Size = new Size(84, 32),
                Font = new Font("Segoe UI", 9f),
                FlatStyle = FlatStyle.System,
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = _exportButton;
            CancelButton = _cancelButton;

            Controls.AddRange(new Control[]
            {
                _titleLabel, _subtitleLabel, _separatorTop,
                _modelsLabel, _modelsDescLabel, _modelsPathTextBox, _browseModelsButton,
                _outputLabel, _outputDescLabel, _outputPathTextBox, _browseOutputButton,
                _separatorBottom, _exportButton, _cancelButton
            });
        }

        private void BrowseModels_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select the folder containing the .rvt models";
                dlg.ShowNewFolderButton = false;
                if (!string.IsNullOrEmpty(_modelsPathTextBox.Text) && Directory.Exists(_modelsPathTextBox.Text))
                    dlg.SelectedPath = _modelsPathTextBox.Text;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                    _modelsPathTextBox.Text = dlg.SelectedPath;
            }
        }

        private void BrowseOutput_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select the output folder for the exported data";
                dlg.ShowNewFolderButton = true;
                if (!string.IsNullOrEmpty(_outputPathTextBox.Text) && Directory.Exists(_outputPathTextBox.Text))
                    dlg.SelectedPath = _outputPathTextBox.Text;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                    _outputPathTextBox.Text = dlg.SelectedPath;
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_modelsPathTextBox.Text) || !Directory.Exists(_modelsPathTextBox.Text))
            {
                MessageBox.Show("Please select a valid models folder.", "Invalid Folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(_outputPathTextBox.Text))
            {
                MessageBox.Show("Please select an output folder.", "Invalid Folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            if (!Directory.Exists(_outputPathTextBox.Text))
            {
                try { Directory.CreateDirectory(_outputPathTextBox.Text); }
                catch
                {
                    MessageBox.Show("Cannot create the output folder. Please select a valid path.", "Invalid Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }
            }
        }
    }
}
