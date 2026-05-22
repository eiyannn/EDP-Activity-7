using MySql.Data.MySqlClient;

namespace LibraryManagementSystem
{
    public class ReturnBookForm : Form
    {
        private TextBox txtLoanId = new();
        private Label   lblStatus = new();

        public ReturnBookForm() => BuildUI();

        private void BuildUI()
        {
            Text = "Return Book";
            Size = new Size(460, 360);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.PageBg;

            var card = new Panel { Size = new Size(400, 260), Location = new Point(20, 30), BackColor = UITheme.CardBg };
            card.Paint += (s, e) => UITheme.PaintCard(e, card, UITheme.Accent);

            int pad = UITheme.CardPad;
            int iw = card.Width - pad * 2;
            int y = pad;

            card.Controls.Add(UITheme.MakeCapsLabel("Transaction: Return Book", pad, y, iw));
            y += UITheme.CapH + UITheme.SM;

            card.Controls.Add(UITheme.MakeCapsLabel("Loan ID", pad, y, iw));
            txtLoanId = UITheme.MakeInput(pad, y + UITheme.CapH + UITheme.XS, iw);
            card.Controls.Add(txtLoanId);
            y += UITheme.CapH + UITheme.XS + UITheme.InputH + UITheme.FieldGap;

            lblStatus = UITheme.MakeLabel("", UITheme.FontBodyS, UITheme.Danger, pad, y, iw, UITheme.LabelH);
            card.Controls.Add(lblStatus);
            y += UITheme.LabelH + UITheme.XS;

            var btnSubmit = UITheme.MakePrimaryBtn("🔄 Process Return", UITheme.Warning, new Size(iw, UITheme.BtnH), new Point(pad, y));
            btnSubmit.Click += DoReturn;
            card.Controls.Add(btnSubmit);

            Controls.Add(card);
        }

        private void DoReturn(object? sender, EventArgs e)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                
                // Get Loan info
                using var cmdInfo = new MySqlCommand("SELECT book_id, user_id, due_date FROM Loans WHERE id = @id AND status = 'active'", conn);
                cmdInfo.Parameters.AddWithValue("@id", txtLoanId.Text);
                using var reader = cmdInfo.ExecuteReader();

                if (!reader.Read())
                {
                    lblStatus.Text = "⚠ Active loan not found.";
                    return;
                }

                int bookId = reader.GetInt32(0);
                int userId = reader.GetInt32(1);
                DateTime dueDate = reader.GetDateTime(2);
                reader.Close();

                // Process return and check overdue
                string sql = "UPDATE Loans SET status = 'returned', return_date = NOW() WHERE id = @id; " +
                             "UPDATE Books SET status = 'available' WHERE id = @bId; ";
                
                if (DateTime.Now > dueDate)
                {
                    int daysLate = (DateTime.Now - dueDate).Days;
                    decimal fineAmount = daysLate * 10.00m; // 10 currency units per day
                    sql += $"INSERT INTO Fines (user_id, loan_id, amount, reason) VALUES ({userId}, {txtLoanId.Text}, {fineAmount}, 'Overdue ({daysLate} days)');";
                }

                using var cmdProcess = new MySqlCommand(sql, conn);
                cmdProcess.Parameters.AddWithValue("@id", txtLoanId.Text);
                cmdProcess.Parameters.AddWithValue("@bId", bookId);
                cmdProcess.ExecuteNonQuery();

                MessageBox.Show("Return processed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex) { lblStatus.Text = "⚠ Error: " + ex.Message; }
        }
    }
}