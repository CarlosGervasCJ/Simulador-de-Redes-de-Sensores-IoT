using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Simulador_de_Redes_de_Sensores_IoT.Enums;
using System.Globalization;

namespace Simulador_de_Redes_de_Sensores_IoT.Models
{
    public class SensorHumidade : Sensor
    {
        public SensorHumidade(
            string identificador,
            string nome,
            string localizacao,
            double limiteMinimo,
            double limiteMaximo,
            EstadoSensor estado)
            : base(identificador, nome, TipoSensor.Humidade, localizacao, limiteMinimo, limiteMaximo, estado)
        {
        }

        public override void DefinirLimites(double minimo, double maximo)
        {
            base.DefinirLimites(minimo, maximo);

            if (minimo < 0.0 || maximo > 100.0)
            {
                throw new ArgumentOutOfRangeException(
                    "Para sensores de humidade, os limites devem situar-se entre 0% e 100%.");
            }
        }

        public override Leitura GerarLeitura(Random rng)
        {
            if (rng == null)
            {
                throw new ArgumentNullException("rng");
            }

            double bruto = LimiteMinimo + (rng.NextDouble() * (LimiteMaximo - LimiteMinimo));
            double valor = Math.Round(bruto, 2);
            string formatado = valor.ToString("0.00", CultureInfo.InvariantCulture);

            return new Leitura(
                Identificador,
                Nome,
                Tipo,
                valor,
                formatado,
                "%",
                DateTime.Now,
                false);
        }
    }
}
