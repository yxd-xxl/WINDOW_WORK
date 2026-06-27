using System;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolSystem.Forms
{
    public class AdminMainForm : Form
    {
        private readonly AppServices _s;

        public AdminMainForm(AppServices s)
        {
            _s = s;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "管理员面板";
            this.Size = new Size(600, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            var lblTitle = new Label
            {
                Text = "管理员功能",
                Font = new Font("Microsoft YaHei", 16, FontStyle.Bold),
                Location = new Point(180, 30),
                Size = new Size(200, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnClassManage = CreateButton("班级管理", 80);
            var btnStudentManage = CreateButton("学生管理", 140);
            var btnTeacherManage = CreateButton("教师管理", 200);
            var btnCourseManage = CreateButton("课程管理", 260);
            var btnSchedule = CreateButton("排课管理", 320);

            btnClassManage.Click += (s, e) => new ClassManageForm(_s).ShowDialog();
            btnStudentManage.Click += (s, e) => new StudentManageForm(_s).ShowDialog();
            btnTeacherManage.Click += (s, e) => new TeacherManageForm(_s).ShowDialog();
            btnCourseManage.Click += (s, e) => new CourseManageForm(_s).ShowDialog();
            btnSchedule.Click += (s, e) => new ScheduleForm(_s).ShowDialog();

            this.Controls.AddRange(new Control[] { lblTitle, btnClassManage, btnStudentManage, btnTeacherManage, btnCourseManage, btnSchedule });
        }

        private Button CreateButton(string text, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(180, y),
                Size = new Size(200, 45),
                Font = new Font("Microsoft YaHei", 11)
            };
        }
    }
}
