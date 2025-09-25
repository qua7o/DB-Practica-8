namespace Практика_8
{
    partial class ManagerForm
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
            this.HelloLbl = new System.Windows.Forms.Label();
            this.Report1Btn = new System.Windows.Forms.Button();
            this.Report2Btn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // HelloLbl
            // 
            this.HelloLbl.AutoSize = true;
            this.HelloLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HelloLbl.Location = new System.Drawing.Point(246, 95);
            this.HelloLbl.Name = "HelloLbl";
            this.HelloLbl.Size = new System.Drawing.Size(216, 20);
            this.HelloLbl.TabIndex = 0;
            this.HelloLbl.Text = "Добрый день Сидоров А.П.";
            this.HelloLbl.Click += new System.EventHandler(this.HelloLbl_Click);
            // 
            // Report1Btn
            // 
            this.Report1Btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Report1Btn.Location = new System.Drawing.Point(250, 159);
            this.Report1Btn.Name = "Report1Btn";
            this.Report1Btn.Size = new System.Drawing.Size(82, 50);
            this.Report1Btn.TabIndex = 1;
            this.Report1Btn.Text = "Отчет 3";
            this.Report1Btn.UseVisualStyleBackColor = true;
            // 
            // Report2Btn
            // 
            this.Report2Btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Report2Btn.Location = new System.Drawing.Point(364, 159);
            this.Report2Btn.Name = "Report2Btn";
            this.Report2Btn.Size = new System.Drawing.Size(82, 50);
            this.Report2Btn.TabIndex = 2;
            this.Report2Btn.Text = "Отчет 4";
            this.Report2Btn.UseVisualStyleBackColor = true;
            // 
            // ExitBtn
            // 
            this.ExitBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitBtn.Location = new System.Drawing.Point(305, 240);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Size = new System.Drawing.Size(92, 31);
            this.ExitBtn.TabIndex = 3;
            this.ExitBtn.Text = "Выйти";
            this.ExitBtn.UseVisualStyleBackColor = true;
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            // 
            // ManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitBtn);
            this.Controls.Add(this.Report2Btn);
            this.Controls.Add(this.Report1Btn);
            this.Controls.Add(this.HelloLbl);
            this.Name = "ManagerForm";
            this.Text = "Форма менеджера";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label HelloLbl;
        private System.Windows.Forms.Button Report1Btn;
        private System.Windows.Forms.Button Report2Btn;
        private System.Windows.Forms.Button ExitBtn;
    }
}