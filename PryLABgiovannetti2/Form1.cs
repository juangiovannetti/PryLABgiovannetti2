using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PryLABgiovannetti2
{
    public partial class frmVector : Form
    {
        public frmVector()
        {
            InitializeComponent();
        }

        String[] Meses = new string[12] { "Enero", "Febrero","Marzo","Abril","Mayo","Junio","Julio","Agosto","Septiembre","Octubre","Noviembre","Diciembre" };
        Decimal[] Importes = new Decimal[12];
        private void brnCargar_Click(object sender, EventArgs e)
        {
            Int32 i = cmbMes.SelectedIndex; 
            Decimal importe = Convert.ToDecimal(txtImporte.Text);
            Importes[i] = Importes[i] + importe;
          //MessageBox.Show("El importe se cargo correctamente");
            Listar();
            
        }

        private void frmVector_Load(object sender, EventArgs e)
        {
           cmbMes.Items.Clear();
            for (Int32 i = 0; i < Meses.Length; i++) 
                { 
                  cmbMes.Items.Add(Meses[i]);    
            
                }
            cmbMes.SelectedIndex = 0;
        }

        private void btnListarFor_Click(object sender, EventArgs e)
        {
            dgvListado.Rows.Clear();
            for (Int32 i = 0; i < Meses.Length; i++)
            {
                dgvListado.Rows.Add(Meses[i], Importes[i]);

            }
        }

        private void btnListarWhile_Click(object sender, EventArgs e)
        {
            Listar();
        }
        private void Listar()
        {
            Int32 i = 0;
            dgvListado.Rows.Clear();
            while (i < Meses.Length)
            {
                dgvListado.Rows.Add(Meses[i], Importes[i]);
                i++;
            }
        }
    }
}
