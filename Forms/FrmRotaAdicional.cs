using System;
using System.Windows.Forms;
using infra.Models;
using infra.Services;
using infra.Utils;

namespace infra.Forms
{
    public partial class FrmRotaAdicional : Form
    {
        private readonly RotaAdicionalService _service = new RotaAdicionalService();

        public FrmRotaAdicional()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdRota.Text) ||
                string.IsNullOrWhiteSpace(txtResponsavel.Text) ||
                string.IsNullOrWhiteSpace(txtMateriaisUtilizados.Text) ||
                string.IsNullOrWhiteSpace(txtMateriaisRetornados.Text) ||
                string.IsNullOrWhiteSpace(txtKm.Text) ||
                string.IsNullOrWhiteSpace(txtObservacao.Text))
            {
                MessageBox.Show("Preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rota = new RotaAdicional
            {
                IdRota = txtIdRota.Text,
                Responsavel = txtResponsavel.Text,
                RotaAdicionalRealizada = chkRotaAdicional.Checked,
                MateriaisUtilizados = txtMateriaisUtilizados.Text,
                MateriaisRetornados = txtMateriaisRetornados.Text,
                KmVeiculo = txtKm.Text,
                Observacao = txtObservacao.Text
            };

            if (_service.Salvar(rota))
                MessageBox.Show("Rota adicional salva!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Erro ao salvar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
