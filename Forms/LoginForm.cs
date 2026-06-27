using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SchoolSystem.Interfaces;

namespace SchoolSystem.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AppServices _s;
        private ComboBox cbRole;
        private TextBox tbUsername;
        private TextBox tbPassword;
        private Button btnLogin;
        private Label lblRole;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblTitle;

        public LoginForm(AppServices s)
        {
            _s = s;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "学生选课系统 - 登录";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTitle = new Label
            {
                Text = "学生选课系统",
                Font = new Font("Microsoft YaHei", 16, FontStyle.Bold),
                Size = new Size(300, 35),
                Location = new Point(60, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblRole = new Label
            {
                Text = "角色:",
                Location = new Point(60, 75),
                Size = new Size(60, 25)
            };

            cbRole = new ComboBox
            {
                Location = new Point(130, 73),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbRole.Items.AddRange(new object[] { "学生", "教师", "管理员" });
            cbRole.SelectedIndex = 0;

            lblUsername = new Label
            {
                Text = cbRole.SelectedIndex == 0 ? "学号:" : (cbRole.SelectedIndex == 1 ? "工号:" : "用户名:"),
                Location = new Point(60, 115),
                Size = new Size(60, 25)
            };

            tbUsername = new TextBox
            {
                Location = new Point(130, 113),
                Size = new Size(200, 25)
            };

            lblPassword = new Label
            {
                Text = "密码:",
                Location = new Point(60, 155),
                Size = new Size(60, 25)
            };

            tbPassword = new TextBox
            {
                Location = new Point(130, 153),
                Size = new Size(200, 25),
                PasswordChar = '*'
            };

            btnLogin = new Button
            {
                Text = "登录",
                Location = new Point(130, 200),
                Size = new Size(200, 35),
                Font = new Font("Microsoft YaHei", 10)
            };
            btnLogin.Click += BtnLogin_Click;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblRole, cbRole, lblUsername, tbUsername, lblPassword, tbPassword, btnLogin
            });

            cbRole.SelectedIndexChanged += CbRole_SelectedIndexChanged;
        }

        private void CbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbRole.SelectedIndex)
            {
                case 0: lblUsername.Text = "学号:"; break;
                case 1: lblUsername.Text = "工号:"; break;
                case 2: lblUsername.Text = "用户名:"; break;
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var username = tbUsername.Text.Trim();
            var password = tbPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("请输入账号和密码", "提示");
                return;
            }

            try
            {
                bool success = false;
                int roleIndex = cbRole.SelectedIndex;

                switch (roleIndex)
                {
                    case 0: // 学生
                        success = _s.StudentDao.Login(username, password);
                        break;
                    case 1: // 教师
                        success = _s.TeacherDao.Login(username, password);
                        break;
                    case 2: // 管理员
                        success = _s.AdminDao.Login(username, password);
                        break;
                }

                if (success)
                {
                    this.Hide();
                    Form mainForm;
                    switch (roleIndex)
                    {
                        case 0:
                            var student = _s.StudentDao.GetByStudentNo(username);
                            mainForm = new StudentMainForm(_s, student);
                            break;
                        case 1:
                            var teacher = _s.TeacherDao.GetByTeacherNo(username);
                            mainForm = new TeacherMainForm(_s, teacher);
                            break;
                        case 2:
                            mainForm = new AdminMainForm(_s);
                            break;
                        default:
                            mainForm = new AdminMainForm(_s);
                            break;
                    }
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("账号或密码错误", "登录失败");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("登录失败：" + ex.Message, "错误");
            }
        }
    }
}
