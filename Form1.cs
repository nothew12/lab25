using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Lab25
{
    public partial class Form1 : Form
    {
        private DataTable _dtStudents    = new();
        private DataTable _dtDepts       = new();
        private DataTable _dtGrades      = new();
        private int       _currentStudId = -1;

        public Form1()
        {
            InitializeComponent();
          
            Load += (_, _) =>
            {
                
                try { splitMain.SplitterDistance = Math.Max(100, (int)(splitMain.Width * 0.55)); }
                catch {  }
                FormLoad();
            };
        }

        
        private void FormLoad()
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            Database.Init(folder);

            LoadDepartments();
            LoadStudents();
            LoadGrades();
        }

        
        private void LoadDepartments()
        {
            _dtDepts = new DataTable();
            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT id, name FROM departments ORDER BY name";
            using var r = cmd.ExecuteReader();
            for (int i = 0; i < r.FieldCount; i++)
                _dtDepts.Columns.Add(r.GetName(i));
            while (r.Read())
            {
                var row = _dtDepts.NewRow();
                for (int i = 0; i < r.FieldCount; i++)
                    row[i] = r.IsDBNull(i) ? DBNull.Value : r.GetValue(i);
                _dtDepts.Rows.Add(row);
            }

            
            cboDept.DataSource    = new DataTable();   
            var dtCombo = _dtDepts.Copy();
            cboDept.DataSource    = dtCombo;
            cboDept.DisplayMember = "name";
            cboDept.ValueMember   = "id";
        }

        
        private void LoadStudents(string filter = "")
        {
            _dtStudents = new DataTable();
            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
SELECT s.id, s.full_name AS [ПІБ], s.group_name AS [Група],
       s.course AS [Курс], d.name AS [Спеціальність],
       s.email AS [Email], s.phone AS [Телефон], s.dept_id
FROM students s
JOIN departments d ON s.dept_id = d.id
WHERE s.full_name LIKE @f OR s.group_name LIKE @f OR d.name LIKE @f
ORDER BY s.full_name";
            cmd.Parameters.AddWithValue("@f", $"%{filter}%");
            
            using var r = cmd.ExecuteReader();
          
            for (int i = 0; i < r.FieldCount; i++)
                _dtStudents.Columns.Add(r.GetName(i));
            while (r.Read())
            {
                var row = _dtStudents.NewRow();
                for (int i = 0; i < r.FieldCount; i++)
                    row[i] = r.IsDBNull(i) ? DBNull.Value : r.GetValue(i);
                _dtStudents.Rows.Add(row);
            }

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = _dtStudents;

         
            if (dgvStudents.Columns.Contains("id"))      dgvStudents.Columns["id"]!.Visible = false;
            if (dgvStudents.Columns.Contains("dept_id")) dgvStudents.Columns["dept_id"]!.Visible = false;

            lblStudCount.Text = $"Студентів: {_dtStudents.Rows.Count}";
        }

      
        private void LoadGrades(int studentId = -1)
        {
            _dtGrades = new DataTable();
            if (studentId < 0) { dgvGrades.DataSource = null; return; }

            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
SELECT subject AS [Дисципліна], grade AS [Оцінка],
       exam_date AS [Дата іспиту]
FROM grades WHERE student_id = @sid ORDER BY exam_date";
            cmd.Parameters.AddWithValue("@sid", studentId);
            using var r = cmd.ExecuteReader();
            for (int i = 0; i < r.FieldCount; i++)
                _dtGrades.Columns.Add(r.GetName(i));
            while (r.Read())
            {
                var row = _dtGrades.NewRow();
                for (int i = 0; i < r.FieldCount; i++)
                    row[i] = r.IsDBNull(i) ? DBNull.Value : r.GetValue(i);
                _dtGrades.Rows.Add(row);
            }

            dgvGrades.DataSource = _dtGrades;
        }

       
        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) { _currentStudId = -1; return; }
            var row = (DataRowView)dgvStudents.CurrentRow.DataBoundItem;
            _currentStudId = Convert.ToInt32(row["id"]);
            FillEditForm(row);
            LoadGrades(_currentStudId);
        }

        private void FillEditForm(DataRowView row)
        {
            txtName.Text   = row["ПІБ"].ToString();
            txtGroup.Text  = row["Група"].ToString();
            nudCourse.Value= Convert.ToInt32(row["Курс"]);
            txtEmail.Text  = row["Email"].ToString();
            txtPhone.Text  = row["Телефон"].ToString();

            
            int deptId = Convert.ToInt32(row["dept_id"]);
            cboDept.SelectedValue = deptId;
        }

       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            int deptId = GetSelectedDeptId();
            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO students(full_name,group_name,course,dept_id,email,phone)
                                VALUES(@n,@g,@c,@d,@e,@p)";
            cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@g", txtGroup.Text.Trim());
            cmd.Parameters.AddWithValue("@c", (int)nudCourse.Value);
            cmd.Parameters.AddWithValue("@d", deptId);
            cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
            cmd.ExecuteNonQuery();
            LoadStudents(txtSearch.Text);
            ShowStatus("Студента додано.", Color.DarkGreen);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentStudId < 0) { ShowStatus("Оберіть студента для редагування.", Color.OrangeRed); return; }
            if (!ValidateForm()) return;
            int deptId = GetSelectedDeptId();
            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"UPDATE students SET full_name=@n, group_name=@g, course=@c,
                                  dept_id=@d, email=@e, phone=@p WHERE id=@id";
            cmd.Parameters.AddWithValue("@n",  txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@g",  txtGroup.Text.Trim());
            cmd.Parameters.AddWithValue("@c",  (int)nudCourse.Value);
            cmd.Parameters.AddWithValue("@d",  deptId);
            cmd.Parameters.AddWithValue("@e",  txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@p",  txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@id", _currentStudId);
            cmd.ExecuteNonQuery();
            LoadStudents(txtSearch.Text);
            ShowStatus("Дані студента оновлено.", Color.DarkGreen);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentStudId < 0) { ShowStatus("Оберіть студента для видалення.", Color.OrangeRed); return; }
            var r = MessageBox.Show("Видалити обраного студента та всі його оцінки?",
                "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;

            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM students WHERE id=@id";
            cmd.Parameters.AddWithValue("@id", _currentStudId);
            cmd.ExecuteNonQuery();
            _currentStudId = -1;
            ClearForm();
            LoadStudents(txtSearch.Text);
            LoadGrades();
            ShowStatus("Студента видалено.", Color.DarkRed);
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void ClearForm()
        {
            txtName.Clear(); txtGroup.Clear(); txtEmail.Clear(); txtPhone.Clear();
            nudCourse.Value = 1;
            if (cboDept.Items.Count > 0) cboDept.SelectedIndex = 0;
            _currentStudId = -1;
            dgvStudents.ClearSelection();
            dgvGrades.DataSource = null;
        }

      
        private void txtSearch_TextChanged(object sender, EventArgs e)
            => LoadStudents(txtSearch.Text.Trim());

        private void btnSearchClear_Click(object sender, EventArgs e)
        { txtSearch.Clear(); LoadStudents(); }

        
        private void btnReport1_Click(object sender, EventArgs e)
        {
            var dt = new DataTable();
            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
SELECT d.name AS [Спеціальність],
       COUNT(DISTINCT s.id) AS [Кількість студентів],
       COUNT(g.id)          AS [Кількість іспитів],
       ROUND(AVG(CAST(g.grade AS REAL)),1) AS [Середня оцінка],
       MIN(g.grade) AS [Мін.оцінка],
       MAX(g.grade) AS [Макс.оцінка]
FROM departments d
JOIN students s ON s.dept_id = d.id
LEFT JOIN grades g ON g.student_id = s.id
GROUP BY d.id, d.name
ORDER BY [Середня оцінка] DESC";
            using var r = cmd.ExecuteReader();
            for (int i = 0; i < r.FieldCount; i++) dt.Columns.Add(r.GetName(i));
            while (r.Read()) { var row = dt.NewRow(); for (int i = 0; i < r.FieldCount; i++) row[i] = r.IsDBNull(i) ? DBNull.Value : r.GetValue(i); dt.Rows.Add(row); }
            ShowReport("Звіт 1 — Успішність по спеціальностях", dt);
        }

        
        private void btnReport2_Click(object sender, EventArgs e)
        {
            var dt = new DataTable();
            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
SELECT s.full_name AS [ПІБ],
       s.group_name AS [Група],
       d.name AS [Спеціальність],
       COUNT(g.id) AS [Іспитів],
       ROUND(AVG(CAST(g.grade AS REAL)),1) AS [Середня оцінка],
       SUM(CASE WHEN g.grade < 60 THEN 1 ELSE 0 END) AS [Незадовільних]
FROM students s
JOIN departments d ON s.dept_id = d.id
LEFT JOIN grades g ON g.student_id = s.id
GROUP BY s.id, s.full_name, s.group_name, d.name
HAVING AVG(CAST(g.grade AS REAL)) < 70 OR AVG(CAST(g.grade AS REAL)) IS NULL
ORDER BY [Середня оцінка]";
            using var r = cmd.ExecuteReader();
            for (int i = 0; i < r.FieldCount; i++) dt.Columns.Add(r.GetName(i));
            while (r.Read()) { var row = dt.NewRow(); for (int i = 0; i < r.FieldCount; i++) row[i] = r.IsDBNull(i) ? DBNull.Value : r.GetValue(i); dt.Rows.Add(row); }
            ShowReport("Звіт 2 — Студенти з низькою успішністю (< 70)", dt);
        }

       
        private static void ShowReport(string title, DataTable dt)
        {
            var frm = new Form
            {
                Text = title, Size = new Size(900, 480),
                StartPosition = FormStartPosition.CenterParent,
                Font = new Font("Segoe UI", 9f)
            };
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = dt,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = { BackColor = Color.FromArgb(44,62,80),
                    ForeColor = Color.White, Font = new Font("Segoe UI", 9f, FontStyle.Bold) },
                EnableHeadersVisualStyles = false,
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(245,248,250) }
            };
            frm.Controls.Add(dgv);
            frm.ShowDialog();
        }

        
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { ShowStatus("Введіть ПІБ студента.", Color.OrangeRed); txtName.Focus(); return false; }
            if (string.IsNullOrWhiteSpace(txtGroup.Text))
            { ShowStatus("Введіть назву групи.", Color.OrangeRed); txtGroup.Focus(); return false; }
            if (cboDept.SelectedItem == null)
            { ShowStatus("Оберіть спеціальність.", Color.OrangeRed); return false; }
            return true;
        }

        private int GetSelectedDeptId()
            => Convert.ToInt32(cboDept.SelectedValue);

        private void ShowStatus(string msg, Color color)
        {
            lblStatus.Text      = msg;
            lblStatus.ForeColor = color;
        }

        
        private void LoadDeptGrid()
        {
            var dt = new DataTable();
            using var con = Database.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
SELECT d.id, d.name AS [Спеціальність], d.head AS [Завідувач],
       d.capacity AS [Місць],
       COUNT(s.id) AS [Студентів]
FROM departments d
LEFT JOIN students s ON s.dept_id = d.id
GROUP BY d.id ORDER BY d.name";
            using var r = cmd.ExecuteReader();
            for (int i = 0; i < r.FieldCount; i++)
                dt.Columns.Add(r.GetName(i));
            while (r.Read())
            {
                var row = dt.NewRow();
                for (int i = 0; i < r.FieldCount; i++)
                    row[i] = r.IsDBNull(i) ? DBNull.Value : r.GetValue(i);
                dt.Rows.Add(row);
            }
            dgvDepts.DataSource = dt;
            if (dgvDepts.Columns.Contains("id")) dgvDepts.Columns["id"]!.Visible = false;
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabDepts) LoadDeptGrid();
        }
    }
}
