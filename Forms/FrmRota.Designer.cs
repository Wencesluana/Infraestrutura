using System.Windows.Forms;

namespace infra.Forms
{
    partial class FrmRota
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel table;
        private Label lblFiliais;
        private TextBox txtFiliais;

        private Label lblMatModelo;
        private TextBox txtMatModelo;

        private Label lblMatQuantidade;
        private TextBox txtMatQuantidade;

        private Label lblMatPatrimonio;
        private TextBox txtMatPatrimonio;

        private Label lblMatFilialPrev;
        private TextBox txtMatFilialPrev;

        private Label lblResponsavel;
        private TextBox txtResponsavel;

        private Label lblAjudante;
        private TextBox txtAjudante;

        private Label lblPlaca;
        private TextBox txtPlaca;

        private Label lblModeloCarro;
        private TextBox txtModeloCarro;

        private Label lblKm;
        private TextBox txtKm;

        private Label lblPrevChegada;
        private TextBox txtPrevChegada;

        private Label lblIdRota;
        private TextBox txtIdRota;

        private Button btnSalvar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.table = new TableLayoutPanel();
            this.table.ColumnCount = 4;
            this.table.RowCount = 7;
            this.table.Dock = DockStyle.Fill;
            this.table.Padding = new Padding(10);
            this.table.AutoSize = true;
            this.table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            // Row 0 - Filiais (span 3 cols)
            lblFiliais = new Label() { Text = "Filiais na rota", AutoSize = true, Anchor = AnchorStyles.Left };
            txtFiliais = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            this.table.Controls.Add(lblFiliais, 0, 0);
            this.table.SetColumnSpan(txtFiliais, 3);
            this.table.Controls.Add(txtFiliais, 0, 1);

            // Row 1 - Material Modelo / Quantidade / Patrimônio / Filial Prevista
            lblMatModelo = new Label() { Text = "Material - Modelo", AutoSize = true, Anchor = AnchorStyles.Left };
            txtMatModelo = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblMatQuantidade = new Label() { Text = "Quantidade", AutoSize = true, Anchor = AnchorStyles.Left };
            txtMatQuantidade = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            this.table.Controls.Add(lblMatModelo, 0, 2);
            this.table.Controls.Add(txtMatModelo, 0, 3);
            this.table.Controls.Add(lblMatQuantidade, 1, 2);
            this.table.Controls.Add(txtMatQuantidade, 1, 3);

            lblMatPatrimonio = new Label() { Text = "Patrimônio", AutoSize = true, Anchor = AnchorStyles.Left };
            txtMatPatrimonio = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblMatFilialPrev = new Label() { Text = "Filial prevista", AutoSize = true, Anchor = AnchorStyles.Left };
            txtMatFilialPrev = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            this.table.Controls.Add(lblMatPatrimonio, 2, 2);
            this.table.Controls.Add(txtMatPatrimonio, 2, 3);
            this.table.Controls.Add(lblMatFilialPrev, 3, 2);
            this.table.Controls.Add(txtMatFilialPrev, 3, 3);

            // Row 2 - Responsável / Ajudante
            lblResponsavel = new Label() { Text = "Responsável pelo veículo", AutoSize = true, Anchor = AnchorStyles.Left };
            txtResponsavel = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblAjudante = new Label() { Text = "Ajudante", AutoSize = true, Anchor = AnchorStyles.Left };
            txtAjudante = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            this.table.Controls.Add(lblResponsavel, 0, 4);
            this.table.Controls.Add(txtResponsavel, 0, 5);
            this.table.Controls.Add(lblAjudante, 1, 4);
            this.table.Controls.Add(txtAjudante, 1, 5);

            // Row 3 - Placa / Modelo / Km / Previsão chegada
            lblPlaca = new Label() { Text = "Placa do carro", AutoSize = true, Anchor = AnchorStyles.Left };
            txtPlaca = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblModeloCarro = new Label() { Text = "Modelo do carro", AutoSize = true, Anchor = AnchorStyles.Left };
            txtModeloCarro = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblKm = new Label() { Text = "KM", AutoSize = true, Anchor = AnchorStyles.Left };
            txtKm = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblPrevChegada = new Label() { Text = "Previsão de chegada", AutoSize = true, Anchor = AnchorStyles.Left };
            txtPrevChegada = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            this.table.Controls.Add(lblPlaca, 0, 6);
            this.table.Controls.Add(txtPlaca, 0, 7);
            this.table.Controls.Add(lblModeloCarro, 1, 6);
            this.table.Controls.Add(txtModeloCarro, 1, 7);
            this.table.Controls.Add(lblKm, 2, 6);
            this.table.Controls.Add(txtKm, 2, 7);
            this.table.Controls.Add(lblPrevChegada, 3, 6);
            this.table.Controls.Add(txtPrevChegada, 3, 7);

            // Row 4 - IdRota and Save button
            lblIdRota = new Label() { Text = "Id Rota", AutoSize = true, Anchor = AnchorStyles.Left };
            txtIdRota = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            btnSalvar = new Button() { Text = "Salvar", Anchor = AnchorStyles.Right, Width = 120 };
            btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);

            this.table.Controls.Add(lblIdRota, 0, 8);
            this.table.Controls.Add(txtIdRota, 0, 9);
            this.table.SetColumnSpan(txtIdRota, 3);
            this.table.Controls.Add(btnSalvar, 3, 9);

            // Finaliza form
            this.Controls.Add(this.table);
            this.Text = "Rota - Saída";
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(900, 520);
        }
    }
}
