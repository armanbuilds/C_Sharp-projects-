namespace DesktopV1.Forms.Passenger
{
    partial class PassengerRouteForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbtTitle = new Label();
            _keyword = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            lblTo = new Label();
            lblFareFrom = new Label();
            _minimum = new NumericUpDown();
            _maximum = new NumericUpDown();
            btnFilterFare = new Button();
            dgvRoutes = new DataGridView();
            btnPrevious = new Button();
            bnNext = new Button();
            RouteId = new DataGridViewTextBoxColumn();
            From = new DataGridViewTextBoxColumn();
            To = new DataGridViewTextBoxColumn();
            Fare = new DataGridViewTextBoxColumn();
            AssignedBuses = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)_minimum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_maximum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
            SuspendLayout();
            // 
            // lbtTitle
            // 
            lbtTitle.AutoSize = true;
            lbtTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbtTitle.Location = new Point(12, 18);
            lbtTitle.Name = "lbtTitle";
            lbtTitle.Size = new Size(348, 38);
            lbtTitle.TabIndex = 0;
            lbtTitle.Text = "Browse Routes and Buses";
            // 
            // _keyword
            // 
            _keyword.Location = new Point(12, 74);
            _keyword.Name = "_keyword";
            _keyword.Size = new Size(256, 31);
            _keyword.TabIndex = 1;
            _keyword.Text = "Route ID, origin, or destination";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(293, 74);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(411, 72);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(112, 34);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(872, 72);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(30, 25);
            lblTo.TabIndex = 4;
            lblTo.Text = "To";
            // 
            // lblFareFrom
            // 
            lblFareFrom.AutoSize = true;
            lblFareFrom.Location = new Point(605, 74);
            lblFareFrom.Name = "lblFareFrom";
            lblFareFrom.Size = new Size(88, 25);
            lblFareFrom.TabIndex = 5;
            lblFareFrom.Text = "Fare from";
            // 
            // _minimum
            // 
            _minimum.Location = new Point(699, 72);
            _minimum.Name = "_minimum";
            _minimum.Size = new Size(144, 31);
            _minimum.TabIndex = 6;
            // 
            // _maximum
            // 
            _maximum.Location = new Point(921, 70);
            _maximum.Name = "_maximum";
            _maximum.Size = new Size(128, 31);
            _maximum.TabIndex = 7;
            // 
            // btnFilterFare
            // 
            btnFilterFare.Location = new Point(1091, 67);
            btnFilterFare.Name = "btnFilterFare";
            btnFilterFare.Size = new Size(112, 34);
            btnFilterFare.TabIndex = 8;
            btnFilterFare.Text = "Filter Fare";
            btnFilterFare.UseVisualStyleBackColor = true;
            // 
            // dgvRoutes
            // 
            dgvRoutes.AllowUserToAddRows = false;
            dgvRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoutes.Columns.AddRange(new DataGridViewColumn[] { RouteId, From, To, Fare, AssignedBuses });
            dgvRoutes.Location = new Point(23, 150);
            dgvRoutes.MultiSelect = false;
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.ReadOnly = true;
            dgvRoutes.RowHeadersWidth = 62;
            dgvRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoutes.Size = new Size(1253, 477);
            dgvRoutes.TabIndex = 9;
            dgvRoutes.Tag = "Route Results";
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(37, 648);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(112, 34);
            btnPrevious.TabIndex = 10;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            // 
            // bnNext
            // 
            bnNext.Location = new Point(217, 648);
            bnNext.Name = "bnNext";
            bnNext.Size = new Size(112, 34);
            bnNext.TabIndex = 11;
            bnNext.Text = "Next";
            bnNext.UseVisualStyleBackColor = true;
            // 
            // RouteId
            // 
            RouteId.HeaderText = "Route Id";
            RouteId.MinimumWidth = 8;
            RouteId.Name = "RouteId";
            RouteId.ReadOnly = true;
            // 
            // From
            // 
            From.HeaderText = "From";
            From.MinimumWidth = 8;
            From.Name = "From";
            From.ReadOnly = true;
            // 
            // To
            // 
            To.HeaderText = "To";
            To.MinimumWidth = 8;
            To.Name = "To";
            To.ReadOnly = true;
            // 
            // Fare
            // 
            Fare.HeaderText = "Fare";
            Fare.MinimumWidth = 8;
            Fare.Name = "Fare";
            Fare.ReadOnly = true;
            // 
            // AssignedBuses
            // 
            AssignedBuses.HeaderText = "Assigned Buses";
            AssignedBuses.MinimumWidth = 8;
            AssignedBuses.Name = "AssignedBuses";
            AssignedBuses.ReadOnly = true;
            // 
            // PassengerRouteForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1380, 718);
            Controls.Add(bnNext);
            Controls.Add(btnPrevious);
            Controls.Add(dgvRoutes);
            Controls.Add(btnFilterFare);
            Controls.Add(_maximum);
            Controls.Add(_minimum);
            Controls.Add(lblFareFrom);
            Controls.Add(lblTo);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(_keyword);
            Controls.Add(lbtTitle);
            Name = "PassengerRouteForm";
            Text = "Browse Routes";
            ((System.ComponentModel.ISupportInitialize)_minimum).EndInit();
            ((System.ComponentModel.ISupportInitialize)_maximum).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbtTitle;
        private TextBox _keyword;
        private Button btnSearch;
        private Button btnShowAll;
        private Label lblTo;
        private Label lblFareFrom;
        private NumericUpDown _minimum;
        private NumericUpDown _maximum;
        private Button btnFilterFare;
        private DataGridView dgvRoutes;
        private Button btnPrevious;
        private Button bnNext;
        private DataGridViewTextBoxColumn RouteId;
        private DataGridViewTextBoxColumn From;
        private DataGridViewTextBoxColumn To;
        private DataGridViewTextBoxColumn Fare;
        private DataGridViewTextBoxColumn AssignedBuses;
    }
}