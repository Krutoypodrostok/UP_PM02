using MediaGuide_3000.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MediaGuide_3000
{
    public partial class ScheduleForm : Form
    {
        private DatabaseManager dbManager;
        private TabControl tabControl;
        private DataGridView dgvToday;
        private DataGridView dgvWeek;
        private DataGridView dgvByChannel;
        private ComboBox cmbChannel;
        private DateTimePicker dtpDate;
        private Button btnRefresh;
        private Button btnGenerateSchedule;

        public ScheduleForm()
        {
            InitializeComponent();
            this.Icon = new Icon("logo.ico");
            dbManager = new DatabaseManager();
            LoadChannels();
            LoadSchedule();
        }

        private void InitializeComponent()
        {
            this.Text = "Расписание передач";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(10)
            };

            var lblChannel = new Label
            {
                Text = "Канал:",
                ForeColor = Color.White,
                Location = new Point(15, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 11)
            };
            panelTop.Controls.Add(lblChannel);

            cmbChannel = new ComboBox
            {
                Location = new Point(70, 22),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            panelTop.Controls.Add(cmbChannel);

            var lblDate = new Label
            {
                Text = "Дата:",
                ForeColor = Color.White,
                Location = new Point(300, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 11)
            };
            panelTop.Controls.Add(lblDate);

            dtpDate = new DateTimePicker
            {
                Location = new Point(350, 22),
                Size = new Size(150, 30),
                Format = DateTimePickerFormat.Short,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            panelTop.Controls.Add(dtpDate);

            btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Location = new Point(520, 20),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnRefresh.Click += BtnRefresh_Click;
            panelTop.Controls.Add(btnRefresh);

            btnGenerateSchedule = new Button
            {
                Text = "📅 Сгенерировать расписание",
                Location = new Point(660, 20),
                Size = new Size(200, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnGenerateSchedule.Click += BtnGenerateSchedule_Click;
            panelTop.Controls.Add(btnGenerateSchedule);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                Padding = new Point(10, 5)
            };

            var tabToday = new TabPage("📅 Сегодня");
            SetupTodayTab(tabToday);
            tabControl.TabPages.Add(tabToday);

            var tabWeek = new TabPage("📆 Неделя");
            SetupWeekTab(tabWeek);
            tabControl.TabPages.Add(tabWeek);

            var tabByChannel = new TabPage("📺 По каналу");
            SetupByChannelTab(tabByChannel);
            tabControl.TabPages.Add(tabByChannel);

            this.Controls.Add(tabControl);
            this.Controls.Add(panelTop);
        }

        private void LoadChannels()
        {
            var channels = dbManager.GetAllChannels();
            cmbChannel.Items.Clear();
            cmbChannel.Items.Add("Все каналы");
            foreach (var channel in channels)
            {
                cmbChannel.Items.Add(channel.Name);
            }
            cmbChannel.SelectedIndex = 0;
        }

        private void SetupTodayTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(30, 30, 30);

            dgvToday = new DataGridView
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

            dgvToday.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Время", DataPropertyName = "Time", Width = 100 });
            dgvToday.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Канал", DataPropertyName = "Channel", Width = 150 });
            dgvToday.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Программа", DataPropertyName = "Program", Width = 250 });
            dgvToday.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Тип", DataPropertyName = "Type", Width = 80 });
            dgvToday.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Жанр", DataPropertyName = "Genre", Width = 150 });
            dgvToday.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Длит.", DataPropertyName = "Duration", Width = 70 });

            dgvToday.EnableHeadersVisualStyles = false;
            dgvToday.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvToday.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvToday.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvToday.ColumnHeadersHeight = 40;

            dgvToday.RowsDefaultCellStyle.BackColor = Color.White;
            dgvToday.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvToday.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvToday.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvToday.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            tab.Controls.Add(dgvToday);
        }

        private void SetupWeekTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(30, 30, 30);

            dgvWeek = new DataGridView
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

            dgvWeek.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "Date", Width = 100 });
            dgvWeek.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Время", DataPropertyName = "Time", Width = 100 });
            dgvWeek.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Канал", DataPropertyName = "Channel", Width = 150 });
            dgvWeek.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Программа", DataPropertyName = "Program", Width = 250 });
            dgvWeek.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Тип", DataPropertyName = "Type", Width = 80 });
            dgvWeek.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Жанр", DataPropertyName = "Genre", Width = 150 });

            dgvWeek.EnableHeadersVisualStyles = false;
            dgvWeek.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvWeek.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvWeek.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvWeek.ColumnHeadersHeight = 40;

            dgvWeek.RowsDefaultCellStyle.BackColor = Color.White;
            dgvWeek.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvWeek.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvWeek.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvWeek.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            tab.Controls.Add(dgvWeek);
        }

        private void SetupByChannelTab(TabPage tab)
        {
            tab.BackColor = Color.FromArgb(30, 30, 30);

            dgvByChannel = new DataGridView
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

            dgvByChannel.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "Date", Width = 100 });
            dgvByChannel.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Время", DataPropertyName = "Time", Width = 100 });
            dgvByChannel.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Программа", DataPropertyName = "Program", Width = 250 });
            dgvByChannel.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Тип", DataPropertyName = "Type", Width = 80 });
            dgvByChannel.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Жанр", DataPropertyName = "Genre", Width = 150 });

            dgvByChannel.EnableHeadersVisualStyles = false;
            dgvByChannel.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvByChannel.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvByChannel.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvByChannel.ColumnHeadersHeight = 40;

            dgvByChannel.RowsDefaultCellStyle.BackColor = Color.White;
            dgvByChannel.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvByChannel.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvByChannel.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvByChannel.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            tab.Controls.Add(dgvByChannel);
        }

        private void LoadSchedule()
        {
            var schedules = dbManager.GetAllSchedule();

            // Загрузка на сегодня
            var today = schedules.Where(s => s.StartTime.Date == DateTime.Today).ToList();
            LoadTodaySchedule(today);

            // Загрузка на неделю
            LoadWeekSchedule(schedules);

            // Загрузка по каналу
            LoadChannelSchedule();
        }

        private void LoadTodaySchedule(List<Schedule> schedules)
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("Time", typeof(string));
            dt.Columns.Add("Channel", typeof(string));
            dt.Columns.Add("Program", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Genre", typeof(string));
            dt.Columns.Add("Duration", typeof(string));

            foreach (var s in schedules.OrderBy(s => s.StartTime))
            {
                string genres = "Не указан";
                if (s.Program.Genres != null && s.Program.Genres.Count > 0)
                {
                    genres = string.Join(", ", s.Program.Genres.Select(g => g.Name));
                }

                dt.Rows.Add(
                    s.StartTime.ToString("HH:mm"),
                    s.Channel?.Name ?? "Неизвестно",
                    s.Program.Title,
                    s.Program.IsMovie ? "Фильм" : (s.Program.Title.Contains("Сериал") ? "Сериал" : "Передача"),
                    genres,
                    $"{s.Program.Duration} мин"
                );
            }

            dgvToday.DataSource = dt;
        }

        private void LoadWeekSchedule(List<Schedule> schedules)
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Time", typeof(string));
            dt.Columns.Add("Channel", typeof(string));
            dt.Columns.Add("Program", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Genre", typeof(string));

            var weekSchedules = schedules.Where(s => s.StartTime.Date >= DateTime.Today &&
                                                     s.StartTime.Date <= DateTime.Today.AddDays(7))
                                         .OrderBy(s => s.StartTime)
                                         .ToList();

            foreach (var s in weekSchedules)
            {
                string genres = "Не указан";
                if (s.Program.Genres != null && s.Program.Genres.Count > 0)
                {
                    genres = string.Join(", ", s.Program.Genres.Select(g => g.Name));
                }

                dt.Rows.Add(
                    s.StartTime.ToString("dd.MM.yyyy"),
                    s.StartTime.ToString("HH:mm"),
                    s.Channel?.Name ?? "Неизвестно",
                    s.Program.Title,
                    s.Program.IsMovie ? "Фильм" : (s.Program.Title.Contains("Сериал") ? "Сериал" : "Передача"),
                    genres
                );
            }

            dgvWeek.DataSource = dt;
        }

        private void LoadChannelSchedule()
        {
            string selectedChannel = cmbChannel.SelectedItem.ToString();
            DateTime selectedDate = dtpDate.Value;

            var allSchedules = dbManager.GetAllSchedule();

            var filtered = allSchedules.Where(s =>
                (selectedChannel == "Все каналы" || s.Channel?.Name == selectedChannel) &&
                s.StartTime.Date == selectedDate.Date
            ).OrderBy(s => s.StartTime).ToList();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Time", typeof(string));
            dt.Columns.Add("Program", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Genre", typeof(string));

            foreach (var s in filtered)
            {
                string genres = "Не указан";
                if (s.Program.Genres != null && s.Program.Genres.Count > 0)
                {
                    genres = string.Join(", ", s.Program.Genres.Select(g => g.Name));
                }

                dt.Rows.Add(
                    s.StartTime.ToString("dd.MM.yyyy"),
                    s.StartTime.ToString("HH:mm"),
                    s.Program.Title,
                    s.Program.IsMovie ? "Фильм" : (s.Program.Title.Contains("Сериал") ? "Сериал" : "Передача"),
                    genres
                );
            }

            dgvByChannel.DataSource = dt;
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadChannelSchedule();
        }

        private void BtnGenerateSchedule_Click(object sender, EventArgs e)
        {
            dbManager.GenerateSchedule();
            LoadSchedule();
            MessageBox.Show("✅ Расписание успешно сгенерировано!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}