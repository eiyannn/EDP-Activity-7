// ═══════════════════════════════════════════════════════════════
//  PasswordRecoveryForm.cs  —  FORM 2  (Activity 5 — DB Recovery)
//  Layout : 480 × 500  (+20px from original 480)
//  Header : 100px navy banner
//  Card   : 420 × 340  (+40px; original 300 had a layout overflow)
//
//  SPACING FIX:
//    Step 1 card had controls overflowing past the 300px height
//    (Back button bottom was at y=328 in a 300px panel).
//    Card is now 340px — all content fits with room to breathe.
//    FieldGap (20px) used between field groups for consistency.
// ═══════════════════════════════════════════════════════════════
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public class PasswordRecoveryForm : Form
    {
        private TextBox txtUsername = new();
        private TextBox txtEmail    = new();
        private Panel   pnlStep1   = new();

        private TextBox txtNewPass     = new();
        private TextBox txtConfirmPass = new();
        private Panel   pnlStep2      = new();

        private Label lblStatus = new();
        private int   _userId   = -1;

        public PasswordRecoveryForm() => BuildUI();

        private void BuildUI()
        {
            Text            = "Password Recovery";
            Size            = new Size(480, 500);
            MinimumSize     = new Size(480, 500);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            BackColor       = UITheme.PageBg;

            BuildHeader();
            BuildStep1();
            BuildStep2();
        }

        // ── Header banner (480 × 100) ─────────────────────────────
        private void BuildHeader()
        {
            var pnl = new Panel
            {
                Size      = new Size(480, 100),
                Location  = new Point(0, 0),
                BackColor = UITheme.Navy
            };

            pnl.Controls.Add(UITheme.MakeLabel(
                "🔑", UITheme.FontH2, UITheme.TextOnDark,
                UITheme.MD, 24, 40, 40,
                ContentAlignment.MiddleCenter));

            pnl.Controls.Add(UITheme.MakeLabel(
                "Password Recovery",
                UITheme.FontH2, UITheme.TextOnDark,
                UITheme.MD + 40 + UITheme.SM, 20, 340, 30));

            pnl.Controls.Add(UITheme.MakeLabel(
                "Verify your account then set a new password.",
                UITheme.FontBodyS, UITheme.TextOnDarkS,
                UITheme.MD + 40 + UITheme.SM, 54, 340, UITheme.LabelH));

            Controls.Add(pnl);
        }

        // ═════════════════════════════════════════════════════════
        //  STEP 1 — Verify identity (420 × 340)
        //
        //  Layout trace (all y relative to panel top):
        //    Step badge cap   :  y=16,  h=18         → 34
        //    FieldGap-SM gap  :  +SM=16              → 50
        //    Username label   :  y=50,  h=18         → 68
        //    Username input   :  y=76,  h=34         → 110
        //    FieldGap         :  +20                 → 130
        //    Email label      :  y=130, h=18         → 148
        //    Email input      :  y=156, h=34         → 190
        //    XS gap           :  +8                  → 198
        //    Status label     :  y=198, h=22         → 220
        //    XS gap           :  +8                  → 228
        //    Verify button    :  y=228, h=44         → 272
        //    XS gap           :  +8                  → 280
        //    Back button      :  y=280, h=36         → 316 ✓ (< 340)
        // ═════════════════════════════════════════════════════════
        private void BuildStep1()
        {
            int cw  = 420;
            int pad = UITheme.MD;
            int iw  = cw - pad * 2;

            pnlStep1 = new Panel
            {
                Size      = new Size(cw, 340),
                Location  = new Point(30, 120),
                BackColor = UITheme.CardBg
            };
            pnlStep1.Paint += (s, e) => UITheme.PaintCard(e, pnlStep1);

            // Step badge
            pnlStep1.Controls.Add(UITheme.MakeCapsLabel(
                "Step 1 of 2 — Verify Your Account", pad, UITheme.SM, iw));

            // Username field
            int y1 = UITheme.SM + UITheme.CapH + UITheme.SM;   // 50
            pnlStep1.Controls.Add(UITheme.MakeCapsLabel("Username", pad, y1, iw));
            txtUsername = UITheme.MakeInput(pad, y1 + UITheme.CapH + UITheme.XS, iw);
            txtUsername.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) txtEmail.Focus(); };
            pnlStep1.Controls.Add(txtUsername);

            // Email field — FieldGap (20) between groups
            int y2 = y1 + UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;  // 130
            pnlStep1.Controls.Add(UITheme.MakeCapsLabel("Registered Email", pad, y2, iw));
            txtEmail = UITheme.MakeInput(pad, y2 + UITheme.CapH + UITheme.XS, iw);
            txtEmail.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) DoVerify(); };
            pnlStep1.Controls.Add(txtEmail);

            // Status label
            int y3 = y2 + UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.XS;   // 198
            lblStatus = UITheme.MakeLabel("", UITheme.FontBodyS,
                UITheme.Danger, pad, y3, iw, UITheme.LabelH);
            lblStatus.Visible = false;
            pnlStep1.Controls.Add(lblStatus);

            // Verify button
            int y4 = y3 + UITheme.LabelH + UITheme.XS;   // 228
            var btnVerify = UITheme.MakePrimaryBtn(
                "Verify Account →", UITheme.Success,
                new Size(iw, UITheme.BtnH), new Point(pad, y4));
            btnVerify.Click += (_, _) => DoVerify();
            pnlStep1.Controls.Add(btnVerify);

            // Back link
            var btnBack = UITheme.MakeGhostBtn(
                "← Back to Login",
                new Size(iw, UITheme.BtnHSm),
                new Point(pad, y4 + UITheme.BtnH + UITheme.XS));   // 280
            btnBack.Click += (_, _) => Close();
            pnlStep1.Controls.Add(btnBack);

            Controls.Add(pnlStep1);
        }

        // ═════════════════════════════════════════════════════════
        //  STEP 2 — Set new password (420 × 340)
        //
        //  Layout trace:
        //    Step badge       :  y=16,  h=18         → 34
        //    Note label       :  y=42,  h=22         → 64
        //    SM gap           :  +16                 → 80
        //    New Pass label   :  y=80,  h=18         → 98
        //    New Pass input   :  y=106, h=34         → 140
        //    FieldGap         :  +20                 → 160
        //    Confirm label    :  y=160, h=18         → 178
        //    Confirm input    :  y=186, h=34         → 220
        //    XS gap           :  +8                  → 228
        //    Status label 2   :  y=228, h=22         → 250
        //    XS gap           :  +8                  → 258
        //    Save button      :  y=258, h=44         → 302 ✓ (< 340)
        // ═════════════════════════════════════════════════════════
        private void BuildStep2()
        {
            int cw  = 420;
            int pad = UITheme.MD;
            int iw  = cw - pad * 2;

            pnlStep2 = new Panel
            {
                Size      = new Size(cw, 340),
                Location  = new Point(30, 120),
                BackColor = UITheme.CardBg,
                Visible   = false
            };
            pnlStep2.Paint += (s, e) => UITheme.PaintCard(e, pnlStep2, UITheme.Success);

            // Step badge
            pnlStep2.Controls.Add(UITheme.MakeCapsLabel(
                "Step 2 of 2 — Set New Password", pad, UITheme.SM, iw));

            // Success note
            var noteLbl = UITheme.MakeLabel(
                "✅  Identity verified. Enter your new password below.",
                UITheme.FontBodyS, UITheme.Success,
                pad, UITheme.SM + UITheme.CapH + UITheme.XS, iw, UITheme.LabelH);  // y=42
            pnlStep2.Controls.Add(noteLbl);

            // New password field — starts at y=80
            int y1 = UITheme.SM + UITheme.CapH + UITheme.XS + UITheme.LabelH + UITheme.SM;  // 80
            pnlStep2.Controls.Add(UITheme.MakeCapsLabel("New Password", pad, y1, iw));
            txtNewPass = UITheme.MakeInput(pad, y1 + UITheme.CapH + UITheme.XS, iw, true);
            txtNewPass.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) txtConfirmPass.Focus(); };
            pnlStep2.Controls.Add(txtNewPass);

            // Confirm field — FieldGap below new-pass group
            int y2 = y1 + UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;  // 160
            pnlStep2.Controls.Add(UITheme.MakeCapsLabel("Confirm New Password", pad, y2, iw));
            txtConfirmPass = UITheme.MakeInput(pad, y2 + UITheme.CapH + UITheme.XS, iw, true);
            txtConfirmPass.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) DoReset(); };
            pnlStep2.Controls.Add(txtConfirmPass);

            // Status label
            int y3 = y2 + UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.XS;   // 228
            var lblStatus2 = UITheme.MakeLabel("", UITheme.FontBodyS,
                UITheme.Danger, pad, y3, iw, UITheme.LabelH);
            lblStatus2.Name    = "lblStatus2";
            lblStatus2.Visible = false;
            pnlStep2.Controls.Add(lblStatus2);

            // Save button
            int y4 = y3 + UITheme.LabelH + UITheme.XS;   // 258
            var btnSave = UITheme.MakePrimaryBtn(
                "Save New Password", UITheme.Accent,
                new Size(iw, UITheme.BtnH), new Point(pad, y4));
            btnSave.Click += (_, _) => DoReset();
            pnlStep2.Controls.Add(btnSave);

            Controls.Add(pnlStep2);
        }

        // ── DoVerify ──────────────────────────────────────────────
        private void DoVerify()
        {
            lblStatus.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblStatus.Text    = "⚠  Please fill in both fields.";
                lblStatus.Visible = true;
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd  = new MySqlCommand(
                    "SELECT id FROM Users " +
                    "WHERE username = @u AND email = @e " +
                    "LIMIT 1", conn);

                cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());

                var result = cmd.ExecuteScalar();

                if (result == null)
                {
                    lblStatus.Text    = "⚠  No account found with those details.";
                    lblStatus.Visible = true;
                }
                else
                {
                    _userId = Convert.ToInt32(result);
                    pnlStep1.Visible = false;
                    pnlStep2.Visible = true;
                    txtNewPass.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DoReset ───────────────────────────────────────────────
        private void DoReset()
        {
            var lbl2 = pnlStep2.Controls["lblStatus2"] as Label;
            if (lbl2 != null) lbl2.Visible = false;

            if (string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPass.Text))
            {
                if (lbl2 != null) { lbl2.Text = "⚠  Both fields are required."; lbl2.Visible = true; }
                return;
            }

            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                if (lbl2 != null) { lbl2.Text = "⚠  Passwords do not match."; lbl2.Visible = true; }
                txtConfirmPass.Clear();
                txtConfirmPass.Focus();
                return;
            }

            if (txtNewPass.Text.Length < 6)
            {
                if (lbl2 != null) { lbl2.Text = "⚠  Password must be at least 6 characters."; lbl2.Visible = true; }
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd  = new MySqlCommand(
                    "UPDATE Users SET password = @p WHERE id = @id", conn);

                cmd.Parameters.AddWithValue("@p",  txtNewPass.Text);
                cmd.Parameters.AddWithValue("@id", _userId);
                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "✅  Your password has been updated successfully!\n\nYou can now log in with your new password.",
                    "Password Changed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update password:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}