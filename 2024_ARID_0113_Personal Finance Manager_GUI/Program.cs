using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceManager
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }

    // =========================================================================
    // 1. DATABASE HELPER & UI STYLING ENGINE
    // =========================================================================
    public static class DbHelper
    {
        public static string ServerName = ".";
        public static string ConnectionString => $@"Server={ServerName};Database=PersonalFinanceDB;Integrated Security=True;";

        public static int CurrentUserID = 1;
        public static string CurrentUserName = "Ahmed Khan";

        public static DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void ExecuteSP(string spName, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(spName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static object GetScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static Panel CreateHeader(string titleText)
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(25, 45, 95) };
            Label lbl = new Label
            {
                Text = titleText,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 14)
            };
            header.Controls.Add(lbl);
            return header;
        }

        public static Button CreateButton(string text, Point loc, Size size, Color bg)
        {
            return new Button
            {
                Text = text,
                Location = loc,
                Size = size,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 65, 130);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 245, 250);
        }
    }

    // =========================================================================
    // 2. SCREEN 1: LOGIN & REGISTRATION SCREEN
    // =========================================================================
    public class LoginForm : Form
    {
        TextBox txtServer, txtUser, txtPass;

        public LoginForm()
        {
            this.Text = "Personal Finance Manager — Login";
            this.ClientSize = new Size(460, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);

            this.Controls.Add(DbHelper.CreateHeader("Personal Finance Manager"));

            Label lblSub = new Label { Text = "Sign in to manage your personal finances", Font = new Font("Segoe UI", 10), ForeColor = Color.DimGray, Location = new Point(35, 70), AutoSize = true };

            Label lblSrv = new Label { Text = "SQL Server Instance (e.g. . or .\\SQLEXPRESS):", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(35, 105), AutoSize = true };
            txtServer = new TextBox { Text = ".", Location = new Point(35, 125), Size = new Size(380, 26), Font = new Font("Segoe UI", 10) };

            Label lblU = new Label { Text = "Username:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(35, 165), AutoSize = true };
            txtUser = new TextBox { Text = "ahmed_khan", Location = new Point(35, 185), Size = new Size(380, 26), Font = new Font("Segoe UI", 10) };

            Label lblP = new Label { Text = "Password:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(35, 225), AutoSize = true };
            txtPass = new TextBox { Text = "1234", PasswordChar = '*', Location = new Point(35, 245), Size = new Size(380, 26), Font = new Font("Segoe UI", 10) };

            Button btnLogin = DbHelper.CreateButton("Login", new Point(35, 295), new Size(180, 40), Color.FromArgb(34, 139, 34));
            Button btnRegister = DbHelper.CreateButton("Register New User", new Point(235, 295), new Size(180, 40), Color.FromArgb(37, 99, 235));
            Button btnTestConn = DbHelper.CreateButton("Test SQL Connection", new Point(35, 350), new Size(380, 35), Color.FromArgb(100, 116, 139));

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += (s, e) => { DbHelper.ServerName = txtServer.Text.Trim(); new RegisterForm().ShowDialog(); };
            btnTestConn.Click += (s, e) =>
            {
                DbHelper.ServerName = txtServer.Text.Trim();
                try
                {
                    DbHelper.GetScalar("SELECT 1");
                    MessageBox.Show("Connected to PersonalFinanceDB successfully!", "Connection OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Failed! Try '.\\SQLEXPRESS' or your PC Server Name.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            this.Controls.AddRange(new Control[] { lblSub, lblSrv, txtServer, lblU, txtUser, lblP, txtPass, btnLogin, btnRegister, btnTestConn });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            DbHelper.ServerName = txtServer.Text.Trim();
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Please enter both Username and Password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DataTable dt = DbHelper.GetData("SELECT UserID, FullName FROM [USER] WHERE Username = @u AND Password = @p",
                    new SqlParameter[] { new SqlParameter("@u", txtUser.Text.Trim()), new SqlParameter("@p", txtPass.Text.Trim()) });

                if (dt.Rows.Count > 0)
                {
                    DbHelper.CurrentUserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                    DbHelper.CurrentUserName = dt.Rows[0]["FullName"].ToString();
                    DashboardForm dash = new DashboardForm();
                    dash.FormClosed += (s, args) => this.Show();
                    dash.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class RegisterForm : Form
    {
        TextBox txtU, txtP, txtName, txtEmail, txtPhone;
        public RegisterForm()
        {
            this.Text = "Register New User";
            this.ClientSize = new Size(400, 390);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.Controls.Add(DbHelper.CreateHeader("Create User Account"));
            txtU = AddField("Username:", 70);
            txtP = AddField("Password:", 120);
            txtName = AddField("Full Name:", 170);
            txtEmail = AddField("Email:", 220);
            txtPhone = AddField("Phone Number:", 270);

            Button btnSave = DbHelper.CreateButton("Save User (Stored Procedure)", new Point(30, 330), new Size(330, 38), Color.FromArgb(34, 139, 34));
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtU.Text) || string.IsNullOrWhiteSpace(txtP.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("All fields except Phone are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DbHelper.ExecuteSP("RegisterNewUser", new SqlParameter[] {
                        new SqlParameter("@Username", txtU.Text.Trim()),
                        new SqlParameter("@Password", txtP.Text.Trim()),
                        new SqlParameter("@FullName", txtName.Text.Trim()),
                        new SqlParameter("@Email", txtEmail.Text.Trim()),
                        new SqlParameter("@PhoneNumber", txtPhone.Text.Trim())
                    });
                    MessageBox.Show("User registered successfully via RegisterNewUser!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };
            this.Controls.Add(btnSave);
        }

        private TextBox AddField(string label, int y)
        {
            this.Controls.Add(new Label { Text = label, Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            TextBox tb = new TextBox { Location = new Point(30, y + 20), Size = new Size(330, 25), Font = new Font("Segoe UI", 9.5f) };
            this.Controls.Add(tb);
            return tb;
        }
    }

    // =========================================================================
    // 3. SCREEN 2: MAIN DASHBOARD SCREEN (Navigation + Scalar Functions)
    // =========================================================================
    public class DashboardForm : Form
    {
        Label lblInc, lblExp, lblBal;

        public DashboardForm()
        {
            this.Text = "Personal Finance Manager — Dashboard";
            this.ClientSize = new Size(880, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);

            this.Controls.Add(DbHelper.CreateHeader($"Dashboard — Welcome, {DbHelper.CurrentUserName}"));

            lblInc = CreateKpiCard("TOTAL INCOME (Scalar Fn)", "PKR 0.00", new Point(30, 80), Color.FromArgb(22, 163, 74));
            lblExp = CreateKpiCard("TOTAL EXPENSE (Scalar Fn)", "PKR 0.00", new Point(315, 80), Color.FromArgb(220, 38, 38));
            lblBal = CreateKpiCard("NET BALANCE (Scalar Fn)", "PKR 0.00", new Point(600, 80), Color.FromArgb(37, 99, 235));

            Label lblModules = new Label { Text = "Application Modules (Click to Open):", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(30, 210), AutoSize = true };
            this.Controls.Add(lblModules);

            Button b1 = DbHelper.CreateButton("1. Income Management", new Point(30, 245), new Size(255, 65), Color.FromArgb(30, 64, 175));
            Button b2 = DbHelper.CreateButton("2. Expense Management", new Point(315, 245), new Size(255, 65), Color.FromArgb(30, 64, 175));
            Button b3 = DbHelper.CreateButton("3. Budget Management", new Point(600, 245), new Size(255, 65), Color.FromArgb(30, 64, 175));
            Button b4 = DbHelper.CreateButton("4. Savings Goals", new Point(30, 330), new Size(255, 65), Color.FromArgb(15, 118, 110));
            Button b5 = DbHelper.CreateButton("5. Transaction History", new Point(315, 330), new Size(255, 65), Color.FromArgb(15, 118, 110));
            Button b6 = DbHelper.CreateButton("6. Analytical Reports", new Point(600, 330), new Size(255, 65), Color.FromArgb(15, 118, 110));

            Button btnRefresh = DbHelper.CreateButton("Refresh Dashboard Totals", new Point(30, 435), new Size(255, 42), Color.FromArgb(71, 85, 105));
            Button btnLogout = DbHelper.CreateButton("Logout", new Point(735, 435), new Size(120, 42), Color.FromArgb(185, 28, 28));

            b1.Click += (s, e) => { new IncomeForm().ShowDialog(); LoadSummary(); };
            b2.Click += (s, e) => { new ExpenseForm().ShowDialog(); LoadSummary(); };
            b3.Click += (s, e) => { new BudgetForm().ShowDialog(); LoadSummary(); };
            b4.Click += (s, e) => { new SavingsGoalForm().ShowDialog(); LoadSummary(); };
            b5.Click += (s, e) => { new TransactionForm().ShowDialog(); LoadSummary(); };
            b6.Click += (s, e) => { new ReportsForm().ShowDialog(); LoadSummary(); };
            btnRefresh.Click += (s, e) => LoadSummary();
            btnLogout.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { b1, b2, b3, b4, b5, b6, btnRefresh, btnLogout });
            LoadSummary();
        }

        private Label CreateKpiCard(string title, string initialVal, Point loc, Color accent)
        {
            Panel p = new Panel { Location = loc, Size = new Size(255, 105), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Panel bar = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = accent };
            Label lTitle = new Label { Text = title, Location = new Point(12, 18), AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.DimGray };
            Label lVal = new Label { Text = initialVal, Location = new Point(12, 48), AutoSize = true, Font = new Font("Segoe UI", 13.5f, FontStyle.Bold), ForeColor = accent };
            p.Controls.AddRange(new Control[] { bar, lTitle, lVal });
            this.Controls.Add(p);
            return lVal;
        }

        private void LoadSummary()
        {
            try
            {
                int uid = DbHelper.CurrentUserID;
                decimal inc = Convert.ToDecimal(DbHelper.GetScalar("SELECT dbo.GetTotalIncome(@u)", new SqlParameter[] { new SqlParameter("@u", uid) }));
                decimal exp = Convert.ToDecimal(DbHelper.GetScalar("SELECT dbo.GetTotalExpense(@u)", new SqlParameter[] { new SqlParameter("@u", uid) }));
                decimal bal = Convert.ToDecimal(DbHelper.GetScalar("SELECT dbo.GetNetBalance(@u)", new SqlParameter[] { new SqlParameter("@u", uid) }));

                lblInc.Text = "PKR " + inc.ToString("N2");
                lblExp.Text = "PKR " + exp.ToString("N2");
                lblBal.Text = "PKR " + bal.ToString("N2");
            }
            catch (Exception ex) { MessageBox.Show("Error loading summary: " + ex.Message); }
        }
    }

    // =========================================================================
    // 4. SCREEN 3: INCOME MANAGEMENT SCREEN (Full CRUD + Search via SPs)
    // =========================================================================
    public class IncomeForm : Form
    {
        TextBox txtID, txtSource, txtAmount, txtDesc, txtSearch;
        DateTimePicker dtpDate;
        DataGridView dgv;

        public IncomeForm()
        {
            this.Text = "Income Management";
            this.ClientSize = new Size(950, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);
            this.Controls.Add(DbHelper.CreateHeader("Income Management (Add, View, Update, Delete, Search)"));

            Panel left = new Panel { Location = new Point(15, 70), Size = new Size(310, 490), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtID = AddInput(left, "Income ID (Auto):", 15, true);
            txtSource = AddInput(left, "Income Source:", 70, false);
            txtAmount = AddInput(left, "Amount (PKR):", 125, false);

            left.Controls.Add(new Label { Text = "Income Date:", Location = new Point(15, 180), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpDate = new DateTimePicker { Location = new Point(15, 200), Size = new Size(275, 25), Format = DateTimePickerFormat.Short };
            left.Controls.Add(dtpDate);

            txtDesc = AddInput(left, "Description:", 235, false);

            Button btnAdd = DbHelper.CreateButton("Add Income", new Point(15, 310), new Size(130, 38), Color.FromArgb(22, 163, 74));
            Button btnUpd = DbHelper.CreateButton("Update", new Point(160, 310), new Size(130, 38), Color.FromArgb(37, 99, 235));
            Button btnDel = DbHelper.CreateButton("Delete", new Point(15, 360), new Size(130, 38), Color.FromArgb(220, 38, 38));
            Button btnClr = DbHelper.CreateButton("Clear", new Point(160, 360), new Size(130, 38), Color.FromArgb(100, 116, 139));

            btnAdd.Click += BtnAdd_Click;
            btnUpd.Click += BtnUpd_Click;
            btnDel.Click += BtnDel_Click;
            btnClr.Click += (s, e) => Clear();
            left.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel, btnClr });
            this.Controls.Add(left);

            this.Controls.Add(new Label { Text = "Search:", Location = new Point(340, 75), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            txtSearch = new TextBox { Location = new Point(405, 72), Size = new Size(320, 26) };
            Button btnSearch = DbHelper.CreateButton("Search", new Point(735, 70), new Size(95, 30), Color.FromArgb(37, 99, 235));
            Button btnAll = DbHelper.CreateButton("Show All", new Point(840, 70), new Size(95, 30), Color.FromArgb(71, 85, 105));
            btnSearch.Click += (s, e) => LoadGrid(txtSearch.Text.Trim());
            btnAll.Click += (s, e) => { txtSearch.Clear(); LoadGrid(); };

            dgv = new DataGridView { Location = new Point(340, 110), Size = new Size(595, 450) };
            DbHelper.StyleGrid(dgv);
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                txtID.Text = r.Cells["IncomeID"].Value.ToString();
                txtSource.Text = r.Cells["Source"].Value.ToString();
                txtAmount.Text = r.Cells["Amount"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(r.Cells["IncomeDate"].Value);
                txtDesc.Text = r.Cells["Description"].Value?.ToString();
            };

            this.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAll, dgv });
            LoadGrid();
        }

        private TextBox AddInput(Panel p, string lbl, int y, bool ro)
        {
            p.Controls.Add(new Label { Text = lbl, Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            TextBox tb = new TextBox { Location = new Point(15, y + 20), Size = new Size(275, 25), ReadOnly = ro };
            p.Controls.Add(tb);
            return tb;
        }

        private void LoadGrid(string kw = "")
        {
            string q = "SELECT IncomeID, Source, Amount, IncomeDate, Description FROM INCOME WHERE UserID = @u";
            if (!string.IsNullOrEmpty(kw)) q += " AND (Source LIKE @k OR Description LIKE @k)";
            q += " ORDER BY IncomeDate DESC";
            dgv.DataSource = DbHelper.GetData(q, new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID), new SqlParameter("@k", "%" + kw + "%") });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text) || !decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0)
            {
                MessageBox.Show("Enter valid Source and positive Amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteSP("AddIncome", new SqlParameter[] {
                    new SqlParameter("@UserID", DbHelper.CurrentUserID),
                    new SqlParameter("@Source", txtSource.Text.Trim()),
                    new SqlParameter("@Amount", amt),
                    new SqlParameter("@IncomeDate", dtpDate.Value.Date),
                    new SqlParameter("@Description", txtDesc.Text.Trim())
                });
                MessageBox.Show("Income added via AddIncome!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid(); Clear();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnUpd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0)
            {
                MessageBox.Show("Select a record and enter valid amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteSP("UpdateIncome", new SqlParameter[] {
                    new SqlParameter("@IncomeID", int.Parse(txtID.Text)),
                    new SqlParameter("@Source", txtSource.Text.Trim()),
                    new SqlParameter("@Amount", amt),
                    new SqlParameter("@IncomeDate", dtpDate.Value.Date),
                    new SqlParameter("@Description", txtDesc.Text.Trim())
                });
                MessageBox.Show("Income updated via UpdateIncome!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid(); Clear();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Select a record first."); return; }
            if (MessageBox.Show("Delete this income record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DbHelper.ExecuteSP("DeleteIncome", new SqlParameter[] { new SqlParameter("@IncomeID", int.Parse(txtID.Text)) });
                MessageBox.Show("Deleted via DeleteIncome!");
                LoadGrid(); Clear();
            }
        }

        private void Clear() { txtID.Clear(); txtSource.Clear(); txtAmount.Clear(); txtDesc.Clear(); dtpDate.Value = DateTime.Now; }
    }

    // =========================================================================
    // 5. SCREEN 4: EXPENSE MANAGEMENT SCREEN (Full CRUD + Search via SPs)
    // =========================================================================
    public class ExpenseForm : Form
    {
        TextBox txtID, txtAmount, txtDesc, txtSearch;
        ComboBox cmbCat, cmbPay;
        DateTimePicker dtpDate;
        DataGridView dgv;

        public ExpenseForm()
        {
            this.Text = "Expense Management";
            this.ClientSize = new Size(950, 590);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);
            this.Controls.Add(DbHelper.CreateHeader("Expense Management (Add, View, Update, Delete, Search)"));

            Panel left = new Panel { Location = new Point(15, 70), Size = new Size(310, 500), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtID = AddInput(left, "Expense ID (Auto):", 10, true);

            left.Controls.Add(new Label { Text = "Category:", Location = new Point(15, 62), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cmbCat = new ComboBox { Location = new Point(15, 82), Size = new Size(275, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            left.Controls.Add(cmbCat);

            txtAmount = AddInput(left, "Amount (PKR):", 115, false);

            left.Controls.Add(new Label { Text = "Expense Date:", Location = new Point(15, 168), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpDate = new DateTimePicker { Location = new Point(15, 188), Size = new Size(275, 25), Format = DateTimePickerFormat.Short };
            left.Controls.Add(dtpDate);

            left.Controls.Add(new Label { Text = "Payment Method:", Location = new Point(15, 222), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cmbPay = new ComboBox { Location = new Point(15, 242), Size = new Size(275, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPay.Items.AddRange(new string[] { "Cash", "Bank Transfer", "Debit Card", "Credit Card", "EasyPaisa", "JazzCash" });
            left.Controls.Add(cmbPay);

            txtDesc = AddInput(left, "Description:", 275, false);

            Button btnAdd = DbHelper.CreateButton("Add Expense", new Point(15, 345), new Size(130, 38), Color.FromArgb(22, 163, 74));
            Button btnUpd = DbHelper.CreateButton("Update", new Point(160, 345), new Size(130, 38), Color.FromArgb(37, 99, 235));
            Button btnDel = DbHelper.CreateButton("Delete", new Point(15, 395), new Size(130, 38), Color.FromArgb(220, 38, 38));
            Button btnClr = DbHelper.CreateButton("Clear", new Point(160, 395), new Size(130, 38), Color.FromArgb(100, 116, 139));

            btnAdd.Click += BtnAdd_Click;
            btnUpd.Click += BtnUpd_Click;
            btnDel.Click += BtnDel_Click;
            btnClr.Click += (s, e) => Clear();
            left.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel, btnClr });
            this.Controls.Add(left);

            this.Controls.Add(new Label { Text = "Search:", Location = new Point(340, 75), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            txtSearch = new TextBox { Location = new Point(405, 72), Size = new Size(320, 26) };
            Button btnSearch = DbHelper.CreateButton("Search", new Point(735, 70), new Size(95, 30), Color.FromArgb(37, 99, 235));
            Button btnAll = DbHelper.CreateButton("Show All", new Point(840, 70), new Size(95, 30), Color.FromArgb(71, 85, 105));
            btnSearch.Click += (s, e) => LoadGrid(txtSearch.Text.Trim());
            btnAll.Click += (s, e) => { txtSearch.Clear(); LoadGrid(); };

            dgv = new DataGridView { Location = new Point(340, 110), Size = new Size(595, 460) };
            DbHelper.StyleGrid(dgv);
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                txtID.Text = r.Cells["ExpenseID"].Value.ToString();
                cmbCat.SelectedIndex = cmbCat.FindStringExact(r.Cells["CategoryName"].Value.ToString());
                txtAmount.Text = r.Cells["Amount"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(r.Cells["ExpenseDate"].Value);
                cmbPay.SelectedItem = r.Cells["PaymentMethod"].Value.ToString();
                txtDesc.Text = r.Cells["Description"].Value?.ToString();
            };

            this.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAll, dgv });

            cmbCat.DataSource = DbHelper.GetData("SELECT CategoryID, CategoryName FROM CATEGORY WHERE CategoryType = 'Expense'");
            cmbCat.DisplayMember = "CategoryName";
            cmbCat.ValueMember = "CategoryID";
            LoadGrid();
        }

        private TextBox AddInput(Panel p, string lbl, int y, bool ro)
        {
            p.Controls.Add(new Label { Text = lbl, Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            TextBox tb = new TextBox { Location = new Point(15, y + 20), Size = new Size(275, 25), ReadOnly = ro };
            p.Controls.Add(tb);
            return tb;
        }

        private void LoadGrid(string kw = "")
        {
            string q = @"SELECT e.ExpenseID, c.CategoryName, e.Amount, e.ExpenseDate, e.PaymentMethod, e.Description 
                         FROM EXPENSE e JOIN CATEGORY c ON e.CategoryID = c.CategoryID WHERE e.UserID = @u";
            if (!string.IsNullOrEmpty(kw)) q += " AND (c.CategoryName LIKE @k OR e.Description LIKE @k OR e.PaymentMethod LIKE @k)";
            q += " ORDER BY e.ExpenseDate DESC";
            dgv.DataSource = DbHelper.GetData(q, new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID), new SqlParameter("@k", "%" + kw + "%") });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0 || cmbPay.SelectedIndex == -1)
            {
                MessageBox.Show("Enter positive Amount and select Payment Method.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteSP("AddExpense", new SqlParameter[] {
                    new SqlParameter("@UserID", DbHelper.CurrentUserID),
                    new SqlParameter("@CategoryID", cmbCat.SelectedValue),
                    new SqlParameter("@Amount", amt),
                    new SqlParameter("@ExpenseDate", dtpDate.Value.Date),
                    new SqlParameter("@Description", txtDesc.Text.Trim()),
                    new SqlParameter("@PaymentMethod", cmbPay.SelectedItem.ToString())
                });
                MessageBox.Show("Expense added via AddExpense!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid(); Clear();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnUpd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0)
            {
                MessageBox.Show("Select a record and enter valid amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DbHelper.ExecuteSP("UpdateExpenseFull", new SqlParameter[] {
                    new SqlParameter("@ExpenseID", int.Parse(txtID.Text)),
                    new SqlParameter("@CategoryID", cmbCat.SelectedValue),
                    new SqlParameter("@Amount", amt),
                    new SqlParameter("@ExpenseDate", dtpDate.Value.Date),
                    new SqlParameter("@Description", txtDesc.Text.Trim()),
                    new SqlParameter("@PaymentMethod", cmbPay.SelectedItem.ToString())
                });
                MessageBox.Show("Expense updated via UpdateExpenseFull!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid(); Clear();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Select a record first."); return; }
            if (MessageBox.Show("Delete this expense record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DbHelper.ExecuteSP("DeleteExpense", new SqlParameter[] { new SqlParameter("@ExpenseID", int.Parse(txtID.Text)) });
                MessageBox.Show("Deleted via DeleteExpense!");
                LoadGrid(); Clear();
            }
        }

        private void Clear() { txtID.Clear(); txtAmount.Clear(); txtDesc.Clear(); cmbPay.SelectedIndex = -1; dtpDate.Value = DateTime.Now; }
    }

    // =========================================================================
    // 6. SCREEN 5: BUDGET MANAGEMENT SCREEN (Full CRUD + Search via SPs)
    // =========================================================================
    public class BudgetForm : Form
    {
        TextBox txtID, txtAmount, txtSearch;
        ComboBox cmbCat, cmbPeriod;
        DateTimePicker dtpStart, dtpEnd;
        DataGridView dgv;

        public BudgetForm()
        {
            this.Text = "Budget Management";
            this.ClientSize = new Size(950, 580);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);
            this.Controls.Add(DbHelper.CreateHeader("Budget Management (Set Limits, Update, Delete, Search)"));

            Panel left = new Panel { Location = new Point(15, 70), Size = new Size(310, 490), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtID = AddInput(left, "Budget ID (Auto):", 10, true);

            left.Controls.Add(new Label { Text = "Expense Category:", Location = new Point(15, 62), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cmbCat = new ComboBox { Location = new Point(15, 82), Size = new Size(275, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            left.Controls.Add(cmbCat);

            txtAmount = AddInput(left, "Allocated Budget (PKR):", 115, false);

            left.Controls.Add(new Label { Text = "Start Date:", Location = new Point(15, 168), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpStart = new DateTimePicker { Location = new Point(15, 188), Size = new Size(275, 25), Format = DateTimePickerFormat.Short };
            left.Controls.Add(dtpStart);

            left.Controls.Add(new Label { Text = "End Date:", Location = new Point(15, 222), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpEnd = new DateTimePicker { Location = new Point(15, 242), Size = new Size(275, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(30) };
            left.Controls.Add(dtpEnd);

            left.Controls.Add(new Label { Text = "Budget Period:", Location = new Point(15, 275), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cmbPeriod = new ComboBox { Location = new Point(15, 295), Size = new Size(275, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPeriod.Items.AddRange(new string[] { "Weekly", "Monthly", "Quarterly", "Yearly" });
            cmbPeriod.SelectedIndex = 1;
            left.Controls.Add(cmbPeriod);

            Button btnAdd = DbHelper.CreateButton("Set Budget", new Point(15, 345), new Size(130, 38), Color.FromArgb(22, 163, 74));
            Button btnUpd = DbHelper.CreateButton("Update", new Point(160, 345), new Size(130, 38), Color.FromArgb(37, 99, 235));
            Button btnDel = DbHelper.CreateButton("Delete", new Point(15, 395), new Size(130, 38), Color.FromArgb(220, 38, 38));
            Button btnClr = DbHelper.CreateButton("Clear", new Point(160, 395), new Size(130, 38), Color.FromArgb(100, 116, 139));

            btnAdd.Click += BtnAdd_Click;
            btnUpd.Click += BtnUpd_Click;
            btnDel.Click += BtnDel_Click;
            btnClr.Click += (s, e) => { txtID.Clear(); txtAmount.Clear(); };
            left.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel, btnClr });
            this.Controls.Add(left);

            this.Controls.Add(new Label { Text = "Search:", Location = new Point(340, 75), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            txtSearch = new TextBox { Location = new Point(405, 72), Size = new Size(320, 26) };
            Button btnSearch = DbHelper.CreateButton("Search", new Point(735, 70), new Size(95, 30), Color.FromArgb(37, 99, 235));
            Button btnAll = DbHelper.CreateButton("Show All", new Point(840, 70), new Size(95, 30), Color.FromArgb(71, 85, 105));
            btnSearch.Click += (s, e) => LoadGrid(txtSearch.Text.Trim());
            btnAll.Click += (s, e) => { txtSearch.Clear(); LoadGrid(); };

            dgv = new DataGridView { Location = new Point(340, 110), Size = new Size(595, 450) };
            DbHelper.StyleGrid(dgv);
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                txtID.Text = r.Cells["BudgetID"].Value.ToString();
                cmbCat.SelectedIndex = cmbCat.FindStringExact(r.Cells["CategoryName"].Value.ToString());
                txtAmount.Text = r.Cells["BudgetAmount"].Value.ToString();
                dtpStart.Value = Convert.ToDateTime(r.Cells["StartDate"].Value);
                dtpEnd.Value = Convert.ToDateTime(r.Cells["EndDate"].Value);
                cmbPeriod.SelectedItem = r.Cells["BudgetPeriod"].Value.ToString();
            };

            this.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAll, dgv });

            cmbCat.DataSource = DbHelper.GetData("SELECT CategoryID, CategoryName FROM CATEGORY WHERE CategoryType = 'Expense'");
            cmbCat.DisplayMember = "CategoryName";
            cmbCat.ValueMember = "CategoryID";
            LoadGrid();
        }

        private TextBox AddInput(Panel p, string lbl, int y, bool ro)
        {
            p.Controls.Add(new Label { Text = lbl, Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            TextBox tb = new TextBox { Location = new Point(15, y + 20), Size = new Size(275, 25), ReadOnly = ro };
            p.Controls.Add(tb);
            return tb;
        }

        private void LoadGrid(string kw = "")
        {
            string q = @"SELECT b.BudgetID, c.CategoryName, b.BudgetAmount, b.StartDate, b.EndDate, b.BudgetPeriod 
                         FROM BUDGET b JOIN CATEGORY c ON b.CategoryID = c.CategoryID WHERE b.UserID = @u";
            if (!string.IsNullOrEmpty(kw)) q += " AND (c.CategoryName LIKE @k OR b.BudgetPeriod LIKE @k)";
            dgv.DataSource = DbHelper.GetData(q, new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID), new SqlParameter("@k", "%" + kw + "%") });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0) { MessageBox.Show("Enter valid Budget Amount."); return; }
            try
            {
                DbHelper.ExecuteSP("AddBudget", new SqlParameter[] {
                    new SqlParameter("@UserID", DbHelper.CurrentUserID),
                    new SqlParameter("@CategoryID", cmbCat.SelectedValue),
                    new SqlParameter("@BudgetAmount", amt),
                    new SqlParameter("@StartDate", dtpStart.Value.Date),
                    new SqlParameter("@EndDate", dtpEnd.Value.Date),
                    new SqlParameter("@BudgetPeriod", cmbPeriod.SelectedItem.ToString())
                });
                MessageBox.Show("Budget added via AddBudget!"); LoadGrid();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnUpd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0) { MessageBox.Show("Select a budget first."); return; }
            try
            {
                DbHelper.ExecuteSP("UpdateBudget", new SqlParameter[] {
                    new SqlParameter("@BudgetID", int.Parse(txtID.Text)),
                    new SqlParameter("@CategoryID", cmbCat.SelectedValue),
                    new SqlParameter("@BudgetAmount", amt),
                    new SqlParameter("@StartDate", dtpStart.Value.Date),
                    new SqlParameter("@EndDate", dtpEnd.Value.Date),
                    new SqlParameter("@BudgetPeriod", cmbPeriod.SelectedItem.ToString())
                });
                MessageBox.Show("Budget updated via UpdateBudget!"); LoadGrid();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Select a budget first."); return; }
            if (MessageBox.Show("Delete this budget?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DbHelper.ExecuteSP("DeleteBudget", new SqlParameter[] { new SqlParameter("@BudgetID", int.Parse(txtID.Text)) });
                MessageBox.Show("Deleted via DeleteBudget!"); LoadGrid(); txtID.Clear(); txtAmount.Clear();
            }
        }
    }

    // =========================================================================
    // 7. SCREEN 6: SAVINGS GOALS SCREEN (CRUD + Quick Deposit via SPs)
    // =========================================================================
    public class SavingsGoalForm : Form
    {
        TextBox txtID, txtName, txtTarget, txtCurrent, txtDeposit, txtSearch;
        DateTimePicker dtpStart, dtpTarget;
        ComboBox cmbStatus;
        DataGridView dgv;

        public SavingsGoalForm()
        {
            this.Text = "Savings Goals Management";
            this.ClientSize = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);
            this.Controls.Add(DbHelper.CreateHeader("Savings Goals (Create, Deposit Progress, Update, Delete)"));

            Panel left = new Panel { Location = new Point(15, 70), Size = new Size(320, 530), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtID = AddInput(left, "Goal ID (Auto):", 8, true);
            txtName = AddInput(left, "Goal Name:", 58, false);
            txtTarget = AddInput(left, "Target Amount (PKR):", 108, false);
            txtCurrent = AddInput(left, "Current Saved (PKR):", 158, false);

            left.Controls.Add(new Label { Text = "Start / Target Dates:", Location = new Point(15, 210), AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) });
            dtpStart = new DateTimePicker { Location = new Point(15, 230), Size = new Size(135, 25), Format = DateTimePickerFormat.Short };
            dtpTarget = new DateTimePicker { Location = new Point(160, 230), Size = new Size(135, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(6) };
            left.Controls.AddRange(new Control[] { dtpStart, dtpTarget });

            left.Controls.Add(new Label { Text = "Status:", Location = new Point(15, 262), AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) });
            cmbStatus = new ComboBox { Location = new Point(15, 282), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new string[] { "In Progress", "Achieved", "Abandoned" });
            cmbStatus.SelectedIndex = 0;
            left.Controls.Add(cmbStatus);

            Button btnAdd = DbHelper.CreateButton("Create Goal", new Point(15, 320), new Size(135, 34), Color.FromArgb(22, 163, 74));
            Button btnUpd = DbHelper.CreateButton("Update Goal", new Point(160, 320), new Size(135, 34), Color.FromArgb(37, 99, 235));
            Button btnDel = DbHelper.CreateButton("Delete Goal", new Point(15, 362), new Size(135, 34), Color.FromArgb(220, 38, 38));
            Button btnClr = DbHelper.CreateButton("Clear", new Point(160, 362), new Size(135, 34), Color.FromArgb(100, 116, 139));

            txtDeposit = AddInput(left, "Add Deposit to Selected Goal (PKR):", 412, false);
            Button btnDep = DbHelper.CreateButton("Add Savings Deposit (UpdateSavingsProgress)", new Point(15, 465), new Size(280, 38), Color.FromArgb(15, 118, 110));

            btnAdd.Click += BtnAdd_Click;
            btnUpd.Click += BtnUpd_Click;
            btnDel.Click += BtnDel_Click;
            btnDep.Click += BtnDep_Click;
            btnClr.Click += (s, e) => { txtID.Clear(); txtName.Clear(); txtTarget.Clear(); txtCurrent.Clear(); txtDeposit.Clear(); };

            left.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel, btnClr, btnDep });
            this.Controls.Add(left);

            this.Controls.Add(new Label { Text = "Search:", Location = new Point(350, 75), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            txtSearch = new TextBox { Location = new Point(415, 72), Size = new Size(340, 26) };
            Button btnSearch = DbHelper.CreateButton("Search", new Point(765, 70), new Size(95, 30), Color.FromArgb(37, 99, 235));
            Button btnAll = DbHelper.CreateButton("Show All", new Point(870, 70), new Size(95, 30), Color.FromArgb(71, 85, 105));
            btnSearch.Click += (s, e) => LoadGrid(txtSearch.Text.Trim());
            btnAll.Click += (s, e) => { txtSearch.Clear(); LoadGrid(); };

            dgv = new DataGridView { Location = new Point(350, 110), Size = new Size(615, 490) };
            DbHelper.StyleGrid(dgv);
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                txtID.Text = r.Cells["GoalID"].Value.ToString();
                txtName.Text = r.Cells["GoalName"].Value.ToString();
                txtTarget.Text = r.Cells["TargetAmount"].Value.ToString();
                txtCurrent.Text = r.Cells["CurrentAmount"].Value.ToString();
                dtpStart.Value = Convert.ToDateTime(r.Cells["StartDate"].Value);
                dtpTarget.Value = Convert.ToDateTime(r.Cells["TargetDate"].Value);
                cmbStatus.SelectedItem = r.Cells["Status"].Value.ToString();
            };

            this.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAll, dgv });
            LoadGrid();
        }

        private TextBox AddInput(Panel p, string lbl, int y, bool ro)
        {
            p.Controls.Add(new Label { Text = lbl, Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) });
            TextBox tb = new TextBox { Location = new Point(15, y + 18), Size = new Size(280, 24), ReadOnly = ro };
            p.Controls.Add(tb);
            return tb;
        }

        private void LoadGrid(string kw = "")
        {
            string q = "SELECT GoalID, GoalName, TargetAmount, CurrentAmount, StartDate, TargetDate, Status FROM SAVINGS_GOAL WHERE UserID = @u";
            if (!string.IsNullOrEmpty(kw)) q += " AND (GoalName LIKE @k OR Status LIKE @k)";
            dgv.DataSource = DbHelper.GetData(q, new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID), new SqlParameter("@k", "%" + kw + "%") });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtTarget.Text, out decimal tgt) || tgt <= 0)
            {
                MessageBox.Show("Enter Goal Name and positive Target Amount."); return;
            }
            DbHelper.ExecuteSP("AddSavingsGoal", new SqlParameter[] {
                new SqlParameter("@UserID", DbHelper.CurrentUserID),
                new SqlParameter("@GoalName", txtName.Text.Trim()),
                new SqlParameter("@TargetAmount", tgt),
                new SqlParameter("@StartDate", dtpStart.Value.Date),
                new SqlParameter("@TargetDate", dtpTarget.Value.Date)
            });
            MessageBox.Show("Goal created via AddSavingsGoal!"); LoadGrid();
        }

        private void BtnUpd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Select a goal first."); return; }
            DbHelper.ExecuteSP("UpdateSavingsGoalFull", new SqlParameter[] {
                new SqlParameter("@GoalID", int.Parse(txtID.Text)),
                new SqlParameter("@GoalName", txtName.Text.Trim()),
                new SqlParameter("@TargetAmount", decimal.Parse(txtTarget.Text)),
                new SqlParameter("@CurrentAmount", decimal.Parse(txtCurrent.Text)),
                new SqlParameter("@StartDate", dtpStart.Value.Date),
                new SqlParameter("@TargetDate", dtpTarget.Value.Date),
                new SqlParameter("@Status", cmbStatus.SelectedItem.ToString())
            });
            MessageBox.Show("Goal updated!"); LoadGrid();
        }

        private void BtnDep_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !decimal.TryParse(txtDeposit.Text, out decimal dep) || dep <= 0)
            {
                MessageBox.Show("Select a goal and enter positive deposit amount."); return;
            }
            DbHelper.ExecuteSP("UpdateSavingsProgress", new SqlParameter[] {
                new SqlParameter("@GoalID", int.Parse(txtID.Text)),
                new SqlParameter("@AddAmount", dep)
            });
            MessageBox.Show("Savings updated via UpdateSavingsProgress!"); txtDeposit.Clear(); LoadGrid();
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) return;
            if (MessageBox.Show("Delete this goal?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DbHelper.ExecuteSP("DeleteSavingsGoal", new SqlParameter[] { new SqlParameter("@GoalID", int.Parse(txtID.Text)) });
                LoadGrid();
            }
        }
    }

    // =========================================================================
    // 8. SCREEN 7: TRANSACTION TRACKING (SP Insert + Inline TVF Filter)
    // =========================================================================
    public class TransactionForm : Form
    {
        ComboBox cmbType, cmbCat;
        TextBox txtAmount, txtDesc;
        DateTimePicker dtpFrom, dtpTo;
        DataGridView dgv;

        public TransactionForm()
        {
            this.Text = "Unified Transaction Tracking";
            this.ClientSize = new Size(950, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);
            this.Controls.Add(DbHelper.CreateHeader("Unified Transaction Tracking (Stored Procedure + Inline TVF Filter)"));

            Panel left = new Panel { Location = new Point(15, 70), Size = new Size(300, 470), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            left.Controls.Add(new Label { Text = "Transaction Type:", Location = new Point(15, 15), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cmbType = new ComboBox { Location = new Point(15, 35), Size = new Size(265, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new string[] { "Income", "Expense", "Transfer" });
            cmbType.SelectedIndex = 0;

            left.Controls.Add(new Label { Text = "Category:", Location = new Point(15, 75), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cmbCat = new ComboBox { Location = new Point(15, 95), Size = new Size(265, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            left.Controls.Add(new Label { Text = "Amount (PKR):", Location = new Point(15, 135), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            txtAmount = new TextBox { Location = new Point(15, 155), Size = new Size(265, 25) };

            left.Controls.Add(new Label { Text = "Description:", Location = new Point(15, 195), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            txtDesc = new TextBox { Location = new Point(15, 215), Size = new Size(265, 25) };

            Button btnRec = DbHelper.CreateButton("Record Transaction (SP)", new Point(15, 265), new Size(265, 40), Color.FromArgb(22, 163, 74));
            btnRec.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0) { MessageBox.Show("Enter valid amount."); return; }
                DbHelper.ExecuteSP("RecordTransaction", new SqlParameter[] {
                    new SqlParameter("@UserID", DbHelper.CurrentUserID),
                    new SqlParameter("@CategoryID", cmbCat.SelectedValue),
                    new SqlParameter("@TransactionType", cmbType.SelectedItem.ToString()),
                    new SqlParameter("@Amount", amt),
                    new SqlParameter("@Description", txtDesc.Text.Trim())
                });
                MessageBox.Show("Transaction logged via RecordTransaction!");
                txtAmount.Clear(); txtDesc.Clear(); LoadAll();
            };

            left.Controls.AddRange(new Control[] { cmbType, cmbCat, txtAmount, txtDesc, btnRec });
            this.Controls.Add(left);

            this.Controls.Add(new Label { Text = "From:", Location = new Point(330, 75), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpFrom = new DateTimePicker { Location = new Point(375, 72), Size = new Size(135, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(-1) };
            this.Controls.Add(new Label { Text = "To:", Location = new Point(520, 75), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpTo = new DateTimePicker { Location = new Point(550, 72), Size = new Size(135, 25), Format = DateTimePickerFormat.Short };

            Button btnFilter = DbHelper.CreateButton("Filter (Inline TVF)", new Point(695, 70), new Size(140, 30), Color.FromArgb(37, 99, 235));
            Button btnAll = DbHelper.CreateButton("All", new Point(845, 70), new Size(90, 30), Color.FromArgb(71, 85, 105));

            btnFilter.Click += (s, e) =>
            {
                dgv.DataSource = DbHelper.GetData("SELECT * FROM dbo.GetTransactionsByDateRange(@u, @s, @e)", new SqlParameter[] {
                    new SqlParameter("@u", DbHelper.CurrentUserID),
                    new SqlParameter("@s", dtpFrom.Value.Date),
                    new SqlParameter("@e", dtpTo.Value.Date)
                });
            };
            btnAll.Click += (s, e) => LoadAll();

            dgv = new DataGridView { Location = new Point(330, 110), Size = new Size(605, 430) };
            DbHelper.StyleGrid(dgv);

            this.Controls.AddRange(new Control[] { dtpFrom, dtpTo, btnFilter, btnAll, dgv });

            cmbCat.DataSource = DbHelper.GetData("SELECT CategoryID, CategoryName FROM CATEGORY");
            cmbCat.DisplayMember = "CategoryName";
            cmbCat.ValueMember = "CategoryID";
            LoadAll();
        }

        private void LoadAll()
        {
            dgv.DataSource = DbHelper.GetData(@"SELECT t.TransactionID, c.CategoryName, t.TransactionType, t.Amount, t.TransactionDate, t.Description 
                                                FROM [TRANSACTION] t LEFT JOIN CATEGORY c ON t.CategoryID = c.CategoryID 
                                                WHERE t.UserID = @u ORDER BY t.TransactionDate DESC",
                                                new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID) });
        }
    }

    // =========================================================================
    // 9. SCREEN 8: ANALYTICAL REPORTS (Multi-Statement TVFs + Save Snapshot)
    // =========================================================================
    public class ReportsForm : Form
    {
        DataGridView dgv;
        string currentReportType = "Budget vs Actual Report";

        public ReportsForm()
        {
            this.Text = "Analytical Reports (Multi-Statement Table-Valued Functions)";
            this.ClientSize = new Size(950, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 251);
            this.Controls.Add(DbHelper.CreateHeader("Analytical Reports & Snapshot History"));

            Button b1 = DbHelper.CreateButton("1. Budget vs Actual Alerts", new Point(15, 70), new Size(215, 38), Color.FromArgb(37, 99, 235));
            Button b2 = DbHelper.CreateButton("2. Savings Goal Summary", new Point(240, 70), new Size(215, 38), Color.FromArgb(15, 118, 110));
            Button b3 = DbHelper.CreateButton("3. Monthly Cashflow", new Point(465, 70), new Size(215, 38), Color.FromArgb(124, 58, 237));
            Button b4 = DbHelper.CreateButton("4. Saved Report Snapshots", new Point(690, 70), new Size(245, 38), Color.FromArgb(71, 85, 105));

            Button btnSaveSnap = DbHelper.CreateButton("Save Current View to REPORT Table (SaveReport)", new Point(15, 505), new Size(360, 40), Color.FromArgb(22, 163, 74));

            b1.Click += (s, e) => { currentReportType = "Budget vs Actual Report"; dgv.DataSource = DbHelper.GetData("SELECT * FROM dbo.CheckBudgetAlerts(@u)", new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID) }); };
            b2.Click += (s, e) => { currentReportType = "Savings Goal Progress Report"; dgv.DataSource = DbHelper.GetData("SELECT * FROM dbo.GetGoalSummary(@u)", new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID) }); };
            b3.Click += (s, e) => { currentReportType = "Monthly Cashflow Summary"; dgv.DataSource = DbHelper.GetData("SELECT * FROM dbo.MonthlyCashflow(@u)", new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID) }); };
            b4.Click += (s, e) => { dgv.DataSource = DbHelper.GetData("SELECT ReportID, ReportType, GeneratedDate, DateRangeFrom, DateRangeTo, ReportData FROM REPORT WHERE UserID = @u ORDER BY GeneratedDate DESC", new SqlParameter[] { new SqlParameter("@u", DbHelper.CurrentUserID) }); };

            btnSaveSnap.Click += (s, e) =>
            {
                string summary = $"Generated {currentReportType} with {dgv.Rows.Count} rows for {DbHelper.CurrentUserName}.";
                DbHelper.ExecuteSP("SaveReport", new SqlParameter[] {
                    new SqlParameter("@UserID", DbHelper.CurrentUserID),
                    new SqlParameter("@ReportType", currentReportType),
                    new SqlParameter("@DateRangeFrom", DateTime.Now.AddDays(-30).Date),
                    new SqlParameter("@DateRangeTo", DateTime.Now.Date),
                    new SqlParameter("@ReportData", summary)
                });
                MessageBox.Show("Report snapshot saved to REPORT table via SaveReport!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            dgv = new DataGridView { Location = new Point(15, 120), Size = new Size(920, 370) };
            DbHelper.StyleGrid(dgv);

            this.Controls.AddRange(new Control[] { b1, b2, b3, b4, dgv, btnSaveSnap });
            b1.PerformClick();
        }
    }
}