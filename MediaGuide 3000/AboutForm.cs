using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace MediaGuide_3000
{
    public partial class AboutForm : Form
    {
        private PictureBox pbLogo;
        private Label lblTitle;
        private Label lblVersion;
        private Label lblDescription;
        private Label lblAuthor;
        private Label lblYear;
        private LinkLabel linkGitHub;
        private Button btnClose;

        public AboutForm()
        {
            InitializeComponent();
            this.Icon = new Icon("logo.ico");
        }

        private void InitializeComponent()
        {
            this.Text = "ℹ️ О программе";
            this.Size = new Size(500, 460);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ✅ СНАЧАЛА СОЗДАЁМ pbLogo
            pbLogo = new PictureBox
            {
                Size = new Size(128, 128),
                Location = new Point((this.ClientSize.Width - 128) / 2, 30),
                BackColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            string logoPath = Path.Combine(Application.StartupPath, "Resources", "logo.jpg");
            if (File.Exists(logoPath))
            {
                try
                {
                    pbLogo.Image = Image.FromFile(logoPath);
                }
                catch
                {
                    pbLogo.Image = SystemIcons.Application.ToBitmap();
                }
            }
            else
            {
                pbLogo.Image = SystemIcons.Application.ToBitmap();
            }

            this.Controls.Add(pbLogo);

            // Название программы
            lblTitle = new Label
            {
                Text = "MediaGuide 3000",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Location = new Point(0, 170),
                Size = new Size(this.ClientSize.Width, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            // Версия
            lblVersion = new Label
            {
                Text = "Версия 1.0.0",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.LightGray,
                Location = new Point(0, 210),
                Size = new Size(this.ClientSize.Width, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblVersion);

            // Описание
            lblDescription = new Label
            {
                Text = "Современный медиагид для телепередач, фильмов и сериалов.\nУдобный поиск, расписание, избранное и статистика просмотров.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                Location = new Point(50, 250),
                Size = new Size(this.ClientSize.Width - 100, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblDescription);

            // Автор
            lblAuthor = new Label
            {
                Text = "Разработано: Жучков Алексей",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightGray,
                Location = new Point(0, 310),
                Size = new Size(this.ClientSize.Width, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblAuthor);

            // Год
            lblYear = new Label
            {
                Text = "© 2026",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightGray,
                Location = new Point(0, 330),
                Size = new Size(this.ClientSize.Width, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblYear);

            // Ссылка на GitHub
            linkGitHub = new LinkLabel
            {
                Text = "Исходный код на GitHub",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(0, 120, 215),
                Location = new Point(0, 360),
                Size = new Size(this.ClientSize.Width, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            linkGitHub.LinkClicked += (s, e) =>
                System.Diagnostics.Process.Start("https://github.com/zhuchkov/mediaguide3000");
            this.Controls.Add(linkGitHub);

            // Кнопка закрытия
            btnClose = new Button
            {
                Text = "✖ Закрыть",
                Location = new Point((this.ClientSize.Width - 120) / 2, 400),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}