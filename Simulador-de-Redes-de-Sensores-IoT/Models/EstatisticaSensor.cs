using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Simulador_de_Redes_de_Sensores_IoT.Enums;

namespace Simulador_de_Redes_de_Sensores_IoT.Models
{
    public class EstatisticaSensor
    {
        public string Chave { get; set; }
        public string Descricao { get; set; }
        public TipoSensor? Tipo { get; set; }
        public int NumeroLeituras { get; set; }
        public double? Minimo { get; set; }
        public double? Maximo { get; set; }
        public double? Media { get; set; }
        public string UltimaLeituraFormatada { get; set; }
        public int NumeroDeteccoes { get; set; }
        public double PercentagemPresenca { get; set; }
        public string Unidade { get; set; }
        public bool TemDados { get; set; }

        public EstatisticaSensor()
        {
            UltimaLeituraFormatada = "Sem leituras";
            Unidade = string.Empty;
            TemDados = false;
        }
    }
}