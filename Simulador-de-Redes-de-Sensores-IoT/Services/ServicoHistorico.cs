using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using System;
using System.Collections.Generic;

namespace Simulador_de_Redes_de_Sensores_IoT.Services
{
    public class ServicoHistorico
    {
        private readonly List<Leitura> _leituras;

        public ServicoHistorico()
        {
            _leituras = new List<Leitura>();
        }

        public int TotalLeituras
        {
            get { return _leituras.Count; }
        }

        public void Registar(Leitura leitura)
        {
            if (leitura == null)
            {
                throw new ArgumentNullException("leitura");
            }

            _leituras.Add(leitura);
        }

        public void Limpar()
        {
            _leituras.Clear();
        }

        public List<Leitura> ObterTodasMaisRecentesPrimeiro()
        {
            List<Leitura> copia = new List<Leitura>(_leituras);
            copia.Sort(delegate (Leitura a, Leitura b)
            {
                return b.DataHora.CompareTo(a.DataHora);
            });
            return copia;
        }

        public List<Leitura> Filtrar(
            string idSensor,
            TipoSensor? tipoSensor,
            DateTime? dataInicio,
            DateTime? dataFim)
        {
            DateTime? inicioNormalizado = dataInicio.HasValue ? dataInicio.Value.Date : (DateTime?)null;
            DateTime? fimNormalizado = dataFim.HasValue
                ? dataFim.Value.Date.AddDays(1).AddTicks(-1)
                : (DateTime?)null;

            if (inicioNormalizado.HasValue && fimNormalizado.HasValue && inicioNormalizado.Value > fimNormalizado.Value)
            {
                throw new ArgumentException("A data inicial nao pode ser superior a data final.");
            }

            List<Leitura> resultado = new List<Leitura>();
            for (int i = 0; i < _leituras.Count; i++)
            {
                Leitura item = _leituras[i];

                if (!string.IsNullOrEmpty(idSensor) &&
                    !string.Equals(item.IdSensor, idSensor, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (tipoSensor.HasValue && item.TipoSensor != tipoSensor.Value)
                {
                    continue;
                }

                if (inicioNormalizado.HasValue && item.DataHora < inicioNormalizado.Value)
                {
                    continue;
                }

                if (fimNormalizado.HasValue && item.DataHora > fimNormalizado.Value)
                {
                    continue;
                }

                resultado.Add(item);
            }

            resultado.Sort(delegate (Leitura a, Leitura b)
            {
                return b.DataHora.CompareTo(a.DataHora);
            });

            return resultado;
        }
    }
}