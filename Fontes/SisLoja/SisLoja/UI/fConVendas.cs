using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisLoja.UI
{
    public partial class fConVendas : Form
    {
        public fPrincipal instanciaprincipal;
        public static int confirmapagamento;
        modeloProduto produto = new modeloProduto();
        VendasBLL VendaBLL = new VendasBLL();
        produtoBLL ProdutoBLL = new produtoBLL();
        bool estornarcartao = false;

        public fConVendas()
        {
            InitializeComponent();
        }

        public void CarregarVendas()
        {
            dtVendas.DataSource = VendaBLL.CarregarVendasDAL();
            dtVendas.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            fConVendas_Click(this, new EventArgs());
        }
        
        private void dtVendas_Click(object sender, EventArgs e)
        {
            if (dtVendas.SelectedRows.Count > 0)
            {
                Habilitar_Estornar_Cartao();
                kbtnEstornar.Enabled = true;
                
                //Criando Colunas dtProdutos
                dtProdutos.Columns.Clear();                
                DataGridViewTextBoxColumn colunaTexto0 = new DataGridViewTextBoxColumn();
                colunaTexto0.HeaderText = "id";
                DataGridViewImageColumn colunaImagem = new DataGridViewImageColumn();
                colunaImagem.HeaderText = "imagem";
                colunaImagem.ImageLayout = DataGridViewImageCellLayout.Zoom;
                colunaImagem.Width = 150;
                DataGridViewTextBoxColumn colunaTexto2 = new DataGridViewTextBoxColumn();
                colunaTexto2.HeaderText = "cód bar.";
                DataGridViewTextBoxColumn colunaTexto3 = new DataGridViewTextBoxColumn();
                colunaTexto3.HeaderText = "nome";
                DataGridViewTextBoxColumn colunaTexto4 = new DataGridViewTextBoxColumn();
                colunaTexto4.HeaderText = "núm";

                dtProdutos.Columns.Insert(0, colunaTexto0);
                dtProdutos.Columns.Insert(1, colunaImagem);
                dtProdutos.Columns.Insert(2, colunaTexto2);
                dtProdutos.Columns.Insert(3, colunaTexto3);
                dtProdutos.Columns.Insert(4, colunaTexto4);

                //Montando dtProdutos com os dados
                DataTable dt = ProdutoBLL.Carregar_ProdutosDAL(dtVendas.SelectedRows[0].Cells[0].Value.ToString());
                Image img;
                foreach(DataRow row in dt.Rows)
                {
                    img = Image.FromFile(row[1].ToString());
                    dtProdutos.Rows.Add(row[0], img, row[2], row[3], row[4]);
                }
                                
                dtProdutos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dtProdutos.ClearSelection();
                kbtnTrocar.Enabled = false;
            }
        }
        private void dtProdutos_Click(object sender, EventArgs e)
        {
            kbtnTrocar.Enabled = true;
        }

        private int Codigo_Tipo_Pagamento(string cod)
        {
            if (cod == "Dinheiro")
                return 1;
            if (cod == "Pix")
                return 2;
            if (cod == "Crédito")
                return 3;
            if (cod == "Parcelado")
                return 4;
            if (cod == "Débito")
                return 5;
            return 0;
        }

        private void Habilitar_Estornar_Cartao()
        {
            DateTime datavenda = DateTime.Parse(dtVendas.SelectedRows[0].Cells[1].Value.ToString());
            int tipopgto = Codigo_Tipo_Pagamento(dtVendas.SelectedRows[0].Cells[3].Value.ToString());
            if (datavenda.Date == DateTime.Today && tipopgto != 1 && tipopgto != 2)
            {
                estornarcartao = true;
            }
            else
            {
                estornarcartao = false;
            }
        }

        private void Desabilitar_Botoes()
        {
            kbtnEstornar.Enabled = false;
            kbtnTrocar.Enabled = false;
        }
        private void Habilitar_Acao()
        {
            ktbPesquisar.Enabled = false;
            kbtnConfirmar.Enabled = true;
            kbtnCancelar.Enabled = true;
            dtVendas.Enabled = false;
            dtProdutos.Enabled = false;
        }
        private void Desabilitar_Acao()
        {
            ktbCodeBar.Text = string.Empty;
            ktbNum.Text = string.Empty;
            ktbPesquisar.Enabled = true;
            kbtnConfirmar.Enabled = false;
            kbtnCancelar.Enabled = false;
            dtVendas.Enabled = true;
            dtProdutos.Enabled = true;
            dtProdutos.ClearSelection();
        }

        private void fConVendas_Click(object sender, EventArgs e)
        {
            if (dtVendas.Enabled == true && dtProdutos.Enabled == true)
            {
                dtVendas.ClearSelection();
                dtProdutos.Columns.Clear();
                ktbCodeBar.Text = "";
                ktbCodeBar.Enabled = false;
                ktbNum.Text = "";
                ktbNum.Enabled = false;
                Desabilitar_Botoes();
                estornarcartao = false;
            }
        }

        private void kbtnEstornar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja Estornar a Venda?", "Mensagem do Sistema.", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (estornarcartao == true)
                {
                    FrmPagamento fpag = new FrmPagamento();
                    fpag.tipopagamento = 0;
                    fpag.estorno = true;
                    fpag.valortotal = Convert.ToDecimal(dtVendas.SelectedRows[0].Cells[4].Value.ToString());
                    FrmPagamento.confirmapagamento = 0;
                    fpag.codestorno = dtVendas.SelectedRows[0].Cells[0].Value.ToString();
                    fpag.StartPosition = FormStartPosition.CenterParent;
                    fpag.ShowDialog(this);
                    if (FrmPagamento.confirmapagamento == 0 && VendaBLL.Estornar_VendaDAL(dtVendas.SelectedRows[0].Cells[0].Value.ToString()) == 0)
                    {
                        MessageBox.Show("Estorno Realizado com Sucesso.", "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ocorreu um Erro ao Processar o Estorno. Código: " + FrmPagamento.confirmapagamento, "Mensagem do Sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    if (VendaBLL.Estornar_VendaDAL(dtVendas.SelectedRows[0].Cells[0].Value.ToString()) == 0)
                        MessageBox.Show("Estorno Realizado com Sucesso.", "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CarregarVendas();
                dtVendas.ClearSelection();
            }
        }

        private void Fazer_Troca()
        {
            if (VendaBLL.Numero_DisponivelDAL(ktbCodeBar.Text, int.Parse(ktbNum.Text), 1))
            {
                if (MessageBox.Show("Deseja Realizar a Troca?", "Mensagem do Sistema.", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    produto.CodBar = ktbCodeBar.Text;  //produto a ser entregue
                    produto.Num = int.Parse(ktbNum.Text);
                    int id = ProdutoBLL.RetornarIDDAL(produto.CodBar);
                    if (id > 0)
                        produto.Id = id;

                    int codtroca = int.Parse(dtProdutos.SelectedRows[0].Cells[0].Value.ToString());
                    int codvenda = int.Parse(dtVendas.SelectedRows[0].Cells[0].Value.ToString());
                    ProdutoBLL.Fazer_TrocaDAL(produto, codtroca, codvenda);  //(produto a ser entregue, produto recolhido, codigo da venda)

                    ktbCodeBar.Text = string.Empty;
                    ktbCodeBar.Enabled = false;
                    ktbNum.Text = string.Empty;
                    ktbNum.Enabled = false;
                    kbtnConfirmar.Enabled = false;
                    kbtnCancelar.Enabled = false;
                    dtProdutos.Columns.Clear();
                    dtProdutos.Enabled = true;
                    dtVendas.Enabled = true;
                    //CarregarVendas();
                    EventArgs e = new EventArgs();
                    dtVendas_Click(dtVendas,e);
                }
            }
            else
            {
                MessageBox.Show("O número informado não se encontra disponível em estoque.", "Mensagem do Sistema.",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ktbNum.Text = string.Empty;
                ktbNum.Focus();
            }
        }

        private void fConVendas_Load(object sender, EventArgs e)
        {
            CarregarVendas();
        }

        private void fConVendas_Shown(object sender, EventArgs e)
        {
            dtVendas.ClearSelection();
        }

        private void ktbPesquisar_TextChanged(object sender, EventArgs e)
        {
            dtVendas.DataSource = VendaBLL.Pesquisar_VendaDAL(ktbPesquisar.Text);
            dtVendas.ClearSelection();
        }

        private void ktbCodeBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ktbNum.Focus();
            }
        }

        private void ktbNum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if(ktbCodeBar.Text != string.Empty & ktbNum.Text != string.Empty)
                Fazer_Troca();
            }
        }

        private void kbtnVoltar_Click(object sender, EventArgs e)
        {
            if (kbtnCancelar.Enabled == true)
                kbtnCancelar.PerformClick();
            instanciaprincipal.btnConsultar_Click(sender, e);
        }

        private void kbtnTrocar_Click(object sender, EventArgs e)
        {
            Desabilitar_Botoes();
            Habilitar_Acao();
            ktbCodeBar.Enabled = true;
            ktbNum.Enabled = true;
            ktbCodeBar.Focus();
        }

        private void kbtnCancelar_Click(object sender, EventArgs e)
        {
            Desabilitar_Acao();
        }

        private void kbtnConfirmar_Click(object sender, EventArgs e)
        {
            if (ktbCodeBar.Text != string.Empty & ktbNum.Text != string.Empty)
                Fazer_Troca();
        }
    }
}
