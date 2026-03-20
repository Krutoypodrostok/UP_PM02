using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using MediaGuide_3000.Models;

namespace MediaGuide_3000
{
    public partial class AddProgramForm : Form
    {
        private DatabaseManager dbManager;
        private TextBox txtTitle;
        private TextBox txtOriginalTitle;
        private TextBox txtDescription;
        private ComboBox cmbType;
        private ComboBox cmbGenre;
        private ComboBox cmbChannel;
        private NumericUpDown nudYear;
        private NumericUpDown nudDuration;
        private ComboBox cmbAgeRating;
        private TextBox txtPosterUrl;
        private TextBox txtTrailerUrl;
        private Button btnSave;
        private Button btnCancel;
        private Button btnLoadPoster;
        private PictureBox pbPreview;
        private int? editId;
        private List<Genre> allGenres;
        private List<Channel> allChannels;
        private List<Genre> selectedGenres = new List<Genre>();

        public AddProgramForm()
        {
            this.Icon = new Icon("logo.ico");
            InitializeComponent();
            dbManager = new DatabaseManager();
            LoadGenres();
            LoadChannels();
            this.Text = "➕ Добавление программы";
        }

        public AddProgramForm(int id) : this()
        {
            editId = id;
            this.Text = "✏️ Редактирование программы";
            LoadProgramData(id);
        }

        private void InitializeComponent()
        {
            this.Size = new Size(750, 800);
            this.MinimumSize = new Size(750, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            int yPos = 30;
            int labelX = 30;
            int controlX = 180;
            int controlWidth = 400;

            var lblTitle = new Label
            {
                Text = "Название:*",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblTitle);

            txtTitle = new TextBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(controlWidth, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtTitle);
            yPos += 35;

            var lblOriginalTitle = new Label
            {
                Text = "Оригинальное название:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblOriginalTitle);

            txtOriginalTitle = new TextBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(controlWidth, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtOriginalTitle);
            yPos += 35;

            var lblType = new Label
            {
                Text = "Тип:*",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblType);

            cmbType = new ComboBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbType.Items.AddRange(new[] { "Фильм", "Сериал", "Передача" });
            cmbType.SelectedIndex = 0;
            this.Controls.Add(cmbType);
            yPos += 35;

            var lblChannel = new Label
            {
                Text = "Канал:*",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblChannel);

            cmbChannel = new ComboBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(cmbChannel);
            yPos += 35;

            var lblGenre = new Label
            {
                Text = "Жанры:*",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblGenre);

            cmbGenre = new ComboBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDown,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbGenre.SelectedIndexChanged += CmbGenre_SelectedIndexChanged;
            this.Controls.Add(cmbGenre);

            var btnAddGenre = new Button
            {
                Text = "➕ Добавить жанр",
                Location = new Point(controlX + 210, yPos - 3),
                Size = new Size(140, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9)
            };
            btnAddGenre.Click += BtnAddGenre_Click;
            this.Controls.Add(btnAddGenre);
            yPos += 35;

            var lblSelectedGenres = new Label
            {
                Text = "Выбранные жанры:",
                ForeColor = Color.LightGray,
                Location = new Point(controlX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };
            this.Controls.Add(lblSelectedGenres);
            yPos += 25;

            var lblYear = new Label
            {
                Text = "Год:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblYear);

            nudYear = new NumericUpDown
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(100, 30),
                Minimum = 1900,
                Maximum = 2026,
                Value = 2024,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(nudYear);
            yPos += 35;

            var lblDuration = new Label
            {
                Text = "Длительность (мин):",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblDuration);

            nudDuration = new NumericUpDown
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(100, 30),
                Minimum = 1,
                Maximum = 300,
                Value = 90,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(nudDuration);
            yPos += 35;

            var lblAgeRating = new Label
            {
                Text = "Возрастной рейтинг:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblAgeRating);

            cmbAgeRating = new ComboBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(100, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbAgeRating.Items.AddRange(new[] { "0+", "6+", "12+", "16+", "18+" });
            cmbAgeRating.SelectedIndex = 2;
            this.Controls.Add(cmbAgeRating);
            yPos += 35;

            var lblPosterUrl = new Label
            {
                Text = "URL постера:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblPosterUrl);

            txtPosterUrl = new TextBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(300, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtPosterUrl);

            btnLoadPoster = new Button
            {
                Text = "Загрузить",
                Location = new Point(controlX + 310, yPos - 3),
                Size = new Size(80, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10)
            };
            btnLoadPoster.Click += BtnLoadPoster_Click;
            this.Controls.Add(btnLoadPoster);
            yPos += 35;

            var lblTrailerUrl = new Label
            {
                Text = "URL трейлера:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblTrailerUrl);

            txtTrailerUrl = new TextBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(controlWidth, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtTrailerUrl);
            yPos += 35;

            var lblDescription = new Label
            {
                Text = "Описание:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblDescription);

            txtDescription = new TextBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(controlWidth, 80),
                Multiline = true,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtDescription);
            yPos += 95;

            pbPreview = new PictureBox
            {
                Location = new Point(controlX, yPos),
                Size = new Size(150, 200),
                BackColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = SystemIcons.Application.ToBitmap()
            };
            this.Controls.Add(pbPreview);
            yPos += 215;

            btnSave = new Button
            {
                Text = "💾 Сохранить",
                Location = new Point(controlX, yPos),
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "✖ Отмена",
                Location = new Point(controlX + 160, yPos),
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 80, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadGenres()
        {
            allGenres = dbManager.GetAllGenres();
            cmbGenre.Items.Clear();
            foreach (var genre in allGenres)
            {
                cmbGenre.Items.Add(genre.Name);
            }
            if (cmbGenre.Items.Count > 0)
                cmbGenre.SelectedIndex = 0;
        }

        private void LoadChannels()
        {
            allChannels = dbManager.GetAllChannels();
            cmbChannel.Items.Clear();
            foreach (var channel in allChannels)
            {
                cmbChannel.Items.Add(channel.Name);
            }
            if (cmbChannel.Items.Count > 0)
                cmbChannel.SelectedIndex = 0;
        }

        private void LoadProgramData(int id)
        {
            var program = dbManager.GetProgramById(id);
            if (program != null)
            {
                txtTitle.Text = program.Title;
                txtOriginalTitle.Text = program.OriginalTitle;
                txtDescription.Text = program.Description;
                cmbType.SelectedItem = program.IsMovie ? "Фильм" : "Передача";

                if (program.ChannelId.HasValue && program.Channel != null)
                {
                    cmbChannel.SelectedItem = program.Channel.Name;
                }

                if (program.Genres != null && program.Genres.Count > 0)
                {
                    selectedGenres = new List<Genre>(program.Genres);
                    UpdateSelectedGenresLabel();
                }

                nudYear.Value = program.Year;
                nudDuration.Value = program.Duration;
                cmbAgeRating.SelectedItem = program.AgeRating ?? "16+";
                txtPosterUrl.Text = program.PosterUrl;
                txtTrailerUrl.Text = program.TrailerUrl;
            }
        }

        private void UpdateSelectedGenresLabel()
        {
            var lbl = this.Controls.OfType<Label>().FirstOrDefault(l => l.Text == "Выбранные жанры:");
            if (lbl != null && selectedGenres.Count > 0)
            {
                lbl.Text = "Выбранные жанры: " + string.Join(", ", selectedGenres.Select(g => g.Name));
            }
            else if (lbl != null)
            {
                lbl.Text = "Выбранные жанры:";
            }
        }

        private void CmbGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ничего не делаем, ждем нажатия кнопки
        }

        private void BtnAddGenre_Click(object sender, EventArgs e)
        {
            if (cmbGenre.SelectedItem != null)
            {
                string genreName = cmbGenre.SelectedItem.ToString();
                var genre = allGenres.FirstOrDefault(g => g.Name == genreName);
                if (genre != null && !selectedGenres.Any(g => g.Id == genre.Id))
                {
                    selectedGenres.Add(genre);
                    UpdateSelectedGenresLabel();
                }
            }
        }

        private void BtnLoadPoster_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPosterUrl.Text))
            {
                try
                {
                    pbPreview.ImageLocation = txtPosterUrl.Text;
                }
                catch
                {
                    MessageBox.Show("Не удалось загрузить изображение", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название программы", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedGenres.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один жанр", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbChannel.SelectedItem == null)
            {
                MessageBox.Show("Выберите канал", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string channelName = cmbChannel.SelectedItem.ToString();
            var channel = allChannels.FirstOrDefault(c => c.Name == channelName);

            var program = new Models.Program
            {
                Id = editId ?? 0,
                Title = txtTitle.Text,
                OriginalTitle = txtOriginalTitle.Text,
                Description = txtDescription.Text,
                Year = (int)nudYear.Value,
                Duration = (int)nudDuration.Value,
                Rating = 0,
                PosterUrl = txtPosterUrl.Text,
                TrailerUrl = txtTrailerUrl.Text,
                AgeRating = cmbAgeRating.SelectedItem?.ToString(),
                IsMovie = cmbType.SelectedItem?.ToString() == "Фильм",
                ChannelId = channel?.Id,
                Genres = selectedGenres
            };

            if (editId.HasValue)
            {
                dbManager.UpdateProgram(program);
                MessageBox.Show("Программа обновлена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dbManager.AddProgram(program);
                MessageBox.Show("Программа добавлена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}