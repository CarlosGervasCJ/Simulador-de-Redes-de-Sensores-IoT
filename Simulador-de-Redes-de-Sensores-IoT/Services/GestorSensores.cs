using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Interfaces;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using Simulador_de_Redes_de_Sensores_IoT.Services;
using System;
using System.Collections.Generic;

namespace Simulador_de_Redes_de_Sensores_IoT.Services
{
    public class GestorSensores : IReceptor
    {
        private readonly RedeSensores _rede;
        private readonly GeradorLeituras _gerador;
        private readonly ServicoHistorico _historico;
        private readonly ServicoEstatisticas _estatisticas;

        public event EventHandler DadosAlterados;

        public GestorSensores(string nomeRede)
        {
            _rede = new RedeSensores(nomeRede);
            _gerador = new GeradorLeituras();
            _historico = new ServicoHistorico();
            _estatisticas = new ServicoEstatisticas(_historico);
        }

        public RedeSensores Rede
        {
            get { return _rede; }
        }

        public ServicoHistorico Historico
        {
            get { return _historico; }
        }

        public ServicoEstatisticas Estatisticas
        {
            get { return _estatisticas; }
        }

        public Sensor CriarSensor(
            string identificador,
            string nome,
            TipoSensor tipo,
            string localizacao,
            double limiteMinimo,
            double limiteMaximo,
            EstadoSensor estado)
        {
            Sensor novoSensor;

            switch (tipo)
            {
                case TipoSensor.Temperatura:
                    novoSensor = new SensorTemperatura(
                        identificador, nome, localizacao, limiteMinimo, limiteMaximo, estado);
                    break;
                case TipoSensor.Humidade:
                    novoSensor = new SensorHumidade(
                        identificador, nome, localizacao, limiteMinimo, limiteMaximo, estado);
                    break;
                case TipoSensor.Presenca:
                    novoSensor = new SensorPresenca(
                        identificador, nome, localizacao, estado);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("tipo", "Tipo de sensor nao suportado.");
            }

            _rede.Adicionar(novoSensor);
            NotificarAlteracao();
            return novoSensor;
        }

        public void ActualizarSensor(
            string identificador,
            string novoNome,
            string novaLocalizacao,
            double limiteMinimo,
            double limiteMaximo,
            EstadoSensor novoEstado)
        {
            Sensor sensor = _rede.ObterPorId(identificador);
            if (sensor == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Sensor com identificador '{0}' nao encontrado.", identificador));
            }

            sensor.Nome = novoNome;
            sensor.Localizacao = novaLocalizacao;
            sensor.Estado = novoEstado;

            if (sensor.Tipo != TipoSensor.Presenca)
            {
                sensor.DefinirLimites(limiteMinimo, limiteMaximo);
            }

            NotificarAlteracao();
        }

        public bool RemoverSensor(string identificador)
        {
            bool removido = _rede.Remover(identificador);
            // Regra documentada: o historico de leituras anteriores e preservado.
            if (removido)
            {
                NotificarAlteracao();
            }
            return removido;
        }

        public void AlternarEstadoSensor(string identificador)
        {
            Sensor sensor = _rede.ObterPorId(identificador);
            if (sensor == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Sensor com identificador '{0}' nao encontrado.", identificador));
            }

            if (sensor.EstaActivo)
            {
                sensor.Desactivar();
            }
            else
            {
                sensor.Activar();
            }

            NotificarAlteracao();
        }

        public List<Sensor> ListarSensores()
        {
            return _rede.ListarTodos();
        }

        public Sensor ObterSensor(string identificador)
        {
            return _rede.ObterPorId(identificador);
        }

        public Leitura GerarLeituraIndividual(string identificador)
        {
            Sensor sensor = _rede.ObterPorId(identificador);
            if (sensor == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Sensor com identificador '{0}' nao encontrado.", identificador));
            }

            Leitura leitura = _gerador.GerarEEnviarLeitura(sensor, this);
            NotificarAlteracao();
            return leitura;
        }

        public List<Leitura> GerarLeiturasParaTodos()
        {
            List<Sensor> activos = _rede.ListarActivos();
            List<Leitura> geradas = _gerador.GerarParaSensores(activos, this);
            if (geradas.Count > 0)
            {
                NotificarAlteracao();
            }
            return geradas;
        }

        public void ReceberLeitura(Leitura leitura)
        {
            if (leitura == null)
            {
                throw new ArgumentNullException("leitura");
            }

            Sensor origem = _rede.ObterPorId(leitura.IdSensor);
            if (origem != null)
            {
                origem.UltimaLeitura = leitura;
            }

            _historico.Registar(leitura);
        }

        public void LimparHistorico()
        {
            _historico.Limpar();
            NotificarAlteracao();
        }

        protected virtual void NotificarAlteracao()
        {
            EventHandler handler = DadosAlterados;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}