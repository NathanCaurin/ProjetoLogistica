using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;

namespace Logistica
{
    public partial class Form1 : Form
    {
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string sql;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(box_modelo_veiculo.Text) ||
                string.IsNullOrWhiteSpace(box_placa_veiculo.Text) ||
                string.IsNullOrWhiteSpace(box_consumo_medio.Text) ||
                string.IsNullOrWhiteSpace(box_carga_maxima.Text))
            {
                // Se qualquer um dos campos estiver vazio, exibe uma mensagem de alerta.
                MessageBox.Show("Por favor, preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // O 'return' para a execução do método aqui. O código abaixo não será executado.
                return;
            }

            // Se o código chegou até aqui, significa que todos os campos estão preenchidos.
            try
            {
                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");
                sql = "INSERT INTO veiculo (veiculoID, Modelo, Placa, Consumo_medio, Carga_maxima) VALUES (@VEICULOID, @MODELO, @PLACA, @CONSUMO_MEDIO, @CARGA_MAXIMA)";
                comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@VEICULOID", box_veiculo_id.Text);
                comando.Parameters.AddWithValue("@MODELO", box_modelo_veiculo.Text);
                comando.Parameters.AddWithValue("@PLACA", box_placa_veiculo.Text);
                comando.Parameters.AddWithValue("@CONSUMO_MEDIO", box_consumo_medio.Text);
                comando.Parameters.AddWithValue("@CARGA_MAXIMA", box_carga_maxima.Text);

                conexao.Open();
                comando.ExecuteNonQuery();

                // Mensagem de sucesso e limpeza dos campos
                MessageBox.Show("Veículo cadastrado com sucesso!");

                box_veiculo_id.Clear();
                box_modelo_veiculo.Clear();
                box_placa_veiculo.Clear();
                box_consumo_medio.Clear();
                box_carga_maxima.Clear();

                this.box_veiculo_id.Focus(); // Coloca o foco no campo veiculoID para o próximo registro
            }
            catch (Exception ex)
            {
                // Mostra uma mensagem de erro específica se algo der errado no banco de dados.
                MessageBox.Show("Ocorreu um erro ao cadastrar o veículo: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Garante que a conexão com o banco seja fechada, mesmo que tenha ocorrido um erro.
                conexao?.Close();
                conexao = null;
                comando = null;
            }
        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(box_veiculo_id.Text))
            {
                // Se estiver vazio, avisa o usuário e para a execução.
                MessageBox.Show("Por favor, informe o código do cliente que deseja excluir.", "Código Necessário", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                box_veiculo_id.Focus(); // Coloca o foco no campo para o usuário preencher.
                return; // Sai do método.
            }

            // 2. CONFIRMAÇÃO DO USUÁRIO: Pergunta se ele realmente quer excluir.
            // Agora com botões de Sim/Não para uma ação real do usuário.
            DialogResult resultado = MessageBox.Show("Tem certeza que deseja excluir este cliente?",
                                                      "Confirmar Exclusão",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

            // 3. VERIFICA A RESPOSTA: O código só continua se o usuário clicar em "Sim".
            if (resultado == DialogResult.Yes)
            {
                try
                {
                    conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=db_cliente;Uid=root;Pwd=");
                    sql = "DELETE FROM CLIENTE WHERE CODIGO = @CODIGO;";
                    comando = new MySqlCommand(sql, conexao);
                    comando.Parameters.AddWithValue("@CODIGO", box_veiculo_id.Text);

                    conexao.Open();
                    int linhasAfetadas = comando.ExecuteNonQuery(); // Captura o número de linhas afetadas

                    // 4. VERIFICA SE ALGO FOI REALMENTE EXCLUÍDO
                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Limpa todos os campos após a exclusão
                        box_veiculo_id.Clear();
                        box_modelo_veiculo.Clear();
                        box_placa_veiculo.Clear();
                        box_consumo_medio.Clear();
                        box_carga_maxima.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum cliente encontrado com o código informado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocorreu um erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // O 'finally' executa sempre, garantindo que a conexão seja fechada.
                    conexao?.Close();
                    conexao = null;
                    comando = null;
                }
            }
            // Se o usuário clicar em "Não", nada acontece.


            try
            {
                MessageBox.Show("Tem certeza que deseja Excluir?");
                box_veiculo_id.Focus();

                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=db_cliente;Uid=root;Pwd=");
                sql = "DELETE FROM CLIENTE WHERE CODIGO = @CODIGO;";

                comando = new MySqlCommand(sql, conexao);

                comando.Parameters.AddWithValue("@CODIGO", box_veiculo_id.Text);
                //comando . Parameters. AddWithValue("@NOME", textNome. Text);
                //comando.Parameters.AddWithValue("@TELEFONE", textTele.Text);

                conexao.Open();

                comando.ExecuteNonQuery();

                MessageBox.Show("Cadastro Excluido!");

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

            finally
            {
                MessageBox.Show("Excluido com sucesso!");
                conexao?.Close();
                conexao = null;
                comando = null;

                box_veiculo_id.Text = "";
            }
        }
        

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void box_modelo_veiculo_TextChanged(object sender, EventArgs e)
        {

        }

        private void box_carga_maxima_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(box_nome_motorista.Text) ||
                string.IsNullOrWhiteSpace(box_cnh_motorista.Text) ||
                string.IsNullOrWhiteSpace(box_tel_motorista.Text))
            {
                // Se qualquer um dos campos estiver vazio, exibe uma mensagem de alerta.
                MessageBox.Show("Por favor, preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // O 'return' para a execução do método aqui. O código abaixo não será executado.
                return;
            }

            // Se o código chegou até aqui, significa que todos os campos estão preenchidos.
            try
            {
                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");
                sql = "INSERT INTO motorista (MotoristaID, Nome, CNH, Telefone) VALUES (@MOTORISTAID, @NOME, @CNH, @TELEFONE)";
                comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@MOTORISTAID", box_motorista_id.Text);
                comando.Parameters.AddWithValue("@NOME", box_nome_motorista.Text);
                comando.Parameters.AddWithValue("@CNH", box_cnh_motorista.Text);
                comando.Parameters.AddWithValue("@TELEFONE", box_tel_motorista.Text);

                conexao.Open();
                comando.ExecuteNonQuery();

                // Mensagem de sucesso e limpeza dos campos
                MessageBox.Show("Motorista cadastrado com sucesso!");

                box_motorista_id.Clear();
                box_nome_motorista.Clear();
                box_cnh_motorista.Clear();
                box_tel_motorista.Clear();

                this.box_motorista_id.Focus(); // Coloca o foco no campo Motorista ID para o próximo registro
            }
            catch (Exception ex)
            {
                // Mostra uma mensagem de erro específica se algo der errado no banco de dados.
                MessageBox.Show("Ocorreu um erro ao cadastrar o motorista: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Garante que a conexão com o banco seja fechada, mesmo que tenha ocorrido um erro.
                conexao?.Close();
                conexao = null;
                comando = null;
            }
        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(box_origem_rota.Text) ||
                string.IsNullOrWhiteSpace(box_destino_rota.Text) ||
                string.IsNullOrWhiteSpace(box_distancia_rota.Text))
            {
                // Se qualquer um dos campos estiver vazio, exibe uma mensagem de alerta.
                MessageBox.Show("Por favor, preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // O 'return' para a execução do método aqui. O código abaixo não será executado.
                return;
            }

            // Se o código chegou até aqui, significa que todos os campos estão preenchidos.
            try
            {
                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");
                sql = "INSERT INTO rota (RotaID, Origem, Destino, Distancia) VALUES (@ROTAID, @ORIGEM, @DESTINO, @DISTANCIA)";
                comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@ROTAID", box_rota_id.Text);
                comando.Parameters.AddWithValue("@ORIGEM", box_origem_rota.Text);
                comando.Parameters.AddWithValue("@DESTINO", box_destino_rota.Text);
                comando.Parameters.AddWithValue("@DISTANCIA", box_distancia_rota.Text);

                conexao.Open();
                comando.ExecuteNonQuery();

                // Mensagem de sucesso e limpeza dos campos
                MessageBox.Show("Rota cadastrada com sucesso!");

                box_rota_id.Clear();
                box_origem_rota.Clear();
                box_destino_rota.Clear();
                box_distancia_rota.Clear();

                this.box_rota_id.Focus(); // Coloca o foco no campo Rota ID para o próximo registro
            }
            catch (Exception ex)
            {
                // Mostra uma mensagem de erro específica se algo der errado no banco de dados.
                MessageBox.Show("Ocorreu um erro ao cadastrar a rota: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Garante que a conexão com o banco seja fechada, mesmo que tenha ocorrido um erro.
                conexao?.Close();
                conexao = null;
                comando = null;
            }
        }

        private void toolStripButton13_Click(object sender, EventArgs e)
        {
            if (
           
                string.IsNullOrWhiteSpace(box_combustivel_precomb.Text) ||
                string.IsNullOrWhiteSpace(dt_data_consulta_precomb.Text))
            {
                // Se qualquer um dos campos estiver vazio, exibe uma mensagem de alerta.
                MessageBox.Show("Por favor, preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // O 'return' para a execução do método aqui. O código abaixo não será executado.
                return;
            }

            // Se o código chegou até aqui, significa que todos os campos estão preenchidos.
            try
            {
                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");
                sql = "INSERT INTO preco_combustivel (precoID, combustivel, preco, data_consulta) VALUES (@PRECOID, @COMBUSTIVEL, @PRECO, @DATACONSULTA)";
                comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@PRECOID", box_combustivel_id.Text);
                comando.Parameters.AddWithValue("@COMBUSTIVEL", box_combustivel_precomb.Text);
                comando.Parameters.AddWithValue("@PRECO", box_precomb.Text);
                comando.Parameters.AddWithValue("@DATACONSULTA", Convert.ToDateTime (dt_data_consulta_precomb.Text));

                conexao.Open();
                comando.ExecuteNonQuery();

                // Mensagem de sucesso e limpeza dos campos
                MessageBox.Show("Preço de combustível cadastrado com sucesso!");

                box_combustivel_id.Clear();
                box_combustivel_precomb.Clear();
                box_precomb.Clear();
                

                this.box_combustivel_id.Focus(); // Coloca o foco no campo precoID para o próximo registro
            }
            catch (Exception ex)
            {
                // Mostra uma mensagem de erro específica se algo der errado no banco de dados.
                MessageBox.Show("Ocorreu um erro ao cadastrar o preço do combustível: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Garante que a conexão com o banco seja fechada, mesmo que tenha ocorrido um erro.
                conexao?.Close();
                conexao = null;
                comando = null;
            }
        }

        private void tab_viagem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton17_Click(object sender, EventArgs e)
        {
            if (
                
                string.IsNullOrWhiteSpace(dt_data_saida_viagem.Text) ||
                string.IsNullOrWhiteSpace(dt_data_chegada_viagem.Text) ||
                string.IsNullOrWhiteSpace(box_veiculo_viagem.Text) ||
                string.IsNullOrWhiteSpace(box_rota_viagem.Text) ||
                string.IsNullOrWhiteSpace(box_motorista.Text))
            {
                // Se qualquer um dos campos estiver vazio, exibe uma mensagem de alerta.
                MessageBox.Show("Por favor, preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // O 'return' para a execução do método aqui. O código abaixo não será executado.
                return;
            }

            // Se o código chegou até aqui, significa que todos os campos estão preenchidos.
            try
            {
                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");
                sql = "INSERT INTO viagem (viagemID, data_saida, data_chegada, veiculoID, rotaID, motoristaID) VALUES (@VIAGEMID, @DATASAIDA, @DATACHEGADA, @VEICULOID, @ROTAID, @MOTORISTAID)";
                comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@VIAGEMID", box_viagem_id.Text);
                comando.Parameters.AddWithValue("@DATASAIDA", Convert.ToDateTime (dt_data_saida_viagem.Text));
                comando.Parameters.AddWithValue("@DATACHEGADA", Convert.ToDateTime (dt_data_chegada_viagem.Text));
                comando.Parameters.AddWithValue("@VEICULOID", box_veiculo_viagem.Text);
                comando.Parameters.AddWithValue("@ROTAID", box_rota_viagem.Text);
                comando.Parameters.AddWithValue("@MOTORISTAID", box_motorista.Text);

                conexao.Open();
                comando.ExecuteNonQuery();

                // Mensagem de sucesso e limpeza dos campos
                MessageBox.Show("Viagem cadastrada com sucesso!");

                box_viagem_id.Clear();
                box_veiculo_viagem.Clear();
                box_rota_viagem.Clear();
                box_motorista.Clear();

                this.box_viagem_id.Focus(); // Coloca o foco no campo Viagem ID para o próximo registro
            }
            catch (Exception ex)
            {
                // Mostra uma mensagem de erro específica se algo der errado no banco de dados.
                MessageBox.Show("Ocorreu um erro ao cadastrar a viagem: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Garante que a conexão com o banco seja fechada, mesmo que tenha ocorrido um erro.
                conexao?.Close();
                conexao = null;
                comando = null;
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            try
            {


                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");

                sql = "SELECT * FROM VEICULO";
                da = new MySqlDataAdapter(sql, conexao);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvDados.DataSource = dt;

                conexao.Open();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;


            }

        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            try
            {


                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");

                sql = "SELECT * FROM MOTORISTA";
                da = new MySqlDataAdapter(sql, conexao);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvDados2.DataSource = dt;

                conexao.Open();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;


            }

        }

        private void toolStripButton11_Click(object sender, EventArgs e)
        {
            try
            {


                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");

                sql = "SELECT * FROM ROTA";
                da = new MySqlDataAdapter(sql, conexao);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvDados3.DataSource = dt;

                conexao.Open();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;


            }

        }

        private void toolStripButton15_Click(object sender, EventArgs e)
        {

            try
            {


                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");

                sql = "SELECT * FROM PRECO_COMBUSTIVEL";
                da = new MySqlDataAdapter(sql, conexao);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvDados4.DataSource = dt;

                conexao.Open();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;


            }

        }

        private void toolStripButton19_Click(object sender, EventArgs e)
        {
            try
            {


                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=logistica;Uid=root;Pwd=");

                sql = "SELECT * FROM VIAGEM";
                da = new MySqlDataAdapter(sql, conexao);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvDados5.DataSource = dt;

                conexao.Open();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;


            }

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=Localhost; Port=3306;Database=Logistica;Uid=root;Pwd=");
                sql = "UPDATE veiculo SET modelo = @MODELO, placa = @PLACA, consumo_medio = @CONSUMO_MEDIO, carga_maxima = @CARGA_MAXIMA WHERE veiculoID = @VEICULOID;";
                comando = new MySqlCommand(sql, conexao);

                comando.Parameters.AddWithValue("@VEICULOID", box_veiculo_id.Text);
                comando.Parameters.AddWithValue("@MODELO", box_modelo_veiculo.Text);
                comando.Parameters.AddWithValue("@PLACA", box_placa_veiculo.Text);
                comando.Parameters.AddWithValue("@CONSUMOMEDIO", box_consumo_medio.Text);
                comando.Parameters.AddWithValue("@CARGAMAXIMA", box_carga_maxima.Text);

                conexao.Open();

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {


                MessageBox.Show(ex.Message);

            }
            finally
            {

                MessageBox.Show("Edição Realizada com Sucesso!");
                conexao.Close();
                conexao = null;
                comando = null;

            }
        }
    }
    }

    

    

    
    
    

