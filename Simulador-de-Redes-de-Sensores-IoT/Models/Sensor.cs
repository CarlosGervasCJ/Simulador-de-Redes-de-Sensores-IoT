using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Interfaces;

namespace Simulador_de_Redes_de_Sensores_IoT.Models
{
    public abstract class Sensor : IComunicavel
    {
        private string _identificador;
        private string _nome;
        private TipoSensor _tipo;
        private EstadoSensor _estado;
        private string _localizacao;
        private double _limiteMinimo;
        private double _limiteMaximo;
        private Leitura _ultimaLeitura;

        protected Sensor(
            string identificador,
            string nome,
            TipoSensor tipo,
            string localizacao,
            double limiteMinimo,
            double limiteMaximo,
            EstadoSensor estado)
        {
            Identificador = identificador;
            Nome = nome;
            _tipo = tipo;
            Localizacao = localizacao;
            DefinirLimites(limiteMinimo, limiteMaximo);
            _estado = estado;
        }

        public string Identificador
        {
            get { return _identificador; }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Trim().Length == 0)
                {
                    throw new ArgumentException("O identificador do sensor nao pode estar vazio.");
                }
                _identificador = value.Trim();
            }
        }

        public string Nome
        {
            get { return _nome; }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Trim().Length == 0)
                {
                    throw new ArgumentException("O nome do sensor nao pode estar vazio.");
                }
                _nome = value.Trim();
            }
        }

        public TipoSensor Tipo
        {
            get { return _tipo; }
        }

        public EstadoSensor Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public string Localizacao
        {
            get { return _localizacao; }
            set
            {
                _localizacao = string.IsNullOrEmpty(value) ? "Nao especificada" : value.Trim();
            }
        }

        public double LimiteMinimo
        {
            get { return _limiteMinimo; }
            set { DefinirLimites(value, _limiteMaximo); }
        }

        public double LimiteMaximo
        {
            get { return _limiteMaximo; }
            set { DefinirLimites(_limiteMinimo, value); }
        }

        public Leitura UltimaLeitura
        {
            get { return _ultimaLeitura; }
            internal set { _ultimaLeitura = value; }
        }

        public bool EstaActivo
        {
            get { return _estado == EstadoSensor.Activo; }
        }

        public virtual void DefinirLimites(double minimo, double maximo)
        {
            if (double.IsNaN(minimo) || double.IsInfinity(minimo) ||
                double.IsNaN(maximo) || double.IsInfinity(maximo))
            {
                throw new ArgumentException("Os limites do sensor devem ser numeros validos.");
            }

            if (minimo >= maximo)
            {
                throw new ArgumentException("O limite minimo deve ser menor do que o limite maximo.");
            }

            _limiteMinimo = minimo;
            _limiteMaximo = maximo;
        }

        public void Activar()
        {
            _estado = EstadoSensor.Activo;
        }

        public void Desactivar()
        {
            _estado = EstadoSensor.Inactivo;
        }

        public abstract Leitura GerarLeitura(Random rng);

        public void EnviarLeitura(Leitura leitura, IReceptor receptor)
        {
            if (leitura == null)
            {
                throw new ArgumentNullException("leitura");
            }

            if (receptor == null)
            {
                throw new ArgumentNullException("receptor");
            }

            _ultimaLeitura = leitura;
            receptor.ReceberLeitura(leitura);
        }

        public override string ToString()
        {
            return string.Format("{0} - {1} [{2} | {3}]", _identificador, _nome, _tipo, _estado);
        }
    }
}
