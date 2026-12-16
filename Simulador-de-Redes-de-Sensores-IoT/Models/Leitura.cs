using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Simulador_de_Redes_de_Sensores_IoT.Enums;


namespace Simulador_de_Redes_de_Sensores_IoT.Models
{
    public class Leitura
    {
        private string _idSensor;
        private string _nomeSensor;
        private TipoSensor _tipoSensor;
        private double _valorNumerico;
        private string _valorFormatado;
        private string _unidade;
        private DateTime _dataHora;
        private bool _presencaDetectada;

        public Leitura(
            string idSensor,
            string nomeSensor,
            TipoSensor tipoSensor,
            double valorNumerico,
            string valorFormatado,
            string unidade,
            DateTime dataHora,
            bool presencaDetectada)
        {
            if (string.IsNullOrEmpty(idSensor) || idSensor.Trim().Length == 0)
            {
                throw new ArgumentException("O identificador do sensor na leitura e obrigatorio.");
            }

            if (string.IsNullOrEmpty(nomeSensor) || nomeSensor.Trim().Length == 0)
            {
                throw new ArgumentException("O nome do sensor na leitura e obrigatorio.");
            }

            _idSensor = idSensor.Trim();
            _nomeSensor = nomeSensor.Trim();
            _tipoSensor = tipoSensor;
            _valorNumerico = valorNumerico;
            _valorFormatado = valorFormatado;
            _unidade = unidade ?? string.Empty;
            _dataHora = dataHora;
            _presencaDetectada = presencaDetectada;
        }

        public string IdSensor
        {
            get { return _idSensor; }
        }

        public string NomeSensor
        {
            get { return _nomeSensor; }
        }

        public TipoSensor TipoSensor
        {
            get { return _tipoSensor; }
        }

        public double ValorNumerico
        {
            get { return _valorNumerico; }
        }

        public string ValorFormatado
        {
            get { return _valorFormatado; }
        }

        public string Unidade
        {
            get { return _unidade; }
        }

        public DateTime DataHora
        {
            get { return _dataHora; }
        }

        public bool PresencaDetectada
        {
            get { return _presencaDetectada; }
        }

        public override string ToString()
        {
            return string.Format(
                "[{0:dd/MM/yyyy HH:mm:ss}] {1} ({2}): {3} {4}",
                _dataHora,
                _nomeSensor,
                _tipoSensor,
                _valorFormatado,
                _unidade).Trim();
        }
    }
}
