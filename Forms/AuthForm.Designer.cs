namespace ExamDemo1302.Forms
{
    partial class AuthForm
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
            loginBtn = new Button();
            passBox = new TextBox();
            loginBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            guestBtn = new Button();
            exitBtn = new Button();
            SuspendLayout();
            // 
            // loginBtn
            // 
            loginBtn.Location = new Point(364, 257);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(117, 30);
            loginBtn.TabIndex = 0;
            loginBtn.Text = "Войти";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += loginBtn_Click;
            // 
            // passBox
            // 
            passBox.Location = new Point(364, 186);
            passBox.Name = "passBox";
            passBox.Size = new Size(117, 23);
            passBox.TabIndex = 1;
            // 
            // loginBox
            // 
            loginBox.Location = new Point(364, 142);
            loginBox.Name = "loginBox";
            loginBox.Size = new Size(117, 23);
            loginBox.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(368, 115);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 3;
            label1.Text = "Введите лошин:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(368, 168);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 4;
            label2.Text = "Введите паро";
            // 
            // guestBtn
            // 
            guestBtn.Location = new Point(629, 389);
            guestBtn.Name = "guestBtn";
            guestBtn.Size = new Size(159, 23);
            guestBtn.TabIndex = 5;
            guestBtn.Text = "Ввоти, как гость";
            guestBtn.UseVisualStyleBackColor = true;
            guestBtn.Click += guestBtn_Click;
            // 
            // exitBtn
            // 
            exitBtn.Location = new Point(629, 418);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(154, 23);
            exitBtn.TabIndex = 6;
            exitBtn.Text = "Выйти";
            exitBtn.UseVisualStyleBackColor = true;
            exitBtn.Click += exitBtn_Click;
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(exitBtn);
            Controls.Add(guestBtn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(loginBox);
            Controls.Add(passBox);
            Controls.Add(loginBtn);
            Name = "AuthForm";
            Text = "AuthForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginBtn;
        private TextBox passBox;
        private TextBox loginBox;
        private Label label1;
        private Label label2;
        private Button guestBtn;
        private Button exitBtn;
    }
}