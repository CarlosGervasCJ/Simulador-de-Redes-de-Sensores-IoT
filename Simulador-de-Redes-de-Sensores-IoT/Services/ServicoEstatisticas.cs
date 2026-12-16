using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using Simulador_de_Redes_de_Sensores_IoT.Services;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Simulador_de_Redes_de_Sensores_IoT.Services
{
    public class ServicoEstatisticas
    {
        private readonly ServicoHistorico _historico;

        public ServicoEstatisticas(ServicoHistorico historico)
        {
            if (historico == null)
            {
                throw new ArgumentNullException("historico");
            }

            _historico = historico;
        }

        public EstatisticaSensor CalcularPorSensor(string idSensor, string nomeSensor, TipoSensor? tipoConhecido)
        {
            List<Leitura> leituras = _historico.Filtrar(idSensor, null, null, null);
            string descricao = string.IsNullOrEmpty(nomeSensor) ? idSensor : nomeSensor;
            return CalcularDeLista("SENSOR:" + idSensor, descricao, tipoConhecido, leituras);
        }

        public EstatisticaSensor CalcularPorTipo(TipoSensor tipoSensor)
        {
            List<Leitura> leituras = _historico.Filtrar(null, tipoSensor, null, null);
            return CalcularDeLista("TIPO:" + tipoSensor, "Tipo: " + tipoSensor, tipoSensor, leituras);
        }

        private EstatisticaSensor CalcularDeLista(
            string chave,
            string descricao,
            TipoSensor? tipoInformado,
            List<Leitura> leiturasOrdenadasDesc)
        {
            EstatisticaSensor stats = new EstatisticaSensor();
            stats.Chave = chave;
            stats.Descricao = descricao;
            stats.Tipo = tipoInformado;

            if (leiturasOrdenadasDesc == null || leiturasOrdenadasDesc.Count == 0)
            {
                stats.TemDados = false;
                stats.NumeroLeituras = 0;
                stats.PercentagemPresenca = 0.0;
                stats.UltimaLeituraFormatada = "Sem leituras registadas";
                return stats;
            }

            stats.TemDados = true;
            stats.NumeroLeituras = leiturasOrdenadasDesc.Count;

            TipoSensor tipoEfetivo = tipoInformado.HasValue
                ? tipoInformado.Value
                : leiturasOrdenadasDesc[0].TipoSensor;
            stats.Tipo = tipoEfetivo;

            // Como leiturasOrdenadasDesc esta ordenado da mais recente para a mais antiga, o indice 0 e a ultima leitura
            Leitura ultima = leiturasOrdenadasDesc[0];
            stats.UltimaLeituraFormatada = string.IsNullOrEmpty(ultima.Unidade)
                ? ultima.ValorFormatado
                : string.Format("{0} {1}", ultima.ValorFormatado, ultima.Unidade);
            stats.Unidade = ultima.Unidade;

            if (tipoEfetivo == TipoSensor.Presenca)
            {
                int deteccoes = 0;
                for (int i = 0; i < leiturasOrdenadasDesc.Count; i++)
                {
                    if (leiturasOrdenadasDesc[i].PresencaDetectada)
                    {
                        deteccoes++;
                    }
                }

                stats.NumeroDeteccoes = deteccoes;
                stats.PercentagemPresenca = Math.Round((deteccoes * 100.0) / leiturasOrdenadasDesc.Count, 2);
                return stats;
            }

            double min = leiturasOrdenadasDesc[0].ValorNumerico;
            double max = leiturasOrdenadasDesc[0].ValorNumerico;
            double soma = 0.0;

            for (int i = 0; i < leiturasOrdenadasDesc.Count; i++)
            {
                double v = leiturasOrdenadasDesc[i].ValorNumerico;
                if (v < min)
                {
                    min = v;
                }
                if (v > max)
                {
                    max = v;
                }
                soma += v;
            }

            stats.Minimo = Math.Round(min, 2);
            stats.Maximo = Math.Round(max, 2);
            stats.Media = Math.Round(soma / leiturasOrdenadasDesc.Count, 2);

            return stats;
        }

        public static string FormatarNumero(double? valor, string unidade)
        {
            if (!valor.HasValue)
            {
                return "N/D";
            }

            string numStr = valor.Value.ToString("0.00", CultureInfo.InvariantCulture);
            return string.IsNullOrEmpty(unidade) ? numStr : numStr + " " + unidade;
        }
    }
}