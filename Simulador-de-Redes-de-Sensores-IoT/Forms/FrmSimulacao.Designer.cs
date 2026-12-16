using System.Drawing;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    partial class FrmSimulacao
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblSensor;
        private ComboBox cmbSensor;
        private Button btnGerarLeitura;
        private Button btnGerarTodos;
        private Label lblIntervalo;
        private NumericUpDown numIntervaloSegundos;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnParar;
        private Label lblEstadoSimulacao;
        private DataGridView dgvUltimasLeituras;
        private Button btnVoltar;
        private Timer tmrSimulacao;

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
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new Label();
            this.lblSensor = new Label();
            this.cmbSensor = new ComboBox();
            this.btnGerarLeitura = new Button();
            this.btnGerarTodos = new Button();
            this.lblIntervalo = new Label();
            this.numIntervaloSegundos = new NumericUpDown();
            this.btnIniciar = new Button();
            this.btnPausar = new Button();
            this.btnParar = new Button();
            this.lblEstadoSimulacao = new Label();
            this.dgvUltimasLeituras = new DataGridView();
            this.btnVoltar = new Button();
            this.tmrSimulacao = new Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.numIntervaloSegundos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUltimasLeituras)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 59, 86);
            this.lblTitulo.Location = new Point(16, 12);
            this.lblTitulo.Text = "Simulacao de Leituras Aleatorias (Dados Ficticios)";

            // Geracao manual
            this.lblSensor.AutoSize = true;
            this.lblSensor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblSensor.Location = new Point(16, 52);
            this.lblSensor.Text = "Sensor:";

            this.cmbSensor.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSensor.Font = new Font("Segoe UI", 9.5F);
            this.cmbSensor.Location = new Point(78, 48);
            this.cmbSensor.Size = new Size(320, 25);

            this.btnGerarLeitura.BackColor = Color.FromArgb(37, 99, 143);
            this.btnGerarLeitura.FlatStyle = FlatStyle.Flat;
            this.btnGerarLeitura.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnGerarLeitura.ForeColor = Color.White;
            this.btnGerarLeitura.Location = new Point(412, 47);
            this.btnGerarLeitura.Size = new Size(145, 28);
            this.btnGerarLeitura.Text = "Gerar leitura";
            this.btnGerarLeitura.UseVisualStyleBackColor = false;
            this.btnGerarLeitura.Click += new System.EventHandler(this.btnGerarLeitura_Click);

            this.btnGerarTodos.BackColor = Color.FromArgb(62, 118, 156);
            this.btnGerarTodos.FlatStyle = FlatStyle.Flat;
            this.btnGerarTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnGerarTodos.ForeColor = Color.White;
            this.btnGerarTodos.Location = new Point(567, 47);
            this.btnGerarTodos.Size = new Size(155, 28);
            this.btnGerarTodos.Text = "Gerar para todos";
            this.btnGerarTodos.UseVisualStyleBackColor = false;
            this.btnGerarTodos.Click += new System.EventHandler(this.btnGerarTodos_Click);

            // Geracao automatica
            this.lblIntervalo.AutoSize = true;
            this.lblIntervalo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblIntervalo.Location = new Point(16, 92);
            this.lblIntervalo.Text = "Intervalo (s):";

            this.numIntervaloSegundos.Font = new Font("Segoe UI", 9.5F);
            this.numIntervaloSegundos.Location = new Point(106, 89);
            this.numIntervaloSegundos.Maximum = 3600;
            this.numIntervaloSegundos.Minimum = 1;
            this.numIntervaloSegundos.Size = new Size(70, 24);
            this.numIntervaloSegundos.Value = 2;

            this.btnIniciar.BackColor = Color.FromArgb(34, 120, 74);
            this.btnIniciar.FlatStyle = FlatStyle.Flat;
            this.btnIniciar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnIniciar.ForeColor = Color.White;
            this.btnIniciar.Location = new Point(192, 87);
            this.btnIniciar.Size = new Size(105, 28);
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);

            this.btnPausar.BackColor = Color.FromArgb(196, 128, 22);
            this.btnPausar.FlatStyle = FlatStyle.Flat;
            this.btnPausar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnPausar.ForeColor = Color.White;
            this.btnPausar.Location = new Point(305, 87);
            this.btnPausar.Size = new Size(105, 28);
            this.btnPausar.Text = "Pausar";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);

            this.btnParar.BackColor = Color.FromArgb(166, 48, 48);
            this.btnParar.FlatStyle = FlatStyle.Flat;
            this.btnParar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnParar.ForeColor = Color.White;
            this.btnParar.Location = new Point(418, 87);
            this.btnParar.Size = new Size(105, 28);
            this.btnParar.Text = "Parar";
            this.btnParar.UseVisualStyleBackColor = false;
            this.btnParar.Click += new System.EventHandler(this.btnParar_Click);

            this.lblEstadoSimulacao.AutoSize = true;
            this.lblEstadoSimulacao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblEstadoSimulacao.ForeColor = Color.FromArgb(24, 59, 86);
            this.lblEstadoSimulacao.Location = new Point(540, 92);
            this.lblEstadoSimulacao.Text = "Estado: Parada";

            // dgvUltimasLeituras
            this.dgvUltimasLeituras.AllowUserToAddRows = false;
            this.dgvUltimasLeituras.AllowUserToDeleteRows = false;
            this.dgvUltimasLeituras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUltimasLeituras.BackgroundColor = Color.White;
            this.dgvUltimasLeituras.Font = new Font("Segoe UI", 9F);
            this.dgvUltimasLeituras.Location = new Point(16, 128);
            this.dgvUltimasLeituras.MultiSelect = false;
            this.dgvUltimasLeituras.ReadOnly = true;
            this.dgvUltimasLeituras.RowHeadersVisible = false;
            this.dgvUltimasLeituras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUltimasLeituras.Size = new Size(706, 265);

            // btnVoltar
            this.btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnVoltar.Location = new Point(597, 403);
            this.btnVoltar.Size = new Size(125, 34);
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);

            // tmrSimulacao
            this.tmrSimulacao.Enabled = false;
            this.tmrSimulacao.Tick += new System.EventHandler(this.tmrSimulacao_Tick);

            // FrmSimulacao
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.ClientSize = new Size(738, 448);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Simulacao - Geracao de Leituras";
            this.FormClosing += new FormClosingEventHandler(this.FrmSimulacao_FormClosing);

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSensor);
            this.Controls.Add(this.cmbSensor);
            this.Controls.Add(this.btnGerarLeitura);
            this.Controls.Add(this.btnGerarTodos);
            this.Controls.Add(this.lblIntervalo);
            this.Controls.Add(this.numIntervaloSegundos);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnPausar);
            this.Controls.Add(this.btnParar);
            this.Controls.Add(this.lblEstadoSimulacao);
            this.Controls.Add(this.dgvUltimasLeituras);
            this.Controls.Add(this.btnVoltar);

            ((System.ComponentModel.ISupportInitialize)(this.numIntervaloSegundos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUltimasLeituras)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}