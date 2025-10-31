namespace Logistica
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.box_veiculo_id = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.box_modelo_veiculo = new System.Windows.Forms.TextBox();
            this.box_placa_veiculo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.box_consumo_medio = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_veiculo = new System.Windows.Forms.TabPage();
            this.dgvDados = new System.Windows.Forms.DataGridView();
            this.box_carga_maxima = new System.Windows.Forms.TextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.tab_motorista = new System.Windows.Forms.TabPage();
            this.dgvDados2 = new System.Windows.Forms.DataGridView();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton6 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton7 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton8 = new System.Windows.Forms.ToolStripButton();
            this.box_tel_motorista = new System.Windows.Forms.MaskedTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.box_motorista_id = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.box_nome_motorista = new System.Windows.Forms.TextBox();
            this.box_cnh_motorista = new System.Windows.Forms.TextBox();
            this.tab_rota = new System.Windows.Forms.TabPage();
            this.dgvDados3 = new System.Windows.Forms.DataGridView();
            this.toolStrip3 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton9 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton10 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton11 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton12 = new System.Windows.Forms.ToolStripButton();
            this.label11 = new System.Windows.Forms.Label();
            this.box_distancia_rota = new System.Windows.Forms.TextBox();
            this.box_rota_id = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.box_origem_rota = new System.Windows.Forms.TextBox();
            this.box_destino_rota = new System.Windows.Forms.TextBox();
            this.tab_preço_comb = new System.Windows.Forms.TabPage();
            this.dgvDados4 = new System.Windows.Forms.DataGridView();
            this.toolStrip4 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton13 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton14 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton15 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton16 = new System.Windows.Forms.ToolStripButton();
            this.dt_data_consulta_precomb = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.box_combustivel_id = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.box_combustivel_precomb = new System.Windows.Forms.TextBox();
            this.box_precomb = new System.Windows.Forms.TextBox();
            this.tab_viagem = new System.Windows.Forms.TabPage();
            this.dgvDados5 = new System.Windows.Forms.DataGridView();
            this.toolStrip5 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton17 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton18 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton19 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton20 = new System.Windows.Forms.ToolStripButton();
            this.box_motorista = new System.Windows.Forms.TextBox();
            this.dt_data_chegada_viagem = new System.Windows.Forms.DateTimePicker();
            this.dt_data_saida_viagem = new System.Windows.Forms.DateTimePicker();
            this.box_rota_viagem = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.box_veiculo_viagem = new System.Windows.Forms.TextBox();
            this.box_viagem_id = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tab_veiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.tab_motorista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados2)).BeginInit();
            this.toolStrip2.SuspendLayout();
            this.tab_rota.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados3)).BeginInit();
            this.toolStrip3.SuspendLayout();
            this.tab_preço_comb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados4)).BeginInit();
            this.toolStrip4.SuspendLayout();
            this.tab_viagem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados5)).BeginInit();
            this.toolStrip5.SuspendLayout();
            this.SuspendLayout();
            // 
            // box_veiculo_id
            // 
            this.box_veiculo_id.Location = new System.Drawing.Point(85, 110);
            this.box_veiculo_id.Name = "box_veiculo_id";
            this.box_veiculo_id.Size = new System.Drawing.Size(52, 20);
            this.box_veiculo_id.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Veiculo ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Modelo Veiculo:";
            // 
            // box_modelo_veiculo
            // 
            this.box_modelo_veiculo.Location = new System.Drawing.Point(119, 142);
            this.box_modelo_veiculo.Name = "box_modelo_veiculo";
            this.box_modelo_veiculo.Size = new System.Drawing.Size(127, 20);
            this.box_modelo_veiculo.TabIndex = 4;
            this.box_modelo_veiculo.TextChanged += new System.EventHandler(this.box_modelo_veiculo_TextChanged);
            // 
            // box_placa_veiculo
            // 
            this.box_placa_veiculo.Location = new System.Drawing.Point(126, 176);
            this.box_placa_veiculo.Name = "box_placa_veiculo";
            this.box_placa_veiculo.Size = new System.Drawing.Size(77, 20);
            this.box_placa_veiculo.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Placa do Veiculo:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 212);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Consumo Medio (Km/L):";
            // 
            // box_consumo_medio
            // 
            this.box_consumo_medio.Location = new System.Drawing.Point(148, 209);
            this.box_consumo_medio.Name = "box_consumo_medio";
            this.box_consumo_medio.Size = new System.Drawing.Size(36, 20);
            this.box_consumo_medio.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Carga Máxima (Kg):";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_veiculo);
            this.tabControl1.Controls.Add(this.tab_motorista);
            this.tabControl1.Controls.Add(this.tab_rota);
            this.tabControl1.Controls.Add(this.tab_preço_comb);
            this.tabControl1.Controls.Add(this.tab_viagem);
            this.tabControl1.Location = new System.Drawing.Point(3, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(794, 426);
            this.tabControl1.TabIndex = 11;
            // 
            // tab_veiculo
            // 
            this.tab_veiculo.Controls.Add(this.dgvDados);
            this.tab_veiculo.Controls.Add(this.box_carga_maxima);
            this.tab_veiculo.Controls.Add(this.toolStrip1);
            this.tab_veiculo.Controls.Add(this.label3);
            this.tab_veiculo.Controls.Add(this.box_veiculo_id);
            this.tab_veiculo.Controls.Add(this.label5);
            this.tab_veiculo.Controls.Add(this.label1);
            this.tab_veiculo.Controls.Add(this.box_consumo_medio);
            this.tab_veiculo.Controls.Add(this.label2);
            this.tab_veiculo.Controls.Add(this.label4);
            this.tab_veiculo.Controls.Add(this.box_modelo_veiculo);
            this.tab_veiculo.Controls.Add(this.box_placa_veiculo);
            this.tab_veiculo.Location = new System.Drawing.Point(4, 22);
            this.tab_veiculo.Name = "tab_veiculo";
            this.tab_veiculo.Padding = new System.Windows.Forms.Padding(3);
            this.tab_veiculo.Size = new System.Drawing.Size(786, 400);
            this.tab_veiculo.TabIndex = 0;
            this.tab_veiculo.Text = "Veículo";
            this.tab_veiculo.UseVisualStyleBackColor = true;
            // 
            // dgvDados
            // 
            this.dgvDados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDados.Location = new System.Drawing.Point(291, 3);
            this.dgvDados.Name = "dgvDados";
            this.dgvDados.Size = new System.Drawing.Size(492, 391);
            this.dgvDados.TabIndex = 13;
            // 
            // box_carga_maxima
            // 
            this.box_carga_maxima.Location = new System.Drawing.Point(126, 239);
            this.box_carga_maxima.Name = "box_carga_maxima";
            this.box_carga_maxima.Size = new System.Drawing.Size(77, 20);
            this.box_carga_maxima.TabIndex = 12;
            this.box_carga_maxima.TextChanged += new System.EventHandler(this.box_carga_maxima_TextChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripButton4});
            this.toolStrip1.Location = new System.Drawing.Point(3, 3);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(780, 47);
            this.toolStrip1.TabIndex = 11;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip1_ItemClicked);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton1.Text = "toolStripButton1";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton2.Text = "toolStripButton2";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton3.Text = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton4.Text = "toolStripButton4";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // tab_motorista
            // 
            this.tab_motorista.Controls.Add(this.dgvDados2);
            this.tab_motorista.Controls.Add(this.toolStrip2);
            this.tab_motorista.Controls.Add(this.box_tel_motorista);
            this.tab_motorista.Controls.Add(this.label6);
            this.tab_motorista.Controls.Add(this.box_motorista_id);
            this.tab_motorista.Controls.Add(this.label7);
            this.tab_motorista.Controls.Add(this.label8);
            this.tab_motorista.Controls.Add(this.label9);
            this.tab_motorista.Controls.Add(this.label10);
            this.tab_motorista.Controls.Add(this.box_nome_motorista);
            this.tab_motorista.Controls.Add(this.box_cnh_motorista);
            this.tab_motorista.Location = new System.Drawing.Point(4, 22);
            this.tab_motorista.Name = "tab_motorista";
            this.tab_motorista.Padding = new System.Windows.Forms.Padding(3);
            this.tab_motorista.Size = new System.Drawing.Size(786, 400);
            this.tab_motorista.TabIndex = 1;
            this.tab_motorista.Text = "Motorista";
            this.tab_motorista.UseVisualStyleBackColor = true;
            // 
            // dgvDados2
            // 
            this.dgvDados2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDados2.Location = new System.Drawing.Point(289, 3);
            this.dgvDados2.Name = "dgvDados2";
            this.dgvDados2.Size = new System.Drawing.Size(497, 397);
            this.dgvDados2.TabIndex = 24;
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton5,
            this.toolStripButton6,
            this.toolStripButton7,
            this.toolStripButton8});
            this.toolStrip2.Location = new System.Drawing.Point(3, 3);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(780, 47);
            this.toolStrip2.TabIndex = 23;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton5.Text = "toolStripButton1";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton5_Click);
            // 
            // toolStripButton6
            // 
            this.toolStripButton6.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton6.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton6.Image")));
            this.toolStripButton6.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton6.Name = "toolStripButton6";
            this.toolStripButton6.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton6.Text = "toolStripButton2";
            // 
            // toolStripButton7
            // 
            this.toolStripButton7.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton7.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton7.Image")));
            this.toolStripButton7.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton7.Name = "toolStripButton7";
            this.toolStripButton7.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton7.Text = "toolStripButton3";
            this.toolStripButton7.Click += new System.EventHandler(this.toolStripButton7_Click);
            // 
            // toolStripButton8
            // 
            this.toolStripButton8.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton8.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton8.Image")));
            this.toolStripButton8.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton8.Name = "toolStripButton8";
            this.toolStripButton8.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton8.Text = "toolStripButton4";
            // 
            // box_tel_motorista
            // 
            this.box_tel_motorista.Location = new System.Drawing.Point(102, 214);
            this.box_tel_motorista.Mask = "(99) 00000-0000";
            this.box_tel_motorista.Name = "box_tel_motorista";
            this.box_tel_motorista.Size = new System.Drawing.Size(100, 20);
            this.box_tel_motorista.TabIndex = 22;
            this.box_tel_motorista.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.maskedTextBox2_MaskInputRejected);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 184);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 13);
            this.label6.TabIndex = 16;
            this.label6.Text = "CNH do Motorista:";
            // 
            // box_motorista_id
            // 
            this.box_motorista_id.Location = new System.Drawing.Point(102, 115);
            this.box_motorista_id.Name = "box_motorista_id";
            this.box_motorista_id.Size = new System.Drawing.Size(52, 20);
            this.box_motorista_id.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(33, 217);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Tel Motorista:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(33, 118);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Motorista ID:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(33, 150);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(99, 13);
            this.label9.TabIndex = 13;
            this.label9.Text = "Nome do Motorista:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(33, 217);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 13);
            this.label10.TabIndex = 17;
            // 
            // box_nome_motorista
            // 
            this.box_nome_motorista.Location = new System.Drawing.Point(129, 147);
            this.box_nome_motorista.Name = "box_nome_motorista";
            this.box_nome_motorista.Size = new System.Drawing.Size(127, 20);
            this.box_nome_motorista.TabIndex = 14;
            this.box_nome_motorista.TextChanged += new System.EventHandler(this.textBox9_TextChanged);
            // 
            // box_cnh_motorista
            // 
            this.box_cnh_motorista.Location = new System.Drawing.Point(129, 181);
            this.box_cnh_motorista.MaxLength = 11;
            this.box_cnh_motorista.Name = "box_cnh_motorista";
            this.box_cnh_motorista.Size = new System.Drawing.Size(77, 20);
            this.box_cnh_motorista.TabIndex = 15;
            // 
            // tab_rota
            // 
            this.tab_rota.Controls.Add(this.dgvDados3);
            this.tab_rota.Controls.Add(this.toolStrip3);
            this.tab_rota.Controls.Add(this.label11);
            this.tab_rota.Controls.Add(this.box_distancia_rota);
            this.tab_rota.Controls.Add(this.box_rota_id);
            this.tab_rota.Controls.Add(this.label12);
            this.tab_rota.Controls.Add(this.label13);
            this.tab_rota.Controls.Add(this.label14);
            this.tab_rota.Controls.Add(this.box_origem_rota);
            this.tab_rota.Controls.Add(this.box_destino_rota);
            this.tab_rota.Location = new System.Drawing.Point(4, 22);
            this.tab_rota.Name = "tab_rota";
            this.tab_rota.Padding = new System.Windows.Forms.Padding(3);
            this.tab_rota.Size = new System.Drawing.Size(786, 400);
            this.tab_rota.TabIndex = 2;
            this.tab_rota.Text = "Rota";
            this.tab_rota.UseVisualStyleBackColor = true;
            // 
            // dgvDados3
            // 
            this.dgvDados3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDados3.Location = new System.Drawing.Point(290, 3);
            this.dgvDados3.Name = "dgvDados3";
            this.dgvDados3.Size = new System.Drawing.Size(496, 397);
            this.dgvDados3.TabIndex = 30;
            // 
            // toolStrip3
            // 
            this.toolStrip3.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.toolStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton9,
            this.toolStripButton10,
            this.toolStripButton11,
            this.toolStripButton12});
            this.toolStrip3.Location = new System.Drawing.Point(3, 3);
            this.toolStrip3.Name = "toolStrip3";
            this.toolStrip3.Size = new System.Drawing.Size(780, 47);
            this.toolStrip3.TabIndex = 29;
            this.toolStrip3.Text = "toolStrip3";
            // 
            // toolStripButton9
            // 
            this.toolStripButton9.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton9.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton9.Image")));
            this.toolStripButton9.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton9.Name = "toolStripButton9";
            this.toolStripButton9.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton9.Text = "toolStripButton1";
            this.toolStripButton9.Click += new System.EventHandler(this.toolStripButton9_Click);
            // 
            // toolStripButton10
            // 
            this.toolStripButton10.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton10.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton10.Image")));
            this.toolStripButton10.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton10.Name = "toolStripButton10";
            this.toolStripButton10.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton10.Text = "toolStripButton2";
            // 
            // toolStripButton11
            // 
            this.toolStripButton11.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton11.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton11.Image")));
            this.toolStripButton11.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton11.Name = "toolStripButton11";
            this.toolStripButton11.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton11.Text = "toolStripButton3";
            this.toolStripButton11.Click += new System.EventHandler(this.toolStripButton11_Click);
            // 
            // toolStripButton12
            // 
            this.toolStripButton12.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton12.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton12.Image")));
            this.toolStripButton12.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton12.Name = "toolStripButton12";
            this.toolStripButton12.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton12.Text = "toolStripButton4";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(29, 180);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(87, 13);
            this.label11.TabIndex = 26;
            this.label11.Text = "Destino da Rota:";
            // 
            // box_distancia_rota
            // 
            this.box_distancia_rota.Location = new System.Drawing.Point(122, 213);
            this.box_distancia_rota.Name = "box_distancia_rota";
            this.box_distancia_rota.Size = new System.Drawing.Size(86, 20);
            this.box_distancia_rota.TabIndex = 28;
            this.box_distancia_rota.TextChanged += new System.EventHandler(this.textBox8_TextChanged);
            // 
            // box_rota_id
            // 
            this.box_rota_id.Location = new System.Drawing.Point(122, 117);
            this.box_rota_id.Name = "box_rota_id";
            this.box_rota_id.Size = new System.Drawing.Size(86, 20);
            this.box_rota_id.TabIndex = 21;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(24, 216);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(95, 13);
            this.label12.TabIndex = 27;
            this.label12.Text = "Distancia da Rota:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(69, 120);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(47, 13);
            this.label13.TabIndex = 22;
            this.label13.Text = "Rota ID:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(32, 149);
            this.label14.Name = "label14";
            this.label14.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label14.Size = new System.Drawing.Size(84, 13);
            this.label14.TabIndex = 23;
            this.label14.Text = "Origem da Rota:";
            // 
            // box_origem_rota
            // 
            this.box_origem_rota.Location = new System.Drawing.Point(122, 146);
            this.box_origem_rota.Name = "box_origem_rota";
            this.box_origem_rota.Size = new System.Drawing.Size(86, 20);
            this.box_origem_rota.TabIndex = 24;
            this.box_origem_rota.TextChanged += new System.EventHandler(this.textBox12_TextChanged);
            // 
            // box_destino_rota
            // 
            this.box_destino_rota.Location = new System.Drawing.Point(122, 177);
            this.box_destino_rota.Name = "box_destino_rota";
            this.box_destino_rota.Size = new System.Drawing.Size(86, 20);
            this.box_destino_rota.TabIndex = 25;
            // 
            // tab_preço_comb
            // 
            this.tab_preço_comb.Controls.Add(this.dgvDados4);
            this.tab_preço_comb.Controls.Add(this.toolStrip4);
            this.tab_preço_comb.Controls.Add(this.dt_data_consulta_precomb);
            this.tab_preço_comb.Controls.Add(this.label15);
            this.tab_preço_comb.Controls.Add(this.box_combustivel_id);
            this.tab_preço_comb.Controls.Add(this.label16);
            this.tab_preço_comb.Controls.Add(this.label17);
            this.tab_preço_comb.Controls.Add(this.label18);
            this.tab_preço_comb.Controls.Add(this.box_combustivel_precomb);
            this.tab_preço_comb.Controls.Add(this.box_precomb);
            this.tab_preço_comb.Location = new System.Drawing.Point(4, 22);
            this.tab_preço_comb.Name = "tab_preço_comb";
            this.tab_preço_comb.Padding = new System.Windows.Forms.Padding(3);
            this.tab_preço_comb.Size = new System.Drawing.Size(786, 400);
            this.tab_preço_comb.TabIndex = 3;
            this.tab_preço_comb.Text = "Preço Combustivel";
            this.tab_preço_comb.UseVisualStyleBackColor = true;
            // 
            // dgvDados4
            // 
            this.dgvDados4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDados4.Location = new System.Drawing.Point(356, 3);
            this.dgvDados4.Name = "dgvDados4";
            this.dgvDados4.Size = new System.Drawing.Size(430, 394);
            this.dgvDados4.TabIndex = 39;
            // 
            // toolStrip4
            // 
            this.toolStrip4.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.toolStrip4.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton13,
            this.toolStripButton14,
            this.toolStripButton15,
            this.toolStripButton16});
            this.toolStrip4.Location = new System.Drawing.Point(3, 3);
            this.toolStrip4.Name = "toolStrip4";
            this.toolStrip4.Size = new System.Drawing.Size(780, 47);
            this.toolStrip4.TabIndex = 38;
            this.toolStrip4.Text = "toolStrip4";
            // 
            // toolStripButton13
            // 
            this.toolStripButton13.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton13.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton13.Image")));
            this.toolStripButton13.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton13.Name = "toolStripButton13";
            this.toolStripButton13.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton13.Text = "toolStripButton1";
            this.toolStripButton13.Click += new System.EventHandler(this.toolStripButton13_Click);
            // 
            // toolStripButton14
            // 
            this.toolStripButton14.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton14.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton14.Image")));
            this.toolStripButton14.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton14.Name = "toolStripButton14";
            this.toolStripButton14.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton14.Text = "toolStripButton2";
            // 
            // toolStripButton15
            // 
            this.toolStripButton15.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton15.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton15.Image")));
            this.toolStripButton15.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton15.Name = "toolStripButton15";
            this.toolStripButton15.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton15.Text = "toolStripButton3";
            this.toolStripButton15.Click += new System.EventHandler(this.toolStripButton15_Click);
            // 
            // toolStripButton16
            // 
            this.toolStripButton16.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton16.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton16.Image")));
            this.toolStripButton16.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton16.Name = "toolStripButton16";
            this.toolStripButton16.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton16.Text = "toolStripButton4";
            // 
            // dt_data_consulta_precomb
            // 
            this.dt_data_consulta_precomb.Location = new System.Drawing.Point(150, 214);
            this.dt_data_consulta_precomb.Name = "dt_data_consulta_precomb";
            this.dt_data_consulta_precomb.Size = new System.Drawing.Size(200, 20);
            this.dt_data_consulta_precomb.TabIndex = 37;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(46, 185);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(98, 13);
            this.label15.TabIndex = 34;
            this.label15.Text = "Preço Combustivel:";
            // 
            // box_combustivel_id
            // 
            this.box_combustivel_id.Location = new System.Drawing.Point(150, 122);
            this.box_combustivel_id.Name = "box_combustivel_id";
            this.box_combustivel_id.Size = new System.Drawing.Size(86, 20);
            this.box_combustivel_id.TabIndex = 29;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(7, 214);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(137, 13);
            this.label16.TabIndex = 35;
            this.label16.Text = "Data Consulta do Precomb:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(63, 125);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(81, 13);
            this.label17.TabIndex = 30;
            this.label17.Text = "Combustivel ID:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(17, 154);
            this.label18.Name = "label18";
            this.label18.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label18.Size = new System.Drawing.Size(127, 13);
            this.label18.TabIndex = 31;
            this.label18.Text = "Combustivel da Precomb:";
            // 
            // box_combustivel_precomb
            // 
            this.box_combustivel_precomb.Location = new System.Drawing.Point(150, 151);
            this.box_combustivel_precomb.Name = "box_combustivel_precomb";
            this.box_combustivel_precomb.Size = new System.Drawing.Size(86, 20);
            this.box_combustivel_precomb.TabIndex = 32;
            // 
            // box_precomb
            // 
            this.box_precomb.Location = new System.Drawing.Point(150, 182);
            this.box_precomb.Name = "box_precomb";
            this.box_precomb.Size = new System.Drawing.Size(86, 20);
            this.box_precomb.TabIndex = 33;
            // 
            // tab_viagem
            // 
            this.tab_viagem.Controls.Add(this.dgvDados5);
            this.tab_viagem.Controls.Add(this.toolStrip5);
            this.tab_viagem.Controls.Add(this.box_motorista);
            this.tab_viagem.Controls.Add(this.dt_data_chegada_viagem);
            this.tab_viagem.Controls.Add(this.dt_data_saida_viagem);
            this.tab_viagem.Controls.Add(this.box_rota_viagem);
            this.tab_viagem.Controls.Add(this.label24);
            this.tab_viagem.Controls.Add(this.label19);
            this.tab_viagem.Controls.Add(this.box_veiculo_viagem);
            this.tab_viagem.Controls.Add(this.box_viagem_id);
            this.tab_viagem.Controls.Add(this.label20);
            this.tab_viagem.Controls.Add(this.label21);
            this.tab_viagem.Controls.Add(this.label22);
            this.tab_viagem.Controls.Add(this.label23);
            this.tab_viagem.Location = new System.Drawing.Point(4, 22);
            this.tab_viagem.Name = "tab_viagem";
            this.tab_viagem.Padding = new System.Windows.Forms.Padding(3);
            this.tab_viagem.Size = new System.Drawing.Size(786, 400);
            this.tab_viagem.TabIndex = 4;
            this.tab_viagem.Text = "Viagem";
            this.tab_viagem.UseVisualStyleBackColor = true;
            this.tab_viagem.Click += new System.EventHandler(this.tab_viagem_Click);
            // 
            // dgvDados5
            // 
            this.dgvDados5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDados5.Location = new System.Drawing.Point(386, 0);
            this.dgvDados5.Name = "dgvDados5";
            this.dgvDados5.Size = new System.Drawing.Size(400, 400);
            this.dgvDados5.TabIndex = 27;
            // 
            // toolStrip5
            // 
            this.toolStrip5.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.toolStrip5.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton17,
            this.toolStripButton18,
            this.toolStripButton19,
            this.toolStripButton20});
            this.toolStrip5.Location = new System.Drawing.Point(3, 3);
            this.toolStrip5.Name = "toolStrip5";
            this.toolStrip5.Size = new System.Drawing.Size(780, 47);
            this.toolStrip5.TabIndex = 26;
            this.toolStrip5.Text = "toolStrip5";
            // 
            // toolStripButton17
            // 
            this.toolStripButton17.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton17.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton17.Image")));
            this.toolStripButton17.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton17.Name = "toolStripButton17";
            this.toolStripButton17.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton17.Text = "toolStripButton1";
            this.toolStripButton17.Click += new System.EventHandler(this.toolStripButton17_Click);
            // 
            // toolStripButton18
            // 
            this.toolStripButton18.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton18.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton18.Image")));
            this.toolStripButton18.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton18.Name = "toolStripButton18";
            this.toolStripButton18.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton18.Text = "toolStripButton2";
            // 
            // toolStripButton19
            // 
            this.toolStripButton19.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton19.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton19.Image")));
            this.toolStripButton19.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton19.Name = "toolStripButton19";
            this.toolStripButton19.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton19.Text = "toolStripButton3";
            this.toolStripButton19.Click += new System.EventHandler(this.toolStripButton19_Click);
            // 
            // toolStripButton20
            // 
            this.toolStripButton20.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton20.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton20.Image")));
            this.toolStripButton20.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton20.Name = "toolStripButton20";
            this.toolStripButton20.Size = new System.Drawing.Size(44, 44);
            this.toolStripButton20.Text = "toolStripButton4";
            // 
            // box_motorista
            // 
            this.box_motorista.Location = new System.Drawing.Point(163, 271);
            this.box_motorista.Name = "box_motorista";
            this.box_motorista.Size = new System.Drawing.Size(77, 20);
            this.box_motorista.TabIndex = 25;
            // 
            // dt_data_chegada_viagem
            // 
            this.dt_data_chegada_viagem.Location = new System.Drawing.Point(163, 179);
            this.dt_data_chegada_viagem.Name = "dt_data_chegada_viagem";
            this.dt_data_chegada_viagem.Size = new System.Drawing.Size(214, 20);
            this.dt_data_chegada_viagem.TabIndex = 24;
            // 
            // dt_data_saida_viagem
            // 
            this.dt_data_saida_viagem.Location = new System.Drawing.Point(163, 151);
            this.dt_data_saida_viagem.Name = "dt_data_saida_viagem";
            this.dt_data_saida_viagem.Size = new System.Drawing.Size(214, 20);
            this.dt_data_saida_viagem.TabIndex = 23;
            // 
            // box_rota_viagem
            // 
            this.box_rota_viagem.Location = new System.Drawing.Point(163, 240);
            this.box_rota_viagem.Name = "box_rota_viagem";
            this.box_rota_viagem.Size = new System.Drawing.Size(77, 20);
            this.box_rota_viagem.TabIndex = 22;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(104, 274);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(53, 13);
            this.label24.TabIndex = 21;
            this.label24.Text = "Motorista:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(12, 179);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(145, 13);
            this.label19.TabIndex = 16;
            this.label19.Text = "Data de chegada da viagem:";
            // 
            // box_veiculo_viagem
            // 
            this.box_veiculo_viagem.Location = new System.Drawing.Point(163, 208);
            this.box_veiculo_viagem.Name = "box_veiculo_viagem";
            this.box_veiculo_viagem.Size = new System.Drawing.Size(77, 20);
            this.box_veiculo_viagem.TabIndex = 20;
            // 
            // box_viagem_id
            // 
            this.box_viagem_id.Location = new System.Drawing.Point(163, 119);
            this.box_viagem_id.Name = "box_viagem_id";
            this.box_viagem_id.Size = new System.Drawing.Size(77, 20);
            this.box_viagem_id.TabIndex = 11;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(71, 243);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(86, 13);
            this.label20.TabIndex = 19;
            this.label20.Text = "Rota da Viagem:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(98, 122);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(59, 13);
            this.label21.TabIndex = 12;
            this.label21.Text = "Viagem ID:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(32, 151);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(125, 13);
            this.label22.TabIndex = 13;
            this.label22.Text = "Data e Saida de Viagem:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(59, 211);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(98, 13);
            this.label23.TabIndex = 17;
            this.label23.Text = "Veiculo da Viagem:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tab_veiculo.ResumeLayout(false);
            this.tab_veiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tab_motorista.ResumeLayout(false);
            this.tab_motorista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados2)).EndInit();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.tab_rota.ResumeLayout(false);
            this.tab_rota.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados3)).EndInit();
            this.toolStrip3.ResumeLayout(false);
            this.toolStrip3.PerformLayout();
            this.tab_preço_comb.ResumeLayout(false);
            this.tab_preço_comb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados4)).EndInit();
            this.toolStrip4.ResumeLayout(false);
            this.toolStrip4.PerformLayout();
            this.tab_viagem.ResumeLayout(false);
            this.tab_viagem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDados5)).EndInit();
            this.toolStrip5.ResumeLayout(false);
            this.toolStrip5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox box_veiculo_id;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox box_modelo_veiculo;
        private System.Windows.Forms.TextBox box_placa_veiculo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox box_consumo_medio;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_veiculo;
        private System.Windows.Forms.TabPage tab_motorista;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox box_motorista_id;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox box_nome_motorista;
        private System.Windows.Forms.TextBox box_cnh_motorista;
        private System.Windows.Forms.TabPage tab_rota;
        private System.Windows.Forms.TabPage tab_preço_comb;
        private System.Windows.Forms.TabPage tab_viagem;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox box_distancia_rota;
        private System.Windows.Forms.TextBox box_rota_id;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox box_origem_rota;
        private System.Windows.Forms.TextBox box_destino_rota;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox box_combustivel_id;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox box_combustivel_precomb;
        private System.Windows.Forms.TextBox box_precomb;
        private System.Windows.Forms.DateTimePicker dt_data_consulta_precomb;
        private System.Windows.Forms.TextBox box_rota_viagem;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox box_veiculo_viagem;
        private System.Windows.Forms.TextBox box_viagem_id;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox box_motorista;
        private System.Windows.Forms.DateTimePicker dt_data_chegada_viagem;
        private System.Windows.Forms.DateTimePicker dt_data_saida_viagem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.MaskedTextBox box_tel_motorista;
        private System.Windows.Forms.TextBox box_carga_maxima;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
        private System.Windows.Forms.ToolStripButton toolStripButton6;
        private System.Windows.Forms.ToolStripButton toolStripButton7;
        private System.Windows.Forms.ToolStripButton toolStripButton8;
        private System.Windows.Forms.ToolStrip toolStrip3;
        private System.Windows.Forms.ToolStripButton toolStripButton9;
        private System.Windows.Forms.ToolStripButton toolStripButton10;
        private System.Windows.Forms.ToolStripButton toolStripButton11;
        private System.Windows.Forms.ToolStripButton toolStripButton12;
        private System.Windows.Forms.ToolStrip toolStrip4;
        private System.Windows.Forms.ToolStripButton toolStripButton13;
        private System.Windows.Forms.ToolStripButton toolStripButton14;
        private System.Windows.Forms.ToolStripButton toolStripButton15;
        private System.Windows.Forms.ToolStripButton toolStripButton16;
        private System.Windows.Forms.ToolStrip toolStrip5;
        private System.Windows.Forms.ToolStripButton toolStripButton17;
        private System.Windows.Forms.ToolStripButton toolStripButton18;
        private System.Windows.Forms.ToolStripButton toolStripButton19;
        private System.Windows.Forms.ToolStripButton toolStripButton20;
        private System.Windows.Forms.DataGridView dgvDados;
        private System.Windows.Forms.DataGridView dgvDados2;
        private System.Windows.Forms.DataGridView dgvDados3;
        private System.Windows.Forms.DataGridView dgvDados4;
        private System.Windows.Forms.DataGridView dgvDados5;
    }
}

