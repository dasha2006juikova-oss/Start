namespace Start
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
            btnReports = new Button();
            btnAttendance = new Button();
            btnCoaches = new Button();
            btnSportsmen = new Button();
            SuspendLayout();
            // 
            // btnReports
            // 
            btnReports.Location = new Point(466, 300);
            btnReports.Margin = new Padding(4, 3, 4, 3);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(226, 48);
            btnReports.TabIndex = 7;
            btnReports.Text = "Отчёты/Статистика";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnAttendance
            // 
            btnAttendance.Location = new Point(109, 300);
            btnAttendance.Margin = new Padding(4, 3, 4, 3);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Size = new Size(226, 48);
            btnAttendance.TabIndex = 6;
            btnAttendance.Text = "Посещения";
            btnAttendance.UseVisualStyleBackColor = true;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnCoaches
            // 
            btnCoaches.Location = new Point(466, 103);
            btnCoaches.Margin = new Padding(4, 3, 4, 3);
            btnCoaches.Name = "btnCoaches";
            btnCoaches.Size = new Size(226, 48);
            btnCoaches.TabIndex = 5;
            btnCoaches.Text = "Тренеры";
            btnCoaches.UseVisualStyleBackColor = true;
            btnCoaches.Click += btnCoaches_Click;
            // 
            // btnSportsmen
            // 
            btnSportsmen.Location = new Point(109, 103);
            btnSportsmen.Margin = new Padding(4, 3, 4, 3);
            btnSportsmen.Name = "btnSportsmen";
            btnSportsmen.Size = new Size(226, 48);
            btnSportsmen.TabIndex = 4;
            btnSportsmen.Text = "Спортсмены";
            btnSportsmen.UseVisualStyleBackColor = true;
            btnSportsmen.Click += btnSportsmen_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReports);
            Controls.Add(btnAttendance);
            Controls.Add(btnCoaches);
            Controls.Add(btnSportsmen);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnReports;
        private Button btnAttendance;
        private Button btnCoaches;
        private Button btnSportsmen;
    }
}
