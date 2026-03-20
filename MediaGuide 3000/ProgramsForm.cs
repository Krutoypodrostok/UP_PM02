using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using MediaGuide_3000.Models;

namespace MediaGuide_3000
{
    public partial class ProgramsForm : Form
    {
        private DatabaseManager dbManager;
        private DataGridView dgvPrograms;
        private ComboBox cmbGenre;
        private ComboBox cmbType;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        public ProgramsForm()
        {
            InitializeComponent();
            this.Icon = new Icon("logo.ico");
            dbManager = new DatabaseManager();
            LoadPrograms();
        }

        private void InitializeComponent()
        {
            this.Text = "Все передачи и фильмы";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            var panelFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(10)
            };

            var lblSearch = new Label
            {
                Text = "Поиск:",
                ForeColor = Color.White,
                Location = new Point(20, 25),
                Size = new Size(50, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10)
            };
            panelFilter.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(80, 20),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            panelFilter.Controls.Add(txtSearch);

            var lblGenre = new Label
            {
                Text = "Жанр:",
                ForeColor = Color.White,
                Location = new Point(300, 25),
                Size = new Size(50, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10)
            };
            panelFilter.Controls.Add(lblGenre);

            cmbGenre = new ComboBox
            {
                Location = new Point(360, 20),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbGenre.Items.AddRange(new[] { "Все жанры", "Драма", "Комедия", "Триллер", "Ужасы", "Фантастика", "Детектив", "Мелодрама", "Приключения", "Документальный", "Новости", "Развлекательное", "Познавательное", "Криминал", "Боевик" });
            cmbGenre.SelectedIndex = 0;
            panelFilter.Controls.Add(cmbGenre);

            var lblType = new Label
            {
                Text = "Тип:",
                ForeColor = Color.White,
                Location = new Point(530, 25),
                Size = new Size(40, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10)
            };
            panelFilter.Controls.Add(lblType);

            cmbType = new ComboBox
            {
                Location = new Point(580, 20),
                Size = new Size(120, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbType.Items.AddRange(new[] { "Все", "Фильмы", "Передачи", "Сериалы" });
            cmbType.SelectedIndex = 0;
            panelFilter.Controls.Add(cmbType);

            btnSearch = new Button
            {
                Text = "🔍 Найти",
                Location = new Point(720, 18),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSearch.Click += BtnSearch_Click;
            panelFilter.Controls.Add(btnSearch);

            btnClear = new Button
            {
                Text = "✖ Сброс",
                Location = new Point(830, 18),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 80, 80),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnClear.Click += (s, e) => ClearFilters();
            panelFilter.Controls.Add(btnClear);

            var panelActions = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(10)
            };

            btnAdd = new Button
            {
                Text = "➕ Добавить",
                Location = new Point(20, 15),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.Click += BtnAdd_Click;
            panelActions.Controls.Add(btnAdd);

            btnEdit = new Button
            {
                Text = "✏️ Редактировать",
                Location = new Point(150, 15),
                Size = new Size(140, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEdit.Click += BtnEdit_Click;
            panelActions.Controls.Add(btnEdit);

            btnDelete = new Button
            {
                Text = "🗑️ Удалить",
                Location = new Point(300, 15),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDelete.Click += BtnDelete_Click;
            panelActions.Controls.Add(btnDelete);

            dgvPrograms = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };

            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", Name = "Id", DataPropertyName = "Id", Width = 50, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });
            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Название", Name = "Title", DataPropertyName = "Title", Width = 200, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });
            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Тип", Name = "Type", DataPropertyName = "Type", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });
            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Жанр", Name = "Genre", DataPropertyName = "Genre", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });
            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Канал", Name = "Channel", DataPropertyName = "Channel", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });
            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Год", Name = "Year", DataPropertyName = "Year", Width = 60, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });
            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Рейтинг", Name = "Rating", DataPropertyName = "Rating", Width = 70, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });
            dgvPrograms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Длительность", Name = "Duration", DataPropertyName = "Duration", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Black } });

            dgvPrograms.EnableHeadersVisualStyles = false;
            dgvPrograms.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvPrograms.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPrograms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPrograms.ColumnHeadersHeight = 40;

            dgvPrograms.RowsDefaultCellStyle.BackColor = Color.White;
            dgvPrograms.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvPrograms.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvPrograms.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvPrograms.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgvPrograms.CellDoubleClick += DgvPrograms_CellDoubleClick;

            this.Controls.Add(dgvPrograms);
            this.Controls.Add(panelActions);
            this.Controls.Add(panelFilter);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadPrograms()
        {
            var programs = dbManager.GetAllPrograms();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Genre", typeof(string));
            dt.Columns.Add("Channel", typeof(string));
            dt.Columns.Add("Year", typeof(int));
            dt.Columns.Add("Rating", typeof(double));
            dt.Columns.Add("Duration", typeof(string));

            foreach (var p in programs)
            {
                string genres = "Не указан";
                if (p.Genres != null && p.Genres.Count > 0)
                {
                    genres = string.Join(", ", p.Genres.Select(g => g.Name));
                }

                string channelName = p.Channel?.Name ?? "Не указан";

                dt.Rows.Add(
                    p.Id,
                    p.Title,
                    p.IsMovie ? "Фильм" : (p.Title.Contains("Сериал") ? "Сериал" : "Передача"),
                    genres,
                    channelName,
                    p.Year,
                    p.Rating,
                    $"{p.Duration} мин"
                );
            }

            dgvPrograms.DataSource = dt;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();

            string selectedGenre = null;
            if (cmbGenre.SelectedItem != null && cmbGenre.SelectedItem.ToString() != "Все жанры")
            {
                selectedGenre = cmbGenre.SelectedItem.ToString();
            }

            string selectedType = null;
            if (cmbType.SelectedItem != null && cmbType.SelectedItem.ToString() != "Все")
            {
                selectedType = cmbType.SelectedItem.ToString();
            }

            var allPrograms = dbManager.GetAllPrograms();

            var filtered = allPrograms.Where(p =>
                (string.IsNullOrEmpty(searchText) ||
                 p.Title.ToLower().Contains(searchText) ||
                 (p.Description != null && p.Description.ToLower().Contains(searchText))) &&

                (selectedGenre == null || (p.Genres != null && p.Genres.Any(g => g.Name == selectedGenre))) &&

                (selectedType == null ||
                 (selectedType == "Фильмы" && p.IsMovie) ||
                 (selectedType == "Сериалы" && !p.IsMovie && p.Title.Contains("Сериал")) ||
                 (selectedType == "Передачи" && !p.IsMovie && !p.Title.Contains("Сериал")))
            ).ToList();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Genre", typeof(string));
            dt.Columns.Add("Channel", typeof(string));
            dt.Columns.Add("Year", typeof(int));
            dt.Columns.Add("Rating", typeof(double));
            dt.Columns.Add("Duration", typeof(string));

            foreach (var p in filtered)
            {
                string genres = "Не указан";
                if (p.Genres != null && p.Genres.Count > 0)
                {
                    genres = string.Join(", ", p.Genres.Select(g => g.Name));
                }

                string channelName = p.Channel?.Name ?? "Не указан";

                dt.Rows.Add(
                    p.Id,
                    p.Title,
                    p.IsMovie ? "Фильм" : (p.Title.Contains("Сериал") ? "Сериал" : "Передача"),
                    genres,
                    channelName,
                    p.Year,
                    p.Rating,
                    $"{p.Duration} мин"
                );
            }

            dgvPrograms.DataSource = dt;
        }

        private void ClearFilters()
        {
            txtSearch.Clear();
            cmbGenre.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;
            LoadPrograms();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var form = new AddProgramForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPrograms();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPrograms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите программу для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvPrograms.SelectedRows[0].Cells["Id"].Value);
            var form = new AddProgramForm(id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPrograms(); // Перезагружаем данные после редактирования
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPrograms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите программу для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Удалить выбранную программу?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvPrograms.SelectedRows[0].Cells["Id"].Value);
                dbManager.DeleteProgram(id);
                LoadPrograms(); // Перезагружаем данные после удаления
            }
        }

        private void DgvPrograms_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dgvPrograms.Rows[e.RowIndex].Cells["Id"].Value);
                var program = dbManager.GetProgramById(id);
                if (program != null)
                {
                    var form = new ProgramDetailForm(program.Title);
                    form.ShowDialog();
                }
            }
        }
    }
}