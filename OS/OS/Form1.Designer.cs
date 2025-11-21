namespace OS
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabCPU;
        private System.Windows.Forms.TabPage tabDisk;

        private System.Windows.Forms.GroupBox grpCPUTop;
        private System.Windows.Forms.Label lblNumProcesses;
        private System.Windows.Forms.NumericUpDown nudNumProcesses;
        private System.Windows.Forms.Button btnCreateProcesses;
        private System.Windows.Forms.DataGridView dgvCPU;
        private System.Windows.Forms.ComboBox cmbCPUScheduling;
        private System.Windows.Forms.Label lblAlgorithm;
        private System.Windows.Forms.Label lblQuantum;
        private System.Windows.Forms.NumericUpDown nudQuantum;
        private System.Windows.Forms.Button btnRunCPU;
        private System.Windows.Forms.Panel pnlGantt;
        private System.Windows.Forms.GroupBox grpCPUResults;
        private System.Windows.Forms.Label lblATAT;
        private System.Windows.Forms.TextBox txtATAT;
        private System.Windows.Forms.Label lblAWT;
        private System.Windows.Forms.TextBox txtAWT;
        private System.Windows.Forms.Label lblART;
        private System.Windows.Forms.TextBox txtART;
        private System.Windows.Forms.DataGridView dgvCPUResults;
        private System.Windows.Forms.Label lblGanttChart;

        private System.Windows.Forms.GroupBox grpDiskTop;
        private System.Windows.Forms.DataGridView dgvDisk;
        private System.Windows.Forms.Button btnCreateDisk;
        private System.Windows.Forms.Label lblInitialHead;
        private System.Windows.Forms.NumericUpDown nudInitialHead;
        private System.Windows.Forms.Label lblDiskSize;
        private System.Windows.Forms.NumericUpDown nudDiskSize;
        private System.Windows.Forms.ComboBox cmbDiskAlgo;
        private System.Windows.Forms.Button btnRunDisk;
        private System.Windows.Forms.ListBox lstDiskOrder;
        private System.Windows.Forms.Label lblTotalHead;
        private System.Windows.Forms.TextBox txtTotalHead;
        private System.Windows.Forms.Panel pnlDisk;
        private System.Windows.Forms.Label lblProcessingOrder;
        private System.Windows.Forms.Label lblDiskVisual;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControlMain = new TabControl();
            tabCPU = new TabPage();
            grpCPUResults = new GroupBox();
            dgvCPUResults = new DataGridView();
            lblATAT = new Label();
            txtATAT = new TextBox();
            lblAWT = new Label();
            txtAWT = new TextBox();
            lblART = new Label();
            txtART = new TextBox();
            lblGanttChart = new Label();
            pnlGantt = new Panel();
            btnRunCPU = new Button();
            nudQuantum = new NumericUpDown();
            lblQuantum = new Label();
            cmbCPUScheduling = new ComboBox();
            lblAlgorithm = new Label();
            grpCPUTop = new GroupBox();
            dgvCPU = new DataGridView();
            btnCreateProcesses = new Button();
            nudNumProcesses = new NumericUpDown();
            lblNumProcesses = new Label();
            tabDisk = new TabPage();
            lblDiskVisual = new Label();
            pnlDisk = new Panel();
            txtTotalHead = new TextBox();
            lblTotalHead = new Label();
            lstDiskOrder = new ListBox();
            lblProcessingOrder = new Label();
            btnRunDisk = new Button();
            cmbDiskAlgo = new ComboBox();
            grpDiskTop = new GroupBox();
            nudDiskSize = new NumericUpDown();
            lblDiskSize = new Label();
            nudInitialHead = new NumericUpDown();
            lblInitialHead = new Label();
            dgvDisk = new DataGridView();
            tabControlMain.SuspendLayout();
            tabCPU.SuspendLayout();
            grpCPUResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCPUResults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantum).BeginInit();
            grpCPUTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCPU).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNumProcesses).BeginInit();
            tabDisk.SuspendLayout();
            grpDiskTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiskSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudInitialHead).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisk).BeginInit();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControlMain.Controls.Add(tabCPU);
            tabControlMain.Controls.Add(tabDisk);
            tabControlMain.Font = new Font("Segoe UI", 9F);
            tabControlMain.Location = new Point(17, 20);
            tabControlMain.Margin = new Padding(4, 5, 4, 5);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1890, 1010);
            tabControlMain.TabIndex = 0;
            // 
            // tabCPU
            // 
            tabCPU.BackColor = Color.WhiteSmoke;
            tabCPU.Controls.Add(grpCPUResults);
            tabCPU.Controls.Add(lblGanttChart);
            tabCPU.Controls.Add(pnlGantt);
            tabCPU.Controls.Add(btnRunCPU);
            tabCPU.Controls.Add(nudQuantum);
            tabCPU.Controls.Add(lblQuantum);
            tabCPU.Controls.Add(cmbCPUScheduling);
            tabCPU.Controls.Add(lblAlgorithm);
            tabCPU.Controls.Add(grpCPUTop);
            tabCPU.Location = new Point(4, 34);
            tabCPU.Margin = new Padding(4, 5, 4, 5);
            tabCPU.Name = "tabCPU";
            tabCPU.Padding = new Padding(14, 17, 14, 17);
            tabCPU.Size = new Size(1882, 972);
            tabCPU.TabIndex = 0;
            tabCPU.Text = "CPU Scheduling";
            // 
            // grpCPUResults
            // 
            grpCPUResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpCPUResults.BackColor = Color.White;
            grpCPUResults.Controls.Add(dgvCPUResults);
            grpCPUResults.Controls.Add(lblATAT);
            grpCPUResults.Controls.Add(txtATAT);
            grpCPUResults.Controls.Add(lblAWT);
            grpCPUResults.Controls.Add(txtAWT);
            grpCPUResults.Controls.Add(lblART);
            grpCPUResults.Controls.Add(txtART);
            grpCPUResults.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpCPUResults.Location = new Point(1205, 22);
            grpCPUResults.Margin = new Padding(4, 5, 4, 5);
            grpCPUResults.Name = "grpCPUResults";
            grpCPUResults.Padding = new Padding(4, 5, 4, 5);
            grpCPUResults.Size = new Size(656, 906);
            grpCPUResults.TabIndex = 8;
            grpCPUResults.TabStop = false;
            grpCPUResults.Text = "Results";
            // 
            // dgvCPUResults
            // 
            dgvCPUResults.AllowUserToAddRows = false;
            dgvCPUResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCPUResults.BackgroundColor = Color.White;
            dgvCPUResults.BorderStyle = BorderStyle.Fixed3D;
            dgvCPUResults.ColumnHeadersHeight = 34;
            dgvCPUResults.Font = new Font("Segoe UI", 9F);
            dgvCPUResults.Location = new Point(21, 233);
            dgvCPUResults.Margin = new Padding(4, 5, 4, 5);
            dgvCPUResults.Name = "dgvCPUResults";
            dgvCPUResults.ReadOnly = true;
            dgvCPUResults.RowHeadersVisible = false;
            dgvCPUResults.RowHeadersWidth = 62;
            dgvCPUResults.Size = new Size(614, 651);
            dgvCPUResults.TabIndex = 6;
            // 
            // lblATAT
            // 
            lblATAT.AutoSize = true;
            lblATAT.Font = new Font("Segoe UI", 9F);
            lblATAT.Location = new Point(21, 58);
            lblATAT.Margin = new Padding(4, 0, 4, 0);
            lblATAT.Name = "lblATAT";
            lblATAT.Size = new Size(221, 25);
            lblATAT.TabIndex = 0;
            lblATAT.Text = "Average Turnaround Time:";
            // 
            // txtATAT
            // 
            txtATAT.Font = new Font("Segoe UI", 9F);
            txtATAT.Location = new Point(286, 53);
            txtATAT.Margin = new Padding(4, 5, 4, 5);
            txtATAT.Name = "txtATAT";
            txtATAT.ReadOnly = true;
            txtATAT.Size = new Size(170, 31);
            txtATAT.TabIndex = 1;
            txtATAT.TextAlign = HorizontalAlignment.Center;
            // 
            // lblAWT
            // 
            lblAWT.AutoSize = true;
            lblAWT.Font = new Font("Segoe UI", 9F);
            lblAWT.Location = new Point(21, 117);
            lblAWT.Margin = new Padding(4, 0, 4, 0);
            lblAWT.Name = "lblAWT";
            lblAWT.Size = new Size(189, 25);
            lblAWT.TabIndex = 2;
            lblAWT.Text = "Average Waiting Time:";
            // 
            // txtAWT
            // 
            txtAWT.Font = new Font("Segoe UI", 9F);
            txtAWT.Location = new Point(286, 112);
            txtAWT.Margin = new Padding(4, 5, 4, 5);
            txtAWT.Name = "txtAWT";
            txtAWT.ReadOnly = true;
            txtAWT.Size = new Size(170, 31);
            txtAWT.TabIndex = 3;
            txtAWT.TextAlign = HorizontalAlignment.Center;
            // 
            // lblART
            // 
            lblART.AutoSize = true;
            lblART.Font = new Font("Segoe UI", 9F);
            lblART.Location = new Point(21, 175);
            lblART.Margin = new Padding(4, 0, 4, 0);
            lblART.Name = "lblART";
            lblART.Size = new Size(205, 25);
            lblART.TabIndex = 4;
            lblART.Text = "Average Response Time:";
            // 
            // txtART
            // 
            txtART.Font = new Font("Segoe UI", 9F);
            txtART.Location = new Point(286, 170);
            txtART.Margin = new Padding(4, 5, 4, 5);
            txtART.Name = "txtART";
            txtART.ReadOnly = true;
            txtART.Size = new Size(170, 31);
            txtART.TabIndex = 5;
            txtART.TextAlign = HorizontalAlignment.Center;
            // 
            // lblGanttChart
            // 
            lblGanttChart.AutoSize = true;
            lblGanttChart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGanttChart.Location = new Point(19, 522);
            lblGanttChart.Margin = new Padding(4, 0, 4, 0);
            lblGanttChart.Name = "lblGanttChart";
            lblGanttChart.Size = new Size(123, 28);
            lblGanttChart.TabIndex = 7;
            lblGanttChart.Text = "Gantt Chart";
            // 
            // pnlGantt
            // 
            pnlGantt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGantt.BackColor = Color.White;
            pnlGantt.BorderStyle = BorderStyle.FixedSingle;
            pnlGantt.Location = new Point(19, 565);
            pnlGantt.Margin = new Padding(4, 5, 4, 5);
            pnlGantt.Name = "pnlGantt";
            pnlGantt.Size = new Size(1164, 362);
            pnlGantt.TabIndex = 6;
            pnlGantt.Paint += pnlGantt_Paint;
            // 
            // btnRunCPU
            // 
            btnRunCPU.BackColor = Color.FromArgb(0, 122, 204);
            btnRunCPU.FlatAppearance.BorderSize = 0;
            btnRunCPU.FlatStyle = FlatStyle.Flat;
            btnRunCPU.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRunCPU.ForeColor = Color.White;
            btnRunCPU.Location = new Point(1001, 447);
            btnRunCPU.Margin = new Padding(4, 5, 4, 5);
            btnRunCPU.Name = "btnRunCPU";
            btnRunCPU.Size = new Size(206, 53);
            btnRunCPU.TabIndex = 5;
            btnRunCPU.Text = "Run Scheduling";
            btnRunCPU.UseVisualStyleBackColor = false;
            btnRunCPU.Click += btnRunCPU_Click;
            // 
            // nudQuantum
            // 
            nudQuantum.Font = new Font("Segoe UI", 9F);
            nudQuantum.Location = new Point(893, 453);
            nudQuantum.Margin = new Padding(4, 5, 4, 5);
            nudQuantum.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudQuantum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantum.Name = "nudQuantum";
            nudQuantum.Size = new Size(100, 31);
            nudQuantum.TabIndex = 4;
            nudQuantum.TextAlign = HorizontalAlignment.Center;
            nudQuantum.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudQuantum.Visible = false;
            // 
            // lblQuantum
            // 
            lblQuantum.AutoSize = true;
            lblQuantum.Font = new Font("Segoe UI", 9F);
            lblQuantum.Location = new Point(750, 457);
            lblQuantum.Margin = new Padding(4, 0, 4, 0);
            lblQuantum.Name = "lblQuantum";
            lblQuantum.Size = new Size(134, 25);
            lblQuantum.TabIndex = 3;
            lblQuantum.Text = "Time Quantum:";
            lblQuantum.Visible = false;
            // 
            // cmbCPUScheduling
            // 
            cmbCPUScheduling.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCPUScheduling.Font = new Font("Segoe UI", 9F);
            cmbCPUScheduling.FormattingEnabled = true;
            cmbCPUScheduling.Location = new Point(146, 452);
            cmbCPUScheduling.Margin = new Padding(4, 5, 4, 5);
            cmbCPUScheduling.Name = "cmbCPUScheduling";
            cmbCPUScheduling.Size = new Size(570, 33);
            cmbCPUScheduling.TabIndex = 2;
            cmbCPUScheduling.SelectedIndexChanged += cmbCPUScheduling_SelectedIndexChanged;
            // 
            // lblAlgorithm
            // 
            lblAlgorithm.AutoSize = true;
            lblAlgorithm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAlgorithm.Location = new Point(19, 457);
            lblAlgorithm.Margin = new Padding(4, 0, 4, 0);
            lblAlgorithm.Name = "lblAlgorithm";
            lblAlgorithm.Size = new Size(103, 25);
            lblAlgorithm.TabIndex = 1;
            lblAlgorithm.Text = "Algorithm:";
            // 
            // grpCPUTop
            // 
            grpCPUTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpCPUTop.BackColor = Color.White;
            grpCPUTop.Controls.Add(dgvCPU);
            grpCPUTop.Controls.Add(btnCreateProcesses);
            grpCPUTop.Controls.Add(nudNumProcesses);
            grpCPUTop.Controls.Add(lblNumProcesses);
            grpCPUTop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpCPUTop.Location = new Point(19, 22);
            grpCPUTop.Margin = new Padding(4, 5, 4, 5);
            grpCPUTop.Name = "grpCPUTop";
            grpCPUTop.Padding = new Padding(4, 5, 4, 5);
            grpCPUTop.Size = new Size(1165, 408);
            grpCPUTop.TabIndex = 0;
            grpCPUTop.TabStop = false;
            grpCPUTop.Text = "Process Input";
            // 
            // dgvCPU
            // 
            dgvCPU.AllowUserToResizeRows = false;
            dgvCPU.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCPU.BackgroundColor = Color.White;
            dgvCPU.BorderStyle = BorderStyle.Fixed3D;
            dgvCPU.ColumnHeadersHeight = 34;
            dgvCPU.Font = new Font("Segoe UI", 9F);
            dgvCPU.Location = new Point(21, 117);
            dgvCPU.Margin = new Padding(4, 5, 4, 5);
            dgvCPU.Name = "dgvCPU";
            dgvCPU.RowHeadersVisible = false;
            dgvCPU.RowHeadersWidth = 62;
            dgvCPU.Size = new Size(1122, 270);
            dgvCPU.TabIndex = 3;
            // 
            // btnCreateProcesses
            // 
            btnCreateProcesses.BackColor = Color.FromArgb(46, 125, 50);
            btnCreateProcesses.FlatAppearance.BorderSize = 0;
            btnCreateProcesses.FlatStyle = FlatStyle.Flat;
            btnCreateProcesses.Font = new Font("Segoe UI", 9F);
            btnCreateProcesses.ForeColor = Color.White;
            btnCreateProcesses.Location = new Point(311, 50);
            btnCreateProcesses.Margin = new Padding(4, 5, 4, 5);
            btnCreateProcesses.Name = "btnCreateProcesses";
            btnCreateProcesses.Size = new Size(171, 47);
            btnCreateProcesses.TabIndex = 2;
            btnCreateProcesses.Text = "Create Table";
            btnCreateProcesses.UseVisualStyleBackColor = false;
            btnCreateProcesses.Click += btnCreateProcesses_Click;
            // 
            // nudNumProcesses
            // 
            nudNumProcesses.Font = new Font("Segoe UI", 9F);
            nudNumProcesses.Location = new Point(203, 53);
            nudNumProcesses.Margin = new Padding(4, 5, 4, 5);
            nudNumProcesses.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudNumProcesses.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNumProcesses.Name = "nudNumProcesses";
            nudNumProcesses.Size = new Size(100, 31);
            nudNumProcesses.TabIndex = 1;
            nudNumProcesses.TextAlign = HorizontalAlignment.Center;
            nudNumProcesses.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // lblNumProcesses
            // 
            lblNumProcesses.AutoSize = true;
            lblNumProcesses.Font = new Font("Segoe UI", 9F);
            lblNumProcesses.Location = new Point(21, 57);
            lblNumProcesses.Margin = new Padding(4, 0, 4, 0);
            lblNumProcesses.Name = "lblNumProcesses";
            lblNumProcesses.Size = new Size(126, 25);
            lblNumProcesses.TabIndex = 0;
            lblNumProcesses.Text = "No. Processes:";
            // 
            // tabDisk
            // 
            tabDisk.BackColor = Color.WhiteSmoke;
            tabDisk.Controls.Add(lblDiskVisual);
            tabDisk.Controls.Add(pnlDisk);
            tabDisk.Controls.Add(txtTotalHead);
            tabDisk.Controls.Add(lblTotalHead);
            tabDisk.Controls.Add(lstDiskOrder);
            tabDisk.Controls.Add(lblProcessingOrder);
            tabDisk.Controls.Add(btnRunDisk);
            tabDisk.Controls.Add(cmbDiskAlgo);
            tabDisk.Controls.Add(grpDiskTop);
            tabDisk.Location = new Point(4, 34);
            tabDisk.Margin = new Padding(4, 5, 4, 5);
            tabDisk.Name = "tabDisk";
            tabDisk.Padding = new Padding(14, 17, 14, 17);
            tabDisk.Size = new Size(1882, 972);
            tabDisk.TabIndex = 1;
            tabDisk.Text = "Disk Scheduling";
            // 
            // lblDiskVisual
            // 
            lblDiskVisual.AutoSize = true;
            lblDiskVisual.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDiskVisual.Location = new Point(19, 633);
            lblDiskVisual.Margin = new Padding(4, 0, 4, 0);
            lblDiskVisual.Name = "lblDiskVisual";
            lblDiskVisual.Size = new Size(279, 28);
            lblDiskVisual.TabIndex = 8;
            lblDiskVisual.Text = "Disk Head Movement Graph";
            // 
            // pnlDisk
            // 
            pnlDisk.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDisk.BackColor = Color.White;
            pnlDisk.BorderStyle = BorderStyle.FixedSingle;
            pnlDisk.Location = new Point(19, 677);
            pnlDisk.Margin = new Padding(4, 5, 4, 5);
            pnlDisk.Name = "pnlDisk";
            pnlDisk.Size = new Size(1841, 250);
            pnlDisk.TabIndex = 7;
            pnlDisk.Paint += pnlDisk_Paint;
            // 
            // txtTotalHead
            // 
            txtTotalHead.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtTotalHead.Location = new Point(296, 560);
            txtTotalHead.Margin = new Padding(4, 5, 4, 5);
            txtTotalHead.Name = "txtTotalHead";
            txtTotalHead.ReadOnly = true;
            txtTotalHead.Size = new Size(170, 37);
            txtTotalHead.TabIndex = 6;
            txtTotalHead.TextAlign = HorizontalAlignment.Center;
            // 
            // lblTotalHead
            // 
            lblTotalHead.AutoSize = true;
            lblTotalHead.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalHead.Location = new Point(19, 565);
            lblTotalHead.Margin = new Padding(4, 0, 4, 0);
            lblTotalHead.Name = "lblTotalHead";
            lblTotalHead.Size = new Size(227, 28);
            lblTotalHead.TabIndex = 5;
            lblTotalHead.Text = "Total Head Movement:";
            // 
            // lstDiskOrder
            // 
            lstDiskOrder.Font = new Font("Consolas", 9F);
            lstDiskOrder.FormattingEnabled = true;
            lstDiskOrder.ItemHeight = 22;
            lstDiskOrder.Location = new Point(514, 420);
            lstDiskOrder.Margin = new Padding(4, 5, 4, 5);
            lstDiskOrder.Name = "lstDiskOrder";
            lstDiskOrder.Size = new Size(498, 224);
            lstDiskOrder.TabIndex = 4;
            // 
            // lblProcessingOrder
            // 
            lblProcessingOrder.AutoSize = true;
            lblProcessingOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProcessingOrder.Location = new Point(514, 377);
            lblProcessingOrder.Margin = new Padding(4, 0, 4, 0);
            lblProcessingOrder.Name = "lblProcessingOrder";
            lblProcessingOrder.Size = new Size(204, 25);
            lblProcessingOrder.TabIndex = 3;
            lblProcessingOrder.Text = "Movement Calculation";
            // 
            // btnRunDisk
            // 
            btnRunDisk.BackColor = Color.FromArgb(0, 122, 204);
            btnRunDisk.FlatAppearance.BorderSize = 0;
            btnRunDisk.FlatStyle = FlatStyle.Flat;
            btnRunDisk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRunDisk.ForeColor = Color.White;
            btnRunDisk.Location = new Point(19, 457);
            btnRunDisk.Margin = new Padding(4, 5, 4, 5);
            btnRunDisk.Name = "btnRunDisk";
            btnRunDisk.Size = new Size(206, 53);
            btnRunDisk.TabIndex = 2;
            btnRunDisk.Text = "Run Scheduling";
            btnRunDisk.UseVisualStyleBackColor = false;
            btnRunDisk.Click += btnRunDisk_Click;
            // 
            // cmbDiskAlgo
            // 
            cmbDiskAlgo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiskAlgo.Font = new Font("Segoe UI", 9F);
            cmbDiskAlgo.FormattingEnabled = true;
            cmbDiskAlgo.Location = new Point(19, 377);
            cmbDiskAlgo.Margin = new Padding(4, 5, 4, 5);
            cmbDiskAlgo.Name = "cmbDiskAlgo";
            cmbDiskAlgo.Size = new Size(465, 33);
            cmbDiskAlgo.TabIndex = 1;
            // 
            // grpDiskTop
            // 
            grpDiskTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDiskTop.BackColor = Color.White;
            grpDiskTop.Controls.Add(nudDiskSize);
            grpDiskTop.Controls.Add(lblDiskSize);
            grpDiskTop.Controls.Add(nudInitialHead);
            grpDiskTop.Controls.Add(lblInitialHead);
            grpDiskTop.Controls.Add(dgvDisk);
            grpDiskTop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDiskTop.Location = new Point(19, 22);
            grpDiskTop.Margin = new Padding(4, 5, 4, 5);
            grpDiskTop.Name = "grpDiskTop";
            grpDiskTop.Padding = new Padding(4, 5, 4, 5);
            grpDiskTop.Size = new Size(1842, 333);
            grpDiskTop.TabIndex = 0;
            grpDiskTop.TabStop = false;
            grpDiskTop.Text = "Request Queue";
            // 
            // nudDiskSize
            // 
            nudDiskSize.Font = new Font("Segoe UI", 9F);
            nudDiskSize.Location = new Point(781, 112);
            nudDiskSize.Margin = new Padding(4, 5, 4, 5);
            nudDiskSize.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudDiskSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDiskSize.Name = "nudDiskSize";
            nudDiskSize.Size = new Size(129, 31);
            nudDiskSize.TabIndex = 7;
            nudDiskSize.TextAlign = HorizontalAlignment.Center;
            nudDiskSize.Value = new decimal(new int[] { 199, 0, 0, 0 });
            // 
            // lblDiskSize
            // 
            lblDiskSize.AutoSize = true;
            lblDiskSize.Font = new Font("Segoe UI", 9F);
            lblDiskSize.Location = new Point(657, 115);
            lblDiskSize.Margin = new Padding(4, 0, 4, 0);
            lblDiskSize.Name = "lblDiskSize";
            lblDiskSize.Size = new Size(86, 25);
            lblDiskSize.TabIndex = 6;
            lblDiskSize.Text = "Disk Size:";
            // 
            // nudInitialHead
            // 
            nudInitialHead.Font = new Font("Segoe UI", 9F);
            nudInitialHead.Location = new Point(781, 52);
            nudInitialHead.Margin = new Padding(4, 5, 4, 5);
            nudInitialHead.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudInitialHead.Name = "nudInitialHead";
            nudInitialHead.Size = new Size(129, 31);
            nudInitialHead.TabIndex = 5;
            nudInitialHead.TextAlign = HorizontalAlignment.Center;
            nudInitialHead.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblInitialHead
            // 
            lblInitialHead.AutoSize = true;
            lblInitialHead.Font = new Font("Segoe UI", 9F);
            lblInitialHead.Location = new Point(571, 55);
            lblInitialHead.Margin = new Padding(4, 0, 4, 0);
            lblInitialHead.Name = "lblInitialHead";
            lblInitialHead.Size = new Size(173, 25);
            lblInitialHead.TabIndex = 4;
            lblInitialHead.Text = "Initial Head Position:";
            // 
            // dgvDisk
            // 
            dgvDisk.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvDisk.BackgroundColor = Color.White;
            dgvDisk.BorderStyle = BorderStyle.Fixed3D;
            dgvDisk.ColumnHeadersHeight = 34;
            dgvDisk.Font = new Font("Segoe UI", 9F);
            dgvDisk.Location = new Point(21, 52);
            dgvDisk.Margin = new Padding(4, 5, 4, 5);
            dgvDisk.Name = "dgvDisk";
            dgvDisk.RowHeadersVisible = false;
            dgvDisk.RowHeadersWidth = 62;
            dgvDisk.Size = new Size(286, 262);
            dgvDisk.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1924, 1050);
            Controls.Add(tabControlMain);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1562, 1046);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CPU & Disk Scheduling Simulator";
            tabControlMain.ResumeLayout(false);
            tabCPU.ResumeLayout(false);
            tabCPU.PerformLayout();
            grpCPUResults.ResumeLayout(false);
            grpCPUResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCPUResults).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantum).EndInit();
            grpCPUTop.ResumeLayout(false);
            grpCPUTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCPU).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNumProcesses).EndInit();
            tabDisk.ResumeLayout(false);
            tabDisk.PerformLayout();
            grpDiskTop.ResumeLayout(false);
            grpDiskTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiskSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudInitialHead).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDisk).EndInit();
            ResumeLayout(false);
        }
    }
}