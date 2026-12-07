namespace YTYG
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblRoomW;
        private System.Windows.Forms.TextBox txtRoomW;
        private System.Windows.Forms.Label lblRoomH;
        private System.Windows.Forms.TextBox txtRoomH;
        private System.Windows.Forms.Label lblOutletX;
        private System.Windows.Forms.TextBox txtOutletX;
        private System.Windows.Forms.Label lblOutletY;
        private System.Windows.Forms.TextBox txtOutletY;
        private System.Windows.Forms.Label lblCord;
        private System.Windows.Forms.TextBox txtCord;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.DataGridView dgvPoints;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.PictureBox pictureBox;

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
            this.lblRoomW = new System.Windows.Forms.Label();
            this.txtRoomW = new System.Windows.Forms.TextBox();
            this.lblRoomH = new System.Windows.Forms.Label();
            this.txtRoomH = new System.Windows.Forms.TextBox();
            this.lblOutletX = new System.Windows.Forms.Label();
            this.txtOutletX = new System.Windows.Forms.TextBox();
            this.lblOutletY = new System.Windows.Forms.Label();
            this.txtOutletY = new System.Windows.Forms.TextBox();
            this.lblCord = new System.Windows.Forms.Label();
            this.txtCord = new System.Windows.Forms.TextBox();
            this.lblPoints = new System.Windows.Forms.Label();
            this.dgvPoints = new System.Windows.Forms.DataGridView();
            this.btnCheck = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRoomW
            // 
            this.lblRoomW.AutoSize = true;
            this.lblRoomW.Location = new System.Drawing.Point(10, 20);
            this.lblRoomW.Name = "lblRoomW";
            this.lblRoomW.Size = new System.Drawing.Size(102, 13);
            this.lblRoomW.TabIndex = 0;
            this.lblRoomW.Text = "Ширина комнаты:";
            // 
            // txtRoomW
            // 
            this.txtRoomW.Location = new System.Drawing.Point(130, 17);
            this.txtRoomW.Name = "txtRoomW";
            this.txtRoomW.Size = new System.Drawing.Size(100, 20);
            this.txtRoomW.TabIndex = 1;
            this.txtRoomW.Text = "6";
            // 
            // lblRoomH
            // 
            this.lblRoomH.AutoSize = true;
            this.lblRoomH.Location = new System.Drawing.Point(10, 50);
            this.lblRoomH.Name = "lblRoomH";
            this.lblRoomH.Size = new System.Drawing.Size(100, 13);
            this.lblRoomH.TabIndex = 2;
            this.lblRoomH.Text = "Высота комнаты:";
            // 
            // txtRoomH
            // 
            this.txtRoomH.Location = new System.Drawing.Point(130, 47);
            this.txtRoomH.Name = "txtRoomH";
            this.txtRoomH.Size = new System.Drawing.Size(100, 20);
            this.txtRoomH.TabIndex = 3;
            this.txtRoomH.Text = "5";
            // 
            // lblOutletX
            // 
            this.lblOutletX.AutoSize = true;
            this.lblOutletX.Location = new System.Drawing.Point(10, 80);
            this.lblOutletX.Name = "lblOutletX";
            this.lblOutletX.Size = new System.Drawing.Size(65, 13);
            this.lblOutletX.TabIndex = 4;
            this.lblOutletX.Text = "Розетка X:";
            // 
            // txtOutletX
            // 
            this.txtOutletX.Location = new System.Drawing.Point(130, 77);
            this.txtOutletX.Name = "txtOutletX";
            this.txtOutletX.Size = new System.Drawing.Size(100, 20);
            this.txtOutletX.TabIndex = 5;
            this.txtOutletX.Text = "1";
            // 
            // lblOutletY
            // 
            this.lblOutletY.AutoSize = true;
            this.lblOutletY.Location = new System.Drawing.Point(10, 110);
            this.lblOutletY.Name = "lblOutletY";
            this.lblOutletY.Size = new System.Drawing.Size(65, 13);
            this.lblOutletY.TabIndex = 6;
            this.lblOutletY.Text = "Розетка Y:";
            // 
            // txtOutletY
            // 
            this.txtOutletY.Location = new System.Drawing.Point(130, 107);
            this.txtOutletY.Name = "txtOutletY";
            this.txtOutletY.Size = new System.Drawing.Size(100, 20);
            this.txtOutletY.TabIndex = 7;
            this.txtOutletY.Text = "0";
            // 
            // lblCord
            // 
            this.lblCord.AutoSize = true;
            this.lblCord.Location = new System.Drawing.Point(10, 140);
            this.lblCord.Name = "lblCord";
            this.lblCord.Size = new System.Drawing.Size(90, 13);
            this.lblCord.TabIndex = 8;
            this.lblCord.Text = "Длина шнура:";
            // 
            // txtCord
            // 
            this.txtCord.Location = new System.Drawing.Point(130, 137);
            this.txtCord.Name = "txtCord";
            this.txtCord.Size = new System.Drawing.Size(100, 20);
            this.txtCord.TabIndex = 9;
            this.txtCord.Text = "3";
            // 
            // lblPoints
            // 
            this.lblPoints.AutoSize = true;
            this.lblPoints.Location = new System.Drawing.Point(10, 165);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(183, 13);
            this.lblPoints.TabIndex = 10;
            this.lblPoints.Text = "Точки предмета: имя, X, Y";
            // 
            // dgvPoints
            // 
            this.dgvPoints.AllowUserToAddRows = true;
            this.dgvPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoints.Location = new System.Drawing.Point(10, 185);
            this.dgvPoints.Name = "dgvPoints";
            this.dgvPoints.RowHeadersVisible = false;
            this.dgvPoints.Size = new System.Drawing.Size(330, 295);
            this.dgvPoints.TabIndex = 11;
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(10, 490);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(330, 30);
            this.btnCheck.TabIndex = 12;
            this.btnCheck.Text = "Проверить";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // lblResult
            // 
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Location = new System.Drawing.Point(10, 530);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(330, 70);
            this.lblResult.TabIndex = 14;
            this.lblResult.Text = "Введите данные и нажмите «Проверить»";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox
            // 
            this.pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox.BackColor = System.Drawing.Color.White;
            this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox.Location = new System.Drawing.Point(360, 20);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(620, 660);
            this.pictureBox.TabIndex = 15;
            this.pictureBox.TabStop = false;
            this.pictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox_Paint);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.dgvPoints);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.txtCord);
            this.Controls.Add(this.lblCord);
            this.Controls.Add(this.txtOutletY);
            this.Controls.Add(this.lblOutletY);
            this.Controls.Add(this.txtOutletX);
            this.Controls.Add(this.lblOutletX);
            this.Controls.Add(this.txtRoomH);
            this.Controls.Add(this.lblRoomH);
            this.Controls.Add(this.txtRoomW);
            this.Controls.Add(this.lblRoomW);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Можно погладить?";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}