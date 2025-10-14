namespace RoomApp
{
    partial class Form1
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
            label1 = new Label();
            txtComment = new TextBox();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            cbbRooms = new ComboBox();
            cbbClients = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnAddReservation = new Button();
            btnAddNewReservation = new Button();
            txtResult = new RichTextBox();
            btnQuery1 = new Button();
            btnQuery2 = new Button();
            btnQuery3 = new Button();
            btnQuery4 = new Button();
            btnQuery5 = new Button();
            btnExport = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 149);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 0;
            label1.Text = "Comment:";
            // 
            // txtComment
            // 
            txtComment.Location = new Point(131, 146);
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(455, 27);
            txtComment.TabIndex = 5;
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "dd/MM/yy HH:mm";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(131, 80);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(455, 27);
            dtpStart.TabIndex = 3;
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "dd/MM/yy HH:mm";
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(131, 113);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(455, 27);
            dtpEnd.TabIndex = 4;
            // 
            // cbbRooms
            // 
            cbbRooms.FormattingEnabled = true;
            cbbRooms.Location = new Point(131, 46);
            cbbRooms.Name = "cbbRooms";
            cbbRooms.Size = new Size(455, 28);
            cbbRooms.TabIndex = 2;
            // 
            // cbbClients
            // 
            cbbClients.FormattingEnabled = true;
            cbbClients.Location = new Point(131, 12);
            cbbClients.Name = "cbbClients";
            cbbClients.Size = new Size(455, 28);
            cbbClients.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 15);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 6;
            label2.Text = "Client:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(63, 49);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 7;
            label3.Text = "Room:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 85);
            label4.Name = "label4";
            label4.Size = new Size(43, 20);
            label4.TabIndex = 8;
            label4.Text = "Start:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(78, 118);
            label5.Name = "label5";
            label5.Size = new Size(37, 20);
            label5.TabIndex = 9;
            label5.Text = "End:";
            // 
            // btnAddReservation
            // 
            btnAddReservation.Location = new Point(131, 179);
            btnAddReservation.Name = "btnAddReservation";
            btnAddReservation.Size = new Size(94, 29);
            btnAddReservation.TabIndex = 10;
            btnAddReservation.Text = "Add";
            btnAddReservation.UseVisualStyleBackColor = true;
            btnAddReservation.Click += btnAddReservation_Click;
            // 
            // btnAddNewReservation
            // 
            btnAddNewReservation.Location = new Point(231, 179);
            btnAddNewReservation.Name = "btnAddNewReservation";
            btnAddNewReservation.Size = new Size(94, 29);
            btnAddNewReservation.TabIndex = 11;
            btnAddNewReservation.Text = "Add new";
            btnAddNewReservation.UseVisualStyleBackColor = true;
            btnAddNewReservation.Click += btnAddNewReservation_Click;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(131, 214);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(455, 232);
            txtResult.TabIndex = 12;
            txtResult.Text = "";
            // 
            // btnQuery1
            // 
            btnQuery1.Location = new Point(36, 219);
            btnQuery1.Name = "btnQuery1";
            btnQuery1.Size = new Size(94, 29);
            btnQuery1.TabIndex = 13;
            btnQuery1.Text = "query 1";
            btnQuery1.UseVisualStyleBackColor = true;
            btnQuery1.Click += btnQuery1_Click;
            // 
            // btnQuery2
            // 
            btnQuery2.Location = new Point(36, 254);
            btnQuery2.Name = "btnQuery2";
            btnQuery2.Size = new Size(94, 29);
            btnQuery2.TabIndex = 14;
            btnQuery2.Text = "query 2";
            btnQuery2.UseVisualStyleBackColor = true;
            btnQuery2.Click += btnQuery2_Click;
            // 
            // btnQuery3
            // 
            btnQuery3.Location = new Point(36, 289);
            btnQuery3.Name = "btnQuery3";
            btnQuery3.Size = new Size(94, 29);
            btnQuery3.TabIndex = 15;
            btnQuery3.Text = "query 3";
            btnQuery3.UseVisualStyleBackColor = true;
            btnQuery3.Click += btnQuery3_Click;
            // 
            // btnQuery4
            // 
            btnQuery4.Location = new Point(36, 324);
            btnQuery4.Name = "btnQuery4";
            btnQuery4.Size = new Size(94, 29);
            btnQuery4.TabIndex = 16;
            btnQuery4.Text = "query 4";
            btnQuery4.UseVisualStyleBackColor = true;
            btnQuery4.Click += btnQuery4_Click;
            // 
            // btnQuery5
            // 
            btnQuery5.Location = new Point(36, 359);
            btnQuery5.Name = "btnQuery5";
            btnQuery5.Size = new Size(94, 29);
            btnQuery5.TabIndex = 17;
            btnQuery5.Text = "query 5";
            btnQuery5.UseVisualStyleBackColor = true;
            btnQuery5.Click += btnQuery5_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(492, 179);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(94, 29);
            btnExport.TabIndex = 18;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 458);
            Controls.Add(btnExport);
            Controls.Add(btnQuery5);
            Controls.Add(btnQuery4);
            Controls.Add(btnQuery3);
            Controls.Add(btnQuery2);
            Controls.Add(btnQuery1);
            Controls.Add(txtResult);
            Controls.Add(btnAddNewReservation);
            Controls.Add(btnAddReservation);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cbbClients);
            Controls.Add(cbbRooms);
            Controls.Add(dtpEnd);
            Controls.Add(dtpStart);
            Controls.Add(txtComment);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtComment;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private ComboBox cbbRooms;
        private ComboBox cbbClients;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnAddReservation;
        private Button btnAddNewReservation;
        private RichTextBox txtResult;
        private Button btnQuery1;
        private Button btnQuery2;
        private Button btnQuery3;
        private Button btnQuery4;
        private Button btnQuery5;
        private Button btnExport;
    }
}
