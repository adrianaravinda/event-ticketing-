namespace EventTicketingSystem.Views
{
    partial class MainForm
    {
        
        private System.ComponentModel.IContainer components = null;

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
            panelSideMenu = new Panel();
            btnPayments = new Button();
            btnTickets = new Button();
            btnAttendees = new Button();
            btnEvents = new Button();
            panelLogo = new Panel();
            lblLogo = new Label();
            panelHeader = new Panel();
            lblWelcome = new Label();
            panelMainContent = new Panel();
            dataGridViewEvents = new DataGridView();
            btnAddNewEvent = new Button();
            lblUpcomingEvents = new Label();
            panelStatsContainer = new Panel();
            panelStat4 = new Panel();
            lblStatValue4 = new Label();
            lblStatTitle4 = new Label();
            panelStat3 = new Panel();
            lblStatValue3 = new Label();
            lblStatTitle3 = new Label();
            panelStat2 = new Panel();
            lblStatValue2 = new Label();
            lblStatTitle2 = new Label();
            panelStat1 = new Panel();
            lblStatValue1 = new Label();
            lblStatTitle1 = new Label();
            panelSideMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            panelHeader.SuspendLayout();
            panelMainContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEvents).BeginInit();
            panelStatsContainer.SuspendLayout();
            panelStat4.SuspendLayout();
            panelStat3.SuspendLayout();
            panelStat2.SuspendLayout();
            panelStat1.SuspendLayout();
            SuspendLayout();
            // 
            // panelSideMenu
            // 
            panelSideMenu.BackColor = Color.FromArgb(17, 24, 39);
            panelSideMenu.Controls.Add(btnPayments);
            panelSideMenu.Controls.Add(btnTickets);
            panelSideMenu.Controls.Add(btnAttendees);
            panelSideMenu.Controls.Add(btnEvents);
            panelSideMenu.Controls.Add(panelLogo);
            panelSideMenu.Dock = DockStyle.Left;
            panelSideMenu.Location = new Point(0, 0);
            panelSideMenu.Margin = new Padding(4, 3, 4, 3);
            panelSideMenu.Name = "panelSideMenu";
            panelSideMenu.Size = new Size(257, 749);
            panelSideMenu.TabIndex = 0;
            // 
            // btnPayments
            // 
            btnPayments.Dock = DockStyle.Top;
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI", 11F);
            btnPayments.ForeColor = Color.Gainsboro;
            btnPayments.Location = new Point(0, 266);
            btnPayments.Margin = new Padding(4, 3, 4, 3);
            btnPayments.Name = "btnPayments";
            btnPayments.Padding = new Padding(12, 0, 0, 0);
            btnPayments.Size = new Size(257, 58);
            btnPayments.TabIndex = 4;
            btnPayments.Text = "Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.UseVisualStyleBackColor = true;
            btnPayments.Click += btnPayments_Click;
            // 
            // btnTickets
            // 
            btnTickets.Dock = DockStyle.Top;
            btnTickets.FlatAppearance.BorderSize = 0;
            btnTickets.FlatStyle = FlatStyle.Flat;
            btnTickets.Font = new Font("Segoe UI", 11F);
            btnTickets.ForeColor = Color.Gainsboro;
            btnTickets.Location = new Point(0, 208);
            btnTickets.Margin = new Padding(4, 3, 4, 3);
            btnTickets.Name = "btnTickets";
            btnTickets.Padding = new Padding(12, 0, 0, 0);
            btnTickets.Size = new Size(257, 58);
            btnTickets.TabIndex = 3;
            btnTickets.Text = "Tickets";
            btnTickets.TextAlign = ContentAlignment.MiddleLeft;
            btnTickets.UseVisualStyleBackColor = true;
            btnTickets.Click += btnTickets_Click;
            // 
            // btnAttendees
            // 
            btnAttendees.Dock = DockStyle.Top;
            btnAttendees.FlatAppearance.BorderSize = 0;
            btnAttendees.FlatStyle = FlatStyle.Flat;
            btnAttendees.Font = new Font("Segoe UI", 11F);
            btnAttendees.ForeColor = Color.Gainsboro;
            btnAttendees.Location = new Point(0, 150);
            btnAttendees.Margin = new Padding(4, 3, 4, 3);
            btnAttendees.Name = "btnAttendees";
            btnAttendees.Padding = new Padding(12, 0, 0, 0);
            btnAttendees.Size = new Size(257, 58);
            btnAttendees.TabIndex = 2;
            btnAttendees.Text = "Attendees";
            btnAttendees.TextAlign = ContentAlignment.MiddleLeft;
            btnAttendees.UseVisualStyleBackColor = true;
            btnAttendees.Click += btnAttendees_Click;
            // 
            // btnEvents
            // 
            btnEvents.Dock = DockStyle.Top;
            btnEvents.FlatAppearance.BorderSize = 0;
            btnEvents.FlatStyle = FlatStyle.Flat;
            btnEvents.Font = new Font("Segoe UI", 11F);
            btnEvents.ForeColor = Color.Gainsboro;
            btnEvents.Location = new Point(0, 92);
            btnEvents.Margin = new Padding(4, 3, 4, 3);
            btnEvents.Name = "btnEvents";
            btnEvents.Padding = new Padding(12, 0, 0, 0);
            btnEvents.Size = new Size(257, 58);
            btnEvents.TabIndex = 1;
            btnEvents.Text = "Events Dashboard";
            btnEvents.TextAlign = ContentAlignment.MiddleLeft;
            btnEvents.UseVisualStyleBackColor = true;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(lblLogo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Margin = new Padding(4, 3, 4, 3);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(257, 92);
            panelLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Margin = new Padding(4, 0, 4, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(257, 92);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "EventGo";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(257, 0);
            panelHeader.Margin = new Padding(4, 3, 4, 3);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1113, 92);
            panelHeader.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(51, 65, 85);
            lblWelcome.Location = new Point(28, 29);
            lblWelcome.Margin = new Padding(4, 0, 4, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(241, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome Back, Admin!";
            // 
            // panelMainContent
            // 
            panelMainContent.BackColor = Color.FromArgb(241, 245, 249);
            panelMainContent.Controls.Add(dataGridViewEvents);
            panelMainContent.Controls.Add(btnAddNewEvent);
            panelMainContent.Controls.Add(lblUpcomingEvents);
            panelMainContent.Controls.Add(panelStatsContainer);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Location = new Point(257, 92);
            panelMainContent.Margin = new Padding(4, 3, 4, 3);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Padding = new Padding(35, 35, 35, 35);
            panelMainContent.Size = new Size(1113, 657);
            panelMainContent.TabIndex = 2;
            // 
            // dataGridViewEvents
            // 
            dataGridViewEvents.AllowUserToAddRows = false;
            dataGridViewEvents.AllowUserToDeleteRows = false;
            dataGridViewEvents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewEvents.BackgroundColor = Color.White;
            dataGridViewEvents.BorderStyle = BorderStyle.None;
            dataGridViewEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEvents.Location = new Point(38, 310);
            dataGridViewEvents.Margin = new Padding(4, 3, 4, 3);
            dataGridViewEvents.Name = "dataGridViewEvents";
            dataGridViewEvents.ReadOnly = true;
            dataGridViewEvents.Size = new Size(1036, 308);
            dataGridViewEvents.TabIndex = 3;
            dataGridViewEvents.CellContentClick += dataGridViewEvents_CellContentClick;
            // 
            // btnAddNewEvent
            // 
            btnAddNewEvent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNewEvent.BackColor = Color.FromArgb(79, 70, 229);
            btnAddNewEvent.FlatAppearance.BorderSize = 0;
            btnAddNewEvent.FlatStyle = FlatStyle.Flat;
            btnAddNewEvent.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNewEvent.ForeColor = Color.White;
            btnAddNewEvent.Location = new Point(899, 246);
            btnAddNewEvent.Margin = new Padding(4, 3, 4, 3);
            btnAddNewEvent.Name = "btnAddNewEvent";
            btnAddNewEvent.Size = new Size(175, 46);
            btnAddNewEvent.TabIndex = 2;
            btnAddNewEvent.Text = "+ Add New Event";
            btnAddNewEvent.UseVisualStyleBackColor = false;
            btnAddNewEvent.Click += btnAddNewEvent_Click;
            // 
            // lblUpcomingEvents
            // 
            lblUpcomingEvents.AutoSize = true;
            lblUpcomingEvents.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpcomingEvents.ForeColor = Color.FromArgb(51, 65, 85);
            lblUpcomingEvents.Location = new Point(33, 255);
            lblUpcomingEvents.Margin = new Padding(4, 0, 4, 0);
            lblUpcomingEvents.Name = "lblUpcomingEvents";
            lblUpcomingEvents.Size = new Size(167, 25);
            lblUpcomingEvents.TabIndex = 1;
            lblUpcomingEvents.Text = "Upcoming Events";
            // 
            // panelStatsContainer
            // 
            panelStatsContainer.Controls.Add(panelStat4);
            panelStatsContainer.Controls.Add(panelStat3);
            panelStatsContainer.Controls.Add(panelStat2);
            panelStatsContainer.Controls.Add(panelStat1);
            panelStatsContainer.Dock = DockStyle.Top;
            panelStatsContainer.Location = new Point(35, 35);
            panelStatsContainer.Margin = new Padding(4, 3, 4, 3);
            panelStatsContainer.Name = "panelStatsContainer";
            panelStatsContainer.Size = new Size(1043, 173);
            panelStatsContainer.TabIndex = 0;
            // 
            // panelStat4
            // 
            panelStat4.BackColor = Color.White;
            panelStat4.Controls.Add(lblStatValue4);
            panelStat4.Controls.Add(lblStatTitle4);
            panelStat4.Location = new Point(794, 17);
            panelStat4.Margin = new Padding(4, 3, 4, 3);
            panelStat4.Name = "panelStat4";
            panelStat4.Size = new Size(233, 138);
            panelStat4.TabIndex = 3;
            // 
            // lblStatValue4
            // 
            lblStatValue4.AutoSize = true;
            lblStatValue4.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblStatValue4.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatValue4.Location = new Point(23, 63);
            lblStatValue4.Margin = new Padding(4, 0, 4, 0);
            lblStatValue4.Name = "lblStatValue4";
            lblStatValue4.Size = new Size(34, 40);
            lblStatValue4.TabIndex = 1;
            lblStatValue4.Text = "0";
            // 
            // lblStatTitle4
            // 
            lblStatTitle4.AutoSize = true;
            lblStatTitle4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatTitle4.ForeColor = Color.Gray;
            lblStatTitle4.Location = new Point(27, 23);
            lblStatTitle4.Margin = new Padding(4, 0, 4, 0);
            lblStatTitle4.Name = "lblStatTitle4";
            lblStatTitle4.Size = new Size(114, 20);
            lblStatTitle4.TabIndex = 0;
            lblStatTitle4.Text = "Total Attendees";
            // 
            // panelStat3
            // 
            panelStat3.BackColor = Color.White;
            panelStat3.Controls.Add(lblStatValue3);
            panelStat3.Controls.Add(lblStatTitle3);
            panelStat3.Location = new Point(531, 17);
            panelStat3.Margin = new Padding(4, 3, 4, 3);
            panelStat3.Name = "panelStat3";
            panelStat3.Size = new Size(233, 138);
            panelStat3.TabIndex = 2;
            // 
            // lblStatValue3
            // 
            lblStatValue3.AutoSize = true;
            lblStatValue3.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblStatValue3.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatValue3.Location = new Point(23, 63);
            lblStatValue3.Margin = new Padding(4, 0, 4, 0);
            lblStatValue3.Name = "lblStatValue3";
            lblStatValue3.Size = new Size(76, 40);
            lblStatValue3.TabIndex = 1;
            lblStatValue3.Text = "$0.0";
            // 
            // lblStatTitle3
            // 
            lblStatTitle3.AutoSize = true;
            lblStatTitle3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatTitle3.ForeColor = Color.Gray;
            lblStatTitle3.Location = new Point(27, 23);
            lblStatTitle3.Margin = new Padding(4, 0, 4, 0);
            lblStatTitle3.Name = "lblStatTitle3";
            lblStatTitle3.Size = new Size(105, 20);
            lblStatTitle3.TabIndex = 0;
            lblStatTitle3.Text = "Total Revenue";
            // 
            // panelStat2
            // 
            panelStat2.BackColor = Color.White;
            panelStat2.Controls.Add(lblStatValue2);
            panelStat2.Controls.Add(lblStatTitle2);
            panelStat2.Location = new Point(267, 17);
            panelStat2.Margin = new Padding(4, 3, 4, 3);
            panelStat2.Name = "panelStat2";
            panelStat2.Size = new Size(233, 138);
            panelStat2.TabIndex = 1;
            // 
            // lblStatValue2
            // 
            lblStatValue2.AutoSize = true;
            lblStatValue2.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblStatValue2.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatValue2.Location = new Point(23, 63);
            lblStatValue2.Margin = new Padding(4, 0, 4, 0);
            lblStatValue2.Name = "lblStatValue2";
            lblStatValue2.Size = new Size(34, 40);
            lblStatValue2.TabIndex = 1;
            lblStatValue2.Text = "0";
            // 
            // lblStatTitle2
            // 
            lblStatTitle2.AutoSize = true;
            lblStatTitle2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatTitle2.ForeColor = Color.Gray;
            lblStatTitle2.Location = new Point(27, 23);
            lblStatTitle2.Margin = new Padding(4, 0, 4, 0);
            lblStatTitle2.Name = "lblStatTitle2";
            lblStatTitle2.Size = new Size(89, 20);
            lblStatTitle2.TabIndex = 0;
            lblStatTitle2.Text = "Tickets Sold";
            // 
            // panelStat1
            // 
            panelStat1.BackColor = Color.White;
            panelStat1.Controls.Add(lblStatValue1);
            panelStat1.Controls.Add(lblStatTitle1);
            panelStat1.Location = new Point(4, 17);
            panelStat1.Margin = new Padding(4, 3, 4, 3);
            panelStat1.Name = "panelStat1";
            panelStat1.Size = new Size(230, 138);
            panelStat1.TabIndex = 0;
            // 
            // lblStatValue1
            // 
            lblStatValue1.AutoSize = true;
            lblStatValue1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblStatValue1.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatValue1.Location = new Point(23, 63);
            lblStatValue1.Margin = new Padding(4, 0, 4, 0);
            lblStatValue1.Name = "lblStatValue1";
            lblStatValue1.Size = new Size(34, 40);
            lblStatValue1.TabIndex = 1;
            lblStatValue1.Text = "0";
            // 
            // lblStatTitle1
            // 
            lblStatTitle1.AutoSize = true;
            lblStatTitle1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatTitle1.ForeColor = Color.Gray;
            lblStatTitle1.Location = new Point(27, 23);
            lblStatTitle1.Margin = new Padding(4, 0, 4, 0);
            lblStatTitle1.Name = "lblStatTitle1";
            lblStatTitle1.Size = new Size(90, 20);
            lblStatTitle1.TabIndex = 0;
            lblStatTitle1.Text = "Total Events";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(panelMainContent);
            Controls.Add(panelHeader);
            Controls.Add(panelSideMenu);
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(1364, 718);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EventGo - Event Management Dashboard";
            Load += MainForm_Load;
            panelSideMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMainContent.ResumeLayout(false);
            panelMainContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEvents).EndInit();
            panelStatsContainer.ResumeLayout(false);
            panelStat4.ResumeLayout(false);
            panelStat4.PerformLayout();
            panelStat3.ResumeLayout(false);
            panelStat3.PerformLayout();
            panelStat2.ResumeLayout(false);
            panelStat2.PerformLayout();
            panelStat1.ResumeLayout(false);
            panelStat1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSideMenu;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Button btnEvents;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelMainContent;
        private System.Windows.Forms.Panel panelStatsContainer;
        private System.Windows.Forms.Panel panelStat1;
        private System.Windows.Forms.Label lblStatTitle1;
        private System.Windows.Forms.Label lblStatValue1;
        private System.Windows.Forms.Panel panelStat4;
        private System.Windows.Forms.Label lblStatValue4;
        private System.Windows.Forms.Label lblStatTitle4;
        private System.Windows.Forms.Panel panelStat3;
        private System.Windows.Forms.Label lblStatValue3;
        private System.Windows.Forms.Label lblStatTitle3;
        private System.Windows.Forms.Panel panelStat2;
        private System.Windows.Forms.Label lblStatValue2;
        private System.Windows.Forms.Label lblStatTitle2;
        private System.Windows.Forms.Label lblUpcomingEvents;
        private System.Windows.Forms.Button btnAddNewEvent;
        private System.Windows.Forms.DataGridView dataGridViewEvents;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnTickets;
        private System.Windows.Forms.Button btnAttendees;
    }
}

