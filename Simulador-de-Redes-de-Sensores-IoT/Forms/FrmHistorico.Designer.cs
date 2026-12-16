using System.Drawing;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    partial class FrmHistorico
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblFiltroSensor;
        private ComboBox cmbFiltroSensor;
        private Label lblFiltroTipo;
        private ComboBox cmbFiltroTipo;
        private CheckBox chkUsarDatas;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFim;
        private Button btnFiltrar;
        private Button btnLimparFiltros;
        private Button btnActualizar;
        private Button btnLimparHistorico;
        private Button btnVoltar;
        private DataGridView dgvHistorico;
        private Label lblMensagemVazio;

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
            this.lblFiltroSensor = new Label();
            this.cmbFiltroSensor = new ComboBox();
            this.lblFiltroTipo = new Label();
            this.cmbFiltroTipo = new ComboBox();
            this.chkUsarDatas = new CheckBox();
            this.dtpInicio = new DateTimePicker();
            this.dtpFim = new DateTimePicker();
            this.btnFiltrar = new Button();
            this.btnLimparFiltros = new Button();
            this.btnActualizar = new Button();
            this.btnLimparHistorico = new Button();
            this.btnVoltar = new Button();
            this.dgvHistorico = new DataGridView();
            this.lblMensagemVazio = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 59, 86);
            this.lblTitulo.Location = new Point(16, 12);
            this.lblTitulo.Text = "Historico de Leituras (Mais Recentes Primeiro)";

            // Filtros linha 1
            this.lblFiltroSensor.AutoSize = true;
            this.lblFiltroSensor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblFiltroSensor.Location = new Point(16, 48);
            this.lblFiltroSensor.Text = "Sensor:";

            this.cmbFiltroSensor.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltroSensor.Font = new Font("Segoe UI", 9F);
            this.cmbFiltroSensor.Location = new Point(72, 45);
            this.cmbFiltroSensor.Size = new Size(185, 23);

            this.lblFiltroTipo.AutoSize = true;
            this.lblFiltroTipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblFiltroTipo.Location = new Point(272, 48);
            this.lblFiltroTipo.Text = "Tipo:";

            this.cmbFiltroTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltroTipo.Font = new Font("Segoe UI", 9F);
            this.cmbFiltroTipo.Location = new Point(312, 45);
            this.cmbFiltroTipo.Size = new Size(145, 23);

            this.chkUsarDatas.AutoSize = true;
            this.chkUsarDatas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.chkUsarDatas.Location = new Point(474, 48);
            this.chkUsarDatas.Text = "Datas:";
            this.chkUsarDatas.CheckedChanged += new System.EventHandler(this.chkUsarDatas_CheckedChanged);

            this.dtpInicio.Enabled = false;
            this.dtpInicio.Font = new Font("Segoe UI", 9F);
            this.dtpInicio.Format = DateTimePickerFormat.Short;
            this.dtpInicio.Location = new Point(536, 45);
            this.dtpInicio.Size = new Size(105, 23);

            this.dtpFim.Enabled = false;
            this.dtpFim.Font = new Font("Segoe UI", 9F);
            this.dtpFim.Format = DateTimePickerFormat.Short;
            this.dtpFim.Location = new Point(648, 45);
            this.dtpFim.Size = new Size(105, 23);

            // Botoes de filtro
            this.btnFiltrar.BackColor = Color.FromArgb(37, 99, 143);
            this.btnFiltrar.FlatStyle = FlatStyle.Flat;
            this.btnFiltrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnFiltrar.ForeColor = Color.White;
            this.btnFiltrar.Location = new Point(16, 80);
            this.btnFiltrar.Size = new Size(110, 30);
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);

            this.btnLimparFiltros.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLimparFiltros.Location = new Point(134, 80);
            this.btnLimparFiltros.Size = new Size(125, 30);
            this.btnLimparFiltros.Text = "Limpar filtros";
            this.btnLimparFiltros.Click += new System.EventHandler(this.btnLimparFiltros_Click);

            this.btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnActualizar.Location = new Point(267, 80);
            this.btnActualizar.Size = new Size(110, 30);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            this.btnLimparHistorico.BackColor = Color.FromArgb(166, 48, 48);
            this.btnLimparHistorico.FlatStyle = FlatStyle.Flat;
            this.btnLimparHistorico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLimparHistorico.ForeColor = Color.White;
            this.btnLimparHistorico.Location = new Point(505, 80);
            this.btnLimparHistorico.Size = new Size(135, 30);
            this.btnLimparHistorico.Text = "Limpar historico";
            this.btnLimparHistorico.UseVisualStyleBackColor = false;
            this.btnLimparHistorico.Click += new System.EventHandler(this.btnLimparHistorico_Click);

            this.btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnVoltar.Location = new Point(648, 80);
            this.btnVoltar.Size = new Size(105, 30);
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);

            // dgvHistorico
            this.dgvHistorico.AllowUserToAddRows = false;
            this.dgvHistorico.AllowUserToDeleteRows = false;
            this.dgvHistorico.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorico.BackgroundColor = Color.White;
            this.dgvHistorico.Font = new Font("Segoe UI", 9F);
            this.dgvHistorico.Location = new Point(16, 120);
            this.dgvHistorico.MultiSelect = false;
            this.dgvHistorico.ReadOnly = true;
            this.dgvHistorico.RowHeadersVisible = false;
            this.dgvHistorico.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorico.Size = new Size(737, 290);

            // lblMensagemVazio
            this.lblMensagemVazio.AutoSize = true;
            this.lblMensagemVazio.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            this.lblMensagemVazio.ForeColor = Color.FromArgb(90, 100, 110);
            this.lblMensagemVazio.Location = new Point(16, 420);
            this.lblMensagemVazio.Text = "Ainda nao existem leituras registadas.";

            // FrmHistorico
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.ClientSize = new Size(770, 448);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Historico de Leituras";

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblFiltroSensor);
            this.Controls.Add(this.cmbFiltroSensor);
            this.Controls.Add(this.lblFiltroTipo);
            this.Controls.Add(this.cmbFiltroTipo);
            this.Controls.Add(this.chkUsarDatas);
            this.Controls.Add(this.dtpInicio);
            this.Controls.Add(this.dtpFim);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.btnLimparFiltros);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnLimparHistorico);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.dgvHistorico);
            this.Controls.Add(this.lblMensagemVazio);

            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}