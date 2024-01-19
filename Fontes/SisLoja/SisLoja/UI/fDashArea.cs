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

namespace SisLoja.UI
{
    public partial class fDashArea : KryptonForm
    {
        public fPrincipal instanciaprincipal;
        public fDashArea()
        {
            InitializeComponent();
        }

        private void fDashArea_Load(object sender, EventArgs e)
        {
            instanciaprincipal.btnHome_Click(sender, e);
        }
    }
}
