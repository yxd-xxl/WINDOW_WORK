using System;
using System.Data;
using System.Drawing;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using SchoolSystem.Interfaces;

namespace SchoolSystem.Forms
{
    public class StudentMainForm : Form
    {
        private readonly AppServices _s;
        private DataRow student;
        private DataGridView dgvAvailable;
        private DataGridView dgvEnrolled;
        private Button btnEnroll;
        private Button btnDrop;
        private Label lblInfo;
        private Label lblRequired;
        private Label lblElective;
        private Label lblLoading;

        public StudentMainForm(AppServices s, DataRow student)
        {
            _s = s;
            this.student = student;
            InitializeComponent();
            _ = LoadDataAsync();
        }

        private void InitializeComponent()
        {
            this.Text = "学生选课 - " + student["StudentNo"] + " " + student["Name"];
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblInfo = new Label
            {
                Text = $"学号: {student["StudentNo"]}  姓名: {student["Name"]}  班级: {student["ClassName"]}",
                Font = new Font("Microsoft YaHei", 11),
                Location = new Point(15, 15),
                Size = new Size(600, 25)
            };

            lblRequired = new Label
            {
                Text = "必修: 0/5",
                Font = new Font("Microsoft YaHei", 10, FontStyle.Bold),
                ForeColor = Color.Blue,
                Location = new Point(500, 15),
                Size = new Size(100, 25)
            };

            lblElective = new Label
            {
                Text = "选修: 0/2",
                Font = new Font("Microsoft YaHei", 10, FontStyle.Bold),
                ForeColor = Color.Green,
                Location = new Point(610, 15),
                Size = new Size(100, 25)
            };

            var lblAvailableTitle = new Label
            {
                Text = "可选课程",
                Font = new Font("Microsoft YaHei", 10, FontStyle.Bold),
                Location = new Point(15, 50),
                Size = new Size(200, 25)
            };

            dgvAvailable = new DataGridView
            {
                Location = new Point(15, 80),
                Size = new Size(850, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnEnroll = new Button
            {
                Text = "选课",
                Location = new Point(15, 290),
                Size = new Size(100, 35)
            };
            btnEnroll.Click += BtnEnroll_Click;

            var lblEnrolledTitle = new Label
            {
                Text = "已选课程",
                Font = new Font("Microsoft YaHei", 10, FontStyle.Bold),
                Location = new Point(15, 340),
                Size = new Size(200, 25)
            };

            dgvEnrolled = new DataGridView
            {
                Location = new Point(15, 370),
                Size = new Size(850, 170),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnDrop = new Button
            {
                Text = "退课",
                Location = new Point(15, 548),
                Size = new Size(100, 35)
            };
            btnDrop.Click += BtnDrop_Click;

            lblLoading = new Label
            {
                Text = "加载中...",
                Font = new Font("Microsoft YaHei", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(780, 15),
                Size = new Size(100, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Visible = false
            };

            this.Controls.AddRange(new Control[] {
                lblInfo, lblRequired, lblElective, lblAvailableTitle, dgvAvailable, btnEnroll,
                lblEnrolledTitle, dgvEnrolled, btnDrop, lblLoading
            });
        }

        private async Task LoadDataAsync()
        {
            SetButtonsEnabled(false);
            lblLoading.Visible = true;

            try
            {
                int studentId = (int)student["Id"];

                var availableTask = Task.Run(() => _s.CourseInstanceDao.GetAll());
                var enrolledTask = Task.Run(() => _s.EnrollmentDao.GetByStudentId(studentId));
                var requiredTask = Task.Run(() => _s.EnrollmentDao.CountByStudentIdAndType(studentId, "Required"));
                var electiveTask = Task.Run(() => _s.EnrollmentDao.CountByStudentIdAndType(studentId, "Elective"));

                await Task.WhenAll(availableTask, enrolledTask, requiredTask, electiveTask);

                dgvAvailable.DataSource = availableTask.Result;
                dgvEnrolled.DataSource = enrolledTask.Result;
                lblRequired.Text = $"必修: {requiredTask.Result}/5";
                lblElective.Text = $"选修: {electiveTask.Result}/2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载数据失败：" + ex.Message, "错误");
            }
            finally
            {
                lblLoading.Visible = false;
                SetButtonsEnabled(true);
            }
        }

        private void SetButtonsEnabled(bool enabled)
        {
            btnEnroll.Enabled = enabled;
            btnDrop.Enabled = enabled;
        }

        private void BtnEnroll_Click(object sender, EventArgs e)
        {
            if (dgvAvailable.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一门课程", "提示");
                return;
            }

            var row = dgvAvailable.SelectedRows[0].DataBoundItem as DataRowView;
            if (row == null) return;

            int studentId = (int)student["Id"];
            int instanceId = (int)row["Id"];
            string courseType = row["CourseType"].ToString();

            try
            {
                // Check limits
                int totalCount = _s.EnrollmentDao.CountByStudentId(studentId);
                if (totalCount >= 7)
                {
                    MessageBox.Show("已选 7 门课程，不能再选", "提示");
                    return;
                }

                int typeCount = _s.EnrollmentDao.CountByStudentIdAndType(studentId, courseType);
                if (courseType == "Required" && typeCount >= 5)
                {
                    MessageBox.Show("必修课已满 5 门", "提示");
                    return;
                }
                if (courseType == "Elective" && typeCount >= 2)
                {
                    MessageBox.Show("选修课已满 2 门", "提示");
                    return;
                }

                bool ok = _s.EnrollmentDao.Enroll(studentId, instanceId);
                if (ok)
                {
                    SystemSounds.Beep.Play();
                    MessageBox.Show("选课成功", "提示");
                    _ = LoadDataAsync();
                }
                else
                {
                    SystemSounds.Hand.Play();
                    MessageBox.Show("选课失败", "错误");
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("UQ_Student_CourseInstance"))
                    MessageBox.Show("已选过该课程，不能重复选课", "提示");
                else
                    MessageBox.Show("选课失败：" + ex.Message, "错误");
            }
        }

        private void BtnDrop_Click(object sender, EventArgs e)
        {
            if (dgvEnrolled.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一门已选课程", "提示");
                return;
            }

            var row = dgvEnrolled.SelectedRows[0].DataBoundItem as DataRowView;
            if (row == null) return;

            try
            {
                _s.EnrollmentDao.Delete((int)row["Id"]);
                SystemSounds.Beep.Play();
                MessageBox.Show("退课成功", "提示");
                _ = LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("退课失败：" + ex.Message, "错误");
            }
        }
    }
}
