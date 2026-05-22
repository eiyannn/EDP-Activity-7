using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public class BorrowBookForm : Form
    {
        private TextBox txtUserId = new();
        private TextBox txtBookId = new();
        private Label   lblStatus = new();

        public BorrowBookForm() => BuildUI();

        private void BuildUI()
        {
            Text = "Issue Book";
            Size = new Size(460, 480);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.PageBg;

            var card = new Panel
            {
                Size = new Size(400, 380),
                Location = new Point(20, 30),
                BackColor = UITheme.CardBg
            };
            card.Paint += (s, e) => UITheme.PaintCard(e, card, UITheme.Accent);

            int pad = UITheme.CardPad;
            int iw = card.Width - pad * 2;
            int y = pad;

            card.Controls.Add(UITheme.MakeCapsLabel("Transaction: Borrow Book", pad, y, iw));
            y += UITheme.CapH + UITheme.SM;

            card.Controls.Add(UITheme.MakeCapsLabel("User ID", pad, y, iw));
            txtUserId = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw);
            card.Controls.Add(txtUserId);
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;

            card.Controls.Add(UITheme.MakeCapsLabel("Book ID", pad, y, iw));
            txtBookId = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw);
            card.Controls.Add(txtBookId);
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;

            lblStatus = UITheme.MakeLabel("", UITheme.FontBodyS, UITheme.Danger, pad, y, iw, UITheme.LabelH);
            card.Controls.Add(lblStatus);
            y += UITheme.LabelH + UITheme.XS;

            var btnSubmit = UITheme.MakePrimaryBtn("✅ Process Loan", UITheme.Success, new Size(iw, UITheme.BtnH), new Point(pad, y));
            btnSubmit.Click += DoBorrow;
            card.Controls.Add(btnSubmit);

            Controls.Add(card);
        }

        private void DoBorrow(object? sender, EventArgs e)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                
                // 1. Check if available
                using var cmdCheck = new MySqlCommand("SELECT status FROM Books WHERE id = @id", conn);
                cmdCheck.Parameters.AddWithValue("@id", txtBookId.Text);
                var status = cmdCheck.ExecuteScalar()?.ToString();

                if (status != "available")
                {
                    lblStatus.Text = "⚠ Book is not available.";
                    return;
                }

                // 2. Issue Loan (Due in 7 days)
                using var cmdLoan = new MySqlCommand(
                    "INSERT INTO Loans (book_id, user_id, due_date) VALUES (@b, @u, DATE_ADD(NOW(), INTERVAL 7 DAY)); " +
                    "UPDATE Books SET status = 'borrowed' WHERE id = @b;", conn);
                cmdLoan.Parameters.AddWithValue("@b", txtBookId.Text);
                cmdLoan.Parameters.AddWithValue("@u", txtUserId.Text);
                cmdLoan.ExecuteNonQuery();

                MessageBox.Show("Book issued successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex) { lblStatus.Text = "⚠ Database Error: " + ex.Message; }
        }
    }
}