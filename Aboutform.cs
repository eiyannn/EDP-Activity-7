// ═══════════════════════════════════════════════════════════════
//  AboutForm.cs  —  FORM 5
//  Layout : 520 × 820  (+30px from original 790)
//    Header  120px  — navy banner
//    Card 1  276px  — About the System  (was 252, +24 for row height)
//    Card 2  264px  — Developer Info
//    Button   44px  — Close
//  All gaps = UITheme.MD (24px)
//
//  SPACING IMPROVEMENT:
//    Feature rows now 28px tall (from 24px) — much easier to read.
//    Card 1 height expanded to 276 to absorb the extra row space.
//    All y-positions below Card 1 adjusted accordingly.
// ═══════════════════════════════════════════════════════════════
namespace LibraryManagementSystem
{
    public class AboutForm : Form
    {
        public AboutForm() => BuildUI();

        private void BuildUI()
        {
            Text            = "About — Library Management System";
            Size            = new Size(520, 820);
            MinimumSize     = new Size(520, 820);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            BackColor       = UITheme.PageBg;

            BuildHeader();
            BuildAboutCard();
            BuildDevCard();
            BuildCloseButton();
        }

        // ── Header (520 × 120) ────────────────────────────────────
        private void BuildHeader()
        {
            var pnl = new Panel
            {
                Size      = new Size(520, 120),
                Location  = new Point(0, 0),
                BackColor = UITheme.Navy
            };

            pnl.Controls.Add(UITheme.MakeLabel(
                "📚", new Font("Segoe UI", 36), UITheme.TextOnDark,
                UITheme.MD, UITheme.MD, 60, 72,
                ContentAlignment.MiddleCenter));

            pnl.Controls.Add(UITheme.MakeLabel(
                "Library Management System",
                UITheme.FontH2, UITheme.TextOnDark,
                UITheme.MD + 60 + UITheme.SM, 22, 370, 30));

            pnl.Controls.Add(UITheme.MakeLabel(
                "Version 1.0.0  ·  Desktop Application",
                UITheme.FontBodyS, UITheme.TextOnDarkS,
                UITheme.MD + 60 + UITheme.SM, 58, 370, UITheme.LabelH));

            pnl.Controls.Add(UITheme.MakeLabel(
                "C#  ·  WinForms  ·  MySQL  ·  .NET 8",
                UITheme.FontBodyS, UITheme.TextHint,
                UITheme.MD + 60 + UITheme.SM, 82, 370, UITheme.LabelH));

            Controls.Add(pnl);
        }

        // ── Card 1: About the System (460 × 276) ─────────────────
        //  top = 120 + 24 = 144
        //  Height: 108 (static top section) + 6 rows × 28px = 276
        private void BuildAboutCard()
        {
            int cw   = 460;
            int pad  = UITheme.MD;    // 24
            int iw   = cw - pad * 2; // 412
            int top  = 120 + UITheme.MD;

            var card = new Panel
            {
                Size      = new Size(cw, 276),
                Location  = new Point(30, top),
                BackColor = UITheme.CardBg
            };
            card.Paint += (s, e) => UITheme.PaintCard(e, card, UITheme.Success);

            // Section heading
            card.Controls.Add(UITheme.MakeCapsLabel("About the System", pad, UITheme.SM, iw));

            // Description paragraph
            card.Controls.Add(UITheme.MakeLabel(
                "The Library Management System (LMS) is a desktop application " +
                "designed to help librarians and administrators efficiently manage " +
                "day-to-day library operations from a single, centralized interface.",
                UITheme.FontBody, UITheme.TextPrimary,
                pad, UITheme.SM + UITheme.CapH + UITheme.XS, iw, 56));

            // Divider (same y as before)
            card.Controls.Add(UITheme.MakeDivider(pad, 100, iw));

            // Feature list — 6 rows × 28px = 168px  (100+8+168 = 276 ✓)
            var features = new[]
            {
                ("📖", "Manage and track book inventory and categories"),
                ("👥", "Register and maintain library member records"),
                ("🔄", "Process book loans and monitor return deadlines"),
                ("⚠️",  "Detect and flag overdue books automatically"),
                ("💰", "Calculate and record member fines via built-in rules"),
                ("📊", "Generate real-time reports from live database views"),
            };

            int fy = 108;
            foreach (var (icon, desc) in features)
            {
                // Icon vertically centred in the 28px row
                card.Controls.Add(UITheme.MakeLabel(
                    icon, UITheme.FontBodyS, UITheme.TextSecond,
                    pad, fy, 24, 26, ContentAlignment.MiddleCenter));

                card.Controls.Add(UITheme.MakeLabel(
                    desc, UITheme.FontBodyS, UITheme.TextPrimary,
                    pad + 28, fy + 3, iw - 28, 22));   // +3 nudge for visual baseline align

                fy += 28;   // 28px rows (was 24px) — noticeably more legible
            }

            Controls.Add(card);
        }

        // ── Card 2: Developer Information (460 × 264) ─────────────
        //  top = 144 + 276 + 24 = 444  (was 420)
        private void BuildDevCard()
        {
            int cw  = 460;
            int pad = UITheme.MD;
            int iw  = cw - pad * 2;
            int top = 120 + UITheme.MD + 276 + UITheme.MD;

            var card = new Panel
            {
                Size      = new Size(cw, 264),
                Location  = new Point(30, top),
                BackColor = UITheme.CardBg
            };
            card.Paint += (s, e) => UITheme.PaintCard(e, card, UITheme.Accent);

            card.Controls.Add(UITheme.MakeCapsLabel("Developer Information", pad, UITheme.SM, iw));

            var rows = new (string label, string value)[]
            {
                ("👤  Developer",  "Sassa Gurl"),
                ("🎓  Course",     "BS Information Technology"),
                ("🏫  School",     "Bading University"),
                ("📅  Year",       DateTime.Now.Year.ToString()),
                ("🛠️  Stack",      "C#  ·  WinForms  ·  MySQL  ·  .NET 8"),
                ("📧  Contact",    "sassagurl@gmail.com"),
            };

            int labelColW = 140;
            int valueColX = pad + labelColW + UITheme.XS;
            int valueColW = iw - labelColW - UITheme.XS;
            int ry        = UITheme.SM + UITheme.CapH + UITheme.XS;  // 42

            foreach (var (label, value) in rows)
            {
                card.Controls.Add(UITheme.MakeLabel(
                    label, UITheme.FontBodyS, UITheme.TextSecond,
                    pad, ry, labelColW, UITheme.LabelH));

                card.Controls.Add(UITheme.MakeLabel(
                    value, UITheme.FontBody, UITheme.TextPrimary,
                    valueColX, ry, valueColW, UITheme.LabelH));

                ry += UITheme.LabelH + UITheme.XS;   // 30px per row
            }

            Controls.Add(card);
        }

        // ── Close button (460 × 44) ───────────────────────────────
        //  top = 444 + 264 + 24 = 732  (was 708)
        private void BuildCloseButton()
        {
            int top = 120 + UITheme.MD + 276 + UITheme.MD + 264 + UITheme.MD;

            var btn = UITheme.MakePrimaryBtn(
                "Close",
                UITheme.Navy,
                new Size(460, UITheme.BtnH),
                new Point(30, top));
            btn.Click += (_, _) => Close();
            Controls.Add(btn);
        }
    }
}