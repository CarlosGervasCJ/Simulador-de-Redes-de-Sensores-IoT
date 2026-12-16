using System.Drawing;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    partial class FrmSensores
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private GroupBox grpFormulario;
        private Label lblId;
        private TextBox txtId;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblLocalizacao;
        private TextBox txtLocalizacao;
        private Label lblMin;
        private TextBox txtMin;
        private Label lblMax;
        private TextBox txtMax;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Button btnNovoLimpar;
        private Button btnCriar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnAlternarEstado;
        private Button btnListarTodos;
        private Button btnVoltar;
        private DataGridView dgvSensores;
        private Label lblEstadoOperacao;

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
            this.grpFormulario = new GroupBox();
            this.lblId = new Label();
            this.txtId = new TextBox();
            this.lblNome = new Label();
            this.txtNome = new TextBox();
            this.lblTipo = new Label();
            this.cmbTipo = new ComboBox();
            this.lblLocalizacao = new Label();
            this.txtLocalizacao = new TextBox();
            this.lblMin = new Label();
            this.txtMin = new TextBox();
            this.lblMax = new Label();
            this.txtMax = new TextBox();
            this.lblEstado = new Label();
            this.cmbEstado = new ComboBox();
            this.btnNovoLimpar = new Button();
            this.btnCriar = new Button();
            this.btnActualizar = new Button();
            this.btnEliminar = new Button();
            this.btnAlternarEstado = new Button();
            this.btnListarTodos = new Button();
            this.btnVoltar = new Button();
            this.dgvSensores = new DataGridView();
            this.lblEstadoOperacao = new Label();

            this.grpFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSensores)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(24, 59, 86);
            this.lblTitulo.Location = new Point(16, 12);
            this.lblTitulo.Text = "Gestao Dinamica de Sensores";

            // grpFormulario
            this.grpFormulario.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.grpFormulario.Location = new Point(16, 44);
            this.grpFormulario.Size = new Size(340, 360);
            this.grpFormulario.Text = "Dados do Sensor";

            int y = 28;
            this.lblId.AutoSize = true;
            this.lblId.Font = new Font("Segoe UI", 9F);
            this.lblId.Location = new Point(14, y);
            this.lblId.Text = "Identificador (*):";
            this.txtId.Font = new Font("Segoe UI", 9F);
            this.txtId.Location = new Point(135, y - 3);
            this.txtId.Size = new Size(188, 23);

            y += 34;
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new Font("Segoe UI", 9F);
            this.lblNome.Location = new Point(14, y);
            this.lblNome.Text = "Nome (*):";
            this.txtNome.Font = new Font("Segoe UI", 9F);
            this.txtNome.Location = new Point(135, y - 3);
            this.txtNome.Size = new Size(188, 23);

            y += 34;
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new Font("Segoe UI", 9F);
            this.lblTipo.Location = new Point(14, y);
            this.lblTipo.Text = "Tipo (*):";
            this.cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTipo.Font = new Font("Segoe UI", 9F);
            this.cmbTipo.Location = new Point(135, y - 3);
            this.cmbTipo.Size = new Size(188, 23);
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);

            y += 34;
            this.lblLocalizacao.AutoSize = true;
            this.lblLocalizacao.Font = new Font("Segoe UI", 9F);
            this.lblLocalizacao.Location = new Point(14, y);
            this.lblLocalizacao.Text = "Localizacao:";
            this.txtLocalizacao.Font = new Font("Segoe UI", 9F);
            this.txtLocalizacao.Location = new Point(135, y - 3);
            this.txtLocalizacao.Size = new Size(188, 23);

            y += 34;
            this.lblMin.AutoSize = true;
            this.lblMin.Font = new Font("Segoe UI", 9F);
            this.lblMin.Location = new Point(14, y);
            this.lblMin.Text = "Limite minimo:";
            this.txtMin.Font = new Font("Segoe UI", 9F);
            this.txtMin.Location = new Point(135, y - 3);
            this.txtMin.Size = new Size(188, 23);

            y += 34;
            this.lblMax.AutoSize = true;
            this.lblMax.Font = new Font("Segoe UI", 9F);
            this.lblMax.Location = new Point(14, y);
            this.lblMax.Text = "Limite maximo:";
            this.txtMax.Font = new Font("Segoe UI", 9F);
            this.txtMax.Location = new Point(135, y - 3);
            this.txtMax.Size = new Size(188, 23);

            y += 34;
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new Font("Segoe UI", 9F);
            this.lblEstado.Location = new Point(14, y);
            this.lblEstado.Text = "Estado:";
            this.cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new Font("Segoe UI", 9F);
            this.cmbEstado.Location = new Point(135, y - 3);
            this.cmbEstado.Size = new Size(188, 23);

            y += 42;
            this.btnNovoLimpar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnNovoLimpar.Location = new Point(14, y);
            this.btnNovoLimpar.Size = new Size(148, 32);
            this.btnNovoLimpar.Text = "Novo / Limpar";
            this.btnNovoLimpar.Click += new System.EventHandler(this.btnNovoLimpar_Click);

            this.btnCriar.BackColor = Color.FromArgb(37, 99, 143);
            this.btnCriar.FlatStyle = FlatStyle.Flat;
            this.btnCriar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnCriar.ForeColor = Color.White;
            this.btnCriar.Location = new Point(175, y);
            this.btnCriar.Size = new Size(148, 32);
            this.btnCriar.Text = "Criar";
            this.btnCriar.UseVisualStyleBackColor = false;
            this.btnCriar.Click += new System.EventHandler(this.btnCriar_Click);

            y += 40;
            this.btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnActualizar.Location = new Point(14, y);
            this.btnActualizar.Size = new Size(148, 32);
            this.btnActualizar.Text = "Editar / Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            this.btnAlternarEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAlternarEstado.Location = new Point(175, y);
            this.btnAlternarEstado.Size = new Size(148, 32);
            this.btnAlternarEstado.Text = "Activar / Desactivar";
            this.btnAlternarEstado.Click += new System.EventHandler(this.btnAlternarEstado_Click);

            this.grpFormulario.Controls.Add(this.lblId);
            this.grpFormulario.Controls.Add(this.txtId);
            this.grpFormulario.Controls.Add(this.lblNome);
            this.grpFormulario.Controls.Add(this.txtNome);
            this.grpFormulario.Controls.Add(this.lblTipo);
            this.grpFormulario.Controls.Add(this.cmbTipo);
            this.grpFormulario.Controls.Add(this.lblLocalizacao);
            this.grpFormulario.Controls.Add(this.txtLocalizacao);
            this.grpFormulario.Controls.Add(this.lblMin);
            this.grpFormulario.Controls.Add(this.txtMin);
            this.grpFormulario.Controls.Add(this.lblMax);
            this.grpFormulario.Controls.Add(this.txtMax);
            this.grpFormulario.Controls.Add(this.lblEstado);
            this.grpFormulario.Controls.Add(this.cmbEstado);
            this.grpFormulario.Controls.Add(this.btnNovoLimpar);
            this.grpFormulario.Controls.Add(this.btnCriar);
            this.grpFormulario.Controls.Add(this.btnActualizar);
            this.grpFormulario.Controls.Add(this.btnAlternarEstado);

            // dgvSensores
            this.dgvSensores.AllowUserToAddRows = false;
            this.dgvSensores.AllowUserToDeleteRows = false;
            this.dgvSensores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSensores.BackgroundColor = Color.White;
            this.dgvSensores.Font = new Font("Segoe UI", 9F);
            this.dgvSensores.Location = new Point(370, 44);
            this.dgvSensores.MultiSelect = false;
            this.dgvSensores.ReadOnly = true;
            this.dgvSensores.RowHeadersVisible = false;
            this.dgvSensores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSensores.Size = new Size(540, 360);
            this.dgvSensores.SelectionChanged += new System.EventHandler(this.dgvSensores_SelectionChanged);

            // Botoes inferiores
            this.btnEliminar.BackColor = Color.FromArgb(166, 48, 48);
            this.btnEliminar.FlatStyle = FlatStyle.Flat;
            this.btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnEliminar.ForeColor = Color.White;
            this.btnEliminar.Location = new Point(370, 414);
            this.btnEliminar.Size = new Size(135, 34);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnListarTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnListarTodos.Location = new Point(515, 414);
            this.btnListarTodos.Size = new Size(135, 34);
            this.btnListarTodos.Text = "Listar todos";
            this.btnListarTodos.Click += new System.EventHandler(this.btnListarTodos_Click);

            this.btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnVoltar.Location = new Point(775, 414);
            this.btnVoltar.Size = new Size(135, 34);
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);

            // lblEstadoOperacao
            this.lblEstadoOperacao.AutoSize = true;
            this.lblEstadoOperacao.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblEstadoOperacao.ForeColor = Color.FromArgb(24, 59, 86);
            this.lblEstadoOperacao.Location = new Point(16, 420);
            this.lblEstadoOperacao.Text = "Pronto.";

            // FrmSensores
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.ClientSize = new Size(926, 464);
            this.MinimumSize = new Size(860, 440);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sensores - Gestao da Rede";

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.grpFormulario);
            this.Controls.Add(this.dgvSensores);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnListarTodos);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.lblEstadoOperacao);

            this.grpFormulario.ResumeLayout(false);
            this.grpFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSensores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
