namespace WinFormsApp2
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbTipo = new ComboBox();
            cmbDescricao = new ComboBox();
            label5 = new Label();
            lblSaldo = new Label();
            txbValor = new TextBox();
            dtpData = new DateTimePicker();
            btnLancar = new Button();
            label6 = new Label();
            btnFiltrar = new Button();
            label7 = new Label();
            cmbTipoF = new ComboBox();
            label8 = new Label();
            cmbDescricaoF = new ComboBox();
            label9 = new Label();
            btnAtualizar = new Button();
            btnExcluir = new Button();
            btnEditar = new Button();
            txbId = new TextBox();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(785, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(514, 746);
            dataGridView1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 14.25F);
            label1.Location = new Point(18, 58);
            label1.Name = "label1";
            label1.Size = new Size(101, 22);
            label1.TabIndex = 3;
            label1.Text = "Descrição:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 14.25F);
            label2.Location = new Point(18, 126);
            label2.Name = "label2";
            label2.Size = new Size(58, 22);
            label2.TabIndex = 4;
            label2.Text = "Valor:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 14.25F);
            label3.Location = new Point(18, 261);
            label3.Name = "label3";
            label3.Size = new Size(190, 22);
            label3.TabIndex = 5;
            label3.Text = "Data do Lançamento:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 14.25F);
            label4.Location = new Point(18, 194);
            label4.Name = "label4";
            label4.Size = new Size(47, 22);
            label4.TabIndex = 6;
            label4.Text = "Tipo";
            // 
            // cmbTipo
            // 
            cmbTipo.Font = new Font("Arial", 14.25F);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Entrada", "Saida" });
            cmbTipo.Location = new Point(13, 217);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(157, 30);
            cmbTipo.TabIndex = 7;
            // 
            // cmbDescricao
            // 
            cmbDescricao.Font = new Font("Arial", 14.25F);
            cmbDescricao.FormattingEnabled = true;
            cmbDescricao.Items.AddRange(new object[] { "Salário", "Freelance", "Investimentos", "Rendimentos Bancários", "Presentes", "Reembolso", "Dividendos", "Alimentação", "Transporte", "Moradia", "Contas (Luz, Água, Internet)", "Compras Pessoais", "Saúde", "Educação", "Lazer", "Viagem", "Pets", "Vestuário", "Veículo", "Assinaturas/Serviços", "Dívidas/Empréstimos", "Manutenção", "Cuidados Pessoais", "Presentes/Doações" });
            cmbDescricao.Location = new Point(13, 83);
            cmbDescricao.Name = "cmbDescricao";
            cmbDescricao.Size = new Size(157, 30);
            cmbDescricao.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Narrow", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(132, 31);
            label5.TabIndex = 9;
            label5.Text = "Saldo Atual:";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Arial Narrow", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSaldo.Location = new Point(137, 9);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(26, 31);
            lblSaldo.TabIndex = 10;
            lblSaldo.Text = "0";
            // 
            // txbValor
            // 
            txbValor.Font = new Font("Arial", 14.25F);
            txbValor.Location = new Point(13, 151);
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(85, 29);
            txbValor.TabIndex = 11;
            // 
            // dtpData
            // 
            dtpData.Font = new Font("Arial", 14.25F);
            dtpData.Location = new Point(13, 286);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(380, 29);
            dtpData.TabIndex = 12;
            // 
            // btnLancar
            // 
            btnLancar.Font = new Font("Arial", 14.25F);
            btnLancar.Location = new Point(48, 369);
            btnLancar.Name = "btnLancar";
            btnLancar.Size = new Size(129, 38);
            btnLancar.TabIndex = 13;
            btnLancar.Text = "Lançar";
            btnLancar.UseVisualStyleBackColor = true;
            btnLancar.Click += btnLancar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 14.25F);
            label6.Location = new Point(432, 9);
            label6.Name = "label6";
            label6.Size = new Size(97, 22);
            label6.TabIndex = 14;
            label6.Text = "Filtrar Por:";
            // 
            // btnFiltrar
            // 
            btnFiltrar.Font = new Font("Arial", 14.25F);
            btnFiltrar.Location = new Point(537, 136);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(103, 31);
            btnFiltrar.TabIndex = 16;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 14.25F);
            label7.Location = new Point(432, 56);
            label7.Name = "label7";
            label7.Size = new Size(101, 22);
            label7.TabIndex = 17;
            label7.Text = "Descrição:";
            // 
            // cmbTipoF
            // 
            cmbTipoF.Font = new Font("Arial", 14.25F);
            cmbTipoF.FormattingEnabled = true;
            cmbTipoF.Items.AddRange(new object[] { "Entrada", "Saida" });
            cmbTipoF.Location = new Point(610, 79);
            cmbTipoF.Name = "cmbTipoF";
            cmbTipoF.Size = new Size(157, 30);
            cmbTipoF.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial", 14.25F);
            label8.Location = new Point(615, 56);
            label8.Name = "label8";
            label8.Size = new Size(47, 22);
            label8.TabIndex = 18;
            label8.Text = "Tipo";
            // 
            // cmbDescricaoF
            // 
            cmbDescricaoF.Font = new Font("Arial", 14.25F);
            cmbDescricaoF.FormattingEnabled = true;
            cmbDescricaoF.Items.AddRange(new object[] { "Salário", "Freelance", "Investimentos", "Rendimentos Bancários", "Presentes", "Reembolso", "Dividendos", "Alimentação", "Transporte", "Moradia", "Contas (Luz, Água, Internet)", "Compras Pessoais", "Saúde", "Educação", "Lazer", "Viagem", "Pets", "Vestuário", "Veículo", "Assinaturas/Serviços", "Dívidas/Empréstimos", "Manutenção", "Cuidados Pessoais", "Presentes/Doações" });
            cmbDescricaoF.Location = new Point(432, 79);
            cmbDescricaoF.Name = "cmbDescricaoF";
            cmbDescricaoF.Size = new Size(157, 30);
            cmbDescricaoF.TabIndex = 20;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial", 14.25F);
            label9.Location = new Point(785, 5);
            label9.Name = "label9";
            label9.Size = new Size(129, 22);
            label9.TabIndex = 21;
            label9.Text = "Lançamentos:";
            // 
            // btnAtualizar
            // 
            btnAtualizar.Font = new Font("Arial", 14.25F);
            btnAtualizar.Location = new Point(204, 369);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(129, 38);
            btnAtualizar.TabIndex = 22;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Font = new Font("Arial", 14.25F);
            btnExcluir.Location = new Point(629, 295);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(129, 38);
            btnExcluir.TabIndex = 23;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Arial", 14.25F);
            btnEditar.Location = new Point(477, 295);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(129, 38);
            btnEditar.TabIndex = 24;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // txbId
            // 
            txbId.Font = new Font("Arial", 14.25F);
            txbId.Location = new Point(537, 250);
            txbId.Name = "txbId";
            txbId.Size = new Size(156, 29);
            txbId.TabIndex = 25;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial", 14.25F);
            label10.Location = new Point(537, 228);
            label10.Name = "label10";
            label10.Size = new Size(35, 22);
            label10.TabIndex = 26;
            label10.Text = "ID:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1346, 797);
            Controls.Add(label10);
            Controls.Add(txbId);
            Controls.Add(btnEditar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAtualizar);
            Controls.Add(label9);
            Controls.Add(cmbDescricaoF);
            Controls.Add(cmbTipoF);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(btnFiltrar);
            Controls.Add(label6);
            Controls.Add(btnLancar);
            Controls.Add(dtpData);
            Controls.Add(txbValor);
            Controls.Add(lblSaldo);
            Controls.Add(label5);
            Controls.Add(cmbDescricao);
            Controls.Add(cmbTipo);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbTipo;
        private ComboBox cmbDescricao;
        private Label label5;
        private Label lblSaldo;
        private TextBox txbValor;
        private DateTimePicker dtpData;
        private Button btnLancar;
        private Label label6;
        private Button btnFiltrar;
        private Label label7;
        private ComboBox cmbTipoF;
        private Label label8;
        private ComboBox cmbDescricaoF;
        private Label label9;
        private Button btnAtualizar;
        private Button btnExcluir;
        private Button btnEditar;
        private TextBox txbId;
        private Label label10;
    }
}
