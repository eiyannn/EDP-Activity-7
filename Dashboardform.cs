// ═══════════════════════════════════════════════════════════════
//  DashboardForm.cs  —  FORM 3  (Activity 5 — Updated)
//  Layout : 1060 × 620
//    Sidebar  224px   — navy navigation
//    Content  836px   — page canvas
//
//  SPACING IMPROVEMENTS:
//    - Top bar height: 72px (from 64px) — more breathing room
//    - Stat cards:     248 × 180 (from 248 × 168) — roomier interior
//    - Section label / card gap now uses FieldGap consistently
// ═══════════════════════════════════════════════════════════════
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public class DashboardForm : Form
    {
        private Label lblClock      = new();
        private Label lblLoansVal   = new();
        private Label lblOverdueVal = new();
        private Label lblMembersVal = new();
        private System.Windows.Forms.Timer ticker = new();

        public DashboardForm() => BuildUI();

        private void BuildUI()
        {
            Text          = "Library Management System — Dashboard";
            Size          = new Size(1060, 620);
            MinimumSize   = new Size(1060, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor     = UITheme.PageBg;
            FormClosing  += OnClosing;

            BuildSidebar();
            BuildContent();

            ticker.Interval = 1000;
            ticker.Tick    += (_, _) =>
                lblClock.Text = DateTime.Now.ToString("ddd, MMM dd yyyy   hh:mm:ss tt");
            ticker.Start();

            Load += (_, _) => LoadStats();
        }

        // ═════════════════════════════════════════════════════════
        //  SIDEBAR  (224 × 620)
        // ═════════════════════════════════════════════════════════
        private void BuildSidebar()
        {
            var sb = new Panel
            {
                Size      = new Size(UITheme.SidebarW, 620),
                Location  = new Point(0, 0),
                BackColor = UITheme.Navy
            };

            // ── Logo strip (80px) ─────────────────────────────────
            var logo = new Panel
            {
                Size      = new Size(UITheme.SidebarW, 80),
                Location  = new Point(0, 0),
                BackColor = Color.FromArgb(10, 20, 52)
            };
            logo.Controls.Add(UITheme.MakeLabel(
                "📚  LMS",
                UITheme.FontH3, UITheme.TextOnDark,
                UITheme.SM, 22, 190, 28));
            logo.Controls.Add(UITheme.MakeLabel(
                "Admin Panel",
                UITheme.FontBodyS, UITheme.TextOnDarkS,
                UITheme.SM, 52, 190, UITheme.LabelH));

            // ── Admin badge ───────────────────────────────────────
            var badge = new Panel
            {
                Size      = new Size(UITheme.SidebarW - UITheme.SM * 2, 56),
                Location  = new Point(UITheme.SM, UITheme.MD + 80),
                BackColor = Color.FromArgb(28, 52, 112)
            };
            badge.Controls.Add(UITheme.MakeLabel(
                "👤", new Font("Segoe UI", 18), UITheme.TextOnDark,
                UITheme.XS, 10, 36, 36, ContentAlignment.MiddleCenter));
            badge.Controls.Add(UITheme.MakeLabel(
                "Administrator", UITheme.FontBtn, UITheme.TextOnDark,
                UITheme.XS + 36 + UITheme.XS, 8, 130, UITheme.LabelH));
            badge.Controls.Add(UITheme.MakeLabel(
                "Super Admin", UITheme.FontBodyS, UITheme.TextOnDarkS,
                UITheme.XS + 36 + UITheme.XS, 30, 130, UITheme.LabelH));

            // ── Nav section label ─────────────────────────────────
            int navBaseY = 80 + UITheme.MD + 56 + UITheme.MD;

            var lblNav = UITheme.MakeLabel(
                "NAVIGATION", UITheme.FontBodyXS, UITheme.TextOnDarkS,
                UITheme.SM, navBaseY + 4, 190, UITheme.CapH);

            // ── Nav buttons ───────────────────────────────────────
            int btnY = navBaseY + UITheme.CapH + UITheme.XS;

            var btnUsers   = MakeSideBtn("👥   User Management", btnY);
            var btnReports = MakeSideBtn("📊   View Reports",    btnY + 48);
            var btnAbout   = MakeSideBtn("ℹ️    About System",    btnY + 96);
            var btnLogout  = MakeSideBtn("🚪   Logout",           560);

            btnLogout.ForeColor = Color.FromArgb(255, 110, 100);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 200, 60, 60);

            btnUsers.Click   += (_, _) => new UserManagementForm().Show();
            btnReports.Click += (_, _) => new ReportForm().Show();
            btnAbout.Click   += (_, _) => new AboutForm().ShowDialog();
            btnLogout.Click  += (_, _) =>
            {
                if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ticker.Stop();
                    var login = new LoginForm();
                    login.Show();
                    this.Close();
                }
            };

            var div = new Panel
            {
                Size      = new Size(UITheme.SidebarW - UITheme.MD * 2, 1),
                Location  = new Point(UITheme.MD, 548),
                BackColor = Color.FromArgb(40, 255, 255, 255)
            };

            sb.Controls.AddRange(new Control[]
            { logo, badge, lblNav, btnUsers, btnReports, btnAbout, div, btnLogout });
            Controls.Add(sb);
        }

        private static Button MakeSideBtn(string text, int y)
        {
            var b = new Button
            {
                Text      = text,
                Font      = UITheme.FontBody,
                Size      = new Size(UITheme.SidebarW - UITheme.SM, 44),
                Location  = new Point(UITheme.XS, y),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(195, 210, 240),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(UITheme.SM, 0, 0, 0)
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 255, 255, 255);
            return b;
        }

        // ═════════════════════════════════════════════════════════
        //  CONTENT  (836 × 620, starts at x=224)
        // ═════════════════════════════════════════════════════════
        private void BuildContent()
        {
            int cw  = 836;
            int cx  = UITheme.SidebarW;
            int pad = UITheme.MD;   // 24

            var pnl = new Panel
            {
                Size      = new Size(cw, 620),
                Location  = new Point(cx, 0),
                BackColor = UITheme.PageBg
            };

            // ── Top bar (cw-pad*2) × 72  (+8px taller) ───────────
            int topBarH = 72;
            var topBar = new Panel
            {
                Size      = new Size(cw - pad * 2, topBarH),
                Location  = new Point(pad, pad),
                BackColor = UITheme.CardBg
            };
            topBar.Paint += (s, e) => UITheme.PaintCard(e, topBar);

            topBar.Controls.Add(UITheme.MakeLabel(
                "Dashboard Overview",
                UITheme.FontH2, UITheme.TextPrimary,
                UITheme.SM, (topBarH - 32) / 2, 280, 32));   // vertically centred

            lblClock.Font      = UITheme.FontBodyS;
            lblClock.ForeColor = UITheme.TextHint;
            lblClock.AutoSize  = false;
            lblClock.Size      = new Size(430, UITheme.LabelH);
            lblClock.Location  = new Point(topBar.Width - 430 - UITheme.SM,
                                           (topBarH - UITheme.LabelH) / 2);
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            lblClock.BackColor = Color.Transparent;
            topBar.Controls.Add(lblClock);

            // ── Section label ─────────────────────────────────────
            int secLblY = pad + topBarH + UITheme.SM;
            var lblSec = UITheme.MakeCapsLabel(
                "Quick Statistics", pad, secLblY, cw - pad * 2);

            // ── Stat cards ────────────────────────────────────────
            int cardTop = secLblY + UITheme.CapH + UITheme.XS;
            int cardW   = 248;
            int cardH   = 180;   // +12px from original 168
            int cardGap = 22;

            var cardLoans   = MakeStatCard("📋", "Active Loans",   UITheme.Accent,
                pad,                           cardTop, cardH, out lblLoansVal);
            var cardOverdue = MakeStatCard("⚠️",  "Overdue Books",  UITheme.Danger,
                pad + cardW + cardGap,          cardTop, cardH, out lblOverdueVal);
            var cardMembers = MakeStatCard("👥", "Total Members",  UITheme.Success,
                pad + (cardW + cardGap) * 2,    cardTop, cardH, out lblMembersVal);

            // ── Refresh button ────────────────────────────────────
            var btnRef = UITheme.MakeGhostBtn(
                "🔄  Refresh",
                new Size(128, UITheme.BtnHSm),
                new Point(pad, cardTop + cardH + UITheme.SM));
            btnRef.Click += (_, _) => LoadStats();

            pnl.Controls.AddRange(new Control[]
            { topBar, lblSec, cardLoans, cardOverdue, cardMembers, btnRef });
            Controls.Add(pnl);
        }

        // ── Stat card helper ──────────────────────────────────────
        // cardH is now passed in so the internal layout scales with it
        private static Panel MakeStatCard(string emoji, string title,
            Color accent, int x, int y, int cardH, out Label valLbl)
        {
            var card = new Panel
            {
                Size      = new Size(248, cardH),
                Location  = new Point(x, y),
                BackColor = UITheme.CardBg
            };
            card.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(accent), 0, 0, card.Width, 4);
                UITheme.PaintCard(e, card);
            };

            // Emoji — vertically centered in top half of card
            int emojiY = UITheme.MD;   // 24px from top (was SM=16)
            card.Controls.Add(UITheme.MakeLabel(
                emoji, new Font("Segoe UI", 28), UITheme.TextPrimary,
                UITheme.SM, emojiY, 48, 48,
                ContentAlignment.MiddleCenter));

            // Value label — aligned with emoji top
            valLbl = UITheme.MakeLabel(
                "—", UITheme.FontH1, accent,
                UITheme.SM + 48 + UITheme.XS, emojiY,
                152, 52);
            card.Controls.Add(valLbl);

            // Divider — at fixed offset from top (maintains clear separation)
            int divY = cardH - 52;   // 52px from bottom
            card.Controls.Add(UITheme.MakeDivider(0, divY, card.Width));

            // Title and subtitle — below divider with consistent 8px gap
            card.Controls.Add(UITheme.MakeLabel(
                title, UITheme.FontBodyS, UITheme.TextSecond,
                UITheme.SM, divY + UITheme.XS, 210, UITheme.LabelH));

            card.Controls.Add(UITheme.MakeLabel(
                "Live count", UITheme.FontBodyS, UITheme.TextHint,
                UITheme.SM, divY + UITheme.XS + UITheme.LabelH, 210, UITheme.LabelH));

            return card;
        }

        // ── DB Stats loader ───────────────────────────────────────
        private void LoadStats()
        {
            try
            {
                using var conn  = DatabaseHelper.GetConnection();
                lblLoansVal.Text   = DBCount(conn, "SELECT COUNT(*) FROM vw_ActiveLoans").ToString();
                lblOverdueVal.Text = DBCount(conn, "SELECT COUNT(*) FROM vw_OverdueBooks").ToString();
                lblMembersVal.Text = DBCount(conn, "SELECT COUNT(*) FROM Members").ToString();
            }
            catch
            {
                lblLoansVal.Text   =
                lblOverdueVal.Text =
                lblMembersVal.Text = "!";
            }
        }

        private static int DBCount(MySqlConnection c, string sql)
        {
            using var cmd = new MySqlCommand(sql, c);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void OnClosing(object? s, FormClosingEventArgs e) { }
    }
}