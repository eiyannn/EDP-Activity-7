// ═══════════════════════════════════════════════════════════════
//  LoginForm.cs  —  FORM 1  (Activity 5 — DB Authentication)
//  Layout: 880 × 560  (+20px taller for better breathing room)
//    Left  340px  — navy branding panel
//    Right 540px  — white login card (440 × 470, margin 45 / 45)
//
//  SPACING IMPROVEMENT: uses UITheme.FieldGap (20px) between
//  field groups instead of SM (16px) for a more spacious feel.
// ═══════════════════════════════════════════════════════════════
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public class LoginForm : Form
    {
        private TextBox txtUser = new();
        private TextBox txtPass = new();
        private Label   lblErr  = new();

        public LoginForm() => BuildUI();

        private void BuildUI()
        {
            Text            = "Library Management System — Login";
            Size            = new Size(880, 560);
            MinimumSize     = new Size(880, 560);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = UITheme.Navy;

            BuildLeftPanel();
            BuildRightPanel();
        }

        // ── LEFT: Branding (340 × 560) ────────────────────────────
        private void BuildLeftPanel()
        {
            var pnl = new Panel
            {
                Size      = new Size(340, 560),
                Location  = new Point(0, 0),
                BackColor = UITheme.Navy
            };

            int cx  = 170;
            int top = 172;   // vertically centered for the taller form

            pnl.Controls.Add(UITheme.MakeLabel(
                "📚", UITheme.FontH1, UITheme.TextOnDark,
                cx - 28, top, 56, 56,
                ContentAlignment.MiddleCenter));

            pnl.Controls.Add(UITheme.MakeLabel(
                "Library Management\nSystem",
                UITheme.FontH1, UITheme.TextOnDark,
                30, top + 56 + UITheme.XS,
                280, 72,
                ContentAlignment.MiddleCenter));

            pnl.Controls.Add(new Panel
            {
                Size      = new Size(48, 3),
                Location  = new Point(cx - 24, top + 56 + UITheme.XS + 72 + UITheme.XS),
                BackColor = UITheme.Accent
            });

            pnl.Controls.Add(UITheme.MakeLabel(
                "Administrator Portal",
                UITheme.FontBodyS, UITheme.TextOnDarkS,
                30, top + 56 + UITheme.XS + 72 + UITheme.XS + 3 + UITheme.SM,
                280, UITheme.LabelH,
                ContentAlignment.MiddleCenter));

            Controls.Add(pnl);
        }

        // ── RIGHT: Login card (540 × 560) ─────────────────────────
        private void BuildRightPanel()
        {
            var pnlRight = new Panel
            {
                Size      = new Size(540, 560),
                Location  = new Point(340, 0),
                BackColor = UITheme.PageBg
            };

            int cw = 440;
            int cx = 50;
            int cy = 45;    // card top margin

            var card = new Panel
            {
                Size      = new Size(cw, 470),   // +20px from original 450
                Location  = new Point(cx, cy),
                BackColor = UITheme.CardBg
            };
            card.Paint += (s, e) => UITheme.PaintCard(e, card);

            int pad = UITheme.MD;   // 24
            int iw  = cw - pad * 2; // 392

            // ── Welcome heading ───────────────────────────────────
            card.Controls.Add(UITheme.MakeLabel(
                "Welcome Back",
                UITheme.FontH2, UITheme.TextPrimary,
                pad, UITheme.MD, iw, 32));

            card.Controls.Add(UITheme.MakeLabel(
                "Sign in to your admin account to continue.",
                UITheme.FontBodyS, UITheme.TextSecond,
                pad, UITheme.MD + 32 + UITheme.XS, iw, UITheme.LabelH));

            card.Controls.Add(UITheme.MakeDivider(pad, 104, iw));

            // ── Username ──────────────────────────────────────────
            //   y1 = 120  (16px below divider)
            int y1 = 120;
            card.Controls.Add(UITheme.MakeCapsLabel("Username", pad, y1, iw));
            txtUser = UITheme.MakeInput(pad, y1 + UITheme.CapH + UITheme.XS, iw);
            txtUser.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) txtPass.Focus(); };
            card.Controls.Add(txtUser);

            // ── Password ──────────────────────────────────────────
            //   FieldGap (20) instead of SM (16) = 4px more space
            int y2 = y1 + UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;
            card.Controls.Add(UITheme.MakeCapsLabel("Password", pad, y2, iw));
            txtPass = UITheme.MakeInput(pad, y2 + UITheme.CapH + UITheme.XS, iw, true);
            txtPass.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };
            card.Controls.Add(txtPass);

            // ── Error label ───────────────────────────────────────
            int y3 = y2 + UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.SM;
            lblErr = UITheme.MakeLabel("", UITheme.FontBodyS,
                UITheme.Danger, pad, y3, iw, UITheme.LabelH);
            lblErr.Visible = false;
            card.Controls.Add(lblErr);

            // ── Sign In button ────────────────────────────────────
            int y4 = y3 + UITheme.LabelH + UITheme.XS;
            var btnLogin = UITheme.MakePrimaryBtn(
                "Sign In", UITheme.Accent,
                new Size(iw, UITheme.BtnH), new Point(pad, y4));
            btnLogin.Click += (_, _) => DoLogin();
            card.Controls.Add(btnLogin);

            // ── Divider above forgot link ─────────────────────────
            int y5 = y4 + UITheme.BtnH + UITheme.MD;
            card.Controls.Add(UITheme.MakeDivider(pad, y5, iw));

            // ── Forgot link ───────────────────────────────────────
            var lnk = new LinkLabel
            {
                Text      = "Forgot your password?",
                Font      = UITheme.FontBodyS,
                AutoSize  = false,
                Size      = new Size(iw, UITheme.LabelH),
                Location  = new Point(pad, y5 + UITheme.SM),
                TextAlign = ContentAlignment.MiddleCenter,
                LinkColor = UITheme.Accent,
                BackColor = Color.Transparent
            };
            lnk.LinkClicked += (_, _) => new PasswordRecoveryForm().ShowDialog();
            card.Controls.Add(lnk);

            pnlRight.Controls.Add(card);
            Controls.Add(pnlRight);
        }

        // ═════════════════════════════════════════════════════════
        //  DoLogin — queries Users table in MySQL
        // ═════════════════════════════════════════════════════════
        private void DoLogin()
        {
            lblErr.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUser.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text))
            {
                lblErr.Text    = "⚠  Please fill in both fields.";
                lblErr.Visible = true;
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd  = new MySqlCommand(
                    "SELECT status FROM Users " +
                    "WHERE username = @u AND password = @p " +
                    "LIMIT 1", conn);

                cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                var result = cmd.ExecuteScalar();

                if (result == null)
                {
                    lblErr.Text    = "⚠  Invalid username or password. Please try again.";
                    lblErr.Visible = true;
                    txtPass.Clear();
                    txtPass.Focus();
                }
                else if (result.ToString() == "inactive")
                {
                    lblErr.Text    = "⚠  Your account is inactive. Contact the administrator.";
                    lblErr.Visible = true;
                }
                else
                {
                    var dash = new DashboardForm();
                    dash.FormClosed += (_, _) => Close();
                    Hide();
                    dash.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database connection error:\n\n{ex.Message}",
                    "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}