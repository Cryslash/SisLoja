using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SisLoja
{
    internal class CfgDAL
    {
        SqlConnection conexao;
        public string StringServer()
        {
            XML_DB_INFO xml = XML_DB_INFO.LoadFromFile("cfg.xml");
            string server = string.Format(@"Data Source={0};Initial Catalog=SisLoja;User Id={1};pwd={2};", xml.Server, xml.User, xml.Pass);
            return server;
        }

        public void Salvar_CFG(modeloCFG cfg)
        {
            try
            {
                string server = StringServer();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("UPDATE Definicoes SET TextoRodape = @texto, ImgLogo = @logo, CaminhoImpressora = @path, " +
                    "PortaMaquinaCartao = @port, DescDinheiro = @din, DescPix = @pix, DescCredito = @cred, DescDebito = @deb, " +
                    "TaxaParcela = @parc WHERE ID = 1",conexao);
                qrComando.Parameters.AddWithValue("@texto", cfg.TextoRodape);
                qrComando.Parameters.AddWithValue("@logo", cfg.Logo);
                qrComando.Parameters.AddWithValue("@path", cfg.Impressora);
                qrComando.Parameters.AddWithValue("@port", cfg.PortaMaquina);
                qrComando.Parameters.AddWithValue("@din", cfg.DescDin);
                qrComando.Parameters.AddWithValue("@pix", cfg.DescPix);
                qrComando.Parameters.AddWithValue("@cred", cfg.DescCred);
                qrComando.Parameters.AddWithValue("@deb", cfg.DescDeb);
                qrComando.Parameters.AddWithValue("@parc", cfg.TaxaParc);
                conexao.Open();
                qrComando.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public modeloCFG Ler_CFG()
        {
            try
            {
                string server = StringServer();
                conexao = new SqlConnection(server);
                SqlCommand qrComando = new SqlCommand("SELECT * FROM Definicoes",conexao);
                modeloCFG cfg = new modeloCFG();
                conexao.Open();
                SqlDataReader dados = qrComando.ExecuteReader();
                while (dados.Read())
                {
                    cfg.Logo = dados["ImgLogo"].ToString();
                    cfg.TextoRodape = dados["TextoRodape"].ToString();
                    cfg.Impressora = dados["CaminhoImpressora"].ToString();
                    cfg.PortaMaquina = dados["PortaMaquinaCartao"].ToString();
                    cfg.DescDin = Convert.ToDecimal(dados["DescDinheiro"]);
                    cfg.DescPix = Convert.ToDecimal(dados["DescPix"]);
                    cfg.DescCred = Convert.ToDecimal(dados["DescCredito"]);
                    cfg.DescDeb = Convert.ToDecimal(dados["DescDebito"]);
                    cfg.TaxaParc = Convert.ToDecimal(dados["TaxaParcela"]);
                }
                conexao.Close();
                return cfg;
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
}