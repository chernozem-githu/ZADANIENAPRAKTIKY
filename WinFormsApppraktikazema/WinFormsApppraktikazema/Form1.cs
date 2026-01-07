using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace zadaniezemapraktika
{
    public class Form1 : Form
    {
        private PasswordManager manager;

        private DataGridView dataGridView;
        private TextBox txtSite, txtLogin, txtPassword, txtNotes, txtSearch;
        private Button btnAdd, btnDelete;

        public Form1()
        {
            this.Text = "Password Manager X";
            this.ClientSize = new Size(900, 600);
            this.BackColor = Color.FromArgb(25, 25, 30);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            InitializeComponents();

            manager = new PasswordManager("passwords.json");
            UpdateTable();
        }

        private void InitializeComponents()
        {
            // === DataGridView ===
            dataGridView = new DataGridView()
            {
                Location = new Point(20, 60),
                Size = new Size(850, 300),
                BackgroundColor = Color.FromArgb(40, 40, 45),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            };
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 65);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.RowHeadersVisible = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.CellDoubleClick += DataGridView_CellDoubleClick; // копирование пароля

            // === TextBoxes ===
            txtSite = CreateTextBox("Сайт", 20, 380);
            txtLogin = CreateTextBox("Логин", 20, 420);
            txtPassword = CreateTextBox("Пароль", 20, 460);
            txtNotes = CreateTextBox("Заметки", 20, 500);
            txtSearch = CreateTextBox("Поиск...", 500, 20, 370);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // === Buttons ===
            btnAdd = CreateButton("Добавить", 500, 380, Color.FromArgb(0, 150, 136));
            btnAdd.Click += BtnAdd_Click;

            btnDelete = CreateButton("Удалить", 500, 430, Color.FromArgb(244, 67, 54));
            btnDelete.Click += BtnDelete_Click;

            // === Добавляем на форму ===
            this.Controls.Add(dataGridView);
            this.Controls.Add(txtSite);
            this.Controls.Add(txtLogin);
            this.Controls.Add(txtPassword);
            this.Controls.Add(txtNotes);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnDelete);
        }

        private TextBox CreateTextBox(string placeholder, int x, int y, int width = 450)
        {
            var tb = new TextBox()
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                BackColor = Color.FromArgb(35, 35, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Text = placeholder
            };
            tb.GotFocus += (s, e) =>
            {
                if (tb.Text == placeholder) tb.Text = "";
            };
            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text)) tb.Text = placeholder;
            };
            return tb;
        }

        private Button CreateButton(string text, int x, int y, Color bgColor)
        {
            var btn = new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(120, 40),
                BackColor = bgColor,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
            };
            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(bgColor);
            btn.MouseLeave += (s, e) => btn.BackColor = bgColor;

            return btn;
        }

        private void UpdateTable(string search = "")
        {
            var entries = manager.Entries;
            if (!string.IsNullOrWhiteSpace(search) && search != "Поиск...")
            {
                entries = entries.Where(e => e.Site.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                             e.Login.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                             e.Notes.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            dataGridView.DataSource = null;
            dataGridView.DataSource = entries;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var entry = new PasswordEntry()
            {
                Site = txtSite.Text,
                Login = txtLogin.Text,
                Password = txtPassword.Text,
                Notes = txtNotes.Text
            };
            manager.AddEntry(entry);
            UpdateTable();

            txtSite.Text = "Сайт";
            txtLogin.Text = "Логин";
            txtPassword.Text = "Пароль";
            txtNotes.Text = "Заметки";
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            var entry = (PasswordEntry)dataGridView.CurrentRow.DataBoundItem;
            manager.RemoveEntry(entry);
            UpdateTable();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            UpdateTable(txtSearch.Text);
        }

        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var entry = (PasswordEntry)dataGridView.Rows[e.RowIndex].DataBoundItem;
            Clipboard.SetText(entry.Password);
            MessageBox.Show("Пароль скопирован в буфер обмена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}



