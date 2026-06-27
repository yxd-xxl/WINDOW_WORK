using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SchoolSystem.Interfaces;

namespace SchoolSystem.Forms
{
    public class CourseManageForm : Form
    {
        private readonly AppServices _s;
        private DataGridView dgv;
        private TextBox tbName;
        private ComboBox cbType;
        private Button btnAdd, btnEdit, btnDelete, btnClear;
        private int editingId = -1;

        public CourseManageForm(AppServices s)
        {
            _s = s;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "课程管理";
            this.Size = new Size(650, 480);
            this.StartPosition = FormStartPosition.CenterParent;

            var gb = new GroupBox { Text = "课程信息", Location = new Point(12, 12), Size = new Size(610, 80) };

            var lblName = new Label { Text = "名称:", Location = new Point(15, 25), Size = new Size(50, 25) };
            tbName = new TextBox { Location = new Point(65, 25), Size = new Size(200, 25) };

            var lblType = new Label { Text = "类型:", Location = new Point(280, 25), Size = new Size(50, 25) };
            cbType = new ComboBox
            {
                Location = new Point(330, 25),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbType.Items.AddRange(new object[] { "Required", "Elective" });
            cbType.SelectedIndex = 0;

            btnAdd = new Button { Text = "添加", Location = new Point(65, 50), Size = new Size(80, 30) };
            btnAdd.Click += BtnAdd_Click;
            btnEdit = new Button { Text = "修改", Location = new Point(155, 50), Size = new Size(80, 30) };
            btnEdit.Click += BtnEdit_Click;
            btnDelete = new Button { Text = "删除", Location = new Point(245, 50), Size = new Size(80, 30) };
            btnDelete.Click += BtnDelete_Click;
            btnClear = new Button { Text = "清空", Location = new Point(335, 50), Size = new Size(80, 30) };
            btnClear.Click += (s, e) => { ClearInput(); };

            gb.Controls.AddRange(new Control[] { lblName, tbName, lblType, cbType, btnAdd, btnEdit, btnDelete, btnClear });

            dgv = new DataGridView
            {
                Location = new Point(12, 105),
                Size = new Size(610, 325),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] { gb, dgv });
        }

        private void LoadData()
        {
            try { dgv.DataSource = _s.CourseDao.GetAll(); }
            catch (Exception ex) { MessageBox.Show("加载失败：" + ex.Message, "错误"); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            editingId = (int)row.Cells["Id"].Value;
            tbName.Text = row.Cells["Name"].Value.ToString();
            cbType.Text = row.Cells["Type"].Value.ToString();
        }

        private void ClearInput()
        {
            editingId = -1;
            tbName.Clear();
            cbType.SelectedIndex = 0;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbName.Text)) { MessageBox.Show("请输入课程名称", "提示"); return; }
            try
            {
                _s.CourseDao.Insert(tbName.Text.Trim(), cbType.SelectedItem.ToString());
                MessageBox.Show("添加成功", "提示"); LoadData(); ClearInput();
            }
            catch (Exception ex) { MessageBox.Show("添加失败：" + ex.Message, "错误"); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择课程", "提示"); return; }
            try
            {
                _s.CourseDao.Update(editingId, tbName.Text.Trim(), cbType.SelectedItem.ToString());
                MessageBox.Show("修改成功", "提示"); LoadData(); ClearInput();
            }
            catch (Exception ex) { MessageBox.Show("修改失败：" + ex.Message, "错误"); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择课程", "提示"); return; }
            if (MessageBox.Show("确定删除？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { _s.CourseDao.Delete(editingId); MessageBox.Show("删除成功", "提示"); LoadData(); ClearInput(); }
                catch (Exception ex) { MessageBox.Show("删除失败：" + ex.Message, "错误"); }
            }
        }
    }
}
