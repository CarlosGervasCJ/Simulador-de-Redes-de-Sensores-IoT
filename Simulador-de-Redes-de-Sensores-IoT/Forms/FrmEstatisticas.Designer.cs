using System.Drawing;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    partial class FrmEstatisticas
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblModo;
        private ComboBox cmbModo;
        private Label lblAlvo;
        private ComboBox cmbAlvo;
        private Button btnCalcular;
        private Button btnActualizar;
        private Button btnVoltar;
        private GroupBox grpResultado;
        private Label lblNumLeituras;
        private Label lblMinimo;
        private Label lblMaximo;
        private Label lblMedia;
        private Label lblUltimaLeitura;
        private Label lblDeteccoes;
        private Label lblPercentagemPresenca;
        private Label lblMensagem;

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
            this.lblTitulo = new Label();
            this.lblModo = new Label();
            this.cmbModo = new ComboBox();
            this.lblAlvo = new Label();
            this.cmbAlvo = new ComboBox();
            this.btnCalcular = new Button();
            this.btnActualizar = new Button();
            this.btnVoltar = new Button();
            this.grpResultado = new GroupBox();
            this.lblNumLeituras = new Label();
            this.lblMinimo = new Label();
            this.lblMaximo = new Label();
            this.lblMedia = new Label();
            this.lblUltimaLeitura = new Label();
            this.lblDeteccoes = new Label();
            this.lblPercentagemPresenca = new Label();
            this.lblMensagem = new Label();

            this.grpResultado.SuspendLayout();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 59, 86);
            this.lblTitulo.Location = new Point(16, 12);
            this.lblTitulo.Text = "Estatisticas Basicas da Rede (Calculadas do Historico)";

            // Selecao
            this.lblModo.AutoSize = true;
            this.lblModo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblModo.Location = new Point(16, 52);
            this.lblModo.Text = "Calcular por:";

            this.cmbModo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbModo.Font = new Font("Segoe UI", 9.5F);
            this.cmbModo.Location = new Point(112, 48);
            this.cmbModo.Size = new Size(140, 25);
            this.cmbModo.SelectedIndexChanged += new System.EventHandler(this.cmbModo_SelectedIndexChanged);

            this.lblAlvo.AutoSize = true;
            this.lblAlvo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblAlvo.Location = new Point(268, 52);
            this.lblAlvo.Text = "Alvo:";

            this.cmbAlvo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbAlvo.Font = new Font("Segoe UI", 9.5F);
            this.cmbAlvo.Location = new Point(312, 48);
            this.cmbAlvo.Size = new Size(260, 25);

            // Botoes
            this.btnCalcular.BackColor = Color.FromArgb(37, 99, 143);
            this.btnCalcular.FlatStyle = FlatStyle.Flat;
            this.btnCalcular.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnCalcular.ForeColor = Color.White;
            this.btnCalcular.Location = new Point(16, 88);
            this.btnCalcular.Size = new Size(125, 32);
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            this.btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnActualizar.Location = new Point(151, 88);
            this.btnActualizar.Size = new Size(125, 32);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            this.btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnVoltar.Location = new Point(447, 88);
            this.btnVoltar.Size = new Size(125, 32);
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);

            // grpResultado
            this.grpResultado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpResultado.Location = new Point(16, 132);
            this.grpResultado.Size = new Size(556, 235);
            this.grpResultado.Text = "Resultados";

            int y = 30;
            this.lblNumLeituras.AutoSize = true;
            this.lblNumLeituras.Font = new Font("Segoe UI", 9.5F);
            this.lblNumLeituras.Location = new Point(18, y);
            this.lblNumLeituras.Text = "Numero de leituras: 0";

            y += 28;
            this.lblMinimo.AutoSize = true;
            this.lblMinimo.Font = new Font("Segoe UI", 9.5F);
            this.lblMinimo.Location = new Point(18, y);
            this.lblMinimo.Text = "Minimo: N/D";

            y += 28;
            this.lblMaximo.AutoSize = true;
            this.lblMaximo.Font = new Font("Segoe UI", 9.5F);
            this.lblMaximo.Location = new Point(18, y);
            this.lblMaximo.Text = "Maximo: N/D";

            y += 28;
            this.lblMedia.AutoSize = true;
            this.lblMedia.Font = new Font("Segoe UI", 9.5F);
            this.lblMedia.Location = new Point(18, y);
            this.lblMedia.Text = "Media: N/D";

            y += 28;
            this.lblDeteccoes.AutoSize = true;
            this.lblDeteccoes.Font = new Font("Segoe UI", 9.5F);
            this.lblDeteccoes.Location = new Point(18, y);
            this.lblDeteccoes.Text = "Deteccoes (Presenca): N/D";

            y += 28;
            this.lblPercentagemPresenca.AutoSize = true;
            this.lblPercentagemPresenca.Font = new Font("Segoe UI", 9.5F);
            this.lblPercentagemPresenca.Location = new Point(18, y);
            this.lblPercentagemPresenca.Text = "Percentagem de presenca: N/D";

            y += 28;
            this.lblUltimaLeitura.AutoSize = true;
            this.lblUltimaLeitura.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblUltimaLeitura.Location = new Point(18, y);
            this.lblUltimaLeitura.Text = "Ultima leitura: Sem leituras registadas";

            this.grpResultado.Controls.Add(this.lblNumLeituras);
            this.grpResultado.Controls.Add(this.lblMinimo);
            this.grpResultado.Controls.Add(this.lblMaximo);
            this.grpResultado.Controls.Add(this.lblMedia);
            this.grpResultado.Controls.Add(this.lblDeteccoes);
            this.grpResultado.Controls.Add(this.lblPercentagemPresenca);
            this.grpResultado.Controls.Add(this.lblUltimaLeitura);

            // lblMensagem
            this.lblMensagem.AutoSize = true;
            this.lblMensagem.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblMensagem.ForeColor = Color.FromArgb(90, 100, 110);
            this.lblMensagem.Location = new Point(16, 378);
            this.lblMensagem.Text = "Seleccione um sensor ou tipo e clique em Calcular.";

            // FrmEstatisticas
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.ClientSize = new Size(588, 410);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Estatisticas Basicas";

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblModo);
            this.Controls.Add(this.cmbModo);
            this.Controls.Add(this.lblAlvo);
            this.Controls.Add(this.cmbAlvo);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.grpResultado);
            this.Controls.Add(this.lblMensagem);

            this.grpResultado.ResumeLayout(false);
            this.grpResultado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}