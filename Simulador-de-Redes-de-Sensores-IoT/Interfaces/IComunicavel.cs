using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Simulador_de_Redes_de_Sensores_IoT.Models;

namespace Simulador_de_Redes_de_Sensores_IoT.Interfaces
{
    public interface IComunicavel
    {
        string Identificador { get; }
        void EnviarLeitura(Leitura leitura, IReceptor receptor);
    }
}