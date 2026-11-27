using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using WebResourceManagerStudio.Models;

namespace WebResourceManagerStudio.UI
{
    public partial class NewWebResourceDialog : Form
    {
        public string ResultFullName { get; private set; } = string.Empty;
        public string ResultDisplayName { get; private set; } = string.Empty;
        public string ResultDescription { get; private set; } = string.Empty;
        public int ResultTypeCode { get; private set; } = 3;
        public string ResultBase64Content { get; private set; } = string.Empty;
        public string ResultSolutionUniqueName { get; private set; } = string.Empty;

        private byte[]? _uploadedBytes = null;

        public NewWebResourceDialog(List<SolutionItem> solutions, string activePrefix = "new_")
        {
            InitializeComponent();

            txtPrefix.Text = activePrefix.EndsWith("_") ? activePrefix : activePrefix + "_";

            cbType.Items.Add(new TypeComboItem { Code = 3, Name = "JavaScript (*.js)" });
            cbType.Items.Add(new TypeComboItem { Code = 1, Name = "HTML Webpage (*.html)" });
            cbType.Items.Add(new TypeComboItem { Code = 2, Name = "CSS Style Sheet (*.css)" });
            cbType.Items.Add(new TypeComboItem { Code = 11, Name = "SVG Vector (*.svg)" });
            cbType.Items.Add(new TypeComboItem { Code = 4, Name = "XML / JSON Data (*.xml, *.json)" });
            cbType.Items.Add(new TypeComboItem { Code = 5, Name = "PNG Image (*.png)" });
            cbType.Items.Add(new TypeComboItem { Code = 6, Name = "JPG Image (*.jpg)" });
            cbType.Items.Add(new TypeComboItem { Code = 12, Name = "RESX Resource (*.resx)" });
            cbType.SelectedIndex = 0;

            foreach (var s in solutions)
            {
                cbSolution.Items.Add(s);
            }
            if (cbSolution.Items.Count > 0) cbSolution.SelectedIndex = 0;
        }

        private class TypeComboItem
        {
            public int Code { get; set; }
            public string Name { get; set; } = string.Empty;
            public override string ToString() => Name;
        }

        private void cbSolution_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSolution.SelectedItem is SolutionItem sol && !string.IsNullOrEmpty(sol.Prefix))
            {
                txtPrefix.Text = sol.Prefix.EndsWith("_") ? sol.Prefix : sol.Prefix + "_";
            }
        }

        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                int code = (cbType.SelectedItem as TypeComboItem)?.Code ?? 3;
                string ext = code switch
                {
                    1 => "html",
                    2 => "css",
                    3 => "js",
                    4 => "xml",
                    5 => "png",
                    6 => "jpg",
                    11 => "svg",
                    12 => "resx",
                    _ => "txt"
                };
                txtName.Text = $"scripts/script.{ext}";
            }
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select File to Upload as Web Resource",
                Filter = "All Supported Files|*.js;*.html;*.htm;*.css;*.svg;*.png;*.jpg;*.jpeg;*.xml;*.json;*.resx|JavaScript (*.js)|*.js|HTML (*.html;*.htm)|*.html;*.htm|CSS (*.css)|*.css|Images (*.svg;*.png;*.jpg)|*.svg;*.png;*.jpg|All Files (*.*)|*.*"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _uploadedBytes = File.ReadAllBytes(ofd.FileName);
                    lblFileSelected.Text = $"Selected: {Path.GetFileName(ofd.FileName)} ({_uploadedBytes.Length:N0} bytes)";
                    lblFileSelected.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);

                    if (string.IsNullOrEmpty(txtDisplayName.Text))
                    {
                        txtDisplayName.Text = Path.GetFileNameWithoutExtension(ofd.FileName);
                    }
                    if (string.IsNullOrEmpty(txtName.Text) || txtName.Text.StartsWith("scripts/script."))
                    {
                        txtName.Text = Path.GetFileName(ofd.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not read file: {ex.Message}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string cleanName = txtName.Text.Trim().TrimStart('/', '\\');
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                MessageBox.Show("Please enter a valid unique name for the web resource.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            string fullPrefix = txtPrefix.Text.Trim();
            if (!fullPrefix.EndsWith("_")) fullPrefix += "_";

            ResultFullName = fullPrefix + cleanName;
            ResultDisplayName = string.IsNullOrWhiteSpace(txtDisplayName.Text) ? cleanName : txtDisplayName.Text.Trim();
            ResultDescription = txtDescription.Text.Trim();
            ResultTypeCode = (cbType.SelectedItem as TypeComboItem)?.Code ?? 3;

            if (_uploadedBytes != null && _uploadedBytes.Length > 0)
            {
                ResultBase64Content = Convert.ToBase64String(_uploadedBytes);
            }
            else
            {
                // Generate blank template based on type
                string template = ResultTypeCode switch
                {
                    1 => "<!DOCTYPE html>\n<html>\n<head>\n    <title>Web Resource</title>\n</head>\n<body>\n    <h3>Dynamics 365 Web Resource</h3>\n</body>\n</html>",
                    2 => "/* Dynamics 365 Custom CSS */\nbody {\n    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;\n}",
                    3 => "/**\n * Dynamics 365 Client Script\n * @param {object} executionContext\n */\nfunction onFormLoad(executionContext) {\n    var formContext = executionContext.getFormContext();\n    // TODO: Add logic here\n}\n",
                    11 => "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><circle cx=\"12\" cy=\"12\" r=\"10\"/></svg>",
                    _ => string.Empty
                };
                ResultBase64Content = Convert.ToBase64String(Encoding.UTF8.GetBytes(template));
            }

            if (cbSolution.SelectedItem is SolutionItem sol)
            {
                ResultSolutionUniqueName = sol.UniqueName;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
