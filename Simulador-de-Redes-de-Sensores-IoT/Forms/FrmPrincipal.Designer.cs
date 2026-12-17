using System.Drawing;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTopo;
        private Label lblTitulo;
        private Label lblAvisoSimulacao;
        private Panel pnlCasaIsometrica;
        private Label lblTituloCasa;
        private Label lblLegendaCasa;
        private GroupBox grpIndicadores;
        private Label lblTotalSensores;
        private Label lblTotalLeituras;
        private Button btnSensores;
        private Button btnSimulacao;
        private Button btnHistorico;
        private Button btnEstatisticas;
        private Button btnSair;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopo = new Panel();
            this.lblTitulo = new Label();
            this.lblAvisoSimulacao = new Label();
            this.pnlCasaIsometrica = new Panel();
            this.lblTituloCasa = new Label();
            this.lblLegendaCasa = new Label();
            this.grpIndicadores = new GroupBox();
            this.lblTotalSensores = new Label();
            this.lblTotalLeituras = new Label();
            this.btnSensores = new Button();
            this.btnSimulacao = new Button();
            this.btnHistorico = new Button();
            this.btnEstatisticas = new Button();
            this.btnSair = new Button();

            this.pnlTopo.SuspendLayout();
            this.pnlCasaIsometrica.SuspendLayout();
            this.grpIndicadores.SuspendLayout();
            this.SuspendLayout();

            // pnlTopo
            this.pnlTopo.BackColor = Color.FromArgb(20, 29, 41);
            this.pnlTopo.Dock = DockStyle.Top;
            this.pnlTopo.Height = 72;
            this.pnlTopo.Padding = new Padding(16, 10, 16, 10);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(236, 243, 250);
            this.lblTitulo.Location = new Point(16, 10);
            this.lblTitulo.Text = "Simulador de Rede de Sensores IoT";

            this.lblAvisoSimulacao.AutoSize = true;
            this.lblAvisoSimulacao.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblAvisoSimulacao.ForeColor = Color.FromArgb(142, 165, 188);
            this.lblAvisoSimulacao.Location = new Point(18, 40);
            this.lblAvisoSimulacao.Text = "Simulacao com dados ficticios  |  Vista isometrica (Luzes, AC e Rega) + Menu de controlo";

            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblAvisoSimulacao);

            // pnlCasaIsometrica (Lado Esquerdo)
            this.pnlCasaIsometrica.BackColor = Color.FromArgb(24, 34, 48);
            this.pnlCasaIsometrica.BorderStyle = BorderStyle.FixedSingle;
            this.pnlCasaIsometrica.Location = new Point(16, 86);
            this.pnlCasaIsometrica.Size = new Size(580, 410);
            this.pnlCasaIsometrica.Paint += new PaintEventHandler(this.pnlCasaIsometrica_Paint);

            this.lblTituloCasa.AutoSize = true;
            this.lblTituloCasa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTituloCasa.ForeColor = Color.FromArgb(215, 228, 242);
            this.lblTituloCasa.Location = new Point(14, 12);
            this.lblTituloCasa.Text = "CASA ISOMETRICA - AREAS E ATUADORES SIMULADOS";

            this.lblLegendaCasa.AutoSize = true;
            this.lblLegendaCasa.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblLegendaCasa.ForeColor = Color.FromArgb(145, 168, 190);
            this.lblLegendaCasa.Location = new Point(14, 382);
            this.lblLegendaCasa.Text = "Presenca -> Luzes   |   Temperatura -> Ar Condicionado (AC)   |   Humidade -> Rega de Plantas";

            this.pnlCasaIsometrica.Controls.Add(this.lblTituloCasa);
            this.pnlCasaIsometrica.Controls.Add(this.lblLegendaCasa);

            // grpIndicadores (Lado Direito)
            int rightX = 612;
            int rightW = 336;

            this.grpIndicadores.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpIndicadores.ForeColor = Color.FromArgb(205, 220, 236);
            this.grpIndicadores.Location = new Point(rightX, 86);
            this.grpIndicadores.Size = new Size(rightW, 84);
            this.grpIndicadores.Text = "Estado Atual em Memoria";

            this.lblTotalSensores.AutoSize = true;
            this.lblTotalSensores.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblTotalSensores.ForeColor = Color.FromArgb(230, 240, 250);
            this.lblTotalSensores.Location = new Point(16, 28);
            this.lblTotalSensores.Text = "Sensores registados: 0";

            this.lblTotalLeituras.AutoSize = true;
            this.lblTotalLeituras.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblTotalLeituras.ForeColor = Color.FromArgb(230, 240, 250);
            this.lblTotalLeituras.Location = new Point(16, 54);
            this.lblTotalLeituras.Text = "Leituras no historico: 0";

            this.grpIndicadores.Controls.Add(this.lblTotalSensores);
            this.grpIndicadores.Controls.Add(this.lblTotalLeituras);

            // Botoes de navegacao (Lado Direito)
            int btnY = 186;
            int btnH = 44;
            int gapY = 10;

            this.btnSensores.BackColor = Color.FromArgb(36, 92, 138);
            this.btnSensores.FlatStyle = FlatStyle.Flat;
            this.btnSensores.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSensores.ForeColor = Color.White;
            this.btnSensores.Location = new Point(rightX, btnY);
            this.btnSensores.Size = new Size(rightW, btnH);
            this.btnSensores.Text = "1. Sensores";
            this.btnSensores.UseVisualStyleBackColor = false;
            this.btnSensores.Click += new System.EventHandler(this.btnSensores_Click);

            this.btnSimulacao.BackColor = Color.FromArgb(36, 92, 138);
            this.btnSimulacao.FlatStyle = FlatStyle.Flat;
            this.btnSimulacao.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSimulacao.ForeColor = Color.White;
            this.btnSimulacao.Location = new Point(rightX, btnY + (btnH + gapY));
            this.btnSimulacao.Size = new Size(rightW, btnH);
            this.btnSimulacao.Text = "2. Simulacao";
            this.btnSimulacao.UseVisualStyleBackColor = false;
            this.btnSimulacao.Click += new System.EventHandler(this.btnSimulacao_Click);

            this.btnHistorico.BackColor = Color.FromArgb(46, 72, 98);
            this.btnHistorico.FlatStyle = FlatStyle.Flat;
            this.btnHistorico.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnHistorico.ForeColor = Color.White;
            this.btnHistorico.Location = new Point(rightX, btnY + (btnH + gapY) * 2);
            this.btnHistorico.Size = new Size(rightW, btnH);
            this.btnHistorico.Text = "3. Historico";
            this.btnHistorico.UseVisualStyleBackColor = false;
            this.btnHistorico.Click += new System.EventHandler(this.btnHistorico_Click);

            this.btnEstatisticas.BackColor = Color.FromArgb(46, 72, 98);
            this.btnEstatisticas.FlatStyle = FlatStyle.Flat;
            this.btnEstatisticas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnEstatisticas.ForeColor = Color.White;
            this.btnEstatisticas.Location = new Point(rightX, btnY + (btnH + gapY) * 3);
            this.btnEstatisticas.Size = new Size(rightW, btnH);
            this.btnEstatisticas.Text = "4. Estatisticas";
            this.btnEstatisticas.UseVisualStyleBackColor = false;
            this.btnEstatisticas.Click += new System.EventHandler(this.btnEstatisticas_Click);

            this.btnSair.BackColor = Color.FromArgb(148, 42, 42);
            this.btnSair.FlatStyle = FlatStyle.Flat;
            this.btnSair.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSair.ForeColor = Color.White;
            this.btnSair.Location = new Point(rightX + rightW - 130, 458);
            this.btnSair.Size = new Size(130, 38);
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);

            // FrmPrincipal
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(16, 24, 35);
            this.ClientSize = new Size(964, 512);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Simulador de Rede de Sensores IoT - Casa Isometrica";

            this.Controls.Add(this.pnlTopo);
            this.Controls.Add(this.pnlCasaIsometrica);
            this.Controls.Add(this.grpIndicadores);
            this.Controls.Add(this.btnSensores);
            this.Controls.Add(this.btnSimulacao);
            this.Controls.Add(this.btnHistorico);
            this.Controls.Add(this.btnEstatisticas);
            this.Controls.Add(this.btnSair);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlCasaIsometrica.ResumeLayout(false);
            this.pnlCasaIsometrica.PerformLayout();
            this.grpIndicadores.ResumeLayout(false);
            this.grpIndicadores.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}