using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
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
                kbtnCupom.Enabled = true;

                //Criando Colunas dtProdutos
                dtProdutos.Columns.Clear();
                DataGridViewTextBoxColumn colunaTexto0 = new DataGridViewTextBoxColumn();
                colunaTexto0.HeaderText = "Id";
                DataGridViewImageColumn colunaImagem = new DataGridViewImageColumn();
                colunaImagem.HeaderText = "Imagem";
                colunaImagem.ImageLayout = DataGridViewImageCellLayout.Zoom;
                colunaImagem.Width = 150;

                DataGridViewTextBoxColumn colunaTexto2 = new DataGridViewTextBoxColumn();
                colunaTexto2.HeaderText = "Produto";
                DataGridViewTextBoxColumn colunaTexto3 = new DataGridViewTextBoxColumn();
                colunaTexto3.HeaderText = "Num";
                DataGridViewTextBoxColumn colunaTexto4 = new DataGridViewTextBoxColumn();
                colunaTexto4.HeaderText = "Preço";

                dtProdutos.Columns.Insert(0, colunaTexto0);
                dtProdutos.Columns.Insert(1, colunaImagem);
                dtProdutos.Columns.Insert(2, colunaTexto2);
                dtProdutos.Columns.Insert(3, colunaTexto3);
                dtProdutos.Columns.Insert(4, colunaTexto4);

                //Montando dtProdutos com os dados
                DataTable dt = ProdutoBLL.Carregar_ProdutosDAL(dtVendas.SelectedRows[0].Cells[0].Value.ToString());
                Image img;
                foreach (DataRow row in dt.Rows)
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
            kbtnCupom.Enabled = false;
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
                    dtVendas_Click(dtVendas, e);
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
                if (ktbCodeBar.Text != string.Empty & ktbNum.Text != string.Empty)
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

        CfgBLL cfgBLL = new CfgBLL();
        modeloCFG cfg = new modeloCFG();

        private void ImprimirCupom()
        {
            cfg = cfgBLL.Ler_CFG_DAL();
            using (var doc = new System.Drawing.Printing.PrintDocument())
            {
                doc.PrinterSettings.PrinterName = cfg.Impressora;
                int tamX = (int)(160 * 0.0393701 * 100);
                int tamY = (int)(3276 * 0.0393701 * 100);
                doc.DefaultPageSettings.PaperSize = new PaperSize("Custom Size", tamX, tamY);

                doc.PrintPage += PrintPage;
                doc.Print();
            }
        }
        int altura = 325;
        private void PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            StringBuilder cupomBuilder = new StringBuilder();

            cupomBuilder.AppendLine("");
            cupomBuilder.AppendLine("Mercado  Central  de  Maranguape  -  Box: 102");
            cupomBuilder.AppendLine("Instagram:    @BeautyMoonCalçados");
            cupomBuilder.AppendLine("Data/Hora:  " + dtVendas.SelectedRows[0].Cells[1].Value.ToString());
            cupomBuilder.AppendLine("Cliente:  " + dtVendas.SelectedRows[0].Cells[2].Value.ToString());

            cupomBuilder.AppendLine("Venda N.°: " + dtVendas.SelectedRows[0].Cells[0].Value.ToString());
            cupomBuilder.AppendLine(new string('-', 69)); // Linha separadora
            cupomBuilder.AppendLine("Cód.   Barras   -   Produto   -  Qtd.  -   Preço");

            foreach (DataGridViewRow row in dtProdutos.Rows)
            {
                string produto = string.Format("{0} - Num{1}", row.Cells[2].Value.ToString(), row.Cells[3].Value.ToString());
                string quantidade = "1";
                string preco = row.Cells[4].Value.ToString();
                string linhaProduto = $"{produto} x{quantidade} - R${preco}";

                // Dividir a linha do produto em várias linhas com 44 caracteres
                int maxCharactersPerLine = 44;
                int startIndex = 0;

                while (startIndex < linhaProduto.Length)
                {
                    int charactersInLine = Math.Min(maxCharactersPerLine, linhaProduto.Length - startIndex);
                    string linhaParcial = linhaProduto.Substring(startIndex, charactersInLine);
                    cupomBuilder.AppendLine(linhaParcial);
                    startIndex += charactersInLine;
                }
                altura += 25;
            }

            cupomBuilder.AppendLine(new string('-', 69)); // Linha separadora

            decimal valortotal = Convert.ToDecimal(dtVendas.SelectedRows[0].Cells[4].Value.ToString());
            decimal descontos = Convert.ToDecimal(dtVendas.SelectedRows[0].Cells[5].Value.ToString());
            decimal valorpago = Convert.ToDecimal(dtVendas.SelectedRows[0].Cells[6].Value.ToString());
            int numparcelas = Convert.ToInt32(dtVendas.SelectedRows[0].Cells[7].Value.ToString());

            if (dtVendas.SelectedRows[0].Cells[3].Value.ToString() == "Dinheiro")
            {
                cupomBuilder.AppendLine("Total sem Desc.:  R$ " + valortotal);
                cupomBuilder.AppendLine("Descontos:            R$ " + descontos);
                cupomBuilder.AppendLine("Valor Final:          R$ " + Convert.ToString(valortotal - descontos));
                cupomBuilder.AppendLine("Valor Pago:         R$ " + valorpago);
                cupomBuilder.AppendLine("Troco:              R$ " + Convert.ToString(valorpago + descontos - valortotal));
            }
            if (dtVendas.SelectedRows[0].Cells[3].Value.ToString() == "Pix")
            {
                cupomBuilder.AppendLine("Forma de pagamento:     Pix");
                cupomBuilder.AppendLine("Total sem Desc.:  R$ " + Convert.ToString(valortotal));
                cupomBuilder.AppendLine("Descontos:            R$ " + Convert.ToString(descontos));
                cupomBuilder.AppendLine("Valor Final:          R$ " + Convert.ToString(valortotal - descontos));
            }
            if (dtVendas.SelectedRows[0].Cells[3].Value.ToString() == "Crédito")
            {
                cupomBuilder.AppendLine("Forma de pagamento:     Crédito à vista");
                cupomBuilder.AppendLine("Total sem Desc.:  R$ " + Convert.ToString(valortotal));
                cupomBuilder.AppendLine("Descontos:            R$ " + Convert.ToString(descontos));
                cupomBuilder.AppendLine("Valor Final:          R$ " + Convert.ToString(valortotal - descontos));
            }
            if (dtVendas.SelectedRows[0].Cells[3].Value.ToString() == "Parcelado")
            {
                cupomBuilder.AppendLine("Forma de pagamento:     Crédito parcelado");
                cupomBuilder.AppendLine("Total:            R$ " + Convert.ToString(valortotal));
                cupomBuilder.AppendLine("Número de parcelas: x" + numparcelas);
                cupomBuilder.AppendLine("Valor da parcela: R$ " + Convert.ToString(Math.Round(valortotal / numparcelas, 2)));
            }
            if (dtVendas.SelectedRows[0].Cells[3].Value.ToString() == "Débito")
            {
                cupomBuilder.AppendLine("Forma de pagamento:     Débito");
                cupomBuilder.AppendLine("Total sem Desc.:  R$ " + Convert.ToString(valortotal));
                cupomBuilder.AppendLine("Descontos:            R$ " + Convert.ToString(descontos));
                cupomBuilder.AppendLine("Valor Final:          R$ " + Convert.ToString(valortotal - descontos));
            }

            cupomBuilder.AppendLine("");

            string agradecimento = cfg.TextoRodape;

            int espacosAntes = (62 - agradecimento.Length) / 2;
            cupomBuilder.AppendLine(new string(' ', espacosAntes) + agradecimento);

            using (var font = new Font("Segoi UI", 9))
            using (var bold = new Font("Segoi UI", 9, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString("                   BeautyMoon Calçados", bold, brush, e.MarginBounds);
                e.Graphics.DrawString(cupomBuilder.ToString(), font, brush, e.MarginBounds);
            }

            Image logo;
            logo = Image.FromFile(cfg.Logo);
            e.Graphics.DrawImage(logo, 180, altura);
        }

        private void kbtnCupom_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Deseja Reimprimir o Cupom da Venda?","Mensagem do Sistema.",MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ImprimirCupom();
            }
        }
    }
}
