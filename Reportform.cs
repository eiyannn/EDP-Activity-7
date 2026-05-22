using System.Data;
using System.IO;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;

namespace LibraryManagementSystem
{
    public class ReportForm : Form
    {
        private Label lblStatus = new();
        private DataGridView dgv = new();
        private Button btnExport = new();
        private string _name = "";
        
        // Mocking the active logged in user for the signature line requirement
        private readonly string CurrentUser = "Administrator"; 

        public ReportForm()
        {
            // Required by EPPlus licensing
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Report Generator";
            Size = new Size(1040, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.PageBg;

            BuildHeader();
            BuildToolbar();
            BuildStatusBar();
            BuildGrid();
        }

        private void BuildHeader()
        {
            var pnl = new Panel { Size = new Size(1040, 80), Location = new Point(0, 0), BackColor = UITheme.Navy };
            pnl.Controls.Add(UITheme.MakeLabel("📊", new Font("Segoe UI", 26), UITheme.TextOnDark, UITheme.MD, 16, 48, 48, ContentAlignment.MiddleCenter));
            pnl.Controls.Add(UITheme.MakeLabel("Report Generator", UITheme.FontH2, UITheme.TextOnDark, UITheme.MD + 48 + UITheme.SM, 18, 400, 30));
            pnl.Controls.Add(UITheme.MakeLabel("Generate live data and export to Excel templates.", UITheme.FontBodyS, UITheme.TextOnDarkS, UITheme.MD + 48 + UITheme.SM, 52, 500, UITheme.LabelH));
            Controls.Add(pnl);
        }

        private void BuildToolbar()
        {
            var pnl = new Panel { Size = new Size(1040, 68), Location = new Point(0, 80), BackColor = UITheme.CardBg };
            int btnW = 210, btnY = 12;

            var b1 = UITheme.MakePrimaryBtn("📋 Active Loans", UITheme.Accent, new Size(btnW, UITheme.BtnH), new Point(UITheme.MD, btnY));
            var b2 = UITheme.MakePrimaryBtn("⚠️ Overdue Books", UITheme.Danger, new Size(btnW, UITheme.BtnH), new Point(UITheme.MD + btnW + UITheme.SM, btnY));
            var b3 = UITheme.MakePrimaryBtn("💰 Member Fines", UITheme.Success, new Size(btnW, UITheme.BtnH), new Point(UITheme.MD + (btnW + UITheme.SM) * 2, btnY));

            b1.Click += (_, _) => LoadData("vw_ActiveLoans", "Active Loans");
            b2.Click += (_, _) => LoadData("vw_OverdueBooks", "Overdue Books");
            b3.Click += (_, _) => LoadData("vw_MemberFinesSummary", "Member Fines Summary");

            btnExport = UITheme.MakeGhostBtn("💾 Export Excel", new Size(148, UITheme.BtnHSm), new Point(1040 - UITheme.MD - 148, btnY + 4));
            btnExport.Enabled = false;
            btnExport.Click += DoExportExcel;

            pnl.Controls.AddRange(new Control[] { b1, b2, b3, btnExport });
            Controls.Add(pnl);
        }

        private void BuildStatusBar()
        {
            var pnl = new Panel { Size = new Size(1040, 34), Location = new Point(0, 148), BackColor = UITheme.StripeBg };
            lblStatus = UITheme.MakeLabel("   Select a report to begin.", UITheme.FontBodyS, UITheme.TextHint, 0, 6, 1020, UITheme.LabelH);
            pnl.Controls.Add(lblStatus);
            Controls.Add(pnl);
        }

        private void BuildGrid()
        {
            dgv.Location = new Point(UITheme.MD, 182 + UITheme.XS);
            dgv.Size = new Size(1040 - UITheme.MD * 2, 640 - 182 - UITheme.XS - UITheme.SM);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = UITheme.CardBg;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = UITheme.TextOnDark;
            dgv.EnableHeadersVisualStyles = false;
            Controls.Add(dgv);
        }

        private void LoadData(string view, string name)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var adapter = new MySqlDataAdapter($"SELECT * FROM `{view}`;", conn);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgv.DataSource = dt;
                _name = name;
                btnExport.Enabled = dt.Rows.Count > 0;
                lblStatus.Text = $"   ✅  {name} — {dt.Rows.Count} record(s) loaded.";
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void DoExportExcel(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Export Report as Excel",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"{_name.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var package = new ExcelPackage(new FileInfo(dlg.FileName));
                
                // SHEET 1: DATA AND TEMPLATE
                var wsData = package.Workbook.Worksheets.Add("Data Report");
                
                // Header & Logo Placeholder
                wsData.Cells["A1:E2"].Merge = true;
                
                // Define the path to where your logo.png is stored
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "C:/REACT/LibraryManagementSystem/logo.png");
                
                // Check if the file exists so the app doesn't crash if it's missing
                if (File.Exists(logoPath))
                {
                    var logoFile = new FileInfo(logoPath);
                    var picture = wsData.Drawings.AddPicture("CompanyLogo", logoFile);

                    wsData.Row(1).Height = 35;
                    wsData.Row(2).Height = 35;
                    
                    // Position the logo at Row 0, Column 0 (Cell A1) with a 5px offset
                    picture.SetPosition(0, 5, 0, 5); 
                    
                    // Adjust these numbers (Width, Height) to make your logo fit nicely
                    picture.SetSize(300, 80);
                }
                else
                {
                    // Fallback just in case the logo image isn't found
                    wsData.Cells["A1"].Value = "[ LOGO MISSING ]";
                    wsData.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    wsData.Cells["A1"].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                }

                wsData.Cells["A3:E3"].Merge = true;
                wsData.Cells["A3"].Value = "LIBRARY MANAGEMENT SYSTEM";
                wsData.Cells["A3"].Style.Font.Bold = true;
                wsData.Cells["A3"].Style.Font.Size = 16;
                
                wsData.Cells["A4:E4"].Merge = true;
                wsData.Cells["A4"].Value = $"Report: {_name} | Date: {DateTime.Now:yyyy-MM-dd}";

                // Data Transfer
                int startRow = 6;
                for (int c = 0; c < dgv.Columns.Count; c++)
                {
                    wsData.Cells[startRow, c + 1].Value = dgv.Columns[c].HeaderText;
                    wsData.Cells[startRow, c + 1].Style.Font.Bold = true;
                }

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    if (dgv.Rows[r].IsNewRow) continue;
                    for (int c = 0; c < dgv.Columns.Count; c++)
                    {
                        wsData.Cells[startRow + 1 + r, c + 1].Value = dgv.Rows[r].Cells[c].Value?.ToString();
                    }
                }
                wsData.Cells.AutoFitColumns();

                // Signature Line Placeholder
                int sigRow = startRow + dgv.Rows.Count + 4;
                wsData.Cells[$"A{sigRow}:C{sigRow}"].Merge = true;
                wsData.Cells[$"A{sigRow}"].Value = "_____________________________________________";
                wsData.Cells[$"A{sigRow + 1}:C{sigRow + 1}"].Merge = true;
                wsData.Cells[$"A{sigRow + 1}"].Value = $"Generated and Signed by: {CurrentUser}";

                // SHEET 2: VISUALIZATION (CHART)
                var wsChart = package.Workbook.Worksheets.Add("Visualization");
                var chart = wsChart.Drawings.AddChart("DataChart", eChartType.ColumnClustered);
                chart.Title.Text = $"{_name} Overview";
                chart.SetPosition(1, 0, 1, 0);
                chart.SetSize(600, 400);

                // Dynamically bind chart based on available columns (first text column vs first numeric/date column)
                var series = chart.Series.Add(wsData.Cells[startRow + 1, 2, startRow + dgv.Rows.Count, 2], wsData.Cells[startRow + 1, 1, startRow + dgv.Rows.Count, 1]);
                series.Header = "Count / Value";

                package.Save();
                MessageBox.Show("✅ Excel report with Template and Visualization generated successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate Excel file:\n\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}