using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


using Simulador_de_Redes_de_Sensores_IoT.Forms;
using Simulador_de_Redes_de_Sensores_IoT.Services;
using System.Windows.Forms;

namespace Simulador_de_Redes_de_Sensores_IoT
{
    public partial class FrmPrincipal : Form
    {
        private readonly GestorSensores _gestor;
        private FrmSensores _frmSensores;
        private FrmSimulacao _frmSimulacao;
        private FrmHistorico _frmHistorico;
        private FrmEstatisticas _frmEstatisticas;

        public FrmPrincipal()
        {
            InitializeComponent();
            _gestor = new GestorSensores("Rede IoT Principal");
            _gestor.DadosAlterados += new EventHandler(Gestor_DadosAlterados);
            ActualizarIndicadores();
        }

        private void Gestor_DadosAlterados(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new MethodInvoker(ActualizarIndicadores));
                return;
            }
            ActualizarIndicadores();
        }

        private void ActualizarIndicadores()
        {
            lblTotalSensores.Text = string.Format("Sensores registados: {0}", _gestor.Rede.TotalSensores);
            lblTotalLeituras.Text = string.Format("Leituras no historico: {0}", _gestor.Historico.TotalLeituras);
        }

        private void AbrirFormularioFilho<T>(ref T formulario, Func<T> fabrica) where T : Form
        {
            if (formulario == null || formulario.IsDisposed)
            {
                formulario = fabrica();
            }

            if (!formulario.Visible)
            {
                formulario.Show(this);
            }
            else
            {
                formulario.BringToFront();
            }
        }

        private void btnSensores_Click(object sender, EventArgs e)
        {
            AbrirFormularioFilho(ref _frmSensores, delegate { return new FrmSensores(_gestor); });
            _frmSensores.RecarregarDados();
        }

        private void btnSimulacao_Click(object sender, EventArgs e)
        {
            AbrirFormularioFilho(ref _frmSimulacao, delegate { return new FrmSimulacao(_gestor); });
            _frmSimulacao.RecarregarDados();
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            AbrirFormularioFilho(ref _frmHistorico, delegate { return new FrmHistorico(_gestor); });
            _frmHistorico.RecarregarDados();
        }

        private void btnEstatisticas_Click(object sender, EventArgs e)
        {
            AbrirFormularioFilho(ref _frmEstatisticas, delegate { return new FrmEstatisticas(_gestor); });
            _frmEstatisticas.RecarregarDados();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show(
                "Deseja encerrar o Simulador de Rede de Sensores IoT?",
                "Confirmar saida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}