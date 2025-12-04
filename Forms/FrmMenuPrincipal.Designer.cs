using System.Windows.Forms;

namespace infra.Forms
{
    partial class FrmMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuRotas;
        private ToolStripMenuItem menuRelatorios;

        private Panel pnlCards;
        private Panel cardSaida;
        private Panel cardEntrada;
        private Panel cardMateriais;
        private Button btnRotaSaida;
        private Button btnRotaEntrada;
        private Button btnMateriais;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new MenuStrip();
            this.menuRotas = new ToolStripMenuItem();
            this.menuRelatorios = new ToolStripMenuItem();

            this.pnlCards = new Panel();
            this.cardSaida = new Panel();
            this.cardEntrada = new Panel();
            this.cardMateriais = new Panel();
            this.btnRotaSaida = new Button();
            this.btnRotaEntrada = new Button();
            this.btnMateriais = new Button();

            // menuStrip
            this.menuStrip.Items.AddRange(new ToolStripItem[] {
                this.menuRotas, this.menuRelatorios
            });
            this.menuStrip.Dock = DockStyle.Top;
            this.menuStrip.BackColor = System.Drawing.Color.LightGray;
            this.menuStrip.Height = 28;
            this.menuRotas.Text = "Rotas";
            this.menuRelatorios.Text = "Relatórios";
            this.menuRotas.Click += new System.EventHandler(this.menuRotas_Click);
            this.menuRelatorios.Click += new System.EventHandler(this.menuRelatorios_Click);

            // pnlCards
            this.pnlCards.Dock = DockStyle.Fill;
            this.pnlCards.Padding = new Padding(30);

            // cardSaida
            this.cardSaida.BorderStyle = BorderStyle.FixedSingle;
            this.cardSaida.Size = new System.Drawing.Size(220, 140);
            this.cardSaida.Location = new System.Drawing.Point(30, 30);

            this.btnRotaSaida.Text = "Rota Saída";
            this.btnRotaSaida.Dock = DockStyle.Fill;
            this.btnRotaSaida.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnRotaSaida.Click += new System.EventHandler(this.btnRotaSaida_Click);
            this.cardSaida.Controls.Add(this.btnRotaSaida);

            // cardEntrada
            this.cardEntrada.BorderStyle = BorderStyle.FixedSingle;
            this.cardEntrada.Size = new System.Drawing.Size(220, 140);
            this.cardEntrada.Location = new System.Drawing.Point(280, 30);

            this.btnRotaEntrada.Text = "Rota Entrada";
            this.btnRotaEntrada.Dock = DockStyle.Fill;
            this.btnRotaEntrada.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnRotaEntrada.Click += new System.EventHandler(this.btnRotaEntrada_Click);
            this.cardEntrada.Controls.Add(this.btnRotaEntrada);

            // cardMateriais
            this.cardMateriais.BorderStyle = BorderStyle.FixedSingle;
            this.cardMateriais.Size = new System.Drawing.Size(220, 140);
            this.cardMateriais.Location = new System.Drawing.Point(530, 30);

            this.btnMateriais.Text = "Materiais";
            this.btnMateriais.Dock = DockStyle.Fill;
            this.btnMateriais.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMateriais.Click += new System.EventHandler(this.btnMateriais_Click);
            this.cardMateriais.Controls.Add(this.btnMateriais);

            // FrmMenuPrincipal
            this.ClientSize = new System.Drawing.Size(800, 360);
            this.Controls.Add(this.cardSaida);
            this.Controls.Add(this.cardEntrada);
            this.Controls.Add(this.cardMateriais);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Menu Principal";
        }
    }
}
