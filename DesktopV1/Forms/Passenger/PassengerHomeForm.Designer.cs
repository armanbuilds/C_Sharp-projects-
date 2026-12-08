namespace DesktopV1.Forms.Passenger
{
    partial class PassengerHomeForm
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
            btnRefreshBuses = new Button();
            lblTitle = new Label();
            lblAvailableBuses = new Label();
            dgvAvailableBuses = new DataGridView();
            lblPassengerDetails = new Label();
            lblPassengerId = new Label();
            lblPassengerName = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            lblAge = new Label();
            numAge = new NumericUpDown();
            lblTicketCount = new Label();
            numericUpDown1 = new NumericUpDown();
            lblSelectedBus = new Label();
            btnBooktickets = new Button();
            btnViewMyBookings = new Button();
            btnBrowseRoutes = new Button();
            lblCancelBooking = new Label();
            lblBookingId = new Label();
            txtBookingId = new TextBox();
            btnCancelBooking = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableBuses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // btnRefreshBuses
            // 
            btnRefreshBuses.Location = new Point(434, 610);
            btnRefreshBuses.Name = "btnRefreshBuses";
            btnRefreshBuses.Size = new Size(112, 34);
            btnRefreshBuses.TabIndex = 0;
            btnRefreshBuses.Text = "Refresh";
            btnRefreshBuses.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(294, 45);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Browse and Book";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblAvailableBuses
            // 
            lblAvailableBuses.AutoSize = true;
            lblAvailableBuses.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableBuses.Location = new Point(12, 79);
            lblAvailableBuses.Name = "lblAvailableBuses";
            lblAvailableBuses.Size = new Size(241, 45);
            lblAvailableBuses.TabIndex = 2;
            lblAvailableBuses.Text = "Available Buses";
            // 
            // dgvAvailableBuses
            // 
            dgvAvailableBuses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailableBuses.Location = new Point(21, 142);
            dgvAvailableBuses.Name = "dgvAvailableBuses";
            dgvAvailableBuses.RowHeadersWidth = 62;
            dgvAvailableBuses.Size = new Size(525, 437);
            dgvAvailableBuses.TabIndex = 3;
            // 
            // lblPassengerDetails
            // 
            lblPassengerDetails.AutoSize = true;
            lblPassengerDetails.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassengerDetails.Location = new Point(793, 20);
            lblPassengerDetails.Name = "lblPassengerDetails";
            lblPassengerDetails.Size = new Size(275, 45);
            lblPassengerDetails.TabIndex = 4;
            lblPassengerDetails.Text = "Passenger Details";
            // 
            // lblPassengerId
            // 
            lblPassengerId.AutoSize = true;
            lblPassengerId.Location = new Point(657, 99);
            lblPassengerId.Name = "lblPassengerId";
            lblPassengerId.Size = new Size(114, 25);
            lblPassengerId.TabIndex = 5;
            lblPassengerId.Text = "Passenger ID";
            // 
            // lblPassengerName
            // 
            lblPassengerName.AutoSize = true;
            lblPassengerName.Location = new Point(657, 161);
            lblPassengerName.Name = "lblPassengerName";
            lblPassengerName.Size = new Size(248, 25);
            lblPassengerName.TabIndex = 6;
            lblPassengerName.Text = "Name( New Passengers Only) ";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(657, 127);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(371, 31);
            textBox2.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(657, 189);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(371, 31);
            textBox1.TabIndex = 9;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(657, 236);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(228, 25);
            lblAge.TabIndex = 10;
            lblAge.Text = "Age (New Passengers Only)";
            // 
            // numAge
            // 
            numAge.Location = new Point(657, 264);
            numAge.Name = "numAge";
            numAge.Size = new Size(371, 31);
            numAge.TabIndex = 11;
            // 
            // lblTicketCount
            // 
            lblTicketCount.AutoSize = true;
            lblTicketCount.Location = new Point(657, 314);
            lblTicketCount.Name = "lblTicketCount";
            lblTicketCount.Size = new Size(157, 25);
            lblTicketCount.TabIndex = 12;
            lblTicketCount.Text = "Number of Tickets";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(657, 356);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(371, 31);
            numericUpDown1.TabIndex = 13;
            // 
            // lblSelectedBus
            // 
            lblSelectedBus.AutoSize = true;
            lblSelectedBus.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedBus.Location = new Point(657, 398);
            lblSelectedBus.Name = "lblSelectedBus";
            lblSelectedBus.Size = new Size(180, 30);
            lblSelectedBus.TabIndex = 14;
            lblSelectedBus.Text = "No Bus Selected";
            // 
            // btnBooktickets
            // 
            btnBooktickets.Location = new Point(657, 435);
            btnBooktickets.Name = "btnBooktickets";
            btnBooktickets.Size = new Size(170, 40);
            btnBooktickets.TabIndex = 15;
            btnBooktickets.Text = "Book Tickets";
            btnBooktickets.UseVisualStyleBackColor = true;
            // 
            // btnViewMyBookings
            // 
            btnViewMyBookings.Location = new Point(857, 435);
            btnViewMyBookings.Name = "btnViewMyBookings";
            btnViewMyBookings.Size = new Size(180, 40);
            btnViewMyBookings.TabIndex = 16;
            btnViewMyBookings.Text = "View Bookings";
            btnViewMyBookings.UseVisualStyleBackColor = true;
            // 
            // btnBrowseRoutes
            // 
            btnBrowseRoutes.Location = new Point(866, 481);
            btnBrowseRoutes.Name = "btnBrowseRoutes";
            btnBrowseRoutes.Size = new Size(171, 38);
            btnBrowseRoutes.TabIndex = 17;
            btnBrowseRoutes.Text = "Browse/Search Routes";
            btnBrowseRoutes.UseVisualStyleBackColor = true;
            // 
            // lblCancelBooking
            // 
            lblCancelBooking.AutoSize = true;
            lblCancelBooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCancelBooking.Location = new Point(605, 527);
            lblCancelBooking.Name = "lblCancelBooking";
            lblCancelBooking.Size = new Size(175, 28);
            lblCancelBooking.TabIndex = 18;
            lblCancelBooking.Text = "Cancel a Booking";
            // 
            // lblBookingId
            // 
            lblBookingId.AutoSize = true;
            lblBookingId.Location = new Point(605, 571);
            lblBookingId.Name = "lblBookingId";
            lblBookingId.Size = new Size(99, 25);
            lblBookingId.TabIndex = 19;
            lblBookingId.Text = "Booking Id";
            // 
            // txtBookingId
            // 
            txtBookingId.Location = new Point(605, 610);
            txtBookingId.Name = "txtBookingId";
            txtBookingId.Size = new Size(284, 31);
            txtBookingId.TabIndex = 20;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelBooking.Location = new Point(985, 609);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(171, 35);
            btnCancelBooking.TabIndex = 21;
            btnCancelBooking.Text = "Cancel Booking";
            btnCancelBooking.UseVisualStyleBackColor = true;
            // 
            // PassengerHomeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1313, 690);
            Controls.Add(btnCancelBooking);
            Controls.Add(txtBookingId);
            Controls.Add(lblBookingId);
            Controls.Add(lblCancelBooking);
            Controls.Add(btnBrowseRoutes);
            Controls.Add(btnViewMyBookings);
            Controls.Add(btnBooktickets);
            Controls.Add(lblSelectedBus);
            Controls.Add(numericUpDown1);
            Controls.Add(lblTicketCount);
            Controls.Add(numAge);
            Controls.Add(lblAge);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(lblPassengerName);
            Controls.Add(lblPassengerId);
            Controls.Add(lblPassengerDetails);
            Controls.Add(lblTitle);
            Controls.Add(dgvAvailableBuses);
            Controls.Add(lblAvailableBuses);
            Controls.Add(btnRefreshBuses);
            Name = "PassengerHomeForm";
            Text = "PassengerHomeForm";
            ((System.ComponentModel.ISupportInitialize)dgvAvailableBuses).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefreshBuses;
        private Label lblTitle;
        private Label lblAvailableBuses;
        private DataGridView dgvAvailableBuses;
        private Label lblPassengerDetails;
        private Label lblPassengerId;
        private Label lblPassengerName;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label lblAge;
        private NumericUpDown numAge;
        private Label lblTicketCount;
        private NumericUpDown numericUpDown1;
        private Label lblSelectedBus;
        private Button btnBooktickets;
        private Button btnViewMyBookings;
        private Button btnBrowseRoutes;
        private Label lblCancelBooking;
        private Label lblBookingId;
        private TextBox txtBookingId;
        private Button btnCancelBooking;
    }
}