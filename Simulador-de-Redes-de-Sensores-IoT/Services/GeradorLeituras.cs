using Simulador_de_Redes_de_Sensores_IoT.Interfaces;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using System;
using System.Collections.Generic;

namespace Simulador_de_Redes_de_Sensores_IoT.Services
{
    public class GeradorLeituras
    {
        private static readonly Random InstanciaAleatoria = new Random();

        public Leitura GerarEEnviarLeitura(Sensor sensor, IReceptor receptor)
        {
            if (sensor == null)
            {
                throw new ArgumentNullException("sensor");
            }

            if (receptor == null)
            {
                throw new ArgumentNullException("receptor");
            }

            if (!sensor.EstaActivo)
            {
                throw new InvalidOperationException(
                    string.Format("O sensor '{0}' esta inactivo e nao pode gerar leituras.", sensor.Identificador));
            }

            // Polimorfismo: cada subclasse gera a leitura conforme o seu tipo
            Leitura leitura = sensor.GerarLeitura(InstanciaAleatoria);

            // Comunicacao por interface IComunicavel -> IReceptor
            IComunicavel comunicavel = sensor;
            comunicavel.EnviarLeitura(leitura, receptor);

            return leitura;
        }

        public List<Leitura> GerarParaSensores(IEnumerable<Sensor> sensores, IReceptor receptor)
        {
            if (sensores == null)
            {
                throw new ArgumentNullException("sensores");
            }

            if (receptor == null)
            {
                throw new ArgumentNullException("receptor");
            }

            List<Leitura> leiturasGeradas = new List<Leitura>();
            foreach (Sensor sensor in sensores)
            {
                if (sensor != null && sensor.EstaActivo)
                {
                    Leitura leitura = GerarEEnviarLeitura(sensor, receptor);
                    leiturasGeradas.Add(leitura);
                }
            }

            return leiturasGeradas;
        }
    }
}