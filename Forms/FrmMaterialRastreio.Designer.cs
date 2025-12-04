using System;
using System.Windows.Forms;

namespace infra.Forms
{
    partial class FrmMaterialRastreio
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel table;
        private Label lblMaterial;
        private TextBox txtMaterial;
        private Label lblQuantidade;
        private TextBox txtQuantidade;
        private Label lblFilialQueVeio;
        private TextBox txtFilialQueVeio;
        private Label lblDefeito;
        private TextBox txtDefeito;
        private Label lblChamadoReferente;
        private TextBox txtChamadoReferente;
        private Label lblTratativa;
        private TextBox txtTratativa;
        private Label lblSubstituido;
        private CheckBox chkSubstituido;
        private Label lblCustoGerado;
        private TextBox txtCustoGerado;
        private Label lblDataChegada;
        private DateTimePicker dtChegada;
        private Label lblDataSaida;
        private DateTimePicker dtSaidaFilial;
        private Label lblDestino;
        private TextBox txtDestino;
        private Label lblRastreio;
        private TextBox txtRastreio;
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
            this.table.ColumnCount = 2;
            this.table.RowCount = 12;
            this.table.Dock = DockStyle.Fill;
            this.table.Padding = new Padding(10);
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));

            lblMaterial = new Label() { Text = "Material", AutoSize = true, Anchor = AnchorStyles.Left };
            txtMaterial = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            lblQuantidade = new Label() { Text = "Quantidade", AutoSize = true, Anchor = AnchorStyles.Left };
            txtQuantidade = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            lblFilialQueVeio = new Label() { Text = "Filial que veio", AutoSize = true, Anchor = AnchorStyles.Left };
            txtFilialQueVeio = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            lblDefeito = new Label() { Text = "Defeito", AutoSize = true, Anchor = AnchorStyles.Left };
            txtDefeito = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right, Multiline = true, Height = 40 };

            lblChamadoReferente = new Label() { Text = "Chamado referente", AutoSize = true, Anchor = AnchorStyles.Left };
            txtChamadoReferente = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            lblTratativa = new Label() { Text = "Tratativa", AutoSize = true, Anchor = AnchorStyles.Left };
            txtTratativa = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right, Multiline = true, Height = 60 };

            lblSubstituido = new Label() { Text = "Já foi substituído?", AutoSize = true, Anchor = AnchorStyles.Left };
            chkSubstituido = new CheckBox() { Anchor = AnchorStyles.Left };

            lblCustoGerado = new Label() { Text = "Custo gerado", AutoSize = true, Anchor = AnchorStyles.Left };
            txtCustoGerado = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            lblDataChegada = new Label() { Text = "Data de chegada", AutoSize = true, Anchor = AnchorStyles.Left };
            dtChegada = new DateTimePicker() { Anchor = AnchorStyles.Left };

            lblDataSaida = new Label() { Text = "Data de saída da filial", AutoSize = true, Anchor = AnchorStyles.Left };
            dtSaidaFilial = new DateTimePicker() { Anchor = AnchorStyles.Left };

            lblDestino = new Label() { Text = "Destino", AutoSize = true, Anchor = AnchorStyles.Left };
            txtDestino = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            lblRastreio = new Label() { Text = "Rastreio de materiais", AutoSize = true, Anchor = AnchorStyles.Left };
            txtRastreio = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };

            btnSalvar = new Button() { Text = "Salvar", Width = 120, Anchor = AnchorStyles.Right };
            btnSalvar.Click += new EventHandler(this.btnSalvar_Click);

            int r = 0;
            this.table.Controls.Add(lblMaterial, 0, r); this.table.Controls.Add(txtMaterial, 1, r); r++;
            this.table.Controls.Add(lblQuantidade, 0, r); this.table.Controls.Add(txtQuantidade, 1, r); r++;
            this.table.Controls.Add(lblFilialQueVeio, 0, r); this.table.Controls.Add(txtFilialQueVeio, 1, r); r++;
            this.table.Controls.Add(lblDefeito, 0, r); this.table.Controls.Add(txtDefeito, 1, r); r++;
            this.table.Controls.Add(lblChamadoReferente, 0, r); this.table.Controls.Add(txtChamadoReferente, 1, r); r++;
            this.table.Controls.Add(lblTratativa, 0, r); this.table.Controls.Add(txtTratativa, 1, r); r++;
            this.table.Controls.Add(lblSubstituido, 0, r); this.table.Controls.Add(chkSubstituido, 1, r); r++;
            this.table.Controls.Add(lblCustoGerado, 0, r); this.table.Controls.Add(txtCustoGerado, 1, r); r++;
            this.table.Controls.Add(lblDataChegada, 0, r); this.table.Controls.Add(dtChegada, 1, r); r++;
            this.table.Controls.Add(lblDataSaida, 0, r); this.table.Controls.Add(dtSaidaFilial, 1, r); r++;
            this.table.Controls.Add(lblDestino, 0, r); this.table.Controls.Add(txtDestino, 1, r); r++;
            this.table.Controls.Add(lblRastreio, 0, r); this.table.Controls.Add(txtRastreio, 1, r); r++;
            this.table.Controls.Add(btnSalvar, 1, r);

            this.Controls.Add(this.table);
            this.Text = "Material / Rastreio";
            this.ClientSize = new System.Drawing.Size(780, 640);
            this.StartPosition = FormStartPosition.CenterParent;
        }
    }
}
