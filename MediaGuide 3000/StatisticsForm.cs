using System;
using System.Drawing;
using System.Windows.Forms;

namespace MediaGuide_3000
{
    public partial class StatisticsForm : Form
    {
        private DatabaseManager dbManager;
        private TabControl tabControl;
        private DataGridView dgvStats;
        private ComboBox cmbPeriod;
        private Button btnRefresh;
        private Label lblTotalViews;
        private Label lblTotalHours;
        private Label lblMostWatched;
        private Label lblFavoriteGenre;

        public StatisticsForm()
        {
            InitializeComponent();
            this.Icon = new Icon("logo.ico");
            dbManager = new DatabaseManager();
            SetupForm();
            LoadStatistics();
        }
        private void SetupForm()
        {
            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(10)
            };

            var lblPeriod = new Label
            {
                Text = "Период:",
                ForeColor = Color.White,
                Location = new Point(20, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 11)
            };
            panelTop.Controls.Add(lblPeriod);

            cmbPeriod = new ComboBox
            {
                Location = new Point(80, 27),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbPeriod.Items.AddRange(new[] { "За всё время", "За месяц", "За неделю", "За сегодня" });
            cmbPeriod.SelectedIndex = 0;
            cmbPeriod.SelectedIndexChanged += (s, e) => LoadStatistics();
            panelTop.Controls.Add(cmbPeriod);

            btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Location = new Point(250, 25),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => LoadStatistics();
            panelTop.Controls.Add(btnRefresh);

            var panelCards = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            lblTotalViews = CreateStatCard(panelCards, "👁️ Всего просмотров", "0", 10);
            lblTotalHours = CreateStatCard(panelCards, "⏱️ Часов просмотрено", "0", 220);
            lblMostWatched = CreateStatCard(panelCards, "📺 Чаще всего", "—", 430);
            lblFavoriteGenre = CreateStatCard(panelCards, "🎭 Любимый жанр", "—", 640);

            var tabDetails = new TabPage("📋 Детальная статистика");
            tabDetails.BackColor = Color.FromArgb(30, 30, 30);

            dgvStats = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };

            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "Date", Width = 100 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Программа", DataPropertyName = "Program", Width = 250 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Канал", DataPropertyName = "Channel", Width = 150 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Жанр", DataPropertyName = "Genre", Width = 150 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Длительность", DataPropertyName = "Duration", Width = 100 });
            dgvStats.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Просмотрено", DataPropertyName = "Watched", Width = 100 });

            tabDetails.Controls.Add(dgvStats);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                Padding = new Point(10, 5)
            };
            tabControl.TabPages.Add(tabDetails);

            this.Controls.Add(tabControl);
            this.Controls.Add(panelCards);
            this.Controls.Add(panelTop);
        }

        private Label CreateStatCard(Panel parent, string title, string value, int x)
        {
            var card = new Panel
            {
                Location = new Point(x, 15),
                Size = new Size(200, 70),
                BackColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.LightGray,
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            card.Controls.Add(lblTitle);

            var lblValue = new Label
            {
                Text = value,
                ForeColor = Color.White,
                Location = new Point(10, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Name = "lblValue"
            };
            card.Controls.Add(lblValue);

            parent.Controls.Add(card);
            return lblValue;
        }

        private void LoadStatistics()
        {
            var stats = dbManager.GetViewStatistics();

            var dynamicStats = stats as dynamic;
            if (dynamicStats != null)
            {
                lblTotalViews.Text = dynamicStats.totalViews.ToString();
                lblTotalHours.Text = dynamicStats.totalHours.ToString();
                lblMostWatched.Text = dynamicStats.mostWatched.ToString();
                lblFavoriteGenre.Text = "Драма";
            }

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Program", typeof(string));
            dt.Columns.Add("Channel", typeof(string));
            dt.Columns.Add("Genre", typeof(string));
            dt.Columns.Add("Duration", typeof(string));
            dt.Columns.Add("Watched", typeof(string));

            dt.Rows.Add("19.03.2026", "Титаник", "Первый", "Драма", "3ч 14м", "Полностью");
            dt.Rows.Add("18.03.2026", "Время", "Первый", "Новости", "30м", "30м");
            dt.Rows.Add("18.03.2026", "Comedy Club", "ТНТ", "Юмор", "45м", "30м");
            dt.Rows.Add("17.03.2026", "Игра престолов", "Россия 1", "Фэнтези", "60м", "60м");
            dt.Rows.Add("17.03.2026", "Что? Где? Когда?", "Первый", "Интеллект", "60м", "45м");

            dgvStats.DataSource = dt;
        }
    }
}