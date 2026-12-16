using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using Simulador_de_Redes_de_Sensores_IoT.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    public partial class FrmHistorico : Form
    {
        private readonly GestorSensores _gestor;

        private sealed class ItemFiltro
        {
            public string Texto { get; set; }
            public object Valor { get; set; }
            public override string ToString() { return Texto; }
        }

        public FrmHistorico(GestorSensores gestor)
        {
            if (gestor == null)
            {
                throw new ArgumentNullException("gestor");
            }

            InitializeComponent();
            _gestor = gestor;
            ConfigurarTabela();
            CarregarFiltros();
            RecarregarDados();
        }

        private void ConfigurarTabela()
        {
            dgvHistorico.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 244, 248);
            dgvHistorico.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 143);
            dgvHistorico.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvHistorico.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void CarregarFiltros()
        {
            List<ItemFiltro> itensSensor = new List<ItemFiltro>();
            itensSensor.Add(new ItemFiltro { Texto = "Todos os sensores", Valor = null });

            List<Sensor> sensores = _gestor.ListarSensores();
            for (int i = 0; i < sensores.Count; i++)
            {
                itensSensor.Add(new ItemFiltro
                {
                    Texto = string.Format("{0} - {1}", sensores[i].Identificador, sensores[i].Nome),
                    Valor = sensores[i].Identificador
                });
            }

            cmbFiltroSensor.DataSource = itensSensor;
            cmbFiltroSensor.SelectedIndex = 0;

            List<ItemFiltro> itensTipo = new List<ItemFiltro>();
            itensTipo.Add(new ItemFiltro { Texto = "Todos os tipos", Valor = null });
            itensTipo.Add(new ItemFiltro { Texto = "Temperatura", Valor = TipoSensor.Temperatura });
            itensTipo.Add(new ItemFiltro { Texto = "Humidade", Valor = TipoSensor.Humidade });
            itensTipo.Add(new ItemFiltro { Texto = "Presenca", Valor = TipoSensor.Presenca });

            cmbFiltroTipo.DataSource = itensTipo;
            cmbFiltroTipo.SelectedIndex = 0;
        }

        public void RecarregarDados()
        {
            CarregarFiltros();
            AplicarFiltroInterno();
        }

        private void AplicarFiltroInterno()
        {
            try
            {
                ItemFiltro itemSensor = cmbFiltroSensor.SelectedItem as ItemFiltro;
                ItemFiltro itemTipo = cmbFiltroTipo.SelectedItem as ItemFiltro;

                string idSensor = itemSensor == null ? null : (itemSensor.Valor as string);
                TipoSensor? tipo = null;
                if (itemTipo != null && itemTipo.Valor != null)
                {
                    tipo = (TipoSensor)itemTipo.Valor;
                }

                DateTime? inicio = chkUsarDatas.Checked ? dtpInicio.Value : (DateTime?)null;
                DateTime? fim = chkUsarDatas.Checked ? dtpFim.Value : (DateTime?)null;

                List<Leitura> leituras = _gestor.Historico.Filtrar(idSensor, tipo, inicio, fim);
                List<object> linhas = new List<object>();

                for (int i = 0; i < leituras.Count; i++)
                {
                    Leitura l = leituras[i];
                    linhas.Add(new
                    {
                        DataHora = l.DataHora.ToString("dd/MM/yyyy HH:mm:ss"),
                        Sensor = l.NomeSensor,
                        Tipo = l.TipoSensor,
                        Valor = l.ValorFormatado,
                        Unidade = l.Unidade
                    });
                }

                dgvHistorico.DataSource = null;
                dgvHistorico.DataSource = linhas;

                if (dgvHistorico.Columns["DataHora"] != null)
                {
                    dgvHistorico.Columns["DataHora"].HeaderText = "Data / Hora";
                }

                if (leituras.Count == 0)
                {
                    lblMensagemVazio.Text = _gestor.Historico.TotalLeituras == 0
                        ? "Ainda nao existem leituras registadas no historico."
                        : "Nenhuma leitura corresponde aos filtros seleccionados.";
                }
                else
                {
                    lblMensagemVazio.Text = string.Format("A apresentar {0} leitura(s).", leituras.Count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Filtro invalido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void chkUsarDatas_CheckedChanged(object sender, EventArgs e)
        {
            dtpInicio.Enabled = chkUsarDatas.Checked;
            dtpFim.Enabled = chkUsarDatas.Checked;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            AplicarFiltroInterno();
        }

        private void btnLimparFiltros_Click(object sender, EventArgs e)
        {
            cmbFiltroSensor.SelectedIndex = 0;
            cmbFiltroTipo.SelectedIndex = 0;
            chkUsarDatas.Checked = false;
            AplicarFiltroInterno();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            RecarregarDados();
        }

        private void btnLimparHistorico_Click(object sender, EventArgs e)
        {
            if (_gestor.Historico.TotalLeituras == 0)
            {
                MessageBox.Show("O historico ja esta vazio.", "Informacao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult resp = MessageBox.Show(
                "Tem certeza de que pretende apagar todas as leituras do historico?",
                "Confirmar limpeza",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                _gestor.LimparHistorico();
                RecarregarDados();
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Hide();
        }
    }
}