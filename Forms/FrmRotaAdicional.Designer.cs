using System.Windows.Forms;

namespace infra.Forms
{
    partial class FrmRotaAdicional
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel table;
        private Label lblIdRota;
        private TextBox txtIdRota;
        private Label lblResponsavel;
        private TextBox txtResponsavel;
        private Label lblRotaAdicional;
        private CheckBox chkRotaAdicional;
        private Label lblMateriaisUtilizados;
        private TextBox txtMateriaisUtilizados;
        private Label lblMateriaisRetornados;
        private TextBox txtMateriaisRetornados;
        private Label lblKm;
        private TextBox txtKm;
        private Label lblObservacao;
        private TextBox txtObservacao;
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
            this.table.RowCount = 7;
            this.table.Dock = DockStyle.Fill;
            this.table.Padding = new Padding(10);
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));

            lblIdRota = new Label() { Text = "Id de rota", AutoSize = true, Anchor = AnchorStyles.Left };
            txtIdRota = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblResponsavel = new Label() { Text = "Responsável pela rota", AutoSize = true, Anchor = AnchorStyles.Left };
            txtResponsavel = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblRotaAdicional = new Label() { Text = "Rota adicional realizada?", AutoSize = true, Anchor = AnchorStyles.Left };
            chkRotaAdicional = new CheckBox() { Anchor = AnchorStyles.Left };

            lblMateriaisUtilizados = new Label() { Text = "Materiais utilizados", AutoSize = true, Anchor = AnchorStyles.Left };
            txtMateriaisUtilizados = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right, Multiline = true, Height = 60 };
            lblMateriaisRetornados = new Label() { Text = "Materiais que retornaram", AutoSize = true, Anchor = AnchorStyles.Left };
            txtMateriaisRetornados = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right, Multiline = true, Height = 60 };

            lblKm = new Label() { Text = "KM veículo", AutoSize = true, Anchor = AnchorStyles.Left };
            txtKm = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            lblObservacao = new Label() { Text = "Observação", AutoSize = true, Anchor = AnchorStyles.Left };
            txtObservacao = new TextBox() { Anchor = AnchorStyles.Left | AnchorStyles.Right, Multiline = true, Height = 60 };

            btnSalvar = new Button() { Text = "Salvar", Width = 120, Anchor = AnchorStyles.Right };
            btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);

            int r = 0;
            this.table.Controls.Add(lblIdRota, 0, r); this.table.Controls.Add(txtIdRota, 1, r); r++;
            this.table.Controls.Add(lblResponsavel, 0, r); this.table.Controls.Add(txtResponsavel, 1, r); r++;
            this.table.Controls.Add(lblRotaAdicional, 0, r); this.table.Controls.Add(chkRotaAdicional, 1, r); r++;
            this.table.Controls.Add(lblMateriaisUtilizados, 0, r); this.table.Controls.Add(txtMateriaisUtilizados, 1, r); r++;
            this.table.Controls.Add(lblMateriaisRetornados, 0, r); this.table.Controls.Add(txtMateriaisRetornados, 1, r); r++;
            this.table.Controls.Add(lblKm, 0, r); this.table.Controls.Add(txtKm, 1, r); r++;
            this.table.Controls.Add(lblObservacao, 0, r); this.table.Controls.Add(txtObservacao, 1, r); r++;
            this.table.Controls.Add(btnSalvar, 1, r);

            this.Controls.Add(this.table);
            this.Text = "Rota Adicional";
            this.ClientSize = new System.Drawing.Size(700, 520);
            this.StartPosition = FormStartPosition.CenterParent;
        }
    }
}
