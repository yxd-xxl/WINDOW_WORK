using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SchoolSystem.Interfaces;

namespace SchoolSystem.Forms
{
    public class ScheduleForm : Form
    {
        private readonly AppServices _s;
        private DataGridView dgv;
        private ComboBox cbCourse, cbTeacher;
        private TextBox tbSemester, tbTimeSlot, tbLocation;
        private Button btnAdd, btnEdit, btnDelete, btnClear;
        private int editingId = -1;

        public ScheduleForm(AppServices s)
        {
            _s = s;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "排课管理";
            this.Size = new Size(880, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            var gb = new GroupBox { Text = "开课信息", Location = new Point(12, 12), Size = new Size(840, 120) };

            var lblCourse = new Label { Text = "课程:", Location = new Point(15, 25), Size = new Size(50, 25) };
            cbCourse = new ComboBox { Location = new Point(65, 25), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblTeacher = new Label { Text = "教师:", Location = new Point(260, 25), Size = new Size(50, 25) };
            cbTeacher = new ComboBox { Location = new Point(310, 25), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblSemester = new Label { Text = "学期:", Location = new Point(480, 25), Size = new Size(50, 25) };
            tbSemester = new TextBox { Location = new Point(530, 25), Size = new Size(130, 25), Text = "2025-2026-2" };

            var lblTime = new Label { Text = "时间:", Location = new Point(15, 65), Size = new Size(50, 25) };
            tbTimeSlot = new TextBox { Location = new Point(65, 65), Size = new Size(180, 25), Text = "周一 1-2节" };

            var lblLocation = new Label { Text = "地点:", Location = new Point(260, 65), Size = new Size(50, 25) };
            tbLocation = new TextBox { Location = new Point(310, 65), Size = new Size(150, 25), Text = "教学楼A201" };

            btnAdd = new Button { Text = "添加", Location = new Point(200, 90), Size = new Size(80, 30) };
            btnAdd.Click += BtnAdd_Click;
            btnEdit = new Button { Text = "修改", Location = new Point(290, 90), Size = new Size(80, 30) };
            btnEdit.Click += BtnEdit_Click;
            btnDelete = new Button { Text = "删除", Location = new Point(380, 90), Size = new Size(80, 30) };
            btnDelete.Click += BtnDelete_Click;
            btnClear = new Button { Text = "清空", Location = new Point(470, 90), Size = new Size(80, 30) };
            btnClear.Click += (s, e) => { ClearInput(); };

            gb.Controls.AddRange(new Control[] { lblCourse, cbCourse, lblTeacher, cbTeacher, lblSemester, tbSemester,
                lblTime, tbTimeSlot, lblLocation, tbLocation, btnAdd, btnEdit, btnDelete, btnClear });

            dgv = new DataGridView
            {
                Location = new Point(12, 145),
                Size = new Size(840, 325),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] { gb, dgv });
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            cbCourse.DataSource = _s.CourseDao.GetAll();
            cbCourse.DisplayMember = "Name";
            cbCourse.ValueMember = "Id";

            cbTeacher.DataSource = _s.TeacherDao.GetAll();
            cbTeacher.DisplayMember = "Name";
            cbTeacher.ValueMember = "Id";
        }

        private void LoadData()
        {
            try { dgv.DataSource = _s.CourseInstanceDao.GetAll(); }
            catch (Exception ex) { MessageBox.Show("加载失败：" + ex.Message, "错误"); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            editingId = (int)row.Cells["Id"].Value;
            var ci = _s.CourseInstanceDao.GetById(editingId);
            if (ci != null)
            {
                cbCourse.SelectedValue = (int)ci["CourseId"];
                cbTeacher.SelectedValue = (int)ci["TeacherId"];
                tbSemester.Text = ci["Semester"].ToString();
                tbTimeSlot.Text = ci["TimeSlot"].ToString();
                tbLocation.Text = ci["Location"].ToString();
            }
        }

        private void ClearInput()
        {
            editingId = -1;
            if (cbCourse.Items.Count > 0) cbCourse.SelectedIndex = 0;
            if (cbTeacher.Items.Count > 0) cbTeacher.SelectedIndex = 0;
            tbSemester.Text = "2025-2026-2";
            tbTimeSlot.Text = "周一 1-2节";
            tbLocation.Text = "教学楼A201";
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(tbSemester.Text) || string.IsNullOrEmpty(tbTimeSlot.Text) || string.IsNullOrEmpty(tbLocation.Text))
            { MessageBox.Show("请填写完整信息", "提示"); return false; }
            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                _s.CourseInstanceDao.Insert((int)cbCourse.SelectedValue, (int)cbTeacher.SelectedValue,
                    tbSemester.Text.Trim(), tbTimeSlot.Text.Trim(), tbLocation.Text.Trim());
                MessageBox.Show("添加成功", "提示"); LoadData(); ClearInput();
            }
            catch (Exception ex) { MessageBox.Show("添加失败：" + ex.Message, "错误"); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择开课", "提示"); return; }
            if (!ValidateInput()) return;
            try
            {
                _s.CourseInstanceDao.Update(editingId, (int)cbCourse.SelectedValue, (int)cbTeacher.SelectedValue,
                    tbSemester.Text.Trim(), tbTimeSlot.Text.Trim(), tbLocation.Text.Trim());
                MessageBox.Show("修改成功", "提示"); LoadData(); ClearInput();
            }
            catch (Exception ex) { MessageBox.Show("修改失败：" + ex.Message, "错误"); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择开课", "提示"); return; }
            if (MessageBox.Show("确定删除？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { _s.CourseInstanceDao.Delete(editingId); MessageBox.Show("删除成功", "提示"); LoadData(); ClearInput(); }
                catch (Exception ex) { MessageBox.Show("删除失败：" + ex.Message, "错误"); }
            }
        }
    }
}
