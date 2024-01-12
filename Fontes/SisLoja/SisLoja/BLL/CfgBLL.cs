using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SisLoja
{
    public class CfgBLL
    {
        CfgDAL DAL = new CfgDAL();
        public void Salvar_CFG_DAL(modeloCFG modelo)
        {
            DAL.Salvar_CFG(modelo);
        }
        public modeloCFG Ler_CFG_DAL()
        {
            modeloCFG cfg = DAL.Ler_CFG();
            return cfg;
        }
    }
}