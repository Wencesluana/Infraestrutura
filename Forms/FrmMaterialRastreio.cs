using System;
using System.Windows.Forms;
using infra.Models;
using infra.Services;
using infra.Utils;

namespace infra.Forms
{
    public partial class FrmMaterialRastreio : Form
    {
        private readonly MaterialRastreioService _service = new MaterialRastreioService();

        public FrmMaterialRastreio()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // Valida campos obrigatórios
            if (string.IsNullOrWhiteSpace(txtMaterial.Text) ||
                string.IsNullOrWhiteSpace(txtQuantidade.Text) ||
                string.IsNullOrWhiteSpace(txtFilialQueVeio.Text) ||
                string.IsNullOrWhiteSpace(txtDefeito.Text) ||
                string.IsNullOrWhiteSpace(txtChamadoReferente.Text) ||
                string.IsNullOrWhiteSpace(txtTratativa.Text) ||
                string.IsNullOrWhiteSpace(txtCustoGerado.Text) ||
                string.IsNullOrWhiteSpace(txtDestino.Text) ||
                string.IsNullOrWhiteSpace(txtRastreio.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Validators.TryParseInt(txtQuantidade.Text, out int quantidade))
            {
                MessageBox.Show("Quantidade inválida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validators.TryParseDecimal(txtCustoGerado.Text, out decimal custo))
            {
                MessageBox.Show("Custo gerado inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var item = new MaterialRastreio
            {
                Material = txtMaterial.Text,
                Quantidade = quantidade,
                FilialQueVeio = txtFilialQueVeio.Text,
                Defeito = txtDefeito.Text,
                ChamadoReferente = txtChamadoReferente.Text,
                Tratativa = txtTratativa.Text,
                JaFoiSubstituido = chkSubstituido.Checked,
                CustoGerado = custo,
                DataChegada = dtChegada.Value,
                DataSaidaFilial = dtSaidaFilial.Value,
                Destino = txtDestino.Text,
                RastreioMateriais = txtRastreio.Text
            };

            if (_service.Salvar(item))
                MessageBox.Show("Informações salvas!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Erro ao salvar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
