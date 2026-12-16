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
            this.grpIndicadores = new GroupBox();
            this.lblTotalSensores = new Label();
            this.lblTotalLeituras = new Label();
            this.btnSensores = new Button();
            this.btnSimulacao = new Button();
            this.btnHistorico = new Button();
            this.btnEstatisticas = new Button();
            this.btnSair = new Button();

            this.pnlTopo.SuspendLayout();
            this.grpIndicadores.SuspendLayout();
            this.SuspendLayout();

            // pnlTopo
            this.pnlTopo.BackColor = Color.FromArgb(24, 59, 86);
            this.pnlTopo.Dock = DockStyle.Top;
            this.pnlTopo.Height = 82;
            this.pnlTopo.Padding = new Padding(16, 10, 16, 10);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location = new Point(16, 12);
            this.lblTitulo.Text = "Simulador de Rede de Sensores IoT";

            this.lblAvisoSimulacao.AutoSize = true;
            this.lblAvisoSimulacao.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblAvisoSimulacao.ForeColor = Color.FromArgb(214, 232, 245);
            this.lblAvisoSimulacao.Location = new Point(18, 46);
            this.lblAvisoSimulacao.Text = "Ambiente totalmente simulado com dados ficticios (Temperatura, Humidade e Presenca).";

            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblAvisoSimulacao);

            // grpIndicadores
            this.grpIndicadores.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpIndicadores.Location = new Point(24, 100);
            this.grpIndicadores.Size = new Size(452, 72);
            this.grpIndicadores.Text = "Estado Atual em Memoria";

            this.lblTotalSensores.AutoSize = true;
            this.lblTotalSensores.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblTotalSensores.Location = new Point(18, 30);
            this.lblTotalSensores.Text = "Sensores registados: 0";

            this.lblTotalLeituras.AutoSize = true;
            this.lblTotalLeituras.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblTotalLeituras.Location = new Point(235, 30);
            this.lblTotalLeituras.Text = "Leituras no historico: 0";

            this.grpIndicadores.Controls.Add(this.lblTotalSensores);
            this.grpIndicadores.Controls.Add(this.lblTotalLeituras);

            // Botoes de navegacao
            int btnX = 24;
            int btnY = 190;
            int btnW = 216;
            int btnH = 44;
            int gapX = 20;
            int gapY = 14;

            this.btnSensores.BackColor = Color.FromArgb(37, 99, 143);
            this.btnSensores.FlatStyle = FlatStyle.Flat;
            this.btnSensores.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSensores.ForeColor = Color.White;
            this.btnSensores.Location = new Point(btnX, btnY);
            this.btnSensores.Size = new Size(btnW, btnH);
            this.btnSensores.Text = "1. Sensores";
            this.btnSensores.UseVisualStyleBackColor = false;
            this.btnSensores.Click += new System.EventHandler(this.btnSensores_Click);

            this.btnSimulacao.BackColor = Color.FromArgb(37, 99, 143);
            this.btnSimulacao.FlatStyle = FlatStyle.Flat;
            this.btnSimulacao.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSimulacao.ForeColor = Color.White;
            this.btnSimulacao.Location = new Point(btnX + btnW + gapX, btnY);
            this.btnSimulacao.Size = new Size(btnW, btnH);
            this.btnSimulacao.Text = "2. Simulacao";
            this.btnSimulacao.UseVisualStyleBackColor = false;
            this.btnSimulacao.Click += new System.EventHandler(this.btnSimulacao_Click);

            this.btnHistorico.BackColor = Color.FromArgb(62, 118, 156);
            this.btnHistorico.FlatStyle = FlatStyle.Flat;
            this.btnHistorico.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnHistorico.ForeColor = Color.White;
            this.btnHistorico.Location = new Point(btnX, btnY + btnH + gapY);
            this.btnHistorico.Size = new Size(btnW, btnH);
            this.btnHistorico.Text = "3. Historico";
            this.btnHistorico.UseVisualStyleBackColor = false;
            this.btnHistorico.Click += new System.EventHandler(this.btnHistorico_Click);

            this.btnEstatisticas.BackColor = Color.FromArgb(62, 118, 156);
            this.btnEstatisticas.FlatStyle = FlatStyle.Flat;
            this.btnEstatisticas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnEstatisticas.ForeColor = Color.White;
            this.btnEstatisticas.Location = new Point(btnX + btnW + gapX, btnY + btnH + gapY);
            this.btnEstatisticas.Size = new Size(btnW, btnH);
            this.btnEstatisticas.Text = "4. Estatisticas";
            this.btnEstatisticas.UseVisualStyleBackColor = false;
            this.btnEstatisticas.Click += new System.EventHandler(this.btnEstatisticas_Click);

            this.btnSair.BackColor = Color.FromArgb(166, 48, 48);
            this.btnSair.FlatStyle = FlatStyle.Flat;
            this.btnSair.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSair.ForeColor = Color.White;
            this.btnSair.Location = new Point(356, btnY + (btnH + gapY) * 2 + 6);
            this.btnSair.Size = new Size(120, 38);
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);

            // FrmPrincipal
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.ClientSize = new Size(500, 365);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Simulador de Rede de Sensores IoT - Menu Principal";

            this.Controls.Add(this.pnlTopo);
            this.Controls.Add(this.grpIndicadores);
            this.Controls.Add(this.btnSensores);
            this.Controls.Add(this.btnSimulacao);
            this.Controls.Add(this.btnHistorico);
            this.Controls.Add(this.btnEstatisticas);
            this.Controls.Add(this.btnSair);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.grpIndicadores.ResumeLayout(false);
            this.grpIndicadores.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}