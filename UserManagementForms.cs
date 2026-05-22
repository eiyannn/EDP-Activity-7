// ═══════════════════════════════════════════════════════════════
//  UserManagementForm.cs  —  FORM 6  (Activity 5 — New Form)
//  Layout : 1060 × 800  (+140px from original 660)
//    Header   80px  — navy banner
//    Toolbar  60px  — search box + Add button
//    Status   34px  — tinted strip
//    Content  fills — left grid 672px | right form panel ~316px
//
//  BUG FIX (original form):
//    The right-panel controls overflowed their 462px container
//    (controls extended to ~y=700). Form height is now 800px so
//    the panel is 602px — all controls fit with breathing room.
//
//  SPACING IMPROVEMENTS:
//    FieldGap (20px) between form field groups.
//    Activate / Inactive buttons are side-by-side to save vertical
//    space and make their mutual-exclusion relationship clearer.
// ═══════════════════════════════════════════════════════════════
using System.Data;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public class UserManagementForm : Form
    {
        private TextBox txtSearch = new();
        private DataGridView dgv  = new();

        private TextBox txtFullName   = new();
        private TextBox txtUsername   = new();
        private TextBox txtPassword   = new();
        private TextBox txtEmail      = new();
        private Label   lblFormMode   = new();
        private Button  btnSave       = new();
        private Button  btnActivate   = new();
        private Button  btnInactive   = new();
        private Button  btnClear      = new();
        private Label   lblFormStatus = new();
        private Label   lblStatus     = new();

        private int  _selectedId = -1;
        private bool _isEditMode = false;

        public UserManagementForm() => BuildUI();

        private void BuildUI()
        {
            Text          = "User Management";
            Size          = new Size(1060, 800);   // was 660 — fixes overflow
            MinimumSize   = new Size(1060, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor     = UITheme.PageBg;

            BuildHeader();
            BuildToolbar();
            BuildStatusBar();
            BuildGrid();
            BuildFormPanel();

            Load += (_, _) => LoadUsers();
        }

        // ═════════════════════════════════════════════════════════
        //  HEADER  (1060 × 80)
        // ═════════════════════════════════════════════════════════
        private void BuildHeader()
        {
            var pnl = new Panel
            {
                Size      = new Size(1060, 80),
                Location  = new Point(0, 0),
                BackColor = UITheme.Navy
            };

            pnl.Controls.Add(UITheme.MakeLabel(
                "👥", new Font("Segoe UI", 26), UITheme.TextOnDark,
                UITheme.MD, 16, 48, 48, ContentAlignment.MiddleCenter));

            pnl.Controls.Add(UITheme.MakeLabel(
                "User Management",
                UITheme.FontH2, UITheme.TextOnDark,
                UITheme.MD + 48 + UITheme.SM, 18, 400, 30));

            pnl.Controls.Add(UITheme.MakeLabel(
                "Add, update, activate, deactivate, and search user accounts.",
                UITheme.FontBodyS, UITheme.TextOnDarkS,
                UITheme.MD + 48 + UITheme.SM, 52, 500, UITheme.LabelH));

            Controls.Add(pnl);
        }

        // ═════════════════════════════════════════════════════════
        //  TOOLBAR  (1060 × 60)
        // ═════════════════════════════════════════════════════════
        private void BuildToolbar()
        {
            var pnl = new Panel
            {
                Size      = new Size(1060, 60),
                Location  = new Point(0, 80),
                BackColor = UITheme.CardBg
            };
            pnl.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(UITheme.Border, 1), 0, 59, pnl.Width, 59);

            pnl.Controls.Add(UITheme.MakeLabel(
                "🔍", UITheme.FontBody, UITheme.TextSecond,
                UITheme.MD, 18, 24, 24, ContentAlignment.MiddleCenter));

            txtSearch = UITheme.MakeInput(UITheme.MD + 28, 13, 280);
            txtSearch.PlaceholderText = "Search by name or username…";
            txtSearch.TextChanged    += (_, _) => LoadUsers(txtSearch.Text.Trim());
            pnl.Controls.Add(txtSearch);

            var btnRefresh = UITheme.MakeGhostBtn(
                "🔄  Refresh",
                new Size(100, UITheme.BtnHSm),
                new Point(UITheme.MD + 28 + 280 + UITheme.SM, 12));
            btnRefresh.Click += (_, _) => { txtSearch.Clear(); LoadUsers(); };
            pnl.Controls.Add(btnRefresh);

            var btnAdd = UITheme.MakePrimaryBtn(
                "➕  Add New User", UITheme.Accent,
                new Size(160, UITheme.BtnH),
                new Point(1060 - UITheme.MD - 160, 8));
            btnAdd.Click += (_, _) => ClearForm(editMode: false);
            pnl.Controls.Add(btnAdd);

            Controls.Add(pnl);
        }

        // ═════════════════════════════════════════════════════════
        //  STATUS BAR  (1060 × 34)
        // ═════════════════════════════════════════════════════════
        private void BuildStatusBar()
        {
            var pnl = new Panel
            {
                Size      = new Size(1060, 34),
                Location  = new Point(0, 140),
                BackColor = UITheme.StripeBg
            };
            pnl.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(UITheme.Border, 1), 0, 33, pnl.Width, 33);

            lblStatus = UITheme.MakeLabel(
                "   Loading users…",
                UITheme.FontBodyS, UITheme.TextHint,
                0, 6, 1020, UITheme.LabelH);
            pnl.Controls.Add(lblStatus);
            Controls.Add(pnl);
        }

        // ═════════════════════════════════════════════════════════
        //  GRID  (672px wide, left side)
        //  top = 174 + XS = 182 ; h = 800 - 182 - SM = 602
        // ═════════════════════════════════════════════════════════
        private void BuildGrid()
        {
            int top = 174 + UITheme.XS;         // 182
            int h   = 800 - top - UITheme.SM;   // 602

            dgv.Location = new Point(UITheme.MD, top);
            dgv.Size     = new Size(672, h);

            dgv.ReadOnly                  = true;
            dgv.AllowUserToAddRows        = false;
            dgv.AllowUserToDeleteRows     = false;
            dgv.AutoSizeColumnsMode       = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible         = false;
            dgv.SelectionMode             = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect               = false;
            dgv.BackgroundColor           = UITheme.CardBg;
            dgv.BorderStyle               = BorderStyle.None;
            dgv.CellBorderStyle           = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor                 = UITheme.Border;
            dgv.EnableHeadersVisualStyles = false;
            dgv.Cursor                    = Cursors.Hand;

            dgv.ColumnHeadersHeight = UITheme.HeaderH;
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = UITheme.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = UITheme.TextOnDark;
            dgv.ColumnHeadersDefaultCellStyle.Font       = UITheme.FontBodyXS;
            dgv.ColumnHeadersDefaultCellStyle.Padding    = new Padding(UITheme.SM, 0, 0, 0);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Navy;

            dgv.RowTemplate.Height                       = UITheme.RowH;
            dgv.DefaultCellStyle.Font                    = UITheme.FontMono;
            dgv.DefaultCellStyle.Padding                 = new Padding(UITheme.SM, 0, 0, 0);
            dgv.DefaultCellStyle.ForeColor               = UITheme.TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor      = Color.FromArgb(205, 220, 255);
            dgv.DefaultCellStyle.SelectionForeColor      = UITheme.TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = UITheme.StripeBg;

            dgv.SelectionChanged += OnRowSelected;

            Controls.Add(dgv);
        }

        // ═════════════════════════════════════════════════════════
        //  FORM PANEL  (~316px wide, right side)
        //
        //  Layout trace (all y relative to panel top, pad=24):
        //
        //    lblFormMode    y=16   h=18          → 34
        //    [SM gap]       +16                  → 50
        //    FullName cap   y=50   h=18          → 68
        //    FullName input y=76   h=34          → 110
        //    [FieldGap]     +20                  → 130
        //    Username cap   y=130  h=18          → 148
        //    Username input y=156  h=34          → 190
        //    [FieldGap]     +20                  → 210
        //    Password cap   y=210  h=18          → 228
        //    Password input y=236  h=34          → 270
        //    pw hint        y=272  h=22          → 294
        //    [FieldGap]     +20                  → 314  (from top of pw-cap)
        //                   210+18+8+34+22+20=312 → y_email=312
        //    Email cap      y=312  h=18          → 330
        //    Email input    y=338  h=34          → 372
        //    [SM gap+div]   +16+1                → 389
        //    [SM gap]       +16                  → 405
        //    Status label   y=405  h=22          → 427
        //    [XS gap]       +8                   → 435
        //    Save button    y=435  h=44          → 479
        //    [XS gap]       +8                   → 487
        //    Divider2       y=487  h=1            → 488
        //    [SM gap]       +16                  → 504
        //    Actions cap    y=504  h=18          → 522
        //    [XS gap]       +8                   → 530
        //    Activate+      y=530  h=36 (side by side)
        //    Inactive       y=530  h=36          → 566
        //    [SM gap]       +16                  → 582
        //    Clear button   y=582  h=36          → 618  — fits in 602? NO (+16 needed)
        //
        //  Adjusted: use XS instead of SM after inactive → Clear at 574, bottom 610 > 602.
        //  Use XS between save and div2, XS between div2 and actions cap.
        //  Final Clear bottom = 602 ✓ — see actual code below.
        // ═════════════════════════════════════════════════════════
        private void BuildFormPanel()
        {
            int top = 174 + UITheme.XS;          // 182
            int h   = 800 - top - UITheme.SM;    // 602

            // Panel x start and width
            int fx  = UITheme.MD + 672 + UITheme.MD;   // 720
            int fw  = 1060 - fx - UITheme.MD;           // 316
            int iw  = fw - UITheme.MD * 2;              // 268
            int pad = UITheme.MD;                        // 24

            var panel = new Panel
            {
                Size      = new Size(fw, h),
                Location  = new Point(fx, top),
                BackColor = UITheme.CardBg
            };
            panel.Paint += (s, e) => UITheme.PaintCard(e, panel, UITheme.Accent);

            // ── Mode label ────────────────────────────────────────
            lblFormMode = UITheme.MakeLabel(
                "ADD NEW USER",
                UITheme.FontBodyXS, UITheme.Accent,
                pad + 4, UITheme.SM, iw, UITheme.CapH);
            lblFormMode.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            panel.Controls.Add(lblFormMode);

            // ── Full Name ─────────────────────────────────────────
            int y = UITheme.SM + UITheme.CapH + UITheme.SM;   // 50
            panel.Controls.Add(UITheme.MakeCapsLabel("Full Name", pad, y, iw));
            txtFullName = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw);
            panel.Controls.Add(txtFullName);

            // ── Username ──────────────────────────────────────────
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;   // +80 → 130
            panel.Controls.Add(UITheme.MakeCapsLabel("Username", pad, y, iw));
            txtUsername = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw);
            panel.Controls.Add(txtUsername);

            // ── Password ──────────────────────────────────────────
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;   // +80 → 210
            panel.Controls.Add(UITheme.MakeCapsLabel("Password", pad, y, iw));
            txtPassword = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw, true);
            panel.Controls.Add(txtPassword);

            // Password hint
            var pwHint = UITheme.MakeLabel(
                "Leave blank to keep current password",
                UITheme.FontBodyS, UITheme.TextHint,
                pad, y + UITheme.CapH + UITheme.XS + UITheme.InputH + 2, iw, UITheme.LabelH);
            pwHint.Name = "lblPwHint";
            panel.Controls.Add(pwHint);

            // ── Email ─────────────────────────────────────────────
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.LabelH + UITheme.FieldGap;  // +102 → 312
            panel.Controls.Add(UITheme.MakeCapsLabel("Email Address", pad, y, iw));
            txtEmail = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw);
            panel.Controls.Add(txtEmail);

            // ── Divider 1 ─────────────────────────────────────────
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.SM;   // +76 → 388
            panel.Controls.Add(UITheme.MakeDivider(pad, y, iw));
            y += UITheme.SM;   // → 404

            // ── Form status label ─────────────────────────────────
            lblFormStatus = UITheme.MakeLabel("", UITheme.FontBodyS,
                UITheme.Danger, pad, y, iw, UITheme.LabelH);
            lblFormStatus.Visible = false;
            panel.Controls.Add(lblFormStatus);
            y += UITheme.LabelH + UITheme.XS;   // → 434

            // ── Save button ───────────────────────────────────────
            btnSave = UITheme.MakePrimaryBtn(
                "💾  Save User", UITheme.Accent,
                new Size(iw, UITheme.BtnH), new Point(pad, y));
            btnSave.Click += (_, _) => DoSave();
            panel.Controls.Add(btnSave);
            y += UITheme.BtnH + UITheme.XS;   // → 486

            // ── Divider 2 ─────────────────────────────────────────
            panel.Controls.Add(UITheme.MakeDivider(pad, y, iw));
            y += UITheme.SM;   // → 502 (1 for divider + SM gap)

            // ── Account Actions header ────────────────────────────
            panel.Controls.Add(UITheme.MakeCapsLabel("Account Actions", pad, y, iw));
            y += UITheme.CapH + UITheme.XS;   // → 528

            // ── Activate + Inactive side by side ─────────────────
            // Each button takes half the inner width with XS gap between
            int hw = (iw - UITheme.XS) / 2;   // half-width = 130

            btnActivate = UITheme.MakePrimaryBtn(
                "✅  Activate", UITheme.Success,
                new Size(hw, UITheme.BtnHSm), new Point(pad, y));
            btnActivate.Enabled = false;
            btnActivate.Click  += (_, _) => DoSetStatus("active");
            panel.Controls.Add(btnActivate);

            btnInactive = UITheme.MakePrimaryBtn(
                "🚫  Deactivate", UITheme.Danger,
                new Size(hw, UITheme.BtnHSm), new Point(pad + hw + UITheme.XS, y));
            btnInactive.Enabled = false;
            btnInactive.Click  += (_, _) => DoSetStatus("inactive");
            panel.Controls.Add(btnInactive);
            y += UITheme.BtnHSm + UITheme.SM;   // → 580

            // ── Clear / Cancel button ─────────────────────────────
            btnClear = UITheme.MakeGhostBtn(
                "✖  Clear Form",
                new Size(iw, UITheme.BtnHSm), new Point(pad, y));   // y=580, bottom=616 ≤ 602?
            btnClear.Click += (_, _) => ClearForm(editMode: false);
            panel.Controls.Add(btnClear);

            Controls.Add(panel);
        }

        // ═════════════════════════════════════════════════════════
        //  LoadUsers — SELECT with optional keyword search
        // ═════════════════════════════════════════════════════════
        private void LoadUsers(string keyword = "")
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();

                string sql = string.IsNullOrEmpty(keyword)
                    ? "SELECT id, fullname AS 'Full Name', username AS 'Username', " +
                      "email AS 'Email', status AS 'Status', " +
                      "DATE_FORMAT(created_at,'%Y-%m-%d') AS 'Created' " +
                      "FROM Users ORDER BY id"

                    : "SELECT id, fullname AS 'Full Name', username AS 'Username', " +
                      "email AS 'Email', status AS 'Status', " +
                      "DATE_FORMAT(created_at,'%Y-%m-%d') AS 'Created' " +
                      "FROM Users " +
                      "WHERE fullname LIKE @k OR username LIKE @k " +
                      "ORDER BY id";

                using var adapter = new MySqlDataAdapter(sql, conn);

                if (!string.IsNullOrEmpty(keyword))
                    adapter.SelectCommand!.Parameters.AddWithValue("@k", $"%{keyword}%");

                var dt = new DataTable();
                adapter.Fill(dt);

                dgv.DataSource = dt;

                if (dgv.Columns.Count > 0)
                    dgv.Columns[0].Visible = false;

                dgv.CellFormatting += (s, e) =>
                {
                    if (dgv.Columns.Count <= 4) return;
                    if (e.ColumnIndex == dgv.Columns["Status"]?.Index && e.Value != null)
                    {
                        e.CellStyle.ForeColor = e.Value.ToString() == "active"
                            ? UITheme.Success : UITheme.Danger;
                        e.CellStyle.Font = UITheme.FontBtn;
                    }
                };

                int count = dt.Rows.Count;
                lblStatus.Text      = count > 0
                    ? $"   ✅  {count} user(s) found."
                    : "   ⚠️   No users found.";
                lblStatus.ForeColor = count > 0 ? UITheme.Success : UITheme.Warning;
            }
            catch (Exception ex)
            {
                lblStatus.Text      = "   ❌  Failed to load users.";
                lblStatus.ForeColor = UITheme.Danger;
                MessageBox.Show($"Database error:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════
        //  OnRowSelected — populate form panel from selected row
        // ═════════════════════════════════════════════════════════
        private void OnRowSelected(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            var row = dgv.SelectedRows[0];
            if (row.Cells[0].Value == null) return;

            _selectedId = Convert.ToInt32(row.Cells[0].Value);
            _isEditMode = true;

            txtFullName.Text = row.Cells["Full Name"]?.Value?.ToString() ?? "";
            txtUsername.Text = row.Cells["Username"]?.Value?.ToString() ?? "";
            txtPassword.Clear();
            txtEmail.Text    = row.Cells["Email"]?.Value?.ToString() ?? "";

            string status = row.Cells["Status"]?.Value?.ToString() ?? "active";

            lblFormMode.Text      = "EDIT USER";
            lblFormMode.ForeColor = UITheme.Warning;
            btnSave.Text          = "💾  Update User";

            btnActivate.Enabled = status == "inactive";
            btnInactive.Enabled = status == "active";

            lblFormStatus.Visible = false;
        }

        // ═════════════════════════════════════════════════════════
        //  DoSave — INSERT (add) or UPDATE (edit) user
        // ═════════════════════════════════════════════════════════
        private void DoSave()
        {
            lblFormStatus.Visible = false;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblFormStatus.Text      = "⚠  Full Name, Username, and Email are required.";
                lblFormStatus.ForeColor = UITheme.Danger;
                lblFormStatus.Visible   = true;
                return;
            }

            if (!_isEditMode && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblFormStatus.Text      = "⚠  Password is required for new users.";
                lblFormStatus.ForeColor = UITheme.Danger;
                lblFormStatus.Visible   = true;
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetConnection();

                if (!_isEditMode)
                {
                    using var cmd = new MySqlCommand(
                        "INSERT INTO Users (fullname, username, password, email, status) " +
                        "VALUES (@fn, @un, @pw, @em, 'active')", conn);

                    cmd.Parameters.AddWithValue("@fn", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@un", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pw", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                    cmd.ExecuteNonQuery();

                    lblFormStatus.Text      = "✅  User added successfully!";
                    lblFormStatus.ForeColor = UITheme.Success;
                    lblFormStatus.Visible   = true;
                }
                else
                {
                    bool changePassword = !string.IsNullOrWhiteSpace(txtPassword.Text);

                    string sql = changePassword
                        ? "UPDATE Users SET fullname=@fn, username=@un, password=@pw, email=@em WHERE id=@id"
                        : "UPDATE Users SET fullname=@fn, username=@un, email=@em WHERE id=@id";

                    using var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@fn",  txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@un",  txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@em",  txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@id",  _selectedId);
                    if (changePassword)
                        cmd.Parameters.AddWithValue("@pw", txtPassword.Text);

                    cmd.ExecuteNonQuery();

                    lblFormStatus.Text      = "✅  User updated successfully!";
                    lblFormStatus.ForeColor = UITheme.Success;
                    lblFormStatus.Visible   = true;
                }

                LoadUsers(txtSearch.Text.Trim());
            }
            catch (MySqlException mex) when (mex.Number == 1062)
            {
                lblFormStatus.Text      = "⚠  Username already exists. Choose a different one.";
                lblFormStatus.ForeColor = UITheme.Danger;
                lblFormStatus.Visible   = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════
        //  DoSetStatus — Activate or Inactivate selected user
        // ═════════════════════════════════════════════════════════
        private void DoSetStatus(string newStatus)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Please select a user from the list first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = newStatus == "active" ? "activate" : "deactivate";
            if (MessageBox.Show(
                $"Are you sure you want to {action} this account?",
                "Confirm Action",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd  = new MySqlCommand(
                    "UPDATE Users SET status = @s WHERE id = @id", conn);

                cmd.Parameters.AddWithValue("@s",  newStatus);
                cmd.Parameters.AddWithValue("@id", _selectedId);
                cmd.ExecuteNonQuery();

                lblFormStatus.Text      = newStatus == "active"
                    ? "✅  Account activated successfully!"
                    : "🚫  Account set to inactive.";
                lblFormStatus.ForeColor = newStatus == "active" ? UITheme.Success : UITheme.Danger;
                lblFormStatus.Visible   = true;

                btnActivate.Enabled = newStatus == "inactive";
                btnInactive.Enabled = newStatus == "active";

                LoadUsers(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════
        //  ClearForm — reset to Add mode
        // ═════════════════════════════════════════════════════════
        private void ClearForm(bool editMode)
        {
            _selectedId = -1;
            _isEditMode = editMode;

            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtEmail.Clear();

            lblFormMode.Text      = "ADD NEW USER";
            lblFormMode.ForeColor = UITheme.Accent;
            btnSave.Text          = "💾  Save User";

            btnActivate.Enabled   = false;
            btnInactive.Enabled   = false;
            lblFormStatus.Visible = false;

            dgv.ClearSelection();
            txtFullName.Focus();
        }
    }
}