using System;
using System.Drawing;
using System.Windows.Forms;

namespace MediaGuide_3000
{
    public partial class SearchForm : Form
    {
        private DatabaseManager dbManager;
        private TextBox txtSearch;
        private ComboBox cmbSearchType;
        private ComboBox cmbGenre;
        private ComboBox cmbYearFrom;
        private ComboBox cmbYearTo;
        private ComboBox cmbRating;
        private CheckBox chkMovie;
        private CheckBox chkSeries;
        private CheckBox chkShow;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvResults;
        private Label lblResultsCount;

        public SearchForm()
        {
            InitializeComponent();
            this.Icon = new Icon("logo.ico");
            dbManager = new DatabaseManager();
            SetupForm();
        }

        private void SetupForm()
        {
            var panelFilters = new Panel
            {
                Dock = DockStyle.Left,
                Width = 300,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(15)
            };

            int yPos = 20;

            var lblFiltersTitle = new Label
            {
                Text = "🔍 Фильтры поиска",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, yPos),
                AutoSize = true
            };
            panelFilters.Controls.Add(lblFiltersTitle);
            yPos += 40;

            var lblSearch = new Label
            {
                Text = "Название:",
                ForeColor = Color.LightGray,
                Location = new Point(15, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(lblSearch);
            yPos += 25;

            txtSearch = new TextBox
            {
                Location = new Point(15, yPos),
                Size = new Size(260, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(txtSearch);
            yPos += 45;

            var lblSearchType = new Label
            {
                Text = "Искать в:",
                ForeColor = Color.LightGray,
                Location = new Point(15, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(lblSearchType);
            yPos += 25;

            cmbSearchType = new ComboBox
            {
                Location = new Point(15, yPos),
                Size = new Size(260, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbSearchType.Items.AddRange(new[] { "Везде", "Только названия", "Описания", "Актёры" });
            cmbSearchType.SelectedIndex = 0;
            panelFilters.Controls.Add(cmbSearchType);
            yPos += 45;

            var lblGenre = new Label
            {
                Text = "Жанр:",
                ForeColor = Color.LightGray,
                Location = new Point(15, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(lblGenre);
            yPos += 25;

            cmbGenre = new ComboBox
            {
                Location = new Point(15, yPos),
                Size = new Size(260, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbGenre.Items.AddRange(new[] { "Любой", "Драма", "Комедия", "Триллер", "Ужасы", "Фантастика", "Детектив", "Мелодрама", "Приключения", "Документальный" });
            cmbGenre.SelectedIndex = 0;
            panelFilters.Controls.Add(cmbGenre);
            yPos += 45;

            var lblYearFrom = new Label
            {
                Text = "Год от:",
                ForeColor = Color.LightGray,
                Location = new Point(15, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(lblYearFrom);
            yPos += 25;

            cmbYearFrom = new ComboBox
            {
                Location = new Point(15, yPos),
                Size = new Size(120, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbYearFrom.Items.AddRange(new[] { "1900", "1950", "1960", "1970", "1980", "1990", "2000", "2010", "2015", "2020", "2021", "2022", "2023", "2024", "2025", "2026" });
            cmbYearFrom.SelectedIndex = 8;
            panelFilters.Controls.Add(cmbYearFrom);
            yPos += 45;

            var lblYearTo = new Label
            {
                Text = "Год до:",
                ForeColor = Color.LightGray,
                Location = new Point(15, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(lblYearTo);
            yPos += 25;

            cmbYearTo = new ComboBox
            {
                Location = new Point(15, yPos),
                Size = new Size(120, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbYearTo.Items.AddRange(new[] { "1950", "1960", "1970", "1980", "1990", "2000", "2010", "2015", "2020", "2021", "2022", "2023", "2024", "2025", "2026" });
            cmbYearTo.SelectedIndex = 14;
            panelFilters.Controls.Add(cmbYearTo);
            yPos += 45;

            var lblRating = new Label
            {
                Text = "Рейтинг не ниже:",
                ForeColor = Color.LightGray,
                Location = new Point(15, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(lblRating);
            yPos += 25;

            cmbRating = new ComboBox
            {
                Location = new Point(15, yPos),
                Size = new Size(120, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbRating.Items.AddRange(new[] { "Любой", "6+", "7+", "8+", "9+" });
            cmbRating.SelectedIndex = 0;
            panelFilters.Controls.Add(cmbRating);
            yPos += 45;

            var lblType = new Label
            {
                Text = "Тип контента:",
                ForeColor = Color.LightGray,
                Location = new Point(15, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(lblType);
            yPos += 25;

            chkMovie = new CheckBox
            {
                Text = "Фильмы",
                Location = new Point(15, yPos),
                AutoSize = true,
                ForeColor = Color.White,
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(chkMovie);
            yPos += 25;

            chkSeries = new CheckBox
            {
                Text = "Сериалы",
                Location = new Point(15, yPos),
                AutoSize = true,
                ForeColor = Color.White,
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(chkSeries);
            yPos += 25;

            chkShow = new CheckBox
            {
                Text = "Передачи",
                Location = new Point(15, yPos),
                AutoSize = true,
                ForeColor = Color.White,
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };
            panelFilters.Controls.Add(chkShow);
            yPos += 45;

            btnSearch = new Button
            {
                Text = "🔍 Найти",
                Location = new Point(15, yPos),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSearch.Click += BtnSearch_Click;
            panelFilters.Controls.Add(btnSearch);

            btnClear = new Button
            {
                Text = "✖ Сброс",
                Location = new Point(150, yPos),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 80, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClear.Click += BtnClear_Click;
            panelFilters.Controls.Add(btnClear);

            var panelResults = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            lblResultsCount = new Label
            {
                Text = "Найдено: 0 записей",
                ForeColor = Color.LightGray,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            panelResults.Controls.Add(lblResultsCount);

            dgvResults = new DataGridView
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

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Название", DataPropertyName = "Title", Width = 250 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Тип", DataPropertyName = "Type", Width = 100 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Год", DataPropertyName = "Year", Width = 80 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Жанр", DataPropertyName = "Genre", Width = 150 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Рейтинг", DataPropertyName = "Rating", Width = 80 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Длит.", DataPropertyName = "Duration", Width = 80 });

            dgvResults.CellDoubleClick += DgvResults_CellDoubleClick;
            panelResults.Controls.Add(dgvResults);

            this.Controls.Add(panelResults);
            this.Controls.Add(panelFilters);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text;
            string genre = cmbGenre.SelectedItem.ToString() != "Любой" ? cmbGenre.SelectedItem.ToString() : null;

            int? yearFrom = null;
            if (cmbYearFrom.SelectedItem != null && cmbYearFrom.SelectedItem.ToString() != "1900")
                yearFrom = int.Parse(cmbYearFrom.SelectedItem.ToString());

            int? yearTo = null;
            if (cmbYearTo.SelectedItem != null)
                yearTo = int.Parse(cmbYearTo.SelectedItem.ToString());

            double? minRating = null;
            if (cmbRating.SelectedItem != null && cmbRating.SelectedItem.ToString() != "Любой")
                minRating = double.Parse(cmbRating.SelectedItem.ToString().Replace("+", ""));

            var results = dbManager.SearchPrograms(searchText, genre, yearFrom, yearTo, minRating);

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Year", typeof(int));
            dt.Columns.Add("Genre", typeof(string));
            dt.Columns.Add("Rating", typeof(double));
            dt.Columns.Add("Duration", typeof(string));

            foreach (var p in results)
            {
                dt.Rows.Add(
                    p.Title,
                    p.IsMovie ? "Фильм" : "Передача",
                    p.Year,
                    "Драма",
                    p.Rating,
                    $"{p.Duration} мин"
                );
            }

            dgvResults.DataSource = dt;
            lblResultsCount.Text = $"Найдено: {dt.Rows.Count} записей";
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSearchType.SelectedIndex = 0;
            cmbGenre.SelectedIndex = 0;
            cmbYearFrom.SelectedIndex = 8;
            cmbYearTo.SelectedIndex = 14;
            cmbRating.SelectedIndex = 0;
            chkMovie.Checked = true;
            chkSeries.Checked = true;
            chkShow.Checked = true;

            dgvResults.DataSource = null;
            lblResultsCount.Text = "Найдено: 0 записей";
        }

        private void DgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string title = dgvResults.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                var form = new ProgramDetailForm(title);
                form.ShowDialog();
            }
        }
    }
}