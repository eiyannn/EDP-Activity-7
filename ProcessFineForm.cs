using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public class ProcessFineForm : Form
    {
        private TextBox txtFineId = new();
        private Label   lblStatus = new();

        public ProcessFineForm() => BuildUI();

        private void BuildUI()
        {
            Text = "Process Fine Payment";
            Size = new Size(460, 360);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.PageBg;

            var card = new Panel { Size = new Size(400, 260), Location = new Point(20, 30), BackColor = UITheme.CardBg };
            card.Paint += (s, e) => UITheme.PaintCard(e, card, UITheme.Success);

            int pad = UITheme.CardPad;
            int iw = card.Width - pad * 2;
            int y = pad;

            card.Controls.Add(UITheme.MakeCapsLabel("Transaction: Fine Payment", pad, y, iw));
            y += UITheme.CapH + UITheme.SM;

            card.Controls.Add(UITheme.MakeCapsLabel("Fine ID", pad, y, iw));
            txtFineId = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw);
            card.Controls.Add(txtFineId);
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;

            lblStatus = UITheme.MakeLabel("", UITheme.FontBodyS, UITheme.Danger, pad, y, iw, UITheme.LabelH);
            card.Controls.Add(lblStatus);
            y += UITheme.LabelH + UITheme.XS;

            var btnSubmit = UITheme.MakePrimaryBtn("💰 Process Payment", UITheme.Success, new Size(iw, UITheme.BtnH), new Point(pad, y));
            btnSubmit.Click += DoPayment;
            card.Controls.Add(btnSubmit);

            Controls.Add(card);
        }

        private void DoPayment(object? sender, EventArgs e)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new MySqlCommand("UPDATE Fines SET status = 'paid', paid_at = NOW() WHERE id = @id AND status = 'unpaid'", conn);
                cmd.Parameters.AddWithValue("@id", txtFineId.Text);
                
                int affected = cmd.ExecuteNonQuery();
                if (affected > 0)
                {
                    MessageBox.Show("Payment recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    lblStatus.Text = "⚠ Fine not found or already paid.";
                }
            }
            catch (Exception ex) { lblStatus.Text = "⚠ Error: " + ex.Message; }
        }
    }
}