using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.IO;

namespace MediaGuide_3000
{
    public partial class FavoritesForm : Form
    {
        private DatabaseManager dbManager;
        private DataGridView dgvFavorites;
        private ComboBox cmbCategory;
        private TextBox txtNotes;
        private Button btnAddNote;
        private Button btnRemove;
        private Button btnExportExcel;
        private Button btnExportWord;
        private Button btnClose;
        private Label lblCount;
        private Label lblMoviesCount;
        private Label lblSeriesCount;
        private Label lblShowsCount;

        public FavoritesForm()
        {
            this.Icon = new Icon("logo.ico");
            InitializeComponent();
            dbManager = new DatabaseManager();
            LoadFavorites();
        }

        private void InitializeComponent()
        {
            this.Text = "⭐ Избранное";
            this.Size = new Size(1000, 700);
            this.MinimumSize = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            var panelLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(15)
            };

            var lblFavoritesTitle = new Label
            {
                Text = "⭐ Моё избранное",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 20),
                AutoSize = true
            };
            panelLeft.Controls.Add(lblFavoritesTitle);

            var lblCategory = new Label
            {
                Text = "Категория:",
                ForeColor = Color.LightGray,
                Location = new Point(15, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 11)
            };
            panelLeft.Controls.Add(lblCategory);

            cmbCategory = new ComboBox
            {
                Location = new Point(15, 100),
                Size = new Size(210, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbCategory.Items.AddRange(new[] { "Все", "Фильмы", "Сериалы", "Передачи", "Буду смотреть", "Просмотрено" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;
            panelLeft.Controls.Add(cmbCategory);

            var lblStats = new Label
            {
                Text = "Статистика:",
                ForeColor = Color.LightGray,
                Location = new Point(15, 150),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            panelLeft.Controls.Add(lblStats);

            lblCount = new Label
            {
                Text = "Всего: 0",
                ForeColor = Color.White,
                Location = new Point(15, 180),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelLeft.Controls.Add(lblCount);

            lblMoviesCount = new Label
            {
                Text = "Фильмы: 0",
                ForeColor = Color.White,
                Location = new Point(15, 205),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelLeft.Controls.Add(lblMoviesCount);

            lblSeriesCount = new Label
            {
                Text = "Сериалы: 0",
                ForeColor = Color.White,
                Location = new Point(15, 230),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelLeft.Controls.Add(lblSeriesCount);

            lblShowsCount = new Label
            {
                Text = "Передачи: 0",
                ForeColor = Color.White,
                Location = new Point(15, 255),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            panelLeft.Controls.Add(lblShowsCount);

            var lblNotes = new Label
            {
                Text = "Заметки:",
                ForeColor = Color.LightGray,
                Location = new Point(15, 300),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            panelLeft.Controls.Add(lblNotes);

            txtNotes = new TextBox
            {
                Location = new Point(15, 330),
                Size = new Size(210, 100),
                Multiline = true,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                ScrollBars = ScrollBars.Vertical
            };
            panelLeft.Controls.Add(txtNotes);

            btnAddNote = new Button
            {
                Text = "💾 Сохранить заметку",
                Location = new Point(15, 440),
                Size = new Size(210, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnAddNote.Click += BtnAddNote_Click;
            panelLeft.Controls.Add(btnAddNote);

            btnRemove = new Button
            {
                Text = "🗑️ Удалить из избранного",
                Location = new Point(15, 485),
                Size = new Size(210, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnRemove.Click += BtnRemove_Click;
            panelLeft.Controls.Add(btnRemove);

            btnExportExcel = new Button
            {
                Text = "📊 Экспорт в Excel",
                Location = new Point(15, 530),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnExportExcel.Click += BtnExportExcel_Click;
            panelLeft.Controls.Add(btnExportExcel);

            btnExportWord = new Button
            {
                Text = "📝 Экспорт в Word",
                Location = new Point(125, 530),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnExportWord.Click += BtnExportWord_Click;
            panelLeft.Controls.Add(btnExportWord);

            btnClose = new Button
            {
                Text = "✖ Закрыть",
                Location = new Point(15, 570),
                Size = new Size(210, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 80, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();
            panelLeft.Controls.Add(btnClose);

            var panelRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            dgvFavorites = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", Name = "Id", DataPropertyName = "Id", Width = 50 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Название", Name = "Title", DataPropertyName = "Title", Width = 200 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Тип", Name = "Type", DataPropertyName = "Type", Width = 80 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Канал", Name = "Channel", DataPropertyName = "Channel", Width = 120 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Категория", Name = "Category", DataPropertyName = "Category", Width = 120 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата добавления", Name = "AddedDate", DataPropertyName = "AddedDate", Width = 120 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Заметки", Name = "Notes", DataPropertyName = "Notes", Width = 150 });

            dgvFavorites.EnableHeadersVisualStyles = false;
            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvFavorites.ColumnHeadersHeight = 40;

            dgvFavorites.RowsDefaultCellStyle.BackColor = Color.White;
            dgvFavorites.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvFavorites.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvFavorites.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvFavorites.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgvFavorites.SelectionChanged += DgvFavorites_SelectionChanged;
            dgvFavorites.CellDoubleClick += DgvFavorites_CellDoubleClick;

            panelRight.Controls.Add(dgvFavorites);

            this.Controls.Add(panelRight);
            this.Controls.Add(panelLeft);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadFavorites()
        {
            var favorites = dbManager.GetAllFavorites();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Channel", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("AddedDate", typeof(string));
            dt.Columns.Add("Notes", typeof(string));

            int movies = 0, series = 0, shows = 0;

            foreach (var f in favorites)
            {
                string type = f.Program?.IsMovie == true ? "Фильм" :
                              (f.Program?.Title?.Contains("Сериал") == true ? "Сериал" : "Передача");
                string channelName = f.Program?.Channel?.Name ?? "Не указан";

                if (type == "Фильм") movies++;
                else if (type == "Сериал") series++;
                else shows++;

                dt.Rows.Add(
                    f.Id,
                    f.Program?.Title ?? "Неизвестно",
                    type,
                    channelName,
                    f.Category ?? "Избранное",
                    f.AddedDate.ToShortDateString(),
                    f.Notes ?? ""
                );
            }

            dgvFavorites.DataSource = dt;

            lblCount.Text = $"Всего: {favorites.Count}";
            lblMoviesCount.Text = $"Фильмы: {movies}";
            lblSeriesCount.Text = $"Сериалы: {series}";
            lblShowsCount.Text = $"Передачи: {shows}";
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = cmbCategory.SelectedItem.ToString();

            if (category == "Все")
            {
                LoadFavorites();
                return;
            }

            var allFavorites = dbManager.GetAllFavorites();
            var dt = new System.Data.DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Channel", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("AddedDate", typeof(string));
            dt.Columns.Add("Notes", typeof(string));

            foreach (var f in allFavorites)
            {
                string type = f.Program?.IsMovie == true ? "Фильм" :
                              (f.Program?.Title?.Contains("Сериал") == true ? "Сериал" : "Передача");
                string channelName = f.Program?.Channel?.Name ?? "Не указан";

                bool matches = false;
                if (category == "Фильмы" && type == "Фильм") matches = true;
                else if (category == "Сериалы" && type == "Сериал") matches = true;
                else if (category == "Передачи" && type == "Передача") matches = true;
                else if (category == f.Category) matches = true;

                if (matches)
                {
                    dt.Rows.Add(
                        f.Id,
                        f.Program?.Title ?? "Неизвестно",
                        type,
                        channelName,
                        f.Category ?? "Избранное",
                        f.AddedDate.ToShortDateString(),
                        f.Notes ?? ""
                    );
                }
            }

            dgvFavorites.DataSource = dt;
        }

        private void DgvFavorites_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count > 0)
            {
                if (dgvFavorites.SelectedRows[0].Cells["Notes"].Value != null)
                {
                    txtNotes.Text = dgvFavorites.SelectedRows[0].Cells["Notes"].Value.ToString();
                }
                else
                {
                    txtNotes.Text = "";
                }
            }
        }

        private void BtnAddNote_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для добавления заметки", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int favoriteId = Convert.ToInt32(dgvFavorites.SelectedRows[0].Cells["Id"].Value);
            dbManager.UpdateFavoriteNotes(favoriteId, txtNotes.Text);

            // Обновляем отображение
            dgvFavorites.SelectedRows[0].Cells["Notes"].Value = txtNotes.Text;

            MessageBox.Show("Заметка сохранена", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Удалить выбранную запись из избранного?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int programId = Convert.ToInt32(dgvFavorites.SelectedRows[0].Cells["Id"].Value);

                try
                {
                    // Удаляем из базы данных
                    dbManager.RemoveFromFavorites(programId);

                    // Принудительно перезагружаем данные
                    LoadFavorites();

                    MessageBox.Show("✅ Запись удалена из избранного", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*",
                DefaultExt = "csv",
                FileName = "favorites_export.csv"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Заголовки
                        writer.WriteLine("ID;Название;Тип;Канал;Категория;Дата добавления;Заметки");

                        // Данные
                        foreach (DataGridViewRow row in dgvFavorites.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                writer.WriteLine($"{row.Cells["Id"].Value};" +
                                                 $"{row.Cells["Title"].Value};" +
                                                 $"{row.Cells["Type"].Value};" +
                                                 $"{row.Cells["Channel"].Value};" +
                                                 $"{row.Cells["Category"].Value};" +
                                                 $"{row.Cells["AddedDate"].Value};" +
                                                 $"{row.Cells["Notes"].Value}");
                            }
                        }
                    }

                    MessageBox.Show($"✅ Избранное экспортировано в {saveDialog.FileName}\n\nФайл можно открыть в Excel", "Экспорт в Excel",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка при экспорте: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnExportWord_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "RTF files (*.rtf)|*.rtf|Word files (*.doc)|*.doc|Текстовые файлы (*.txt)|*.txt",
                DefaultExt = "rtf",
                FileName = "favorites_export.rtf"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Заголовок документа
                        writer.WriteLine("МОЁ ИЗБРАННОЕ");
                        writer.WriteLine("=".PadRight(50, '='));
                        writer.WriteLine($"Дата экспорта: {DateTime.Now.ToString("dd.MM.yyyy HH:mm")}");
                        writer.WriteLine();
                        writer.WriteLine();

                        // Данные
                        int counter = 1;
                        foreach (DataGridViewRow row in dgvFavorites.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                writer.WriteLine($"Запись #{counter}");
                                writer.WriteLine($"Название: {row.Cells["Title"].Value}");
                                writer.WriteLine($"Тип: {row.Cells["Type"].Value}");
                                writer.WriteLine($"Канал: {row.Cells["Channel"].Value}");
                                writer.WriteLine($"Категория: {row.Cells["Category"].Value}");
                                writer.WriteLine($"Дата добавления: {row.Cells["AddedDate"].Value}");
                                writer.WriteLine($"Заметки: {row.Cells["Notes"].Value}");
                                writer.WriteLine("-".PadRight(40, '-'));
                                writer.WriteLine();
                                counter++;
                            }
                        }
                    }

                    MessageBox.Show($"✅ Избранное экспортировано в {saveDialog.FileName}\n\nФайл можно открыть в Word", "Экспорт в Word",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка при экспорте: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string title = dgvFavorites.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                var form = new ProgramDetailForm(title);
                form.ShowDialog();
            }
        }
    }
}