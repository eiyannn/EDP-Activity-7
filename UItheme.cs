// ═══════════════════════════════════════════════════════════════
//  UITheme.cs — Centralized Design System  (Improved Spacing)
//  All forms import from here. Change once, updates everywhere.
//
//  FONT PAIR:
//    Heading  → "Georgia"   (serif — distinct, authoritative)
//    Body     → "Segoe UI"  (sans-serif — clean, highly legible)
//
//  SPACING SCALE (px):
//    XS = 8  |  SM = 16  |  MD = 24  |  LG = 32  |  XL = 48
//
//  IMPROVEMENT NOTES:
//    FieldGap = 20  — replaces SM between form-field groups for
//                     more breathing room without bloating layout
//    CardPad  = 28  — inner card padding (slightly more than MD)
//    PaintCard now draws a subtle inner-shadow at the card bottom
// ═══════════════════════════════════════════════════════════════
namespace LibraryManagementSystem
{
    internal static class UITheme
    {
        // ── Font Pair ─────────────────────────────────────────────
        public static readonly Font FontH1    = new("Georgia", 18, FontStyle.Bold);
        public static readonly Font FontH2    = new("Georgia", 14, FontStyle.Bold);
        public static readonly Font FontH3    = new("Georgia", 11, FontStyle.Bold);

        public static readonly Font FontBody  = new("Segoe UI", 10);
        public static readonly Font FontBodyS = new("Segoe UI",  9);
        public static readonly Font FontBodyXS= new("Segoe UI",  8, FontStyle.Bold);
        public static readonly Font FontBtn   = new("Segoe UI", 10, FontStyle.Bold);
        public static readonly Font FontMono  = new("Segoe UI",  9);

        // ── Color Palette ─────────────────────────────────────────
        public static readonly Color Navy      = Color.FromArgb( 15,  32,  74);
        public static readonly Color NavyMid   = Color.FromArgb( 25,  50, 110);
        public static readonly Color Accent    = Color.FromArgb( 66, 133, 244);
        public static readonly Color AccentHov = Color.FromArgb( 48, 112, 220);

        public static readonly Color Success   = Color.FromArgb( 34, 155,  95);
        public static readonly Color Danger    = Color.FromArgb(210,  65,  55);
        public static readonly Color Warning   = Color.FromArgb(215, 135,  20);

        public static readonly Color PageBg    = Color.FromArgb(238, 242, 250);
        public static readonly Color CardBg    = Color.White;
        public static readonly Color InputBg   = Color.FromArgb(248, 249, 252);
        public static readonly Color StripeBg  = Color.FromArgb(244, 246, 252);

        public static readonly Color TextPrimary = Color.FromArgb( 22,  32,  58);
        public static readonly Color TextSecond  = Color.FromArgb( 95, 108, 138);
        public static readonly Color TextHint    = Color.FromArgb(160, 170, 192);
        public static readonly Color TextOnDark  = Color.White;
        public static readonly Color TextOnDarkS = Color.FromArgb(170, 192, 230);

        public static readonly Color Border      = Color.FromArgb(210, 216, 232);
        public static readonly Color BorderFocus = Accent;

        // ── Spacing Scale ─────────────────────────────────────────
        public const int XS = 8;
        public const int SM = 16;
        public const int MD = 24;
        public const int LG = 32;
        public const int XL = 48;

        /// <summary>
        /// Use between adjacent form-field groups instead of SM.
        /// Adds 4px of extra breathing room that makes forms feel
        /// significantly less cramped without increasing total height.
        /// </summary>
        public const int FieldGap = 20;

        /// <summary>
        /// Inner card padding — slightly more generous than MD.
        /// Use for cards that contain several stacked elements.
        /// </summary>
        public const int CardPad = 28;

        // ── Standard control heights ──────────────────────────────
        public const int InputH  = 34;
        public const int BtnH    = 44;
        public const int BtnHSm  = 36;
        public const int LabelH  = 22;
        public const int CapH    = 18;
        public const int RowH    = 36;
        public const int HeaderH = 40;

        // ── Sidebar width ─────────────────────────────────────────
        public const int SidebarW = 224;

        // ── Helper: card border + optional accent bar + inner shadow
        public static void PaintCard(PaintEventArgs e, Control card,
            Color? accentColor = null, int accentW = 4)
        {
            var g = e.Graphics;

            // Accent bar on the left edge
            if (accentColor.HasValue)
                g.FillRectangle(
                    new SolidBrush(accentColor.Value), 0, 0, accentW, card.Height);

            // Outer border
            g.DrawRectangle(new Pen(Border, 1), 0, 0, card.Width - 1, card.Height - 1);

            // Subtle inner shadow: two faint horizontal lines at card bottom
            // gives a lightweight "lifted" look without needing real drop shadows
            g.DrawLine(new Pen(Color.FromArgb(12, 0, 0, 0), 1),
                1, card.Height - 2, card.Width - 2, card.Height - 2);
            g.DrawLine(new Pen(Color.FromArgb(6, 0, 0, 0), 1),
                1, card.Height - 3, card.Width - 2, card.Height - 3);
        }

        // ── Helper: primary button ────────────────────────────────
        public static Button MakePrimaryBtn(string text, Color bg, Size size, Point loc)
        {
            var b = new Button
            {
                Text      = text,
                Font      = FontBtn,
                Size      = size,
                Location  = loc,
                BackColor = bg,
                ForeColor = TextOnDark,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, _) => ((Button)s!).BackColor = ControlPaint.Dark(bg, 0.10f);
            b.MouseLeave += (s, _) => ((Button)s!).BackColor = bg;
            return b;
        }

        // ── Helper: ghost / secondary button ─────────────────────
        public static Button MakeGhostBtn(string text, Size size, Point loc)
        {
            var b = new Button
            {
                Text      = text,
                Font      = FontBody,
                Size      = size,
                Location  = loc,
                BackColor = CardBg,
                ForeColor = TextSecond,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.BorderSize  = 1;
            b.MouseEnter += (s, _) => ((Button)s!).BackColor = StripeBg;
            b.MouseLeave += (s, _) => ((Button)s!).BackColor = CardBg;
            return b;
        }

        // ── Helper: CAPS section label ────────────────────────────
        public static Label MakeCapsLabel(string text, int x, int y, int width = 380)
        {
            return new Label
            {
                Text      = text.ToUpper(),
                Font      = FontBodyXS,
                ForeColor = TextSecond,
                AutoSize  = false,
                Size      = new Size(width, CapH),
                Location  = new Point(x, y),
                BackColor = Color.Transparent
            };
        }

        // ── Helper: general label ─────────────────────────────────
        public static Label MakeLabel(string text, Font font, Color color,
            int x, int y, int w, int h,
            ContentAlignment align = ContentAlignment.TopLeft)
        {
            return new Label
            {
                Text      = text,
                Font      = font,
                ForeColor = color,
                AutoSize  = false,
                Size      = new Size(w, h),
                Location  = new Point(x, y),
                BackColor = Color.Transparent,
                TextAlign = align
            };
        }

        // ── Helper: styled TextBox ────────────────────────────────
        public static TextBox MakeInput(int x, int y, int width, bool password = false)
        {
            var t = new TextBox
            {
                Font        = FontBody,
                Size        = new Size(width, InputH),
                Location    = new Point(x, y),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = InputBg,
                ForeColor   = TextPrimary
            };
            if (password) t.PasswordChar = '*';
            return t;
        }

        // ── Helper: thin horizontal divider ──────────────────────
        public static Panel MakeDivider(int x, int y, int width)
        {
            return new Panel
            {
                Size      = new Size(width, 1),
                Location  = new Point(x, y),
                BackColor = Border
            };
        }
    }
}