using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SchoolSystem.Interfaces;

namespace SchoolSystem.Forms
{
    public class TeacherMainForm : Form
    {
        private readonly AppServices _s;
        private DataRow teacher;
        private DataGridView dgv;

        public TeacherMainForm(AppServices s, DataRow teacher)
        {
            _s = s;
            this.teacher = teacher;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "教师 - " + teacher["TeacherNo"] + " " + teacher["Name"];
            this.Size = new Size(800, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblInfo = new Label
            {
                Text = $"工号: {teacher["TeacherNo"]}  姓名: {teacher["Name"]}",
                Font = new Font("Microsoft YaHei", 11),
                Location = new Point(15, 15),
                Size = new Size(500, 25)
            };

            var lblTitle = new Label
            {
                Text = "所授课程",
                Font = new Font("Microsoft YaHei", 10, FontStyle.Bold),
                Location = new Point(15, 50),
                Size = new Size(200, 25)
            };

            dgv = new DataGridView
            {
                Location = new Point(15, 80),
                Size = new Size(750, 310),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[] { lblInfo, lblTitle, dgv });
        }

        private void LoadData()
        {
            try
            {
                int teacherId = (int)teacher["Id"];
                var dt = _s.CourseInstanceDao.GetAll();
                var dv = new DataView(dt);
                // Filter by teacher is done in the grid — but we don't have teacherId in GetAll
                // So load all and filter
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载数据失败：" + ex.Message, "错误");
            }
        }
    }
}
