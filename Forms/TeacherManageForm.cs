using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SchoolSystem.Interfaces;

namespace SchoolSystem.Forms
{
    public class TeacherManageForm : Form
    {
        private readonly AppServices _s;
        private DataGridView dgv;
        private TextBox tbTeacherNo, tbName, tbPassword;
        private Button btnAdd, btnEdit, btnDelete, btnClear;
        private int editingId = -1;

        public TeacherManageForm(AppServices s)
        {
            _s = s;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "教师管理";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            var gb = new GroupBox { Text = "教师信息", Location = new Point(12, 12), Size = new Size(660, 80) };

            var lblNo = new Label { Text = "工号:", Location = new Point(15, 25), Size = new Size(50, 25) };
            tbTeacherNo = new TextBox { Location = new Point(65, 25), Size = new Size(120, 25) };

            var lblName = new Label { Text = "姓名:", Location = new Point(200, 25), Size = new Size(50, 25) };
            tbName = new TextBox { Location = new Point(250, 25), Size = new Size(120, 25) };

            var lblPwd = new Label { Text = "密码:", Location = new Point(385, 25), Size = new Size(50, 25) };
            tbPassword = new TextBox { Location = new Point(435, 25), Size = new Size(120, 25) };

            btnAdd = new Button { Text = "添加", Location = new Point(280, 48), Size = new Size(80, 30) };
            btnAdd.Click += BtnAdd_Click;
            btnEdit = new Button { Text = "修改", Location = new Point(370, 48), Size = new Size(80, 30) };
            btnEdit.Click += BtnEdit_Click;
            btnDelete = new Button { Text = "删除", Location = new Point(460, 48), Size = new Size(80, 30) };
            btnDelete.Click += BtnDelete_Click;
            btnClear = new Button { Text = "清空", Location = new Point(550, 48), Size = new Size(80, 30) };
            btnClear.Click += (s, e) => { ClearInput(); };

            gb.Controls.AddRange(new Control[] { lblNo, tbTeacherNo, lblName, tbName, lblPwd, tbPassword,
                btnAdd, btnEdit, btnDelete, btnClear });

            dgv = new DataGridView
            {
                Location = new Point(12, 105),
                Size = new Size(660, 345),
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
            try { dgv.DataSource = _s.TeacherDao.GetAll(); }
            catch (Exception ex) { MessageBox.Show("加载失败：" + ex.Message, "错误"); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            editingId = (int)row.Cells["Id"].Value;
            tbTeacherNo.Text = row.Cells["TeacherNo"].Value.ToString();
            tbName.Text = row.Cells["Name"].Value.ToString();
            tbPassword.Text = "";
        }

        private void ClearInput()
        {
            editingId = -1;
            tbTeacherNo.Clear();
            tbName.Clear();
            tbPassword.Clear();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbTeacherNo.Text) || string.IsNullOrEmpty(tbName.Text) || string.IsNullOrEmpty(tbPassword.Text))
            { MessageBox.Show("请填写完整信息", "提示"); return; }
            try
            {
                _s.TeacherDao.Insert(tbTeacherNo.Text.Trim(), tbName.Text.Trim(), tbPassword.Text.Trim());
                MessageBox.Show("添加成功", "提示"); LoadData(); ClearInput();
            }
            catch (Exception ex) { MessageBox.Show("添加失败：" + ex.Message, "错误"); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择教师", "提示"); return; }
            if (string.IsNullOrEmpty(tbPassword.Text)) { MessageBox.Show("请输入密码", "提示"); return; }
            try
            {
                _s.TeacherDao.Update(editingId, tbTeacherNo.Text.Trim(), tbName.Text.Trim(), tbPassword.Text.Trim());
                MessageBox.Show("修改成功", "提示"); LoadData(); ClearInput();
            }
            catch (Exception ex) { MessageBox.Show("修改失败：" + ex.Message, "错误"); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择教师", "提示"); return; }
            if (MessageBox.Show("确定删除？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { _s.TeacherDao.Delete(editingId); MessageBox.Show("删除成功", "提示"); LoadData(); ClearInput(); }
                catch (Exception ex) { MessageBox.Show("删除失败：" + ex.Message, "错误"); }
            }
        }
    }
}
