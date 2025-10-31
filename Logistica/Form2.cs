using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Logistica
{
    public partial class Form2 : Form
    {
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string sql;
        public Form2()
        {
            InitializeComponent();
        }

        private void btn_entrar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validação básica
                if (string.IsNullOrWhiteSpace(box_usuario_login.Text) || string.IsNullOrWhiteSpace(box_senha_login.Text))
                {
                    MessageBox.Show("Preencha usuário e senha.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Conectar e verificar usuário
                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");

                string sql = "SELECT COUNT(*) FROM usuarios WHERE usuario = @USUARIO AND senha = @SENHA";
                comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@USUARIO", box_usuario_login.Text.Trim());
                comando.Parameters.AddWithValue("@SENHA", box_senha_login.Text);

                conexao.Open();
                int count = Convert.ToInt32(comando.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Aqui você coloca o que acontece após o login
                    Form1 CRUD = new Form1();
                    this.Hide();
                    CRUD.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha incorretos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    box_senha_login.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                comando?.Dispose();
                conexao?.Close();
            }
        }
        

        private void lb_naotemconta_Click(object sender, EventArgs e)
        {

        }

        private void box_usuario_login_TextChanged(object sender, EventArgs e)
        {

        }

        private void box_senha_login_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 formulario3 = new Form3();
            this.Hide();
            formulario3.ShowDialog();
        }

        private void lb_senha_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void lb_usuario_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
