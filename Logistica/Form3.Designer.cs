namespace Logistica
{
    partial class Form3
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
            this.btn_cadastrar = new System.Windows.Forms.Button();
            this.box_confirmar_cad = new System.Windows.Forms.TextBox();
            this.box_confirmar = new System.Windows.Forms.Label();
            this.box_senha_cadastro = new System.Windows.Forms.TextBox();
            this.box_usuario_cadastro = new System.Windows.Forms.TextBox();
            this.box_senha = new System.Windows.Forms.Label();
            this.lb_usuario = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_cadastrar
            // 
            this.btn_cadastrar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_cadastrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cadastrar.ForeColor = System.Drawing.SystemColors.Window;
            this.btn_cadastrar.Location = new System.Drawing.Point(251, 312);
            this.btn_cadastrar.Name = "btn_cadastrar";
            this.btn_cadastrar.Size = new System.Drawing.Size(75, 36);
            this.btn_cadastrar.TabIndex = 13;
            this.btn_cadastrar.Text = "Cadastrar";
            this.btn_cadastrar.UseVisualStyleBackColor = false;
            this.btn_cadastrar.Click += new System.EventHandler(this.btn_cadastrar_Click);
            // 
            // box_confirmar_cad
            // 
            this.box_confirmar_cad.Location = new System.Drawing.Point(152, 259);
            this.box_confirmar_cad.Name = "box_confirmar_cad";
            this.box_confirmar_cad.Size = new System.Drawing.Size(290, 20);
            this.box_confirmar_cad.TabIndex = 12;
            // 
            // box_confirmar
            // 
            this.box_confirmar.AutoSize = true;
            this.box_confirmar.Location = new System.Drawing.Point(149, 243);
            this.box_confirmar.Name = "box_confirmar";
            this.box_confirmar.Size = new System.Drawing.Size(85, 13);
            this.box_confirmar.TabIndex = 11;
            this.box_confirmar.Text = "Confirmar Senha";
            // 
            // box_senha_cadastro
            // 
            this.box_senha_cadastro.Location = new System.Drawing.Point(152, 187);
            this.box_senha_cadastro.Name = "box_senha_cadastro";
            this.box_senha_cadastro.Size = new System.Drawing.Size(290, 20);
            this.box_senha_cadastro.TabIndex = 10;
            // 
            // box_usuario_cadastro
            // 
            this.box_usuario_cadastro.Location = new System.Drawing.Point(152, 122);
            this.box_usuario_cadastro.Name = "box_usuario_cadastro";
            this.box_usuario_cadastro.Size = new System.Drawing.Size(290, 20);
            this.box_usuario_cadastro.TabIndex = 9;
            // 
            // box_senha
            // 
            this.box_senha.AutoSize = true;
            this.box_senha.Location = new System.Drawing.Point(149, 171);
            this.box_senha.Name = "box_senha";
            this.box_senha.Size = new System.Drawing.Size(38, 13);
            this.box_senha.TabIndex = 8;
            this.box_senha.Text = "Senha";
            // 
            // lb_usuario
            // 
            this.lb_usuario.AutoSize = true;
            this.lb_usuario.Location = new System.Drawing.Point(149, 106);
            this.lb_usuario.Name = "lb_usuario";
            this.lb_usuario.Size = new System.Drawing.Size(43, 13);
            this.lb_usuario.TabIndex = 7;
            this.lb_usuario.Text = "Usuario";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(607, 450);
            this.Controls.Add(this.btn_cadastrar);
            this.Controls.Add(this.box_confirmar_cad);
            this.Controls.Add(this.box_confirmar);
            this.Controls.Add(this.box_senha_cadastro);
            this.Controls.Add(this.box_usuario_cadastro);
            this.Controls.Add(this.box_senha);
            this.Controls.Add(this.lb_usuario);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_cadastrar;
        private System.Windows.Forms.TextBox box_confirmar_cad;
        private System.Windows.Forms.Label box_confirmar;
        private System.Windows.Forms.TextBox box_senha_cadastro;
        private System.Windows.Forms.TextBox box_usuario_cadastro;
        private System.Windows.Forms.Label box_senha;
        private System.Windows.Forms.Label lb_usuario;
    }
}