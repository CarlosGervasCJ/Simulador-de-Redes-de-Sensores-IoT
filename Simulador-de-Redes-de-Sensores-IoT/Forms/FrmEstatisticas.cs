using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using Simulador_de_Redes_de_Sensores_IoT.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT.Forms
{
    public partial class FrmEstatisticas : Form
    {
        private readonly GestorSensores _gestor;

        private sealed class OpcaoAlvo
        {
            public string Texto { get; set; }
            public object Valor { get; set; }
            public TipoSensor? TipoSensor { get; set; }
            public override string ToString() { return Texto; }
        }

        public FrmEstatisticas(GestorSensores gestor)
        {
            if (gestor == null)
            {
                throw new ArgumentNullException("gestor");
            }

            InitializeComponent();
            _gestor = gestor;

            cmbModo.Items.Clear();
            cmbModo.Items.Add("Por Sensor");
            cmbModo.Items.Add("Por Tipo");
            cmbModo.SelectedIndex = 0;

            RecarregarDados();
        }

        public void RecarregarDados()
        {
            PopularAlvos();
            CalcularEApresentar();
        }

        private void PopularAlvos()
        {
            List<OpcaoAlvo> opcoes = new List<OpcaoAlvo>();
            string modo = cmbModo.SelectedItem == null ? "Por Sensor" : cmbModo.SelectedItem.ToString();

            if (modo == "Por Tipo")
            {
                opcoes.Add(new OpcaoAlvo { Texto = "Temperatura", Valor = TipoSensor.Temperatura, TipoSensor = TipoSensor.Temperatura });
                opcoes.Add(new OpcaoAlvo { Texto = "Humidade", Valor = TipoSensor.Humidade, TipoSensor = TipoSensor.Humidade });
                opcoes.Add(new OpcaoAlvo { Texto = "Presenca", Valor = TipoSensor.Presenca, TipoSensor = TipoSensor.Presenca });
            }
            else
            {
                List<Sensor> sensores = _gestor.ListarSensores();
                for (int i = 0; i < sensores.Count; i++)
                {
                    opcoes.Add(new OpcaoAlvo
                    {
                        Texto = string.Format("{0} - {1} ({2})", sensores[i].Identificador, sensores[i].Nome, sensores[i].Tipo),
                        Valor = sensores[i],
                        TipoSensor = sensores[i].Tipo
                    });
                }
            }

            cmbAlvo.DataSource = null;
            cmbAlvo.DataSource = opcoes;
            if (opcoes.Count > 0)
            {
                cmbAlvo.SelectedIndex = 0;
            }
        }

        private void CalcularEApresentar()
        {
            OpcaoAlvo alvo = cmbAlvo.SelectedItem as OpcaoAlvo;
            if (alvo == null)
            {
                LimparResultados("Nao existem sensores ou alvos disponiveis para calcular estatisticas.");
                return;
            }

            EstatisticaSensor stats;
            string modo = cmbModo.SelectedItem == null ? "Por Sensor" : cmbModo.SelectedItem.ToString();

            if (modo == "Por Tipo")
            {
                TipoSensor tipo = (TipoSensor)alvo.Valor;
                stats = _gestor.Estatisticas.CalcularPorTipo(tipo);
            }
            else
            {
                Sensor sensor = alvo.Valor as Sensor;
                stats = _gestor.Estatisticas.CalcularPorSensor(sensor.Identificador, sensor.Nome, sensor.Tipo);
            }

            lblNumLeituras.Text = string.Format("Numero de leituras: {0}", stats.NumeroLeituras);
            lblUltimaLeitura.Text = string.Format("Ultima leitura: {0}", stats.UltimaLeituraFormatada);

            if (!stats.TemDados)
            {
                lblMinimo.Text = "Minimo: N/D";
                lblMaximo.Text = "Maximo: N/D";
                lblMedia.Text = "Media: N/D";
                lblDeteccoes.Text = "Deteccoes (Presenca): N/D";
                lblPercentagemPresenca.Text = "Percentagem de presenca: N/D";
                lblMensagem.Text = "Nao existem leituras registadas para a seleccao actual.";
                return;
            }

            if (stats.Tipo == TipoSensor.Presenca)
            {
                lblMinimo.Text = "Minimo: N/A (sensor discreto)";
                lblMaximo.Text = "Maximo: N/A (sensor discreto)";
                lblMedia.Text = "Media: N/A (utiliza deteccoes e %)";
                lblDeteccoes.Text = string.Format("Deteccoes (Presenca): {0}", stats.NumeroDeteccoes);
                lblPercentagemPresenca.Text = string.Format(
                    "Percentagem de presenca: {0}%",
                    stats.PercentagemPresenca.ToString("0.00", CultureInfo.InvariantCulture));
            }
            else
            {
                lblMinimo.Text = string.Format("Minimo: {0}", ServicoEstatisticas.FormatarNumero(stats.Minimo, stats.Unidade));
                lblMaximo.Text = string.Format("Maximo: {0}", ServicoEstatisticas.FormatarNumero(stats.Maximo, stats.Unidade));
                lblMedia.Text = string.Format("Media: {0}", ServicoEstatisticas.FormatarNumero(stats.Media, stats.Unidade));
                lblDeteccoes.Text = "Deteccoes (Presenca): N/A";
                lblPercentagemPresenca.Text = "Percentagem de presenca: N/A";
            }

            lblMensagem.Text = string.Format("Estatisticas actualizadas para '{0}'.", alvo.Texto);
        }

        private void LimparResultados(string mensagem)
        {
            lblNumLeituras.Text = "Numero de leituras: 0";
            lblMinimo.Text = "Minimo: N/D";
            lblMaximo.Text = "Maximo: N/D";
            lblMedia.Text = "Media: N/D";
            lblDeteccoes.Text = "Deteccoes (Presenca): N/D";
            lblPercentagemPresenca.Text = "Percentagem de presenca: N/D";
            lblUltimaLeitura.Text = "Ultima leitura: Sem leituras registadas";
            lblMensagem.Text = mensagem;
        }

        private void cmbModo_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopularAlvos();
            CalcularEApresentar();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularEApresentar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            RecarregarDados();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Hide();
        }
    }
}