using System;
using System.Drawing;
using System.Windows.Forms;
using MediaGuide_3000.Models;

namespace MediaGuide_3000
{
    public partial class AddChannelForm : Form
    {
        private DatabaseManager dbManager;
        private TextBox txtName;
        private TextBox txtDescription;
        private TextBox txtLogoUrl;
        private ComboBox cmbCountry;
        private ComboBox cmbLanguage;
        private CheckBox chkIsActive;
        private PictureBox pbLogo;
        private Button btnSave;
        private Button btnCancel;
        private Button btnLoadLogo;
        private int? editId;

        public AddChannelForm()
        {
            InitializeComponent();
            this.Icon = new Icon("logo.ico");
            dbManager = new DatabaseManager();
            SetupForm();
            this.Text = "➕ Добавление канала";
        }

        public AddChannelForm(int id) : this()
        {
            editId = id;
            this.Text = "✏️ Редактирование канала";
            LoadChannelData(id);
        }
        private void SetupForm()
        {
            int yPos = 30;
            int labelX = 30;
            int controlX = 150;
            int controlWidth = 350;

            var lblName = new Label
            {
                Text = "Название канала:*",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblName);

            txtName = new TextBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(controlWidth, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtName);
            yPos += 40;

            var lblCountry = new Label
            {
                Text = "Страна:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblCountry);

            cmbCountry = new ComboBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbCountry.Items.AddRange(new[] { "Россия", "США", "Великобритания", "Германия", "Франция", "Другая" });
            cmbCountry.SelectedIndex = 0;
            this.Controls.Add(cmbCountry);
            yPos += 40;

            var lblLanguage = new Label
            {
                Text = "Язык:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblLanguage);

            cmbLanguage = new ComboBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cmbLanguage.Items.AddRange(new[] { "Русский", "Английский", "Немецкий", "Французский", "Другой" });
            cmbLanguage.SelectedIndex = 0;
            this.Controls.Add(cmbLanguage);
            yPos += 40;

            var lblLogoUrl = new Label
            {
                Text = "URL логотипа:",
                ForeColor = Color.White,
                Location = new Point(labelX, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblLogoUrl);

            txtLogoUrl = new TextBox
            {
                Location = new Point(controlX, yPos - 3),
                Size = new Size(250, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtLogoUrl);

            btnLoadLogo = new Button
            {
                Text = "Загрузить",
                Location = new Point(controlX + 260, yPos - 3),
                Size = new Size(80, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLoadLogo.Click += BtnLoadLogo_Click;
            this.Controls.Add(btnLoadLogo);
            yPos += 40;

            pbLogo = new PictureBox
            {
                Location = new Point(controlX, yPos),
                Size = new Size(100, 100),
                BackColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = SystemIcons.Application.ToBitmap()
            };
            this.Controls.Add(pbLogo);
            yPos += 110;

            chkIsActive = new CheckBox
            {
                Text = "Канал активен",
                ForeColor = Color.White,
                Location = new Point(controlX, yPos),
                AutoSize = true,
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(chkIsActive);
            yPos += 30;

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
            yPos += 90;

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
        }

        private void LoadChannelData(int id)
        {
            var channel = dbManager.GetChannelById(id);
            if (channel != null)
            {
                txtName.Text = channel.Name;
                cmbCountry.SelectedItem = channel.Country ?? "Россия";
                cmbLanguage.SelectedItem = channel.Language ?? "Русский";
                txtDescription.Text = channel.Description;
                txtLogoUrl.Text = channel.Logo;
                chkIsActive.Checked = channel.IsActive;
            }
        }

        private void BtnLoadLogo_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtLogoUrl.Text))
            {
                MessageBox.Show("Логотип загружен (заглушка)", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название канала", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var channel = new Channel
            {
                Id = editId ?? 0,
                Name = txtName.Text,
                Description = txtDescription.Text,
                Logo = txtLogoUrl.Text,
                Country = cmbCountry.SelectedItem?.ToString(),
                Language = cmbLanguage.SelectedItem?.ToString(),
                IsActive = chkIsActive.Checked
            };

            if (editId.HasValue)
            {
                dbManager.UpdateChannel(channel);
                MessageBox.Show("Канал обновлен!", "Успех");
            }
            else
            {
                dbManager.AddChannel(channel);
                MessageBox.Show("Канал добавлен!", "Успех");
            }

            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}