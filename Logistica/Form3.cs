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
    public partial class Form3 : Form
    {
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string sql;
        public Form3()
        {
            InitializeComponent();
        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica se os campos obrigatórios estão preenchidos
                if (string.IsNullOrWhiteSpace(box_usuario_cadastro.Text) ||
                    string.IsNullOrWhiteSpace(box_senha_cadastro.Text) ||
                    string.IsNullOrWhiteSpace(box_confirmar_cad.Text))
                {
                    MessageBox.Show("Por favor, preencha todos os campos obrigatórios (Usuário, Senha e Confirmação de Senha).");
                    return;
                }

                // Verifica se as senhas coincidem
                if (box_senha_cadastro.Text != box_confirmar_cad.Text)
                {
                    MessageBox.Show("As senhas não coincidem!");
                    box_confirmar_cad.Text = "";
                    box_confirmar_cad.Focus();
                    return;
                }

                // Conexão e inserção no banco de dados
                conexao = new MySqlConnection("Server=localhost;Port=3306;Database=logistica;Uid=root;Pwd=;");

                // Primeiro verifica se o usuário já existe
                if (UsuarioJaExiste(box_usuario_cadastro.Text))
                {
                    MessageBox.Show("Usuário já existente!");
                    return;
                }

                // SQL para inserir o usuário na tabela usuarios
                sql = "INSERT INTO usuarios (usuario, senha) VALUES (@usuario, @senha)";

                comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@usuario", box_usuario_cadastro.Text);
                comando.Parameters.AddWithValue("@senha", box_senha_cadastro.Text);

                conexao.Open();
                comando.ExecuteNonQuery();

                MessageBox.Show("Cadastro realizado com sucesso!");
                Form2 login = new Form2();
                this.Hide();
                login.ShowDialog();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
            finally
            {
                // Limpeza dos recursos
                if (conexao != null && conexao.State == ConnectionState.Open)
                    conexao.Close();

                conexao = null;
                comando = null;
            }
        }

        private bool UsuarioJaExiste(string usuario)
        {
            MySqlConnection conexaoTemp = null;
            MySqlCommand comandoTemp = null;

            try
            {
                conexaoTemp = new MySqlConnection("Server=localhost;Port=3306;Database=logistica;Uid=root;Pwd=;");
                string sqlVerificar = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario";

                comandoTemp = new MySqlCommand(sqlVerificar, conexaoTemp);
                comandoTemp.Parameters.AddWithValue("@usuario", usuario);

                conexaoTemp.Open();
                int count = Convert.ToInt32(comandoTemp.ExecuteScalar());

                return count > 0;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                if (conexaoTemp != null && conexaoTemp.State == ConnectionState.Open)
                    conexaoTemp.Close();

                conexaoTemp = null;
                comandoTemp = null;
            }
        }

        private void LimparCampos()
        {
            box_usuario_cadastro.Text = "";
            box_senha_cadastro.Text = "";
            box_confirmar_cad.Text = "";
            box_usuario_cadastro.Focus();
        }
    }
    }

