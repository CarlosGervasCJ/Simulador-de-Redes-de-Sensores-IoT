using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Simulador_de_Redes_de_Sensores_IoT.Enums;

namespace Simulador_de_Redes_de_Sensores_IoT.Models
{
    public class SensorPresenca : Sensor
    {
        public SensorPresenca(
            string identificador,
            string nome,
            string localizacao,
            EstadoSensor estado)
            : base(identificador, nome, TipoSensor.Presenca, localizacao, 0.0, 1.0, estado)
        {
        }

        public override Leitura GerarLeitura(Random rng)
        {
            if (rng == null)
            {
                throw new ArgumentNullException("rng");
            }

            bool detectada = rng.Next(0, 2) == 1;
            double valorNumerico = detectada ? 1.0 : 0.0;
            string texto = detectada ? "Detectada" : "Nao detectada";

            return new Leitura(
                Identificador,
                Nome,
                Tipo,
                valorNumerico,
                texto,
                string.Empty,
                DateTime.Now,
                detectada);
        }
    }
}
