using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace SisLoja.UI
{
    public partial class fCfg : Form
    {
        public fPrincipal instanciaprincipal;
        CfgBLL cfgBLL = new CfgBLL();
        modeloCFG cfg = new modeloCFG();
        public fCfg()
        {
            InitializeComponent();
        }

        private void Carregar_Impressoras()
        {
            kcbPrinter.Items.Clear();
            foreach (var impressora in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                kcbPrinter.Items.Add(impressora);
            }
        }          

        private void fCfg_Load(object sender, EventArgs e)
        {
            cfg = cfgBLL.Ler_CFG_DAL();
            Carregar_Impressoras();
            //if (cfg.Impressora != string.Empty)
            //{
            //    kcbPrinter.Text = cfg.Impressora;
            //}
            ktbTextoCupom.Text = cfg.TextoRodape;
            ktbLogo.Text = cfg.Logo;
            kcbPrinter.Text = cfg.Impressora;
            ktbPort.Text = cfg.PortaMaquina;
            ktbDin.Text = cfg.DescDin.ToString();
            ktbPix.Text = cfg.DescPix.ToString();
            ktbCred.Text = cfg.DescCred.ToString();
            ktbDeb.Text = cfg.DescDeb.ToString();
            //ktbParc.Text = cfg.TaxaParc.ToString();
        }

        private void kbtnSalvar_Click(object sender, EventArgs e)
        {
            cfg.TextoRodape = ktbTextoCupom.Text;
            cfg.Logo = ktbLogo.Text;
            cfg.Impressora = kcbPrinter.Text;
            cfg.PortaMaquina = ktbPort.Text;
            
            cfg.DescDin = ktbDin.Text != string.Empty ? Convert.ToDecimal(ktbDin.Text) : 0;            
            cfg.DescPix = ktbPix.Text != string.Empty ? Convert.ToDecimal(ktbPix.Text) : 0;            
            cfg.DescCred = ktbCred.Text != string.Empty ? Convert.ToDecimal(ktbCred.Text) : 0;
            cfg.DescDeb = ktbDeb.Text != string.Empty ? Convert.ToDecimal(ktbDeb.Text) : 0;
            //cfg.TaxaParc = ktbParc.Text != string.Empty ? Convert.ToDecimal(ktbParc.Text) : 0;
            cfgBLL.Salvar_CFG_DAL(cfg);
        }

        private void kbtnLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog janela = new OpenFileDialog();
            janela.Title = "Abrir Imagem";
            janela.Filter = "All Files|*.*|JPG Image|*.jpg|PNG Image|*.png";
            if (janela.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ktbLogo.Text = janela.FileName;
            }
        }

        private void kbtnTerminal_Click(object sender, EventArgs e)
        {
            fTerminal terminal = new fTerminal();
            terminal.Show();
        }
    }
}
