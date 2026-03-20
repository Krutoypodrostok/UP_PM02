using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MediaGuide_3000
{
    public partial class MainForm : Form
    {
        private DatabaseManager dbManager;
        private Button btnNowOnAir;
        private Button btnPrograms;
        private Button btnSchedule;
        private Button btnSearch;
        private Button btnFavorites;
        private Button btnStatistics;
        private Button btnRandom;
        private Button btnAbout;
        private Panel panelTop;
        private Panel panelNav;
        private Panel panelContent;
        private FlowLayoutPanel panelNowOnAir;
        private FlowLayoutPanel panelPopular;
        private Label lblWelcome;
        private Label lblTime;
        private Timer timer;

        private Dictionary<string, string> imageMap = new Dictionary<string, string>
        {
            { "Титаник", "Титаник.png" },
            { "Аватар", "Аватар.jpg" },
            { "Новости", "Новости.jpg" },
            { "Comedy Club", "Comedy Club.jpg" },
            { "Время", "Время.jpg" },
            { "Игра престолов", "Игра престолов.jpg" },
            { "Что? Где? Когда?", "Что Где Когда.jpg" },
            { "Сериал 'Мент'", "Мент.jpg" },
            { "Уральские пельмени", "Уральские пельмени.jpg" },
            { "Друзья", "Друзья.jpg" },
            { "Холоп", "Холоп.jpg" },
            { "Бригада", "Бригада.jpg" }
        };

        public MainForm()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();
            this.Icon = new Icon("logo.ico");
            LoadNowOnAir();
            LoadPopular();
        }

        private void InitializeComponent()
        {
            this.Text = "MediaGuide 3000";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(45, 45, 45)
            };

            lblWelcome = new Label
            {
                Text = "📺 MediaGuide 3000",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Location = new Point(20, 15),
                AutoSize = true
            };
            panelTop.Controls.Add(lblWelcome);

            lblTime = new Label
            {
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.LightGray,
                Location = new Point(this.Width - 200, 20),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            panelTop.Controls.Add(lblTime);

            timer = new Timer { Interval = 1000 };
            timer.Tick += (s, e) => lblTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timer.Start();

            panelNav = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(10)
            };

            string[] buttonTexts = {
                "📡 Сейчас в эфире",
                "📋 Все передачи",
                "📅 Расписание",
                "🔍 Поиск",
                "⭐ Избранное",
                "📊 Статистика",
                "🎲 Мне повезёт",
                "ℹ️ О программе"
            };

            string[] buttonNames = {
                "btnNowOnAir",
                "btnPrograms",
                "btnSchedule",
                "btnSearch",
                "btnFavorites",
                "btnStatistics",
                "btnRandom",
                "btnAbout"
            };

            int yPos = 20;
            for (int i = 0; i < buttonTexts.Length; i++)
            {
                var btn = new Button
                {
                    Text = buttonTexts[i],
                    Name = buttonNames[i],
                    Size = new Size(200, 45),
                    Location = new Point(10, yPos),
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance = { BorderSize = 0 },
                    BackColor = Color.FromArgb(60, 60, 60),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Cursor = Cursors.Hand
                };

                btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(80, 80, 80);
                btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(60, 60, 60);
                btn.Click += BtnNav_Click;

                panelNav.Controls.Add(btn);
                yPos += 50;
            }

            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(20),
                AutoScroll = true
            };

            var lblNowOnAirTitle = new Label
            {
                Text = "📡 Сейчас в эфире",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };
            panelContent.Controls.Add(lblNowOnAirTitle);

            panelNowOnAir = new FlowLayoutPanel
            {
                Location = new Point(20, 60),
                Size = new Size(panelContent.Width - 60, 300),
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.FromArgb(30, 30, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            panelContent.Controls.Add(panelNowOnAir);

            var lblPopularTitle = new Label
            {
                Text = "🔥 Популярное сегодня",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 380),
                AutoSize = true
            };
            panelContent.Controls.Add(lblPopularTitle);

            panelPopular = new FlowLayoutPanel
            {
                Location = new Point(20, 420),
                Size = new Size(panelContent.Width - 60, 300),
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.FromArgb(30, 30, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            panelContent.Controls.Add(panelPopular);

            this.Controls.Add(panelContent);
            this.Controls.Add(panelNav);
            this.Controls.Add(panelTop);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadNowOnAir()
        {
            panelNowOnAir.Controls.Clear();
            var programs = dbManager.GetAllPrograms();
            var nowOnAir = programs.Take(6).ToList();

            for (int i = 0; i < nowOnAir.Count; i++)
            {
                var p = nowOnAir[i];
                panelNowOnAir.Controls.Add(CreateProgramCard(p.Title, "Первый канал", "21:00", p.Rating.ToString()));
            }
        }

        private void LoadPopular()
        {
            panelPopular.Controls.Clear();
            var programs = dbManager.GetAllPrograms();
            var popular = programs.OrderByDescending(p => p.Rating).Take(6).ToList();

            for (int i = 0; i < popular.Count; i++)
            {
                var p = popular[i];
                panelPopular.Controls.Add(CreateProgramCard(p.Title, "Первый канал", "21:00", p.Rating.ToString()));
            }
        }

        private Panel CreateProgramCard(string title, string channel, string time, string rating = "")
        {
            var card = new Panel
            {
                Size = new Size(180, 280),
                Margin = new Padding(10),
                BackColor = Color.FromArgb(45, 45, 45),
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle
            };

            var poster = new PictureBox
            {
                Size = new Size(160, 160),
                Location = new Point(10, 10),
                BackColor = Color.FromArgb(60, 60, 60),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            poster.Image = GetImageForTitle(title);
            card.Controls.Add(poster);

            var lblTitle = new Label
            {
                Text = title.Length > 20 ? title.Substring(0, 17) + "..." : title,
                Location = new Point(10, 175),
                Size = new Size(160, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblTitle);

            var lblChannel = new Label
            {
                Text = channel,
                Location = new Point(10, 200),
                Size = new Size(160, 20),
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblChannel);

            var lblTime = new Label
            {
                Text = time,
                Location = new Point(10, 220),
                Size = new Size(80, 20),
                ForeColor = Color.FromArgb(0, 120, 215),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lblTime);

            if (!string.IsNullOrEmpty(rating))
            {
                var lblRating = new Label
                {
                    Text = $"⭐ {rating}",
                    Location = new Point(100, 220),
                    Size = new Size(70, 20),
                    ForeColor = Color.Gold,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight
                };
                card.Controls.Add(lblRating);
            }

            var btnFavorite = new Button
            {
                Text = "🤍",
                Location = new Point(140, 245),
                Size = new Size(30, 30),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12),
                Cursor = Cursors.Hand,
                Tag = title
            };

            btnFavorite.MouseEnter += (s, e) => btnFavorite.BackColor = Color.FromArgb(60, 60, 60);
            btnFavorite.MouseLeave += (s, e) => btnFavorite.BackColor = Color.Transparent;
            btnFavorite.Click += BtnFavorite_Click;

            card.Controls.Add(btnFavorite);
            card.Click += (s, e) => OpenProgramDetail(title);

            return card;
        }

        private Image GetImageForTitle(string title)
        {
            if (imageMap.ContainsKey(title))
            {
                string fileName = imageMap[title];
                string imagePath = Path.Combine(Application.StartupPath, "Resources", fileName);

                if (File.Exists(imagePath))
                {
                    try
                    {
                        return Image.FromFile(imagePath);
                    }
                    catch
                    {
                        return GetDefaultIcon(title);
                    }
                }
            }

            string pngPath = Path.Combine(Application.StartupPath, "Resources", title + ".png");
            if (File.Exists(pngPath))
            {
                try
                {
                    return Image.FromFile(pngPath);
                }
                catch
                {
                    return GetDefaultIcon(title);
                }
            }

            string jpgPath = Path.Combine(Application.StartupPath, "Resources", title + ".jpg");
            if (File.Exists(jpgPath))
            {
                try
                {
                    return Image.FromFile(jpgPath);
                }
                catch
                {
                    return GetDefaultIcon(title);
                }
            }

            return GetDefaultIcon(title);
        }

        private Image GetDefaultIcon(string title)
        {
            if (title.Contains("Новости"))
                return SystemIcons.Information.ToBitmap();
            else if (title.Contains("Сериал") || title.Contains("Игра"))
                return SystemIcons.Shield.ToBitmap();
            else if (title.Contains("Comedy") || title.Contains("пельмени"))
                return SystemIcons.WinLogo.ToBitmap();
            else
                return SystemIcons.Application.ToBitmap();
        }

        private void BtnFavorite_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            string title = btn.Tag.ToString();

            var programs = dbManager.GetAllPrograms();
            var program = programs.FirstOrDefault(p => p.Title == title);

            if (program == null)
            {
                MessageBox.Show($"❌ Программа '{title}' не найдена в базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (btn.Text == "🤍")
            {
                btn.Text = "❤️";
                btn.ForeColor = Color.Red;
                dbManager.AddToFavorites(program.Id);
                MessageBox.Show($"✅ Добавлено в избранное: {title}", "Избранное",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                btn.Text = "🤍";
                btn.ForeColor = Color.White;
                dbManager.RemoveFromFavorites(program.Id);
                MessageBox.Show($"❌ Удалено из избранного: {title}", "Избранное",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnNav_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            switch (btn.Name)
            {
                case "btnNowOnAir":
                    LoadNowOnAir();
                    break;
                case "btnPrograms":
                    OpenProgramsForm();
                    break;
                case "btnSchedule":
                    OpenScheduleForm();
                    break;
                case "btnSearch":
                    OpenSearchForm();
                    break;
                case "btnFavorites":
                    OpenFavoritesForm();
                    break;
                case "btnStatistics":
                    OpenStatisticsForm();
                    break;
                case "btnRandom":
                    OpenRandomProgram();
                    break;
                case "btnAbout":
                    OpenAboutForm();
                    break;
            }
        }

        private void OpenProgramsForm()
        {
            var form = new ProgramsForm();
            form.ShowDialog();
        }

        private void OpenScheduleForm()
        {
            var form = new ScheduleForm();
            form.ShowDialog();
        }

        private void OpenSearchForm()
        {
            var form = new SearchForm();
            form.ShowDialog();
        }

        private void OpenFavoritesForm()
        {
            var form = new FavoritesForm();
            form.ShowDialog();
        }

        private void OpenStatisticsForm()
        {
            var form = new StatisticsForm();
            form.ShowDialog();
        }

        private void OpenRandomProgram()
        {
            var programs = dbManager.GetAllPrograms();
            if (programs.Count > 0)
            {
                Random rand = new Random();
                var program = programs[rand.Next(programs.Count)];
                var form = new ProgramDetailForm(program.Title);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Нет доступных программ", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenAboutForm()
        {
            var form = new AboutForm();
            form.ShowDialog();
        }

        private void OpenProgramDetail(string title)
        {
            var form = new ProgramDetailForm(title);
            form.ShowDialog();
        }
    }
}