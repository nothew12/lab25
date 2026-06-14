namespace Lab25
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlHeader    = new System.Windows.Forms.Panel();
            this.lblHeader    = new System.Windows.Forms.Label();

            this.tabControl   = new System.Windows.Forms.TabControl();
            this.tabStudents  = new System.Windows.Forms.TabPage();
            this.tabDepts     = new System.Windows.Forms.TabPage();

            this.splitMain    = new System.Windows.Forms.SplitContainer();

            this.pnlSearch    = new System.Windows.Forms.Panel();
            this.lblSearch    = new System.Windows.Forms.Label();
            this.txtSearch    = new System.Windows.Forms.TextBox();
            this.btnSearchClear = new System.Windows.Forms.Button();
            this.dgvStudents  = new System.Windows.Forms.DataGridView();
            this.lblStudCount = new System.Windows.Forms.Label();

            this.grpEdit      = new System.Windows.Forms.GroupBox();
            this.lblName      = new System.Windows.Forms.Label();
            this.txtName      = new System.Windows.Forms.TextBox();
            this.lblGroup     = new System.Windows.Forms.Label();
            this.txtGroup     = new System.Windows.Forms.TextBox();
            this.lblCourse    = new System.Windows.Forms.Label();
            this.nudCourse    = new System.Windows.Forms.NumericUpDown();
            this.lblDept      = new System.Windows.Forms.Label();
            this.cboDept      = new System.Windows.Forms.ComboBox();
            this.lblEmail     = new System.Windows.Forms.Label();
            this.txtEmail     = new System.Windows.Forms.TextBox();
            this.lblPhone     = new System.Windows.Forms.Label();
            this.txtPhone     = new System.Windows.Forms.TextBox();

            this.pnlButtons   = new System.Windows.Forms.Panel();
            this.btnAdd       = new System.Windows.Forms.Button();
            this.btnUpdate    = new System.Windows.Forms.Button();
            this.btnDelete    = new System.Windows.Forms.Button();
            this.btnClear     = new System.Windows.Forms.Button();

           
            this.pnlReports   = new System.Windows.Forms.Panel();
            this.lblReports   = new System.Windows.Forms.Label();
            this.btnReport1   = new System.Windows.Forms.Button();
            this.btnReport2   = new System.Windows.Forms.Button();

           
            this.grpGrades    = new System.Windows.Forms.GroupBox();
            this.dgvGrades    = new System.Windows.Forms.DataGridView();

            this.dgvDepts     = new System.Windows.Forms.DataGridView();

         
            this.pnlStatus    = new System.Windows.Forms.Panel();
            this.lblStatus    = new System.Windows.Forms.Label();

            
            this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height    = 46;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.pnlHeader.Padding   = new System.Windows.Forms.Padding(14, 0, 0, 0);

            this.lblHeader.Text      = "Деканат  —  Інформаційна система";
            this.lblHeader.Font      = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlHeader.Controls.Add(this.lblHeader);

            this.pnlStatus.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Height    = 26;
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.pnlStatus.Padding   = new System.Windows.Forms.Padding(8, 4, 0, 0);

            this.lblStatus.Text      = "Готово";
            this.lblStatus.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatus.Controls.Add(this.lblStatus);

           
            this.tabControl.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font     = new System.Drawing.Font("Segoe UI", 9f);
            this.tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;

            this.tabStudents.Text    = "  Студенти  ";
            this.tabStudents.Padding = new System.Windows.Forms.Padding(4);
            this.tabStudents.UseVisualStyleBackColor = true;

            this.tabDepts.Text       = "  Спеціальності  ";
            this.tabDepts.Padding    = new System.Windows.Forms.Padding(4);
            this.tabDepts.UseVisualStyleBackColor = true;

            this.tabControl.TabPages.Add(this.tabStudents);
            this.tabControl.TabPages.Add(this.tabDepts);

            
            this.splitMain.Dock          = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Panel1MinSize = 100;
            this.splitMain.Panel2MinSize = 100;
            
            this.pnlSearch.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Height    = 38;
            this.pnlSearch.Padding   = new System.Windows.Forms.Padding(4, 6, 4, 0);

            this.lblSearch.Text      = "🔍";
            this.lblSearch.Font      = new System.Drawing.Font("Segoe UI", 11f);
            this.lblSearch.Location  = new System.Drawing.Point(4, 7);
            this.lblSearch.Size      = new System.Drawing.Size(24, 24);

            this.txtSearch.Location  = new System.Drawing.Point(30, 8);
            this.txtSearch.Size      = new System.Drawing.Size(220, 23);
            this.txtSearch.Font      = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtSearch.PlaceholderText = "Пошук за ПІБ, групою або спеціальністю…";
            this.txtSearch.TextChanged += txtSearch_TextChanged;

            this.btnSearchClear.Text     = "✕";
            this.btnSearchClear.Size     = new System.Drawing.Size(28, 23);
            this.btnSearchClear.Location = new System.Drawing.Point(254, 8);
            this.btnSearchClear.FlatStyle= System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchClear.FlatAppearance.BorderSize = 0;
            this.btnSearchClear.Font     = new System.Drawing.Font("Segoe UI", 9f);
            this.btnSearchClear.Click   += btnSearchClear_Click;

            this.pnlSearch.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.lblSearch, this.txtSearch, this.btnSearchClear });

           
            StyleGrid(this.dgvStudents);
            this.dgvStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.lblStudCount.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.lblStudCount.Height    = 22;
            this.lblStudCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStudCount.Font      = new System.Drawing.Font("Segoe UI", 8f);
            this.lblStudCount.ForeColor = System.Drawing.Color.Gray;
            this.lblStudCount.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);

            this.splitMain.Panel1.Controls.Add(this.dgvStudents);
            this.splitMain.Panel1.Controls.Add(this.lblStudCount);
            this.splitMain.Panel1.Controls.Add(this.pnlSearch);

            
            this.grpEdit.Text    = "Картка студента";
            this.grpEdit.Font    = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.grpEdit.Dock    = System.Windows.Forms.DockStyle.Top;
            this.grpEdit.Height  = 220;
            this.grpEdit.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);

            int lx = 10, tx = 100, tw = 160, rh = 26, ry = 22;

            AddRow(this.grpEdit, this.lblName,   this.txtName,   "ПІБ:",          lx, tx, tw, ry);        ry += rh + 4;
            AddRow(this.grpEdit, this.lblGroup,  this.txtGroup,  "Група:",         lx, tx, tw, ry);        ry += rh + 4;

            this.lblCourse.Text     = "Курс:";
            this.lblCourse.Location = new System.Drawing.Point(lx, ry + 3);
            this.lblCourse.Size     = new System.Drawing.Size(88, 20);
            this.lblCourse.Font     = new System.Drawing.Font("Segoe UI", 9f);

            this.nudCourse.Location = new System.Drawing.Point(tx, ry);
            this.nudCourse.Size     = new System.Drawing.Size(60, 23);
            this.nudCourse.Minimum  = 1; this.nudCourse.Maximum = 6;
            this.nudCourse.Font     = new System.Drawing.Font("Segoe UI", 9.5f);
            this.grpEdit.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.lblCourse, this.nudCourse });
            ry += rh + 4;

            this.lblDept.Text     = "Спеціальність:";
            this.lblDept.Location = new System.Drawing.Point(lx, ry + 3);
            this.lblDept.Size     = new System.Drawing.Size(88, 20);
            this.lblDept.Font     = new System.Drawing.Font("Segoe UI", 9f);

            this.cboDept.Location     = new System.Drawing.Point(tx, ry);
            this.cboDept.Size         = new System.Drawing.Size(tw, 23);
            this.cboDept.DropDownStyle= System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDept.Font         = new System.Drawing.Font("Segoe UI", 9.5f);
            this.grpEdit.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.lblDept, this.cboDept });
            ry += rh + 4;

            AddRow(this.grpEdit, this.lblEmail, this.txtEmail, "Email:",   lx, tx, tw, ry); ry += rh + 4;
            AddRow(this.grpEdit, this.lblPhone, this.txtPhone, "Телефон:", lx, tx, tw, ry);

          
            this.pnlButtons.Dock    = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Height  = 44;
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);

            MakeBtn(this.btnAdd,    "＋ Додати",    System.Drawing.Color.FromArgb(39,174,96));
            MakeBtn(this.btnUpdate, "✎ Змінити",    System.Drawing.Color.FromArgb(41,128,185));
            MakeBtn(this.btnDelete, "✕ Видалити",   System.Drawing.Color.FromArgb(192,57,43));
            MakeBtn(this.btnClear,  "↺ Очистити",   System.Drawing.Color.FromArgb(127,140,141));

            this.btnAdd.Location    = new System.Drawing.Point(10, 6);
            this.btnUpdate.Location = new System.Drawing.Point(85, 6);
            this.btnDelete.Location = new System.Drawing.Point(160, 6);
            this.btnClear.Location  = new System.Drawing.Point(235, 6);

            this.btnAdd.Click    += btnAdd_Click;
            this.btnUpdate.Click += btnUpdate_Click;
            this.btnDelete.Click += btnDelete_Click;
            this.btnClear.Click  += btnClear_Click;

            this.pnlButtons.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.btnAdd, this.btnUpdate, this.btnDelete, this.btnClear });

           
            this.pnlReports.Dock    = System.Windows.Forms.DockStyle.Top;
            this.pnlReports.Height  = 44;
            this.pnlReports.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlReports.BackColor = System.Drawing.Color.FromArgb(245, 245, 247);

            this.lblReports.Text      = "Звіти:";
            this.lblReports.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblReports.Location  = new System.Drawing.Point(10, 12);
            this.lblReports.Size      = new System.Drawing.Size(48, 20);
            this.lblReports.ForeColor = System.Drawing.Color.DimGray;

            MakeBtn(this.btnReport1, "📊 Успішність по спец.", System.Drawing.Color.FromArgb(52,152,219));
            MakeBtn(this.btnReport2, "⚠ Відстаючі студенти",   System.Drawing.Color.FromArgb(230,126,34));
            this.btnReport1.Width    = 170;
            this.btnReport2.Width    = 170;
            this.btnReport1.Location = new System.Drawing.Point(60, 6);
            this.btnReport2.Location = new System.Drawing.Point(236, 6);
            this.btnReport1.Click   += btnReport1_Click;
            this.btnReport2.Click   += btnReport2_Click;

            this.pnlReports.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.lblReports, this.btnReport1, this.btnReport2 });

            
            this.grpGrades.Text     = "Оцінки обраного студента";
            this.grpGrades.Font     = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.grpGrades.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.grpGrades.Padding  = new System.Windows.Forms.Padding(6, 4, 6, 6);

            StyleGrid(this.dgvGrades);
            this.dgvGrades.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.dgvGrades.ReadOnly = true;
            this.grpGrades.Controls.Add(this.dgvGrades);

            this.splitMain.Panel2.Controls.Add(this.grpGrades);
            this.splitMain.Panel2.Controls.Add(this.pnlReports);
            this.splitMain.Panel2.Controls.Add(this.pnlButtons);
            this.splitMain.Panel2.Controls.Add(this.grpEdit);

            this.tabStudents.Controls.Add(this.splitMain);

            StyleGrid(this.dgvDepts);
            this.dgvDepts.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.dgvDepts.ReadOnly = true;
            this.tabDepts.Controls.Add(this.dgvDepts);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.Text        = "Лабораторна робота №25 — Деканат";
            this.Size        = new System.Drawing.Size(1100, 680);
            this.MinimumSize = new System.Drawing.Size(800, 550);
            this.Font        = new System.Drawing.Font("Segoe UI", 9f);
            this.BackColor   = System.Drawing.Color.White;

            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlHeader);
        }

        private static void StyleGrid(System.Windows.Forms.DataGridView dgv)
        {
            dgv.ReadOnly            = false;
            dgv.AllowUserToAddRows  = false;
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BorderStyle         = System.Windows.Forms.BorderStyle.None;
            dgv.CellBorderStyle     = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor           = System.Drawing.Color.FromArgb(220, 220, 220);
            dgv.BackgroundColor     = System.Drawing.Color.White;
            dgv.RowHeadersVisible   = false;
            dgv.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect         = false;
            dgv.Font                = new System.Drawing.Font("Segoe UI", 9f);

            dgv.ColumnHeadersDefaultCellStyle.BackColor  = System.Drawing.Color.FromArgb(44, 62, 80);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = System.Drawing.Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font       = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            dgv.EnableHeadersVisualStyles  = false;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        }

        private static void AddRow(System.Windows.Forms.GroupBox grp,
            System.Windows.Forms.Label lbl, System.Windows.Forms.TextBox txt,
            string labelText, int lx, int tx, int tw, int y)
        {
            lbl.Text      = labelText;
            lbl.Location  = new System.Drawing.Point(lx, y + 3);
            lbl.Size      = new System.Drawing.Size(88, 20);
            lbl.Font      = new System.Drawing.Font("Segoe UI", 9f);

            txt.Location  = new System.Drawing.Point(tx, y);
            txt.Size      = new System.Drawing.Size(tw, 23);
            txt.Font      = new System.Drawing.Font("Segoe UI", 9.5f);

            grp.Controls.Add(lbl);
            grp.Controls.Add(txt);
        }

        private static void MakeBtn(System.Windows.Forms.Button btn, string text,
            System.Drawing.Color bg)
        {
            btn.Text      = text;
            btn.Size      = new System.Drawing.Size(70, 30);
            btn.BackColor = bg;
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            btn.Cursor    = System.Windows.Forms.Cursors.Hand;
        }

        #endregion

       
        private System.Windows.Forms.Panel             pnlHeader, pnlStatus, pnlSearch;
        private System.Windows.Forms.Panel             pnlButtons, pnlReports;
        private System.Windows.Forms.Label             lblHeader, lblStatus, lblSearch, lblStudCount;
        private System.Windows.Forms.Label             lblReports;
        private System.Windows.Forms.TabControl        tabControl;
        private System.Windows.Forms.TabPage           tabStudents, tabDepts;
        private System.Windows.Forms.SplitContainer    splitMain;
        private System.Windows.Forms.DataGridView      dgvStudents, dgvGrades, dgvDepts;
        private System.Windows.Forms.GroupBox          grpEdit, grpGrades;
        private System.Windows.Forms.Label             lblName, lblGroup, lblCourse;
        private System.Windows.Forms.Label             lblDept, lblEmail, lblPhone;
        private System.Windows.Forms.TextBox           txtName, txtGroup, txtEmail, txtPhone;
        private System.Windows.Forms.TextBox           txtSearch;
        private System.Windows.Forms.Button            btnSearchClear;
        private System.Windows.Forms.NumericUpDown     nudCourse;
        private System.Windows.Forms.ComboBox          cboDept;
        private System.Windows.Forms.Button            btnAdd, btnUpdate, btnDelete, btnClear;
        private System.Windows.Forms.Button            btnReport1, btnReport2;
    }
}
