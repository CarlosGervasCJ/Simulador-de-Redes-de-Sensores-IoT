using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using Simulador_de_Redes_de_Sensores_IoT.Services;
using System.Globalization;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    public partial class FrmSensores : Form
    {
        private readonly GestorSensores _gestor;
        private bool _preenchendoCampos;

        public FrmSensores(GestorSensores gestor)
        {
            if (gestor == null)
            {
                throw new ArgumentNullException("gestor");
            }

            InitializeComponent();
            _gestor = gestor;
            ConfigurarTabela();
            CarregarCombos();
            LimparCampos();
            RecarregarDados();
        }

        private void ConfigurarTabela()
        {
            dgvSensores.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 244, 248);
            dgvSensores.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 143);
            dgvSensores.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvSensores.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void CarregarCombos()
        {
            cmbTipo.Items.Clear();
            cmbTipo.Items.Add(TipoSensor.Temperatura);
            cmbTipo.Items.Add(TipoSensor.Humidade);
            cmbTipo.Items.Add(TipoSensor.Presenca);
            cmbTipo.SelectedIndex = 0;

            cmbEstado.Items.Clear();
            cmbEstado.Items.Add(EstadoSensor.Activo);
            cmbEstado.Items.Add(EstadoSensor.Inactivo);
            cmbEstado.SelectedIndex = 0;
        }

        public void RecarregarDados()
        {
            string idSelecionado = ObterIdSeleccionado();
            List<Sensor> lista = _gestor.ListarSensores();

            List<object> linhas = new List<object>();
            for (int i = 0; i < lista.Count; i++)
            {
                Sensor s = lista[i];
                bool ePresenca = s.Tipo == TipoSensor.Presenca;
                linhas.Add(new
                {
                    Identificador = s.Identificador,
                    Nome = s.Nome,
                    Tipo = s.Tipo,
                    Localizacao = s.Localizacao,
                    Minimo = ePresenca ? "-" : s.LimiteMinimo.ToString("0.00", CultureInfo.InvariantCulture),
                    Maximo = ePresenca ? "-" : s.LimiteMaximo.ToString("0.00", CultureInfo.InvariantCulture),
                    Estado = s.Estado,
                    UltimaLeitura = s.UltimaLeitura == null ? "Sem leitura" : s.UltimaLeitura.ValorFormatado
                });
            }

            dgvSensores.DataSource = null;
            dgvSensores.DataSource = linhas;

            if (dgvSensores.Columns["Identificador"] != null)
            {
                dgvSensores.Columns["Identificador"].HeaderText = "ID";
            }
            if (dgvSensores.Columns["Localizacao"] != null)
            {
                dgvSensores.Columns["Localizacao"].HeaderText = "Localizacao";
            }
            if (dgvSensores.Columns["Minimo"] != null)
            {
                dgvSensores.Columns["Minimo"].HeaderText = "Min.";
            }
            if (dgvSensores.Columns["Maximo"] != null)
            {
                dgvSensores.Columns["Maximo"].HeaderText = "Max.";
            }
            if (dgvSensores.Columns["UltimaLeitura"] != null)
            {
                dgvSensores.Columns["UltimaLeitura"].HeaderText = "Ultima Leitura";
            }

            if (!string.IsNullOrEmpty(idSelecionado))
            {
                SelecionarLinhaPorId(idSelecionado);
            }
            else if (dgvSensores.Rows.Count == 0)
            {
                lblEstadoOperacao.Text = "Nenhum sensor registado. Utilize o formulario para criar o primeiro sensor.";
            }
        }

        private void SelecionarLinhaPorId(string id)
        {
            for (int i = 0; i < dgvSensores.Rows.Count; i++)
            {
                object val = dgvSensores.Rows[i].Cells["Identificador"].Value;
                if (val != null && string.Equals(val.ToString(), id, StringComparison.OrdinalIgnoreCase))
                {
                    dgvSensores.ClearSelection();
                    dgvSensores.Rows[i].Selected = true;
                    break;
                }
            }
        }

        private string ObterIdSeleccionado()
        {
            if (dgvSensores.SelectedRows.Count == 0)
            {
                return null;
            }
            object val = dgvSensores.SelectedRows[0].Cells["Identificador"].Value;
            return val == null ? null : val.ToString();
        }

        private void AjustarCamposPorTipo()
        {
            TipoSensor tipo = (TipoSensor)cmbTipo.SelectedItem;
            bool ePresenca = tipo == TipoSensor.Presenca;

            txtMin.Enabled = !ePresenca;
            txtMax.Enabled = !ePresenca;

            if (ePresenca)
            {
                txtMin.Text = "0";
                txtMax.Text = "1";
            }
            else if (!_preenchendoCampos && string.IsNullOrEmpty(txtMin.Text) && string.IsNullOrEmpty(txtMax.Text))
            {
                if (tipo == TipoSensor.Temperatura)
                {
                    txtMin.Text = "15";
                    txtMax.Text = "35";
                }
                else if (tipo == TipoSensor.Humidade)
                {
                    txtMin.Text = "30";
                    txtMax.Text = "90";
                }
            }
        }

        private bool LerLimites(out double minimo, out double maximo)
        {
            minimo = 0.0;
            maximo = 1.0;

            TipoSensor tipo = (TipoSensor)cmbTipo.SelectedItem;
            if (tipo == TipoSensor.Presenca)
            {
                return true;
            }

            bool okMin = double.TryParse(
                txtMin.Text.Trim().Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out minimo);

            bool okMax = double.TryParse(
                txtMax.Text.Trim().Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out maximo);

            if (!okMin || !okMax)
            {
                MessageBox.Show(
                    "Introduza valores numericos validos para os limites minimo e maximo.",
                    "Limites invalidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (minimo >= maximo)
            {
                MessageBox.Show(
                    "O limite minimo deve ser menor do que o limite maximo.",
                    "Intervalo invalido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LimparCampos()
        {
            _preenchendoCampos = true;
            txtId.ReadOnly = false;
            cmbTipo.Enabled = true;
            txtId.Text = string.Empty;
            txtNome.Text = string.Empty;
            txtLocalizacao.Text = string.Empty;
            cmbTipo.SelectedItem = TipoSensor.Temperatura;
            cmbEstado.SelectedItem = EstadoSensor.Activo;
            txtMin.Text = "15";
            txtMax.Text = "35";
            _preenchendoCampos = false;
            AjustarCamposPorTipo();
            dgvSensores.ClearSelection();
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem != null)
            {
                AjustarCamposPorTipo();
            }
        }

        private void dgvSensores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSensores.SelectedRows.Count == 0)
            {
                return;
            }

            string id = ObterIdSeleccionado();
            Sensor s = _gestor.ObterSensor(id);
            if (s == null)
            {
                return;
            }

            _preenchendoCampos = true;
            txtId.Text = s.Identificador;
            txtId.ReadOnly = true;
            txtNome.Text = s.Nome;
            txtLocalizacao.Text = s.Localizacao;
            cmbTipo.SelectedItem = s.Tipo;
            cmbTipo.Enabled = false;
            cmbEstado.SelectedItem = s.Estado;
            _preenchendoCampos = false;

            AjustarCamposPorTipo();
            if (s.Tipo != TipoSensor.Presenca)
            {
                txtMin.Text = s.LimiteMinimo.ToString("0.##", CultureInfo.InvariantCulture);
                txtMax.Text = s.LimiteMaximo.ToString("0.##", CultureInfo.InvariantCulture);
            }
        }

        private void btnNovoLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            lblEstadoOperacao.Text = "Formulario limpo para criacao de novo sensor.";
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            try
            {
                double min;
                double max;
                if (!LerLimites(out min, out max))
                {
                    return;
                }

                TipoSensor tipo = (TipoSensor)cmbTipo.SelectedItem;
                EstadoSensor estado = (EstadoSensor)cmbEstado.SelectedItem;

                Sensor criado = _gestor.CriarSensor(
                    txtId.Text,
                    txtNome.Text,
                    tipo,
                    txtLocalizacao.Text,
                    min,
                    max,
                    estado);

                RecarregarDados();
                SelecionarLinhaPorId(criado.Identificador);
                lblEstadoOperacao.Text = string.Format("Sensor '{0}' criado com sucesso.", criado.Identificador);
                MessageBox.Show(
                    string.Format("Sensor '{0}' ({1}) criado com sucesso.", criado.Identificador, criado.Tipo),
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblEstadoOperacao.Text = "Erro ao criar sensor.";
                MessageBox.Show(ex.Message, "Erro de validacao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            string id = ObterIdSeleccionado();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show(
                    "Seleccione um sensor na tabela antes de actualizar.",
                    "Seleccao obrigatoria",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                double min;
                double max;
                if (!LerLimites(out min, out max))
                {
                    return;
                }

                EstadoSensor estado = (EstadoSensor)cmbEstado.SelectedItem;
                _gestor.ActualizarSensor(id, txtNome.Text, txtLocalizacao.Text, min, max, estado);

                RecarregarDados();
                SelecionarLinhaPorId(id);
                lblEstadoOperacao.Text = string.Format("Sensor '{0}' actualizado.", id);
                MessageBox.Show("Sensor actualizado com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao actualizar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAlternarEstado_Click(object sender, EventArgs e)
        {
            string id = ObterIdSeleccionado();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show(
                    "Seleccione um sensor na tabela para activar ou desactivar.",
                    "Seleccao obrigatoria",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                _gestor.AlternarEstadoSensor(id);
                Sensor actualizado = _gestor.ObterSensor(id);
                RecarregarDados();
                SelecionarLinhaPorId(id);
                string msg = string.Format("Sensor '{0}' encontra-se agora {1}.", id, actualizado.Estado);
                lblEstadoOperacao.Text = msg;
                MessageBox.Show(msg, "Estado alterado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string id = ObterIdSeleccionado();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show(
                    "Seleccione um sensor na tabela para eliminar.",
                    "Seleccao obrigatoria",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                string.Format(
                    "Confirma a eliminacao do sensor '{0}'? As leituras anteriores no historico serao mantidas.",
                    id),
                "Confirmar eliminacao",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacao != DialogResult.Yes)
            {
                return;
            }

            if (_gestor.RemoverSensor(id))
            {
                LimparCampos();
                RecarregarDados();
                lblEstadoOperacao.Text = string.Format("Sensor '{0}' eliminado (historico preservado).", id);
                MessageBox.Show("Sensor eliminado com sucesso.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnListarTodos_Click(object sender, EventArgs e)
        {
            RecarregarDados();
            lblEstadoOperacao.Text = string.Format("Listagem actualizada ({0} sensor(es)).", _gestor.Rede.TotalSensores);
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Hide();
        }
    }
}