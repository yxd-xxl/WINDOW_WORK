using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SchoolSystem.Interfaces;

namespace SchoolSystem.Forms
{
    public class StudentManageForm : Form
    {
        private readonly AppServices _s;
        private DataGridView dgv;
        private TextBox tbStudentNo, tbName, tbPassword;
        private ComboBox cbClass;
        private Button btnAdd, btnEdit, btnDelete, btnClear;
        private int editingId = -1;

        public StudentManageForm(AppServices s)
        {
            _s = s;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "学生管理";
            this.Size = new Size(800, 550);
            this.StartPosition = FormStartPosition.CenterParent;

            // Input panel
            var gb = new GroupBox { Text = "学生信息", Location = new Point(12, 12), Size = new Size(760, 120) };

            var lblNo = new Label { Text = "学号:", Location = new Point(15, 25), Size = new Size(50, 25) };
            tbStudentNo = new TextBox { Location = new Point(65, 25), Size = new Size(120, 25) };

            var lblName = new Label { Text = "姓名:", Location = new Point(200, 25), Size = new Size(50, 25) };
            tbName = new TextBox { Location = new Point(250, 25), Size = new Size(120, 25) };

            var lblPwd = new Label { Text = "密码:", Location = new Point(385, 25), Size = new Size(50, 25) };
            tbPassword = new TextBox { Location = new Point(435, 25), Size = new Size(120, 25) };

            var lblClass = new Label { Text = "班级:", Location = new Point(15, 60), Size = new Size(50, 25) };
            cbClass = new ComboBox { Location = new Point(65, 60), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            btnAdd = new Button { Text = "添加", Location = new Point(400, 58), Size = new Size(80, 30) };
            btnAdd.Click += BtnAdd_Click;
            btnEdit = new Button { Text = "修改", Location = new Point(490, 58), Size = new Size(80, 30) };
            btnEdit.Click += BtnEdit_Click;
            btnDelete = new Button { Text = "删除", Location = new Point(580, 58), Size = new Size(80, 30) };
            btnDelete.Click += BtnDelete_Click;
            btnClear = new Button { Text = "清空", Location = new Point(670, 58), Size = new Size(80, 30) };
            btnClear.Click += (s, e) => { ClearInput(); };

            var btnImport = new Button { Text = "批量导入CSV", Location = new Point(15, 88), Size = new Size(110, 25) };
            btnImport.Click += BtnImportCsv_Click;

            gb.Controls.AddRange(new Control[] { lblNo, tbStudentNo, lblName, tbName, lblPwd, tbPassword,
                lblClass, cbClass, btnAdd, btnEdit, btnDelete, btnClear, btnImport });

            dgv = new DataGridView
            {
                Location = new Point(12, 145),
                Size = new Size(760, 355),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] { gb, dgv });
            LoadClasses();
        }

        private void LoadClasses()
        {
            var dt = _s.ClassDao.GetAll();
            cbClass.DataSource = dt;
            cbClass.DisplayMember = "Name";
            cbClass.ValueMember = "Id";
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = _s.StudentDao.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载失败：" + ex.Message, "错误");
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            editingId = (int)row.Cells["Id"].Value;
            tbStudentNo.Text = row.Cells["StudentNo"].Value.ToString();
            tbName.Text = row.Cells["Name"].Value.ToString();
            tbPassword.Text = "";
            // ClassId is hidden in the joined query, need to get it from GetById
            var student = _s.StudentDao.GetById(editingId);
            if (student != null)
            {
                cbClass.SelectedValue = (int)student["ClassId"];
            }
        }

        private void ClearInput()
        {
            editingId = -1;
            tbStudentNo.Clear();
            tbName.Clear();
            tbPassword.Clear();
            if (cbClass.Items.Count > 0) cbClass.SelectedIndex = 0;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbStudentNo.Text) || string.IsNullOrEmpty(tbName.Text) || string.IsNullOrEmpty(tbPassword.Text))
            {
                MessageBox.Show("请填写完整信息", "提示"); return;
            }
            try
            {
                _s.StudentDao.Insert(tbStudentNo.Text.Trim(), tbName.Text.Trim(), tbPassword.Text.Trim(), (int)cbClass.SelectedValue);
                MessageBox.Show("添加成功", "提示");
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("添加失败：" + ex.Message, "错误");
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择学生", "提示"); return; }
            if (string.IsNullOrEmpty(tbPassword.Text))
            {
                MessageBox.Show("请输入密码", "提示"); return;
            }
            try
            {
                _s.StudentDao.Update(editingId, tbStudentNo.Text.Trim(), tbName.Text.Trim(), tbPassword.Text.Trim(), (int)cbClass.SelectedValue);
                MessageBox.Show("修改成功", "提示");
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失败：" + ex.Message, "错误");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (editingId < 0) { MessageBox.Show("请先选择学生", "提示"); return; }
            if (MessageBox.Show("确定删除？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _s.StudentDao.Delete(editingId);
                    MessageBox.Show("删除成功", "提示");
                    LoadData();
                    ClearInput();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("删除失败：" + ex.Message, "错误");
                }
            }
        }

        private void BtnImportCsv_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "选择学生信息CSV文件";
                dlg.Filter = "CSV文件|*.csv|文本文件|*.txt|所有文件|*.*";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var errors = new List<string>();
                var classes = _s.ClassDao.GetAll();
                int success = 0;

                using (var reader = new StreamReader(dlg.FileName, System.Text.Encoding.UTF8))
                {
                    string line;
                    int lineNo = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNo++;
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var parts = line.Split(',');
                        if (parts.Length < 4)
                        {
                            errors.Add($"第{lineNo}行: 列数不足（需要: 学号,姓名,密码,班级名称）");
                            continue;
                        }

                        var studentNo = parts[0].Trim();
                        var name = parts[1].Trim();
                        var password = parts[2].Trim();
                        var className = parts[3].Trim();

                        if (string.IsNullOrEmpty(studentNo) || string.IsNullOrEmpty(name)
                            || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(className))
                        {
                            errors.Add($"第{lineNo}行: 存在空字段");
                            continue;
                        }

                        int classId = -1;
                        foreach (DataRow row in classes.Rows)
                        {
                            if (row["Name"].ToString() == className)
                            {
                                classId = (int)row["Id"];
                                break;
                            }
                        }
                        if (classId < 0)
                        {
                            errors.Add($"第{lineNo}行: 班级'{className}'不存在，跳过");
                            continue;
                        }

                        try
                        {
                            _s.StudentDao.Insert(studentNo, name, password, classId);
                            success++;
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"第{lineNo}行({studentNo}): {ex.Message}");
                        }
                    }
                }

                var msg = $"导入完成：成功 {success} 条";
                if (errors.Count > 0)
                {
                    msg += $"，失败 {errors.Count} 条\n\n错误详情:\n";
                    msg += string.Join("\n", errors);
                }
                MessageBox.Show(msg, "批量导入结果");
                LoadData();
            }
        }
    }
}
