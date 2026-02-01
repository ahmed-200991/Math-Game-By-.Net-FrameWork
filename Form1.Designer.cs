namespace Math_Game
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtNumOfQuestions = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnStartGame = new System.Windows.Forms.Button();
            this.cbOp = new System.Windows.Forms.ComboBox();
            this.cbLevel = new System.Windows.Forms.ComboBox();
            this.lblQuestionNum = new System.Windows.Forms.Label();
            this.lblNum1 = new System.Windows.Forms.Label();
            this.lblNum2 = new System.Windows.Forms.Label();
            this.lblOp = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtReadAnswer = new System.Windows.Forms.TextBox();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblRightOrWrong = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(769, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(822, 195);
            this.label1.TabIndex = 0;
            this.label1.Text = "Math Game";
            // 
            // txtNumOfQuestions
            // 
            this.txtNumOfQuestions.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtNumOfQuestions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumOfQuestions.Location = new System.Drawing.Point(420, 352);
            this.txtNumOfQuestions.MaxLength = 1;
            this.txtNumOfQuestions.Multiline = true;
            this.txtNumOfQuestions.Name = "txtNumOfQuestions";
            this.txtNumOfQuestions.Size = new System.Drawing.Size(212, 67);
            this.txtNumOfQuestions.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 269);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(484, 61);
            this.label2.TabIndex = 7;
            this.label2.Text = "Question Number :";
            // 
            // btnStartGame
            // 
            this.btnStartGame.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnStartGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartGame.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnStartGame.Location = new System.Drawing.Point(450, 866);
            this.btnStartGame.Name = "btnStartGame";
            this.btnStartGame.Size = new System.Drawing.Size(532, 123);
            this.btnStartGame.TabIndex = 8;
            this.btnStartGame.Text = "Start Game >>";
            this.btnStartGame.UseVisualStyleBackColor = false;
            this.btnStartGame.Click += new System.EventHandler(this.button1_Click);
            this.btnStartGame.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            this.btnStartGame.MouseHover += new System.EventHandler(this.button1_MouseHover);
            // 
            // cbOp
            // 
            this.cbOp.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOp.FormattingEnabled = true;
            this.cbOp.Items.AddRange(new object[] {
            "Add +",
            "Sub  -",
            "Mul  x",
            "Div   /",
            "Mix "});
            this.cbOp.Location = new System.Drawing.Point(512, 484);
            this.cbOp.Name = "cbOp";
            this.cbOp.Size = new System.Drawing.Size(412, 69);
            this.cbOp.TabIndex = 10;
            this.cbOp.Text = "Operation";
            // 
            // cbLevel
            // 
            this.cbLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLevel.FormattingEnabled = true;
            this.cbLevel.Items.AddRange(new object[] {
            "Easy",
            "Medium",
            "Hard",
            "Mix"});
            this.cbLevel.Location = new System.Drawing.Point(32, 484);
            this.cbLevel.Name = "cbLevel";
            this.cbLevel.Size = new System.Drawing.Size(412, 69);
            this.cbLevel.TabIndex = 11;
            this.cbLevel.Text = "Level";
            // 
            // lblQuestionNum
            // 
            this.lblQuestionNum.AutoSize = true;
            this.lblQuestionNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionNum.ForeColor = System.Drawing.Color.Teal;
            this.lblQuestionNum.Location = new System.Drawing.Point(1557, 626);
            this.lblQuestionNum.Name = "lblQuestionNum";
            this.lblQuestionNum.Size = new System.Drawing.Size(501, 83);
            this.lblQuestionNum.TabIndex = 12;
            this.lblQuestionNum.Text = "Question [  /  ]";
            // 
            // lblNum1
            // 
            this.lblNum1.AutoSize = true;
            this.lblNum1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNum1.ForeColor = System.Drawing.Color.Teal;
            this.lblNum1.Location = new System.Drawing.Point(1377, 827);
            this.lblNum1.Name = "lblNum1";
            this.lblNum1.Size = new System.Drawing.Size(210, 69);
            this.lblNum1.TabIndex = 13;
            this.lblNum1.Text = "Num 1";
            // 
            // lblNum2
            // 
            this.lblNum2.AutoSize = true;
            this.lblNum2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNum2.ForeColor = System.Drawing.Color.Teal;
            this.lblNum2.Location = new System.Drawing.Point(1377, 931);
            this.lblNum2.Name = "lblNum2";
            this.lblNum2.Size = new System.Drawing.Size(210, 69);
            this.lblNum2.TabIndex = 14;
            this.lblNum2.Text = "Num 2";
            // 
            // lblOp
            // 
            this.lblOp.AutoSize = true;
            this.lblOp.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOp.ForeColor = System.Drawing.Color.Teal;
            this.lblOp.Location = new System.Drawing.Point(1632, 931);
            this.lblOp.Name = "lblOp";
            this.lblOp.Size = new System.Drawing.Size(301, 69);
            this.lblOp.TabIndex = 15;
            this.lblOp.Text = "Operation";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Teal;
            this.label7.Location = new System.Drawing.Point(1377, 1028);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(792, 76);
            this.label7.TabIndex = 16;
            this.label7.Text = "____________________";
            // 
            // txtReadAnswer
            // 
            this.txtReadAnswer.BackColor = System.Drawing.Color.Teal;
            this.txtReadAnswer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReadAnswer.Enabled = false;
            this.txtReadAnswer.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReadAnswer.Location = new System.Drawing.Point(1390, 1156);
            this.txtReadAnswer.MaxLength = 6;
            this.txtReadAnswer.Multiline = true;
            this.txtReadAnswer.Name = "txtReadAnswer";
            this.txtReadAnswer.Size = new System.Drawing.Size(330, 83);
            this.txtReadAnswer.TabIndex = 17;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Teal;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.Teal;
            this.btnNext.Location = new System.Drawing.Point(2051, 1304);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(243, 93);
            this.btnNext.TabIndex = 19;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblRightOrWrong
            // 
            this.lblRightOrWrong.AutoSize = true;
            this.lblRightOrWrong.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRightOrWrong.ForeColor = System.Drawing.Color.Teal;
            this.lblRightOrWrong.Location = new System.Drawing.Point(1599, 1318);
            this.lblRightOrWrong.Name = "lblRightOrWrong";
            this.lblRightOrWrong.Size = new System.Drawing.Size(154, 61);
            this.lblRightOrWrong.TabIndex = 20;
            this.lblRightOrWrong.Text = "Right";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(2326, 1455);
            this.Controls.Add(this.lblRightOrWrong);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.txtReadAnswer);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblOp);
            this.Controls.Add(this.lblNum2);
            this.Controls.Add(this.lblNum1);
            this.Controls.Add(this.lblQuestionNum);
            this.Controls.Add(this.cbLevel);
            this.Controls.Add(this.cbOp);
            this.Controls.Add(this.btnStartGame);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNumOfQuestions);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNumOfQuestions;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnStartGame;
        private System.Windows.Forms.ComboBox cbOp;
        private System.Windows.Forms.ComboBox cbLevel;
        private System.Windows.Forms.Label lblQuestionNum;
        private System.Windows.Forms.Label lblNum1;
        private System.Windows.Forms.Label lblNum2;
        private System.Windows.Forms.Label lblOp;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnNext;
        public System.Windows.Forms.TextBox txtReadAnswer;
        private System.Windows.Forms.Label lblRightOrWrong;
    }
}

