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
using pix_payload_generator;
using pix_payload_generator.net.Models.CobrancaModels;
using pix_payload_generator.net.Models.PayloadModels;

namespace SisLoja.UI
{
    public partial class popTipoPagamento : KryptonForm
    {
        //public modeloVenda dadosvenda;
        public fVendas fvendas;
        CfgBLL cfgBLL = new CfgBLL();        

        public popTipoPagamento()
        {
            InitializeComponent();
        }

        private void popTipoPagamento_KeyDown(object sender, KeyEventArgs e)
        {
            //1-dinheiro
            //2-pix
            //3-crédito a vista
            //4-crédito parcelado
            //5-débito
            modeloCFG cfg = cfgBLL.Ler_CFG_DAL();

            if (e.KeyCode == Keys.D1)
            {
                fVendas.dadosvenda.TipoPagamento = 1;
                // fvendas.valordesconto = Math.Round(fvendas.valortotal * Convert.ToDecimal(0.10), 2);
                fvendas.valordesconto = Math.Round(fvendas.valortotal * Convert.ToDecimal(cfg.DescDin / 100), 2);
                fvendas.lblDesc.Text = string.Format("Descontos: R$ {0}", fvendas.valordesconto);
                fvendas.lblValorTotal.Text = string.Format("{0}", fvendas.valortotal - fvendas.valordesconto);
                fvendas.lblValorPago.Text = "Valor Pago:";
                fvendas.lblTroco.Text = "Troco:";
                fvendas.pbPix.Visible = false;
                PagDinheiro();
            }
            if (e.KeyCode == Keys.D2)
            {
                fVendas.dadosvenda.TipoPagamento = 2;
                fvendas.valordesconto = Math.Round(fvendas.valortotal * Convert.ToDecimal(cfg.DescPix / 100), 2);
                fvendas.lblDesc.Text = string.Format("Descontos: R$ {0}", fvendas.valordesconto);
                fvendas.lblValorTotal.Text = string.Format("{0}", fvendas.valortotal - fvendas.valordesconto);
                fvendas.lblValorPago.Visible = false;
                fvendas.lblTroco.Visible = false;
                PagPix();
                this.Close();
            }
            if (e.KeyCode == Keys.D3)
            {
                fVendas.dadosvenda.TipoPagamento = 3;
                fvendas.valordesconto = Math.Round(fvendas.valortotal * Convert.ToDecimal(cfg.DescCred / 100), 2);
                fvendas.lblDesc.Text = string.Format("Descontos: R$ {0}", fvendas.valordesconto);
                fvendas.lblValorPago.Visible = false;
                fvendas.lblTroco.Visible = false;
                fvendas.pbPix.Visible = false;
                this.Close();
            }
            if (e.KeyCode == Keys.D4)
            {
                fVendas.dadosvenda.TipoPagamento = 4;
                fvendas.valordesconto = 0;
                fvendas.lblDesc.Text = "Descontos: R$ 0,00";
                fvendas.lblValorTotal.Text = string.Format("{0}", fvendas.valortotal - fvendas.valordesconto);
                fvendas.lblValorPago.Visible = false;
                fvendas.lblTroco.Visible = false;
                fvendas.pbPix.Visible = false;
                PagCreditoParcelado();                
            }
            if (e.KeyCode == Keys.D5)
            {
                fVendas.dadosvenda.TipoPagamento = 5;
                fvendas.valordesconto = Math.Round(fvendas.valortotal * Convert.ToDecimal(cfg.DescDeb / 100), 2);
                fvendas.lblDesc.Text = string.Format("Descontos: R$ {0}", fvendas.valordesconto);
                fvendas.lblValorPago.Visible = false;
                fvendas.lblTroco.Visible = false;
                fvendas.pbPix.Visible = false;
                this.Close();
            }
            if (e.KeyCode == Keys.Escape)
            {
                fVendas.dadosvenda.TipoPagamento = 0;
                this.Close();
            }
        }

        private string CodigoVenda(int cod)
        {
            if (cod == 1) return "dinheiro";
            if (cod == 2) return "pix";
            if (cod == 3) return "crédito a vista";
            if (cod == 4) return "crédito parcelado";
            if (cod == 5) return "débito";
            return "inválido";
        }

        private void popTipoPagamento_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (fVendas.dadosvenda.TipoPagamento > 0)
            {
                fvendas.lblDescricao.Text = string.Format("Forma de Pagamento: {0}", CodigoVenda(fVendas.dadosvenda.TipoPagamento));
                //fvendas.lblValorTotal.Text = string.Format("{0}", fvendas.valortotal - fvendas.valordesconto);
            }
            if(fVendas.dadosvenda.TipoPagamento != 4)
                fvendas.lblValorTotal.Text = string.Format("{0}", fvendas.valortotal - fvendas.valordesconto);

            fvendas.dtProdutos.Visible = true;
            fvendas.tbCodBar.Focus();
        }
        private void popTipoPagamento_FormClosed(object sender, FormClosedEventArgs e)
        {
            fvendas.FinalizarVenda();
        }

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
                if (valordigitado >= fvendas.valortotal - fvendas.valordesconto)
                {
                    fVendas.dadosvenda.ValorPago = valordigitado;
                    fvendas.lblValorPago.Visible = true;
                    fvendas.lblValorPago.Text = string.Format("Valor Pago: R$ {0}", fVendas.dadosvenda.ValorPago.ToString());
                    fvendas.lblTroco.Visible = true;
                    fvendas.lblTroco.Text = string.Format("Troco: R$ {0}", fVendas.dadosvenda.ValorPago + fvendas.valordesconto - fvendas.valortotal);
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

        private void PagCreditoParceladoKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //fVendas.numparcelas = Convert.ToInt32(((TextBox)sender).Text);
                fVendas.dadosvenda.NumParcelas = Convert.ToInt32(((TextBox)sender).Text); //<---
                //if (fVendas.numparcelas > 3) 
                if (fVendas.dadosvenda.NumParcelas > 3) //<---
                {
                    modeloCFG cfg = cfgBLL.Ler_CFG_DAL();
                    fvendas.lblValorTotal.Text = fvendas.valortotal.ToString();
                    //decimal juros = Convert.ToDecimal(ObterPorcentagemCobrada(fVendas.numparcelas));
                    decimal juros = Convert.ToDecimal(ObterPorcentagemCobrada(fVendas.dadosvenda.NumParcelas)); //<---
                    //fvendas.valortotal = Math.Round(fvendas.valortotal + fvendas.valortotal * juros/100,2);
                    decimal valortemp = Math.Round(fvendas.valortotal + fvendas.valortotal * juros / 100, 2);
                    fvendas.lblValorTotal.Text = Convert.ToString(valortemp);
                    fvendas.lblDesc.Text = string.Format("Total de juros: R$ {0}", valortemp -
                        Convert.ToDecimal(fvendas.lblValorSemDesconto.Text.Replace("Valor s/ Desc.: R$ ", "")));
                    fvendas.lblDesc.Visible = true;
                    //fvendas.lblTroco.Text = string.Format("Valor da Parcela: R$: {0}", Math.Round(valortemp / fVendas.numparcelas, 2));
                    fvendas.lblTroco.Text = string.Format("Valor da Parcela: R$: {0}", Math.Round(valortemp / fVendas.dadosvenda.NumParcelas, 2)); //<---
                }
                //if (fVendas.numparcelas <= 3)
                if (fVendas.dadosvenda.NumParcelas <= 3) //<---
                {
                    //fvendas.lblTroco.Text = string.Format("Valor da Parcela: R$: {0}", Math.Round(fvendas.valortotal / fVendas.numparcelas, 2));
                    fvendas.lblTroco.Text = string.Format("Valor da Parcela: R$: {0}", Math.Round(fvendas.valortotal / fVendas.dadosvenda.NumParcelas, 2)); //<---
                }
                fvendas.lblTroco.Visible = true;
                //fvendas.lblValorPago.Text = string.Format("Número de Parcelas: {0}", fVendas.numparcelas);
                fvendas.lblValorPago.Text = string.Format("Número de Parcelas: {0}", fVendas.dadosvenda.NumParcelas); //<---
                fvendas.lblValorPago.Visible = true;
                this.Close();
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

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

        private void PagPix()
        {
            Cobranca cobranca = new Cobranca(_chave: "5a00ab38-6371-4c8d-b274-750718121b25")
            {
                SolicitacaoPagador = String.Format("Pagamento da Venda {0}", fVendas.dadosvenda.Id),
                Valor = new Valor
                {
                    Original = Convert.ToString(fvendas.valortotal - fvendas.valordesconto).Replace(",",".")
                }
            };
            var payload = cobranca.ToPayload(fVendas.dadosvenda.Id.ToString(), new Merchant("Crystofher Lins", "Maranguape"));
            
            fvendas.stringToQrCode = payload.GenerateStringToQrCode();


            QRCoder.QRCodeGenerator gen = new QRCoder.QRCodeGenerator();
            var dados = gen.CreateQrCode(fvendas.stringToQrCode, QRCoder.QRCodeGenerator.ECCLevel.H);
            var qrcode = new QRCoder.QRCode(dados);
            fvendas.pbPix.Image = qrcode.GetGraphic(50);
            fvendas.pbPix.Visible = true;
            MessageBox.Show("Escaneie o QrCode para realizar o pagamento.", "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
