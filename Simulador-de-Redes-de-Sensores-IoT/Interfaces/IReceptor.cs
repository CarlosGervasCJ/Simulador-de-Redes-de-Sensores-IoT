using Simulador_de_Redes_de_Sensores_IoT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Simulador_de_Redes_de_Sensores_IoT.Interfaces
{
    public interface IReceptor
    {
        void ReceberLeitura(Leitura leitura);
    }
}
