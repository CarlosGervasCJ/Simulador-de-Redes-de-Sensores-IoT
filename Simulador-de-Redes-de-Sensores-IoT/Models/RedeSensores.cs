using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulador_de_Redes_de_Sensores_IoT.Models
{
    public class RedeSensores
    {
        private readonly string _nomeRede;
        private readonly List<Sensor> _sensores;

        public RedeSensores(string nomeRede)
        {
            _nomeRede = string.IsNullOrEmpty(nomeRede) ? "Rede IoT Simulada" : nomeRede.Trim();
            _sensores = new List<Sensor>();
        }

        public string NomeRede
        {
            get { return _nomeRede; }
        }

        public int TotalSensores
        {
            get { return _sensores.Count; }
        }

        public void Adicionar(Sensor sensor)
        {
            if (sensor == null)
            {
                throw new ArgumentNullException("sensor");
            }

            if (ObterPorId(sensor.Identificador) != null)
            {
                throw new InvalidOperationException(
                    string.Format("Ja existe um sensor com o identificador '{0}'.", sensor.Identificador));
            }

            _sensores.Add(sensor);
        }

        public bool Remover(string identificador)
        {
            Sensor existente = ObterPorId(identificador);
            if (existente == null)
            {
                return false;
            }

            return _sensores.Remove(existente);
        }

        public Sensor ObterPorId(string identificador)
        {
            if (string.IsNullOrEmpty(identificador))
            {
                return null;
            }

            string alvo = identificador.Trim();
            for (int i = 0; i < _sensores.Count; i++)
            {
                if (string.Equals(_sensores[i].Identificador, alvo, StringComparison.OrdinalIgnoreCase))
                {
                    return _sensores[i];
                }
            }

            return null;
        }

        public List<Sensor> ListarTodos()
        {
            return new List<Sensor>(_sensores);
        }

        public List<Sensor> ListarActivos()
        {
            List<Sensor> activos = new List<Sensor>();
            for (int i = 0; i < _sensores.Count; i++)
            {
                if (_sensores[i].EstaActivo)
                {
                    activos.Add(_sensores[i]);
                }
            }
            return activos;
        }
    }
}