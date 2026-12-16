using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Simulador_de_Redes_de_Sensores_IoT.Enums;
using System.Globalization;

namespace Simulador_de_Redes_de_Sensores_IoT.Models
{
    public class SensorTemperatura : Sensor
    {
        public SensorTemperatura(
            string identificador,
            string nome,
            string localizacao,
            double limiteMinimo,
            double limiteMaximo,
            EstadoSensor estado)
            : base(identificador, nome, TipoSensor.Temperatura, localizacao, limiteMinimo, limiteMaximo, estado)
        {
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
                "°C",
                DateTime.Now,
                false);
        }
    }
}
