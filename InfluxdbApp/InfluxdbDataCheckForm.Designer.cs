namespace InfluxdbApp
{
    partial class InfluxdbDataCheckForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            textBox5 = new TextBox();
            InfluxdbSource = new BindingSource(components);
            label5 = new Label();
            textBox4 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtInfluxdbHost = new TextBox();
            gbConfig = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            label9 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label7 = new Label();
            label6 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label8 = new Label();
            textBox1 = new TextBox();
            btnSelectFile = new Button();
            cboTimeUnit = new ComboBox();
            panel1 = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            btnStatistics = new Button();
            btnSaveConfig = new Button();
            btnCancel = new Button();
            btnExport = new Button();
            pgBar = new ProgressBar();
            panelResult = new Panel();
            groupBox1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)InfluxdbSource).BeginInit();
            gbConfig.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(tableLayoutPanel1);
            groupBox1.Location = new Point(10, 14);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(998, 85);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Influxdb配置";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanel1.Controls.Add(textBox5, 3, 1);
            tableLayoutPanel1.Controls.Add(label5, 2, 1);
            tableLayoutPanel1.Controls.Add(textBox4, 1, 1);
            tableLayoutPanel1.Controls.Add(label4, 0, 1);
            tableLayoutPanel1.Controls.Add(textBox3, 5, 0);
            tableLayoutPanel1.Controls.Add(label3, 4, 0);
            tableLayoutPanel1.Controls.Add(textBox2, 3, 0);
            tableLayoutPanel1.Controls.Add(label2, 2, 0);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(txtInfluxdbHost, 1, 0);
            tableLayoutPanel1.Location = new Point(14, 26);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(978, 53);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // textBox5
            // 
            textBox5.DataBindings.Add(new Binding("Text", InfluxdbSource, "Password", true));
            textBox5.Dock = DockStyle.Fill;
            textBox5.Location = new Point(386, 29);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(257, 23);
            textBox5.TabIndex = 9;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label5.Location = new Point(326, 28);
            label5.Name = "label5";
            label5.Size = new Size(54, 23);
            label5.TabIndex = 8;
            label5.Text = "密码";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox4
            // 
            textBox4.DataBindings.Add(new Binding("Text", InfluxdbSource, "UserName", true));
            textBox4.Dock = DockStyle.Fill;
            textBox4.Location = new Point(63, 29);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(257, 23);
            textBox4.TabIndex = 7;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label4.Location = new Point(3, 28);
            label4.Name = "label4";
            label4.Size = new Size(54, 23);
            label4.TabIndex = 6;
            label4.Text = "用户名";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox3
            // 
            textBox3.DataBindings.Add(new Binding("Text", InfluxdbSource, "Measurement", true));
            textBox3.Dock = DockStyle.Fill;
            textBox3.Location = new Point(709, 3);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(266, 23);
            textBox3.TabIndex = 5;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label3.Location = new Point(649, 1);
            label3.Name = "label3";
            label3.Size = new Size(54, 23);
            label3.TabIndex = 4;
            label3.Text = "数据表";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox2
            // 
            textBox2.DataBindings.Add(new Binding("Text", InfluxdbSource, "DbName", true));
            textBox2.Dock = DockStyle.Fill;
            textBox2.Location = new Point(386, 3);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(257, 23);
            textBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2.Location = new Point(326, 1);
            label2.Name = "label2";
            label2.Size = new Size(54, 23);
            label2.TabIndex = 2;
            label2.Text = "数据库";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.Location = new Point(3, 1);
            label1.Name = "label1";
            label1.Size = new Size(54, 23);
            label1.TabIndex = 0;
            label1.Text = "地址";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtInfluxdbHost
            // 
            txtInfluxdbHost.DataBindings.Add(new Binding("Text", InfluxdbSource, "Host", true));
            txtInfluxdbHost.Dock = DockStyle.Fill;
            txtInfluxdbHost.Location = new Point(63, 3);
            txtInfluxdbHost.Name = "txtInfluxdbHost";
            txtInfluxdbHost.Size = new Size(257, 23);
            txtInfluxdbHost.TabIndex = 1;
            // 
            // gbConfig
            // 
            gbConfig.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbConfig.Controls.Add(tableLayoutPanel2);
            gbConfig.Location = new Point(9, 104);
            gbConfig.Name = "gbConfig";
            gbConfig.Size = new Size(999, 89);
            gbConfig.TabIndex = 1;
            gbConfig.TabStop = false;
            gbConfig.Text = "测点配置";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 7;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Controls.Add(label9, 4, 0);
            tableLayoutPanel2.Controls.Add(dateTimePicker2, 3, 0);
            tableLayoutPanel2.Controls.Add(label7, 2, 0);
            tableLayoutPanel2.Controls.Add(label6, 0, 0);
            tableLayoutPanel2.Controls.Add(dateTimePicker1, 1, 0);
            tableLayoutPanel2.Controls.Add(label8, 0, 1);
            tableLayoutPanel2.Controls.Add(textBox1, 1, 1);
            tableLayoutPanel2.Controls.Add(btnSelectFile, 4, 1);
            tableLayoutPanel2.Controls.Add(cboTimeUnit, 5, 0);
            tableLayoutPanel2.Location = new Point(12, 20);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(981, 63);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label9.Location = new Point(533, 4);
            label9.Name = "label9";
            label9.Size = new Size(74, 23);
            label9.TabIndex = 9;
            label9.Text = "统计周期";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CustomFormat = "yyyy-MM-dd HH:mm:00";
            dateTimePicker2.DataBindings.Add(new Binding("Value", InfluxdbSource, "EndTime", true));
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Location = new Point(348, 3);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(164, 23);
            dateTimePicker2.TabIndex = 4;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label7.Location = new Point(268, 4);
            label7.Name = "label7";
            label7.Size = new Size(74, 23);
            label7.TabIndex = 3;
            label7.Text = "结束时间";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label6.Location = new Point(3, 4);
            label6.Name = "label6";
            label6.Size = new Size(74, 23);
            label6.TabIndex = 1;
            label6.Text = "开始时间";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:00";
            dateTimePicker1.DataBindings.Add(new Binding("Value", InfluxdbSource, "BeginTime", true));
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(83, 3);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(164, 23);
            dateTimePicker1.TabIndex = 2;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label8.Location = new Point(3, 35);
            label8.Name = "label8";
            label8.Size = new Size(74, 23);
            label8.TabIndex = 5;
            label8.Text = "测点文件";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            tableLayoutPanel2.SetColumnSpan(textBox1, 3);
            textBox1.DataBindings.Add(new Binding("Text", InfluxdbSource, "FilePath", true));
            textBox1.Enabled = false;
            textBox1.Location = new Point(83, 34);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(437, 23);
            textBox1.TabIndex = 8;
            // 
            // btnSelectFile
            // 
            btnSelectFile.Location = new Point(533, 34);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new Size(55, 23);
            btnSelectFile.TabIndex = 7;
            btnSelectFile.Text = "选择";
            btnSelectFile.UseVisualStyleBackColor = true;
            btnSelectFile.Click += btnSelectFile_Click;
            // 
            // cboTimeUnit
            // 
            cboTimeUnit.DataBindings.Add(new Binding("SelectedItem", InfluxdbSource, "TimeUnit", true));
            cboTimeUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTimeUnit.FormattingEnabled = true;
            cboTimeUnit.Location = new Point(613, 3);
            cboTimeUnit.Name = "cboTimeUnit";
            cboTimeUnit.Size = new Size(216, 25);
            cboTimeUnit.TabIndex = 10;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(tableLayoutPanel3);
            panel1.Location = new Point(12, 199);
            panel1.Name = "panel1";
            panel1.Size = new Size(997, 47);
            panel1.TabIndex = 2;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.ColumnCount = 6;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel3.Controls.Add(btnStatistics, 1, 0);
            tableLayoutPanel3.Controls.Add(btnSaveConfig, 2, 0);
            tableLayoutPanel3.Controls.Add(btnCancel, 3, 0);
            tableLayoutPanel3.Controls.Add(btnExport, 4, 0);
            tableLayoutPanel3.Location = new Point(4, 8);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(990, 36);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // btnStatistics
            // 
            btnStatistics.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnStatistics.Location = new Point(129, 3);
            btnStatistics.Margin = new Padding(30, 3, 30, 3);
            btnStatistics.Name = "btnStatistics";
            btnStatistics.Size = new Size(138, 30);
            btnStatistics.TabIndex = 0;
            btnStatistics.Text = "开始统计";
            btnStatistics.UseVisualStyleBackColor = true;
            // 
            // btnSaveConfig
            // 
            btnSaveConfig.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSaveConfig.Location = new Point(327, 3);
            btnSaveConfig.Margin = new Padding(30, 3, 30, 3);
            btnSaveConfig.Name = "btnSaveConfig";
            btnSaveConfig.Size = new Size(138, 30);
            btnSaveConfig.TabIndex = 1;
            btnSaveConfig.Text = "保存配置";
            btnSaveConfig.UseVisualStyleBackColor = true;
            btnSaveConfig.Click += btnSaveConfig_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCancel.Location = new Point(525, 3);
            btnCancel.Margin = new Padding(30, 3, 30, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(138, 30);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "取消统计";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnExport.Location = new Point(723, 3);
            btnExport.Margin = new Padding(30, 3, 30, 3);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(138, 30);
            btnExport.TabIndex = 3;
            btnExport.Text = "导出结果";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // pgBar
            // 
            pgBar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pgBar.Location = new Point(9, 693);
            pgBar.Name = "pgBar";
            pgBar.Size = new Size(1000, 23);
            pgBar.TabIndex = 4;
            // 
            // panelResult
            // 
            panelResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelResult.Location = new Point(10, 263);
            panelResult.Name = "panelResult";
            panelResult.Size = new Size(999, 424);
            panelResult.TabIndex = 5;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 724);
            Controls.Add(panelResult);
            Controls.Add(pgBar);
            Controls.Add(panel1);
            Controls.Add(gbConfig);
            Controls.Add(groupBox1);
            Name = "MainForm";
            Text = "测点统计";
            groupBox1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)InfluxdbSource).EndInit();
            gbConfig.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            panel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label2;
        private Label label1;
        private TextBox txtInfluxdbHost;
        private TextBox textBox5;
        private Label label5;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private BindingSource InfluxdbSource;
        private GroupBox gbConfig;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label6;
        private DateTimePicker dateTimePicker1;
        private Label label8;
        private DateTimePicker dateTimePicker2;
        private Label label7;
        private Button btnSelectFile;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel3;
        private Button btnStatistics;
        private Label label9;
        private TextBox textBox1;
        private ComboBox cboTimeUnit;
        private Button button2;
        private Button btnSaveConfig;
        private ProgressBar pgBar;
        private Panel panelResult;
        private Button btnExport;
    }
}
