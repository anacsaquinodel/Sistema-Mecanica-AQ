namespace SistemaMecanicaACQ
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
            lblLogin = new Label();
            lblSenha = new Label();
            txtLogin = new TextBox();
            txtSenha = new TextBox();
            bntEntrar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Window;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(229, 61);
            label1.Name = "label1";
            label1.Size = new Size(203, 30);
            label1.TabIndex = 0;
            label1.Text = "Acessar a sua conta ";
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.BackColor = SystemColors.Window;
            lblLogin.Font = new Font("Segoe UI", 12F);
            lblLogin.Location = new Point(155, 141);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(52, 21);
            lblLogin.TabIndex = 2;
            lblLogin.Text = "Login:";
            lblLogin.Click += label2_Click;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.BackColor = SystemColors.Window;
            lblSenha.Font = new Font("Segoe UI", 12F);
            lblSenha.Location = new Point(155, 183);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(56, 21);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "Senha:";
            lblSenha.Click += label3_Click;
            // 
            // txtLogin
            // 
            txtLogin.Font = new Font("Segoe UI", 12F);
            txtLogin.Location = new Point(223, 138);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(251, 29);
            txtLogin.TabIndex = 4;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 12F);
            txtSenha.Location = new Point(223, 180);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(251, 29);
            txtSenha.TabIndex = 5;
            // 
            // bntEntrar
            // 
            bntEntrar.Location = new Point(229, 267);
            bntEntrar.Name = "bntEntrar";
            bntEntrar.Size = new Size(169, 46);
            bntEntrar.TabIndex = 6;
            bntEntrar.Text = "Entrar";
            bntEntrar.UseVisualStyleBackColor = true;
            bntEntrar.Click += bntEntrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(652, 450);
            Controls.Add(bntEntrar);
            Controls.Add(txtSenha);
            Controls.Add(txtLogin);
            Controls.Add(lblSenha);
            Controls.Add(lblLogin);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Label lblLogin;
        private Label lblSenha;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Button bntEntrar;
    }
}
