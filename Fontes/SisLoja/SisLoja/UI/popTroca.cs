using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using pix_payload_generator.net.Models.CobrancaModels;
using pix_payload_generator.net.Models.PayloadModels;

namespace SisLoja.UI
{
    public partial class popTroca : KryptonForm
    {
        CfgBLL cfgBLL = new CfgBLL();
        public fConVendas fconvendas = new fConVendas();
        string stringToQrCode;

        public popTroca()
        {
            InitializeComponent();
        }

        private void popTroca_KeyDown(object sender, KeyEventArgs e)
        {
            //1-dinheiro
            //2-pix
            //3-crédito a vista
            //4-crédito parcelado
            //5-débito
            modeloCFG cfg = cfgBLL.Ler_CFG_DAL();

            if (e.KeyCode == Keys.D1)
            {
                fConVendas.dadosvenda.TipoPagamento = 1;
                fConVendas.descontodiferenca = Math.Round(fConVendas.diferenca * Convert.ToDecimal(cfg.DescDin / 100), 2);
                PagDinheiro();
                lbltextopgto.Text = string.Format("Valor a ser pago: R${0}", Math.Truncate((fConVendas.diferenca - fConVendas.descontodiferenca)*100)/100);
            }
            if (e.KeyCode == Keys.D2)
            {
                fConVendas.dadosvenda.TipoPagamento = 2;
                fConVendas.descontodiferenca = Math.Round(fConVendas.diferenca * Convert.ToDecimal(cfg.DescPix / 100), 2);
                PagPix();
                lbltextopgto.Text = string.Format("Valor a ser pago: R${0}", Math.Truncate((fConVendas.diferenca - fConVendas.descontodiferenca) * 100) / 100);
            }
            if (e.KeyCode == Keys.D3)
            {
                fConVendas.dadosvenda.TipoPagamento = 3;
                fConVendas.descontodiferenca = Math.Round(fConVendas.diferenca * Convert.ToDecimal(cfg.DescCred / 100), 2);
                this.Close();
            }
            if (e.KeyCode == Keys.D4)
            {
                fConVendas.dadosvenda.TipoPagamento = 4;
                fConVendas.descontodiferenca = 0;
                PagCreditoParcelado();
            }
            if (e.KeyCode == Keys.D5)
            {
                fConVendas.dadosvenda.TipoPagamento = 5;
                fConVendas.descontodiferenca = Math.Round(fConVendas.diferenca * Convert.ToDecimal(cfg.DescDeb / 100), 2);
                this.Close();
            }
            if (e.KeyCode == Keys.Escape)
            {
               // fConVendas.dadosvenda.TipoPagamento = 0;
               // fConVendas.descontodiferenca = 0;
                this.Close();
            }
        }

        //-----------------------------------------
        private void PagDinheiro()
        {
            lblDinheiro.Visible = false;
            lblPix.Visible = false;
            lblCredito.Visible = false;
            lblParcelado.Visible = false;
            lblDebito.Visible = false;

            TextBox tb = new TextBox();

            tb.Size = new Size(287, 23);
            tb.Location = new Point(48, 83);
            tb.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            tb.BackColor = Color.FromArgb(37, 77, 113);
            tb.TextAlign = HorizontalAlignment.Center;
            tb.ForeColor = Color.White;
            tb.BorderStyle = BorderStyle.None;
            tb.Text = "R$ 0,00";
            tb.SelectionStart = tb.Text.Length;
            tb.TextChanged += PagDinheiroTextChanged;
            tb.KeyDown += PagDinheiroKeyDown;
            tb.KeyPress += ApenasNumeros;

            this.pSkin.Controls.Add(tb);
            tb.Focus();
        }

        private void PagDinheiroTextChanged(object sender, EventArgs e)
        {
            bool tirarzero = false;
            if (((TextBox)sender).Text[3] == '0' && ((TextBox)sender).Text.Length >= 7)
            {
                tirarzero = true;
            }

            string texto = ((TextBox)sender).Text.Replace(",", "").Replace("R$ ", "");
            if (tirarzero)
                texto = texto.Substring(1);
            string textocorrigido = texto;

            if (texto.Length < 3)
            {
                for (int i = 0; i < texto.Length; i++)
                {
                    textocorrigido = string.Format("0{0}", texto);
                }
            }

            StringBuilder builder = new StringBuilder(textocorrigido);
            int posicaovirgula = builder.Length - 2;

            builder.Insert(posicaovirgula, ",");
            string textofinal = string.Format("R$ {0}", builder.ToString());

            ((TextBox)sender).Text = textofinal;
            ((TextBox)sender).SelectionStart = textofinal.Length;
        }

        private void PagDinheiroKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                decimal valordigitado = Convert.ToDecimal(((TextBox)sender).Text.Replace("R$ ", ""));
                if (valordigitado >= fConVendas.diferenca - fConVendas.descontodiferenca)
                {
                    //fConVendas.dadosvenda.ValorPago = valordigitado;                    
                    this.Close();
                }
                else
                {
                    MessageBox.Show("O valor informado não é suficiente para o pagamento.", "Mensagem do Sistema.",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    ((TextBox)sender).Text = "R$ 0,00";
                }
            }
        }
        //-----------------------------------------

        private void PagCreditoParcelado()
        {
            lblDinheiro.Visible = false;
            lblPix.Visible = false;
            lblCredito.Visible = false;
            lblParcelado.Visible = false;
            lblDebito.Visible = false;

            Label lbl = new Label();
            lbl.Text = "Número de Parcelas";
            lbl.Font = new Font("Segoe UI", 16, FontStyle.Regular);
            lbl.ForeColor = Color.White;
            lbl.Size = new Size(207, 30);
            lbl.Location = new Point(48, 83);

            TextBox tb = new TextBox();
            tb.Size = new Size(50, 23);
            tb.Location = new Point(280, 83);
            tb.Font = new Font("Segoe UI", 16, FontStyle.Regular);
            tb.BackColor = Color.FromArgb(37, 77, 113);
            tb.ForeColor = Color.White;
            tb.BorderStyle = BorderStyle.None;
            tb.KeyDown += PagCreditoParceladoKeyDown;
            tb.KeyPress += ApenasNumeros;

            this.pSkin.Controls.Add(lbl);
            this.pSkin.Controls.Add(tb);
            tb.Focus();
        }

        private void PagCreditoParceladoKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                fConVendas.dadosvenda.NumParcelas = Convert.ToInt32(((TextBox)sender).Text); //<---
                if (fConVendas.dadosvenda.NumParcelas > 3) //<---
                {
                    //modeloCFG cfg = cfgBLL.Ler_CFG_DAL();

                    decimal juros = Convert.ToDecimal(ObterPorcentagemCobrada(fConVendas.dadosvenda.NumParcelas)); //<---
                    fConVendas.dadosvenda.ValorPago = Math.Round(fConVendas.diferenca + fConVendas.diferenca * juros / 100, 2);
                }
                if (fConVendas.dadosvenda.NumParcelas <= 3)
                {
                    fConVendas.dadosvenda.ValorPago = fConVendas.diferenca;
                }
                this.Close();
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        private double ObterPorcentagemCobrada(int numParcelas)
        {
            switch (numParcelas)
            {
                case 4: return 3.10;
                case 5: return 4.70;
                case 6: return 6.20;
                case 7: return 7.90;
                case 8: return 9.55;
                case 9: return 11.20;
                case 10: return 12.90;
                default: return 0.0;
            }
        }
        //----------------------------------

        private void PagPix()
        {
            lblDinheiro.Visible = false;
            lblPix.Visible = false;
            lblCredito.Visible = false;
            lblParcelado.Visible = false;
            lblDebito.Visible = false;

            Cobranca cobranca = new Cobranca(_chave: "5a00ab38-6371-4c8d-b274-750718121b25")
            {
                SolicitacaoPagador = String.Format("Pagamento da Venda {0}", fVendas.dadosvenda.Id),
                Valor = new Valor
                {
                    Original = Convert.ToString(fConVendas.diferenca - fConVendas.descontodiferenca).Replace(",", ".")
                }
            };
            var payload = cobranca.ToPayload(fVendas.dadosvenda.Id.ToString(), new Merchant("Crystofher Lins", "Maranguape"));

            stringToQrCode = payload.GenerateStringToQrCode();


            QRCoder.QRCodeGenerator gen = new QRCoder.QRCodeGenerator();
            var dados = gen.CreateQrCode(stringToQrCode, QRCoder.QRCodeGenerator.ECCLevel.H);
            var qrcode = new QRCoder.QRCode(dados);
            pbPix.Image = qrcode.GetGraphic(50);
            pbPix.Visible = true;
            MessageBox.Show("Escaneie o QrCode para realizar o pagamento.", "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //----------------------------------
        private void ApenasNumeros(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                // backspace
            }
            else if ((e.KeyChar < 48) || (e.KeyChar > 57))
            {
                // 0 - 9
                e.Handled = true;
            }
        }

        private void popTroca_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (fConVendas.dadosvenda.TipoPagamento != 0)
                fconvendas.pagamento_diferenca();
        }
    }
}
