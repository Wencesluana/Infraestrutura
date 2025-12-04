using System;
using System.Windows.Forms;
using infra.Models;
using infra.Services;
using infra.Utils;

namespace infra.Forms
{
    public partial class FrmRota : Form
    {
        private readonly RotaService _service = new RotaService();

        public FrmRota()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // Validação básica
            if (string.IsNullOrWhiteSpace(txtFiliais.Text) ||
                string.IsNullOrWhiteSpace(txtMatModelo.Text) ||
                string.IsNullOrWhiteSpace(txtMatQuantidade.Text) ||
                string.IsNullOrWhiteSpace(txtMatPatrimonio.Text) ||
                string.IsNullOrWhiteSpace(txtMatFilialPrev.Text) ||
                string.IsNullOrWhiteSpace(txtResponsavel.Text) ||
                string.IsNullOrWhiteSpace(txtAjudante.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtModeloCarro.Text) ||
                string.IsNullOrWhiteSpace(txtKm.Text) ||
                string.IsNullOrWhiteSpace(txtPrevChegada.Text) ||
                string.IsNullOrWhiteSpace(txtIdRota.Text))
            {
                MessageBox.Show("Preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Validators.TryParseInt(txtMatQuantidade.Text, out int quantidade))
            {
                MessageBox.Show("Quantidade do material inválida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var rota = new Rota
            {
                FiliaisNaRota = txtFiliais.Text,
                MaterialModelo = txtMatModelo.Text,
                MaterialQuantidade = quantidade,
                MaterialPatrimonio = txtMatPatrimonio.Text,
                MaterialFilialPrevista = txtMatFilialPrev.Text,
                Responsavel = txtResponsavel.Text,
                Ajudante = txtAjudante.Text,
                PlacaCarro = txtPlaca.Text,
                ModeloCarro = txtModeloCarro.Text,
                Km = txtKm.Text,
                PrevisaoChegada = txtPrevChegada.Text,
                IdRota = txtIdRota.Text
            };

            if (_service.Salvar(rota))
                MessageBox.Show("Rota salva!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Erro ao salvar rota.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
