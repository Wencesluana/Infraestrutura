using System;
using System.Windows.Forms;

namespace infra.Forms
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void menuRotas_Click(object sender, EventArgs e)
        {
            // exibe menu interno; aqui vamos abrir a tela de Rota Saída (padrão)
            OpenRotaSaida();
        }

        private void menuRelatorios_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidade de relatórios ainda não implementada.", "Relatórios");
        }

        private void btnRotaSaida_Click(object sender, EventArgs e)
        {
            OpenRotaSaida();
        }

        private void btnRotaEntrada_Click(object sender, EventArgs e)
        {
            using (var f = new FrmRotaAdicional())
                f.ShowDialog();
        }

        private void btnMateriais_Click(object sender, EventArgs e)
        {
            using (var f = new FrmMaterialRastreio())
                f.ShowDialog();
        }

        private void OpenRotaSaida()
        {
            using (var f = new FrmRota())
                f.ShowDialog();
        }
    }
}
