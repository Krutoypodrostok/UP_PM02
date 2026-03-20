using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace MediaGuide_3000
{
    public partial class ProgramDetailForm : Form
    {
        private string programTitle;
        private DatabaseManager dbManager;
        private PictureBox pbPoster;
        private Label lblTitle;
        private Label lblOriginalTitle;
        private Label lblYear;
        private Label lblRating;
        private Label lblDuration;
        private Label lblAgeRating;
        private Label lblGenres;
        private TextBox txtDescription;
        private FlowLayoutPanel panelSchedule;
        private Button btnAddToFavorites;
        private Button btnWatchTrailer;
        private Button btnSimilar;
        private Button btnClose;
        private Models.Program currentProgram;

        public ProgramDetailForm(string title)
        {
            programTitle = title;
            this.Icon = new Icon("logo.ico");
            InitializeComponent();
            dbManager = new DatabaseManager();
            LoadProgramData();
            CheckIfFavorite();
        }

        private void InitializeComponent()
        {
            this.Text = "Информация о программе";
            this.Size = new Size(900, 700);
            this.MinimumSize = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var panelScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(30, 30, 30)
            };

            pbPoster = new PictureBox
            {
                Size = new Size(300, 400),
                Location = new Point(30, 30),
                BackColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            panelScroll.Controls.Add(pbPoster);

            int infoX = 360;
            int infoY = 30;
            int labelWidth = 500;
            int labelHeight = 30;

            lblTitle = new Label
            {
                Text = programTitle,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, 50),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblTitle);
            infoY += 60;

            lblOriginalTitle = new Label
            {
                Text = "Оригинальное название:",
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = Color.LightGray,
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, labelHeight),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblOriginalTitle);
            infoY += 40;

            lblYear = new Label
            {
                Text = "📅 Год:",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, labelHeight),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblYear);
            infoY += 35;

            lblRating = new Label
            {
                Text = "⭐ Рейтинг:",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gold,
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, labelHeight),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblRating);
            infoY += 35;

            lblDuration = new Label
            {
                Text = "⏱ Длительность:",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, labelHeight),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblDuration);
            infoY += 35;

            lblAgeRating = new Label
            {
                Text = "🔞 Возрастное ограничение:",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, labelHeight),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblAgeRating);
            infoY += 35;

            lblGenres = new Label
            {
                Text = "🎭 Жанры:",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, labelHeight),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblGenres);
            infoY += 45;

            var lblDescTitle = new Label
            {
                Text = "📝 Описание:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(infoX, infoY),
                Size = new Size(200, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblDescTitle);
            infoY += 35;

            txtDescription = new TextBox
            {
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, 100),
                Multiline = true,
                ReadOnly = true,
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };
            panelScroll.Controls.Add(txtDescription);
            infoY += 120;

            var lblScheduleTitle = new Label
            {
                Text = "📅 Ближайшие показы:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(infoX, infoY),
                Size = new Size(200, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelScroll.Controls.Add(lblScheduleTitle);
            infoY += 35;

            panelSchedule = new FlowLayoutPanel
            {
                Location = new Point(infoX, infoY),
                Size = new Size(labelWidth, 150),
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.TopDown,
                BackColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.FixedSingle
            };
            panelScroll.Controls.Add(panelSchedule);

            var panelButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(10)
            };

            btnAddToFavorites = new Button
            {
                Text = "⭐ Добавить в избранное",
                Location = new Point(10, 15),
                Size = new Size(200, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 215, 0),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAddToFavorites.Click += BtnAddToFavorites_Click;
            panelButtons.Controls.Add(btnAddToFavorites);

            btnWatchTrailer = new Button
            {
                Text = "▶ Смотреть трейлер",
                Location = new Point(220, 15),
                Size = new Size(180, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnWatchTrailer.Click += BtnWatchTrailer_Click;
            panelButtons.Controls.Add(btnWatchTrailer);

            btnSimilar = new Button
            {
                Text = "🎬 Похожие",
                Location = new Point(410, 15),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSimilar.Click += BtnSimilar_Click;
            panelButtons.Controls.Add(btnSimilar);

            btnClose = new Button
            {
                Text = "✖ Закрыть",
                Location = new Point(540, 15),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 80, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();
            panelButtons.Controls.Add(btnClose);

            this.Controls.Add(panelButtons);
            this.Controls.Add(panelScroll);
        }

        private void LoadProgramData()
        {
            var programs = dbManager.GetAllPrograms();
            currentProgram = programs.FirstOrDefault(p => p.Title == programTitle);

            if (currentProgram != null)
            {
                lblTitle.Text = currentProgram.Title;
                lblOriginalTitle.Text = $"Оригинальное название: {currentProgram.OriginalTitle ?? currentProgram.Title}";
                lblYear.Text = $"📅 Год: {currentProgram.Year}";
                lblRating.Text = $"⭐ Рейтинг: {currentProgram.Rating}/10";
                lblDuration.Text = $"⏱ Длительность: {currentProgram.Duration} мин";

                string ageRating = currentProgram.AgeRating ?? "16+";
                lblAgeRating.Text = $"🔞 Возрастное ограничение: {ageRating}";

                string genres = "Не указан";
                if (currentProgram.Genres != null && currentProgram.Genres.Count > 0)
                {
                    genres = string.Join(", ", currentProgram.Genres.Select(g => g.Name));
                }
                lblGenres.Text = $"🎭 Жанры: {genres}";

                txtDescription.Text = currentProgram.Description ?? "Описание отсутствует";

                if (!string.IsNullOrEmpty(currentProgram.PosterUrl))
                {
                    try
                    {
                        pbPoster.ImageLocation = currentProgram.PosterUrl;
                    }
                    catch
                    {
                        pbPoster.Image = SystemIcons.Application.ToBitmap();
                    }
                }
                else
                {
                    pbPoster.Image = SystemIcons.Application.ToBitmap();
                }
            }

            LoadSchedule();
        }

        private void LoadSchedule()
        {
            panelSchedule.Controls.Clear();

            var channels = dbManager.GetAllChannels();
            var random = new Random();

            for (int i = 0; i < Math.Min(5, channels.Count); i++)
            {
                var channel = channels[i];
                var startTime = DateTime.Today.AddHours(19 + i * 2);
                var endTime = startTime.AddHours(2);

                var item = new Panel
                {
                    Size = new Size(panelSchedule.Width - 25, 40),
                    Margin = new Padding(0, 2, 0, 2),
                    BackColor = Color.FromArgb(60, 60, 60)
                };

                var lblChannel = new Label
                {
                    Text = channel.Name,
                    Location = new Point(5, 10),
                    Size = new Size(150, 20),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9)
                };
                item.Controls.Add(lblChannel);

                var lblTime = new Label
                {
                    Text = startTime.ToString("dd.MM.yyyy HH:mm"),
                    Location = new Point(200, 10),
                    Size = new Size(150, 20),
                    ForeColor = Color.FromArgb(0, 120, 215),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                };
                item.Controls.Add(lblTime);

                panelSchedule.Controls.Add(item);
            }

            if (panelSchedule.Controls.Count == 0)
            {
                var lblNoSchedule = new Label
                {
                    Text = "Нет запланированных показов",
                    ForeColor = Color.LightGray,
                    Location = new Point(10, 10),
                    AutoSize = true
                };
                panelSchedule.Controls.Add(lblNoSchedule);
            }
        }

        private void CheckIfFavorite()
        {
            var favorites = dbManager.GetAllFavorites();
            if (currentProgram != null && favorites.Any(f => f.ProgramId == currentProgram.Id))
            {
                btnAddToFavorites.Text = "✓ В избранном";
                btnAddToFavorites.BackColor = Color.FromArgb(0, 150, 0);
                btnAddToFavorites.ForeColor = Color.White;
            }
        }

        private void BtnAddToFavorites_Click(object sender, EventArgs e)
        {
            if (currentProgram == null) return;

            var favorites = dbManager.GetAllFavorites();
            bool isFavorite = favorites.Any(f => f.ProgramId == currentProgram.Id);

            if (!isFavorite)
            {
                dbManager.AddToFavorites(currentProgram.Id);
                btnAddToFavorites.Text = "✓ В избранном";
                btnAddToFavorites.BackColor = Color.FromArgb(0, 150, 0);
                btnAddToFavorites.ForeColor = Color.White;
                MessageBox.Show($"✅ Добавлено в избранное: {currentProgram.Title}", "Избранное",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dbManager.RemoveFromFavorites(currentProgram.Id);
                btnAddToFavorites.Text = "⭐ Добавить в избранное";
                btnAddToFavorites.BackColor = Color.FromArgb(255, 215, 0);
                btnAddToFavorites.ForeColor = Color.Black;
                MessageBox.Show($"❌ Удалено из избранного: {currentProgram.Title}", "Избранное",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnWatchTrailer_Click(object sender, EventArgs e)
        {
            if (currentProgram != null && !string.IsNullOrEmpty(currentProgram.TrailerUrl))
            {
                try
                {
                    System.Diagnostics.Process.Start(currentProgram.TrailerUrl);
                }
                catch
                {
                    MessageBox.Show("Не удалось открыть трейлер", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Трейлер недоступен", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSimilar_Click(object sender, EventArgs e)
        {
            if (currentProgram == null) return;

            var allPrograms = dbManager.GetAllPrograms();
            var similar = allPrograms.Where(p => p.Id != currentProgram.Id &&
                                            p.IsMovie == currentProgram.IsMovie &&
                                            p.Genres != null && currentProgram.Genres != null &&
                                            p.Genres.Intersect(currentProgram.Genres).Any())
                                     .Take(5)
                                     .ToList();

            if (similar.Count > 0)
            {
                string message = "Похожие программы:\n\n";
                foreach (var p in similar)
                {
                    message += $"• {p.Title} ({p.Year}) - {p.Rating}/10\n";
                }
                MessageBox.Show(message, "Похожие программы",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Похожие программы не найдены", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}