using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Forms;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using Simulador_de_Redes_de_Sensores_IoT.Services;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    public partial class FrmSimulacao : Form
    {
        private readonly GestorSensores _gestor;
        private EstadoSimulacao _estadoSimulacao;

        public FrmSimulacao(GestorSensores gestor)
        {
            if (gestor == null)
            {
                throw new ArgumentNullException("gestor");
            }

            InitializeComponent();
            _gestor = gestor;
            _estadoSimulacao = EstadoSimulacao.Parada;
            ConfigurarTabela();
            ActualizarEstadoVisual();
            RecarregarDados();
        }

        private void ConfigurarTabela()
        {
            dgvUltimasLeituras.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 244, 248);
            dgvUltimasLeituras.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 143);
            dgvUltimasLeituras.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUltimasLeituras.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void ActualizarEstadoVisual()
        {
            lblEstadoSimulacao.Text = string.Format("Estado: {0}", _estadoSimulacao);
            btnIniciar.Enabled = (_estadoSimulacao != EstadoSimulacao.EmExecucao);
            btnPausar.Enabled = (_estadoSimulacao == EstadoSimulacao.EmExecucao);
            btnParar.Enabled = (_estadoSimulacao != EstadoSimulacao.Parada);
            numIntervaloSegundos.Enabled = (_estadoSimulacao != EstadoSimulacao.EmExecucao);
        }

        public void RecarregarDados()
        {
            string idAnterior = null;
            Sensor actual = cmbSensor.SelectedItem as Sensor;
            if (actual != null)
            {
                idAnterior = actual.Identificador;
            }

            List<Sensor> sensores = _gestor.ListarSensores();
            cmbSensor.DataSource = null;
            cmbSensor.DisplayMember = "Nome";
            cmbSensor.ValueMember = "Identificador";
            cmbSensor.DataSource = sensores;

            if (!string.IsNullOrEmpty(idAnterior))
            {
                for (int i = 0; i < sensores.Count; i++)
                {
                    if (string.Equals(sensores[i].Identificador, idAnterior, StringComparison.OrdinalIgnoreCase))
                    {
                        cmbSensor.SelectedIndex = i;
                        break;
                    }
                }
            }

            ActualizarTabelaLeituras();
        }

        private void ActualizarTabelaLeituras()
        {
            List<Leitura> todas = _gestor.Historico.ObterTodasMaisRecentesPrimeiro();
            int limite = Math.Min(30, todas.Count);
            List<object> linhas = new List<object>();

            for (int i = 0; i < limite; i++)
            {
                Leitura l = todas[i];
                linhas.Add(new
                {
                    DataHora = l.DataHora.ToString("dd/MM/yyyy HH:mm:ss"),
                    Sensor = l.NomeSensor,
                    Tipo = l.TipoSensor,
                    Valor = l.ValorFormatado,
                    Unidade = l.Unidade
                });
            }

            dgvUltimasLeituras.DataSource = null;
            dgvUltimasLeituras.DataSource = linhas;
        }

        private void btnGerarLeitura_Click(object sender, EventArgs e)
        {
            Sensor seleccionado = cmbSensor.SelectedItem as Sensor;
            if (seleccionado == null)
            {
                MessageBox.Show(
                    "Seleccione um sensor valido antes de gerar leitura.",
                    "Sem sensor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                _gestor.GerarLeituraIndividual(seleccionado.Identificador);
                ActualizarTabelaLeituras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGerarTodos_Click(object sender, EventArgs e)
        {
            if (_gestor.Rede.TotalSensores == 0)
            {
                MessageBox.Show(
                    "Nao existem sensores registados na rede.",
                    "Rede vazia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            List<Leitura> geradas = _gestor.GerarLeiturasParaTodos();
            ActualizarTabelaLeituras();

            if (geradas.Count == 0)
            {
                MessageBox.Show(
                    "Nenhum sensor activo gerou leitura (verifique se existem sensores activos).",
                    "Sem leituras geradas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (_estadoSimulacao == EstadoSimulacao.EmExecucao)
            {
                return;
            }

            int segundos = (int)numIntervaloSegundos.Value;
            tmrSimulacao.Interval = segundos * 1000;
            tmrSimulacao.Enabled = true;
            _estadoSimulacao = EstadoSimulacao.EmExecucao;
            ActualizarEstadoVisual();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            if (_estadoSimulacao != EstadoSimulacao.EmExecucao)
            {
                return;
            }

            tmrSimulacao.Enabled = false;
            _estadoSimulacao = EstadoSimulacao.Pausada;
            ActualizarEstadoVisual();
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            if (_estadoSimulacao == EstadoSimulacao.Parada)
            {
                return;
            }

            tmrSimulacao.Enabled = false;
            _estadoSimulacao = EstadoSimulacao.Parada;
            ActualizarEstadoVisual();
        }

        private void tmrSimulacao_Tick(object sender, EventArgs e)
        {
            if (_estadoSimulacao != EstadoSimulacao.EmExecucao)
            {
                return;
            }

            try
            {
                _gestor.GerarLeiturasParaTodos();
                ActualizarTabelaLeituras();
            }
            catch
            {
                tmrSimulacao.Enabled = false;
                _estadoSimulacao = EstadoSimulacao.Parada;
                ActualizarEstadoVisual();
            }
        }

        private void FrmSimulacao_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Regra documentada: ao fechar o formulario, a geracao automatica e parada de forma segura.
            tmrSimulacao.Enabled = false;
            _estadoSimulacao = EstadoSimulacao.Parada;
            ActualizarEstadoVisual();
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            tmrSimulacao.Enabled = false;
            _estadoSimulacao = EstadoSimulacao.Parada;
            ActualizarEstadoVisual();
            Hide();
        }
    }
}