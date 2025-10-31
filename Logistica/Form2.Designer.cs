namespace Logistica
{
    partial class Form2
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
            this.btn_entrar = new System.Windows.Forms.Button();
            this.lb_naotemconta = new System.Windows.Forms.Label();
            this.box_usuario_login = new System.Windows.Forms.TextBox();
            this.box_senha_login = new System.Windows.Forms.TextBox();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.lb_senha = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.lb_usuario = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_entrar
            // 
            this.btn_entrar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_entrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_entrar.ForeColor = System.Drawing.SystemColors.Window;
            this.btn_entrar.Location = new System.Drawing.Point(259, 338);
            this.btn_entrar.Name = "btn_entrar";
            this.btn_entrar.Size = new System.Drawing.Size(75, 33);
            this.btn_entrar.TabIndex = 15;
            this.btn_entrar.Text = "Entrar";
            this.btn_entrar.UseVisualStyleBackColor = false;
            this.btn_entrar.Click += new System.EventHandler(this.btn_entrar_Click);
            // 
            // lb_naotemconta
            // 
            this.lb_naotemconta.AutoSize = true;
            this.lb_naotemconta.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lb_naotemconta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_naotemconta.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lb_naotemconta.Location = new System.Drawing.Point(195, 388);
            this.lb_naotemconta.Name = "lb_naotemconta";
            this.lb_naotemconta.Size = new System.Drawing.Size(130, 16);
            this.lb_naotemconta.TabIndex = 14;
            this.lb_naotemconta.Text = "Não tem uma conta?";
            this.lb_naotemconta.Click += new System.EventHandler(this.lb_naotemconta_Click);
            // 
            // box_usuario_login
            // 
            this.box_usuario_login.Location = new System.Drawing.Point(174, 222);
            this.box_usuario_login.Name = "box_usuario_login";
            this.box_usuario_login.Size = new System.Drawing.Size(260, 20);
            this.box_usuario_login.TabIndex = 13;
            this.box_usuario_login.TextChanged += new System.EventHandler(this.box_usuario_login_TextChanged);
            // 
            // box_senha_login
            // 
            this.box_senha_login.Location = new System.Drawing.Point(174, 284);
            this.box_senha_login.Name = "box_senha_login";
            this.box_senha_login.Size = new System.Drawing.Size(260, 20);
            this.box_senha_login.TabIndex = 12;
            this.box_senha_login.UseSystemPasswordChar = true;
            this.box_senha_login.TextChanged += new System.EventHandler(this.box_senha_login_TextChanged);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.linkLabel2.Location = new System.Drawing.Point(322, 388);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(73, 16);
            this.linkLabel2.TabIndex = 11;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Criar Conta";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // lb_senha
            // 
            this.lb_senha.AutoSize = true;
            this.lb_senha.Location = new System.Drawing.Point(171, 268);
            this.lb_senha.Name = "lb_senha";
            this.lb_senha.Size = new System.Drawing.Size(38, 13);
            this.lb_senha.TabIndex = 10;
            this.lb_senha.Text = "Senha";
            this.lb_senha.Click += new System.EventHandler(this.lb_senha_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(195, 329);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(0, 13);
            this.linkLabel1.TabIndex = 9;
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // lb_usuario
            // 
            this.lb_usuario.AutoSize = true;
            this.lb_usuario.Location = new System.Drawing.Point(171, 206);
            this.lb_usuario.Name = "lb_usuario";
            this.lb_usuario.Size = new System.Drawing.Size(43, 13);
            this.lb_usuario.TabIndex = 8;
            this.lb_usuario.Text = "Usuário";
            this.lb_usuario.Click += new System.EventHandler(this.lb_usuario_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Logistica.Properties.Resources.jadlog_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(148, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(302, 153);
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(607, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_entrar);
            this.Controls.Add(this.lb_naotemconta);
            this.Controls.Add(this.box_usuario_login);
            this.Controls.Add(this.box_senha_login);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.lb_senha);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.lb_usuario);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_entrar;
        private System.Windows.Forms.Label lb_naotemconta;
        private System.Windows.Forms.TextBox box_usuario_login;
        private System.Windows.Forms.TextBox box_senha_login;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.Label lb_senha;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Label lb_usuario;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}