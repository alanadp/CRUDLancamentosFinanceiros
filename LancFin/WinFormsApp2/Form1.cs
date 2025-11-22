using System.Data;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        double saldo = 0;

        public bool validacao()
        {
            if (cmbDescricao.Text == "")
            {
                MessageBox.Show("Insira a descrição!");
                return false;
            }
            if (txbValor.Text == "")
            {
                MessageBox.Show("Insira um valor");
                return false;
            }
            else if (double.Parse(txbValor.Text) <= 0)
            {
                MessageBox.Show("Insira um valor positivo!");
                return false;
            }
            if (cmbTipo.Text != "Entrada" && cmbTipo.Text != "Saida")
            {
                MessageBox.Show("Apenas entradas ou saidas sao aceitas");
                return false;
            }

            return true;
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void btnLancar_Click(object sender, EventArgs e)
        {
            if (!validacao())
                return;

            Lancamento lancamento = new Lancamento();
            lancamento.descricao = cmbDescricao.Text;
            lancamento.valor = double.Parse(txbValor.Text);
            lancamento.dataLanc = dtpData.Value;
            lancamento.tipo = cmbTipo.Text;

            bool retorno = lancamento.gravarLancamento();

            if (retorno)
            {
                MessageBox.Show("Lancamento gravado com sucesso!");
            }
            else
            {
                MessageBox.Show("Erro ao lancar");
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            Banco bd = new Banco();

            string sql = "select * from lancamentos where 1=1";

            if (!string.IsNullOrEmpty(cmbDescricaoF.Text))
            {
                sql += " and descricao = '" + cmbDescricaoF.Text + "'";
            }

            if (!string.IsNullOrEmpty(cmbTipoF.Text))
            {
                sql += " and tipo = '" + cmbTipoF.Text + "'";
            }

            DataTable dt = bd.executarConsultaGenerica(sql);
            dataGridView1.DataSource = dt;
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            Banco bd = new Banco();

            string sql = "select * from lancamentos";

            DataTable dt = new DataTable();

            dt = bd.executarConsultaGenerica(sql);

            dataGridView1.DataSource = dt;

            saldo = 0; 

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string tipo = row.Cells["tipo"].Value.ToString();
                double valor = double.Parse(row.Cells["valor"].Value.ToString());

                if (tipo == "Entrada")
                {
                    saldo += valor;
                }
                else if (tipo == "Saida")
                {
                    saldo -= valor;
                }    
                   
            }

            lblSaldo.Text = saldo.ToString("F2");
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (txbId.Text == "")
            {
                MessageBox.Show("Insira um ID válido!");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Tem certeza que deseja excluir o Lancamento?",
                "Excluir Lancamento", MessageBoxButtons.YesNo);

            Lancamento lancamento = new Lancamento();
            lancamento.id = int.Parse(txbId.Text);

            

            if (dialogResult == DialogResult.Yes)
            {
                bool retorno = lancamento.excluirLancamento();



                if (retorno == true)
                {
                    MessageBox.Show("Excluído com sucesso!");
                }
                else
                {
                    MessageBox.Show("Erro ao excluir!");
                }
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!validacao())
                return;

            if (txbId.Text == "")
            {
                MessageBox.Show("Insira um ID válido!");
                return;
            }

            Lancamento lancamento = new Lancamento();
            lancamento.id = int.Parse(txbId.Text);
            lancamento.descricao = cmbDescricao.Text;
            lancamento.valor = double.Parse(txbValor.Text);
            lancamento.dataLanc = dtpData.Value;
            lancamento.tipo = cmbTipo.Text;

            bool retorno = lancamento.atualizarLancamento();

            if (retorno)
            {
                MessageBox.Show("Alterado com sucesso!");
            }
            else
            {
                MessageBox.Show("Erro ao alterar!");
            }
        }
    }
}
