using Simulador_de_Redes_de_Sensores_IoT.Forms;
using Simulador_de_Redes_de_Sensores_IoT.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Simulador_de_Redes_de_Sensores_IoT.Enums;
using Simulador_de_Redes_de_Sensores_IoT.Models;
using System.Drawing.Drawing2D;
using System.Globalization;


namespace Simulador_de_Redes_de_Sensores_IoT
{
    public partial class FrmPrincipal : Form
    {
        private readonly GestorSensores _gestor;
        private FrmSensores _frmSensores;
        private FrmSimulacao _frmSimulacao;
        private FrmHistorico _frmHistorico;
        private FrmEstatisticas _frmEstatisticas;

        // Animacao do lado esquerdo
        private readonly System.Windows.Forms.Timer _animacao = new System.Windows.Forms.Timer();
        private readonly List<PointF> _pessoas = new List<PointF>(); // posicao (x, y) na casa
        private int _frame;
        private float _porta; // 0 = fechada, 1 = aberta

        public FrmPrincipal()
        {
            InitializeComponent();
            _gestor = new GestorSensores("Rede IoT Casa Isometrica");
            _gestor.DadosAlterados += new EventHandler(Gestor_DadosAlterados);
            ActualizarIndicadores();
            IniciarAnimacao();
            PermitirRedimensionar();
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
            pnlCasaIsometrica.Invalidate();
        }

        private void IniciarAnimacao()
        {
            // Double buffer para o painel nao piscar
            typeof(Panel).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(pnlCasaIsometrica, true, null);

            _animacao.Interval = 40;
            _animacao.Tick += delegate { _frame++; pnlCasaIsometrica.Invalidate(); };
            _animacao.Start();
            FormClosed += delegate { _animacao.Stop(); };
        }

        // Janela ajustavel: o desenho cresce e o menu fica encostado a direita
        private void PermitirRedimensionar()
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = Size;

            pnlCasaIsometrica.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblLegendaCasa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            foreach (Control c in new Control[] { grpIndicadores, btnSensores, btnSimulacao, btnHistorico, btnEstatisticas })
                c.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSair.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        }

        private Point Iso(float cx, float cy, float x, float y)
        {
            float isoX = cx + (x - y) * 0.866f;
            float isoY = cy + (x + y) * 0.5f;
            return new Point((int)Math.Round(isoX), (int)Math.Round(isoY));
        }

        // Ponto da casa com altura z
        private PointF P(float x, float y, float z)
        {
            Point p = Iso(290f, 96f, x, y);
            return new PointF(p.X, p.Y - z);
        }

        private void pnlCasaIsometrica_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            List<Sensor> sensores = _gestor.ListarSensores();
            Sensor sensorPresenca = ObterUltimoSensorPorTipo(sensores, TipoSensor.Presenca);
            Sensor sensorTemperatura = ObterUltimoSensorPorTipo(sensores, TipoSensor.Temperatura);
            Sensor sensorHumidade = ObterUltimoSensorPorTipo(sensores, TipoSensor.Humidade);

            bool luzLigada = sensorPresenca != null &&
                             sensorPresenca.EstaActivo &&
                             sensorPresenca.UltimaLeitura != null &&
                             sensorPresenca.UltimaLeitura.PresencaDetectada;

            bool acLigado = sensorTemperatura != null &&
                            sensorTemperatura.EstaActivo &&
                            sensorTemperatura.UltimaLeitura != null &&
                            sensorTemperatura.UltimaLeitura.ValorNumerico >= 24.0;

            bool regaLigada = sensorHumidade != null &&
                              sensorHumidade.EstaActivo &&
                              sensorHumidade.UltimaLeitura != null &&
                              sensorHumidade.UltimaLeitura.ValorNumerico < 50.0;

            bool aChover = sensorHumidade != null &&
                           sensorHumidade.EstaActivo &&
                           sensorHumidade.UltimaLeitura != null &&
                           sensorHumidade.UltimaLeitura.ValorNumerico >= 70.0;

            // Fundo com luz suave ao centro
            using (GraphicsPath fundo = new GraphicsPath())
            {
                fundo.AddRectangle(pnlCasaIsometrica.ClientRectangle);
                using (PathGradientBrush brFundo = new PathGradientBrush(fundo))
                {
                    brFundo.CenterColor = Color.FromArgb(38, 54, 74);
                    brFundo.SurroundColors = new Color[] { Color.FromArgb(18, 26, 38) };
                    brFundo.CenterPoint = new PointF(pnlCasaIsometrica.ClientSize.Width / 2f, pnlCasaIsometrica.ClientSize.Height / 2f);
                    g.FillRectangle(brFundo, pnlCasaIsometrica.ClientRectangle);
                }
            }

            // Ajusta o desenho (pensado para 580 x 410) ao tamanho do painel
            float fator = Math.Min(pnlCasaIsometrica.ClientSize.Width / 580f, pnlCasaIsometrica.ClientSize.Height / 410f);
            g.TranslateTransform((pnlCasaIsometrica.ClientSize.Width - 580f * fator) / 2f,
                                 (pnlCasaIsometrica.ClientSize.Height - 410f * fator) / 2f);
            g.ScaleTransform(fator, fator);
            GraphicsState semZoom = g.Save();

            // Amplia a casa para ocupar melhor o painel
            g.TranslateTransform(-101f, -8f);
            g.ScaleTransform(1.35f, 1.35f);

            float cx = 290f;
            float cy = 96f;

            // Plataforma do terreno com grelha tecnica
            DesenharDivisaoIso(g, cx, cy, -12f, -12f, 190f, 190f, Color.FromArgb(26, 40, 52), Color.FromArgb(70, 95, 120));
            for (int i = 20; i < 190; i += 20)
            {
                DesenharLinha(g, Color.FromArgb(28, 150, 190, 230), 1f, P(i, -12, 0), P(i, 190, 0));
                DesenharLinha(g, Color.FromArgb(28, 150, 190, 230), 1f, P(-12, i, 0), P(190, i, 0));
            }

            // Laje da casa (da espessura a estrutura)
            DesenharBloco(g, -6, -6, 192, 192, 10, Color.FromArgb(62, 74, 90), -10);

            // Zona A: Sala (Presenca -> Luzes)
            Color corSala = luzLigada ? Color.FromArgb(95, 86, 34) : Color.FromArgb(34, 48, 65);
            DesenharDivisaoIso(g, cx, cy, 0f, 0f, 90f, 90f, corSala, luzLigada ? Color.Gold : Color.FromArgb(90, 115, 140));

            // Zona B: Quarto (Temperatura -> AC)
            Color corQuarto = acLigado ? Color.FromArgb(28, 74, 108) : Color.FromArgb(34, 48, 65);
            DesenharDivisaoIso(g, cx, cy, 90f, 0f, 180f, 90f, corQuarto, acLigado ? Color.DeepSkyBlue : Color.FromArgb(90, 115, 140));

            // Zona C: Jardim (Humidade -> Rega de Plantas)
            Color corJardim = regaLigada ? Color.FromArgb(28, 84, 62) : Color.FromArgb(29, 54, 48);
            DesenharDivisaoIso(g, cx, cy, 0f, 90f, 180f, 180f, corJardim, regaLigada ? Color.MediumSpringGreen : Color.FromArgb(80, 120, 105));

            DesenharPisos(g);
            ActualizarPessoas(luzLigada);
            DesenharPessoas(g, p => p.X < 0);
            DesenharParedes(g);
            DesenharSala(g, luzLigada);
            DesenharBloco(g, 88, 0, 4, 60, 20, CorParede); // divisoria com passagem
            DesenharQuarto(g, acLigado);
            DesenharBloco(g, 0, 88, 28, 4, 10, CorParede); // muretes da frente
            DesenharBloco(g, 62, 88, 56, 4, 10, CorParede);
            DesenharBloco(g, 152, 88, 28, 4, 10, CorParede);
            DesenharJardim(g, regaLigada);
            DesenharVedacao(g);
            DesenharTelhado(g, aChover);
            DesenharRede(g, luzLigada, acLigado, regaLigada);

            // Etiquetas em tamanho normal, fora da casa
            DesenharZonas(g);

            string badgeSala = sensorPresenca == null ? "SEM SENSOR" : luzLigada ? "LUZES ON" : "LUZES OFF";
            string badgeQuarto = sensorTemperatura == null || sensorTemperatura.UltimaLeitura == null
                ? "AC: --"
                : string.Format("AC {0} | {1} C", acLigado ? "ON" : "OFF",
                    sensorTemperatura.UltimaLeitura.ValorNumerico.ToString("0.0", CultureInfo.InvariantCulture));
            string badgeJardim = sensorHumidade == null || sensorHumidade.UltimaLeitura == null
                ? "REGA: --"
                : string.Format("REGA {0} | {1}%", regaLigada ? "ON" : "OFF",
                    sensorHumidade.UltimaLeitura.ValorNumerico.ToString("0", CultureInfo.InvariantCulture));

            Color corSala2 = luzLigada ? Color.FromArgb(235, 195, 50) : Color.FromArgb(140, 160, 180);
            Color corQuarto2 = acLigado ? Color.FromArgb(65, 175, 245) : Color.FromArgb(140, 160, 180);
            Color corJardim2 = regaLigada ? Color.FromArgb(255, 170, 60) : Color.FromArgb(60, 215, 140);
            DesenharCartao(g, P(45, 45, 66), badgeSala, corSala2, false);
            DesenharCartao(g, P(135, 45, 66), badgeQuarto, corQuarto2, true);
            DesenharCartao(g, P(140, 140, 36), badgeJardim, corJardim2, false);

            g.Restore(semZoom);
            DesenharCartaoEstado(g, sensorPresenca, sensorTemperatura, sensorHumidade);
        }

        private static readonly Color CorParede = Color.FromArgb(92, 112, 138);

        private void DesenharPisos(Graphics g)
        {
            Color junta = Color.FromArgb(45, 255, 255, 255);
            for (int y = 9; y < 90; y += 9) // soalho da sala
                DesenharLinha(g, junta, 1f, P(0, y, 0), P(90, y, 0));
            for (int i = 15; i < 90; i += 15) // mosaicos do quarto
            {
                DesenharLinha(g, junta, 1f, P(90, i, 0), P(180, i, 0));
                DesenharLinha(g, junta, 1f, P(90 + i, 0, 0), P(90 + i, 90, 0));
            }
            for (int x = -40; x < -6; x += 12) // caminho ate a porta
                DesenharBloco(g, x, 45, 9, 14, 2, Color.Gray, -4);
        }

        private void DesenharParedes(Graphics g)
        {
            DesenharBloco(g, -5, -5, 185, 5, 46, CorParede);  // fundo
            DesenharBloco(g, -5, 0, 5, 38, 46, CorParede);    // esquerda, antes da porta
            DesenharBloco(g, -5, 66, 5, 26, 46, CorParede);   // esquerda, depois da porta
            DesenharBloco(g, -5, 38, 5, 28, 8, CorParede, 38); // verga da porta

            foreach (int x in new[] { 18, 62, 160 }) // janelas com caixilho
            {
                PointF[] vidro = { P(x, 0, 18), P(x + 18, 0, 18), P(x + 18, 0, 36), P(x, 0, 36) };
                using (SolidBrush b = new SolidBrush(Color.FromArgb(120, 190, 230)))
                    g.FillPolygon(b, vidro);
                using (Pen caixilho = new Pen(Color.WhiteSmoke, 1.5f))
                    g.DrawPolygon(caixilho, vidro);
                DesenharLinha(g, Color.WhiteSmoke, 1f, P(x + 9, 0, 18), P(x + 9, 0, 36));
                DesenharLinha(g, Color.FromArgb(110, 255, 255, 255), 2.5f, P(x + 3, 0, 21), P(x + 7, 0, 33)); // reflexo
            }
        }

        // Sala: tapete, sofa, mesa, lampada e pessoas

        private void DesenharSala(Graphics g, bool presenca)
        {
            if (presenca) DesenharLuzNoChao(g, 45f, 45f, 48f, Color.FromArgb(120, 255, 220, 120));
            DesenharBloco(g, 18, 28, 58, 44, 1, Color.FromArgb(135, 80, 85));  // tapete
            DesenharBloco(g, 4, 78, 9, 9, 8, Color.Sienna);                    // vaso
            DesenharCirculo(g, Color.SeaGreen, P(8.5f, 82.5f, 17), 7f);
            DesenharCirculo(g, Color.MediumSeaGreen, P(7f, 81f, 22), 4.5f);
            DesenharBloco(g, 22, 4, 52, 7, 20, Color.SteelBlue);               // encosto
            DesenharBloco(g, 22, 11, 52, 13, 8, Color.CadetBlue);              // assento
            DesenharBloco(g, 18, 4, 6, 20, 13, Color.SteelBlue);               // bracos
            DesenharBloco(g, 72, 4, 6, 20, 13, Color.SteelBlue);
            DesenharBloco(g, 40, 48, 18, 12, 2, Color.Peru, 8);                // mesa
            DesenharBloco(g, 47, 52, 4, 4, 8, Color.SaddleBrown);

            PointF luz = P(45, 45, 45);
            if (presenca) DesenharCirculo(g, Color.FromArgb(70, 255, 225, 100), luz, 24f); // brilho
            DesenharLinha(g, Color.Gray, 1f, P(45, 45, 70), luz);
            DesenharCirculo(g, presenca ? Color.Gold : Color.DimGray, luz, 6f);

            // A porta tapa quem passa atras dela
            Func<PointF, bool> atrasDaPorta = p => p.X >= 0 && p.X < 28 && p.Y < 65;
            DesenharPessoas(g, atrasDaPorta);
            DesenharPorta(g);
            DesenharPessoas(g, p => p.X >= 0 && !atrasDaPorta(p));
        }

        // A porta roda na dobradica (0, 66), de fechada (0 graus) a aberta (90 graus)
        private void DesenharPorta(Graphics g)
        {
            double angulo = _porta * Math.PI / 2;
            float x = 28f * (float)Math.Sin(angulo);
            float y = 66f - 28f * (float)Math.Cos(angulo);
            PointF[] folha = { P(0, 66, 0), P(x, y, 0), P(x, y, 38), P(0, 66, 38) };

            using (SolidBrush madeira = new SolidBrush(Color.Peru))
            using (Pen contorno = new Pen(Color.SaddleBrown, 1.5f))
            {
                g.FillPolygon(madeira, folha);
                g.DrawPolygon(contorno, folha);
            }
            DesenharCirculo(g, Color.Gold, P(x * 0.8f, 66f + (y - 66f) * 0.8f, 18), 1.8f); // puxador
        }

        // Entram e saem sempre pelo corredor da porta (y = 52)
        private void ActualizarPessoas(bool presenca)
        {
            PointF rua = new PointF(-40f, 52f);
            PointF entrada = new PointF(26f, 52f);
            PointF[] lugares = { new PointF(30, 36), new PointF(72, 40), new PointF(68, 80), new PointF(34, 76) };

            if (presenca && _pessoas.Count < lugares.Length && _frame % 20 == 0 &&
                !_pessoas.Any(p => p.X < 0))
                _pessoas.Add(rua);

            for (int i = _pessoas.Count - 1; i >= 0; i--)
            {
                PointF p = _pessoas[i];
                bool noCorredor = p.X <= entrada.X && Math.Abs(p.Y - entrada.Y) < 0.5f;
                PointF destino;
                if (presenca) destino = p.X < entrada.X ? entrada : lugares[i];
                else destino = noCorredor ? rua : entrada;

                // Anda em linha recta, 2 unidades de cada vez
                float dx = destino.X - p.X, dy = destino.Y - p.Y;
                float distancia = (float)Math.Sqrt(dx * dx + dy * dy);
                if (distancia <= 2f) p = destino;
                else p = new PointF(p.X + dx / distancia * 2f, p.Y + dy / distancia * 2f);
                _pessoas[i] = p;

                if (!presenca && p == rua) _pessoas.RemoveAt(i);
            }

            // Abre quando alguem se aproxima e fecha depois de passar
            bool alguemNaPorta = _pessoas.Any(p => p.X > -35 && p.X < 26);
            _porta = alguemNaPorta ? Math.Min(1f, _porta + 0.1f) : Math.Max(0f, _porta - 0.1f);
        }

        private void DesenharPessoas(Graphics g, Func<PointF, bool> filtro)
        {
            foreach (PointF p in _pessoas.Where(filtro).OrderBy(q => q.X + q.Y))
            {
                DesenharLinha(g, Color.MediumAquamarine, 5f, P(p.X, p.Y, 2), P(p.X, p.Y, 13));
                DesenharCirculo(g, Color.Aquamarine, P(p.X, p.Y, 18), 4f);
            }
        }

        // Quarto: cama e AC com particulas de ar frio
        private void DesenharQuarto(Graphics g, bool acLigado)
        {
            if (acLigado) DesenharLuzNoChao(g, 138f, 40f, 48f, Color.FromArgb(110, 90, 190, 255));
            DesenharBloco(g, 100, 10, 12, 12, 11, Color.Peru);           // mesa de cabeceira
            DesenharCirculo(g, Color.Khaki, P(106, 16, 17), 4f);
            DesenharBloco(g, 122, 8, 40, 6, 24, Color.Sienna);           // cabeceira
            DesenharBloco(g, 122, 14, 40, 54, 7, Color.Sienna);          // estrutura
            DesenharBloco(g, 124, 15, 36, 51, 4, Color.WhiteSmoke, 7);   // colchao
            DesenharBloco(g, 129, 18, 26, 11, 3, Color.White, 11);       // almofada
            DesenharBloco(g, 124, 35, 36, 31, 2, Color.SlateBlue, 11);   // cobertor
            DesenharBloco(g, 115, 0, 42, 6, 11, Color.Gainsboro, 30);    // aparelho AC
            DesenharLinha(g, Color.DimGray, 1.5f, P(118, 6, 33), P(154, 6, 33));

            if (!acLigado) return;

            for (int i = 0; i < 20; i++)
            {
                float t = (_frame * 0.025f + i / 20f) % 1f; // 0 = sai do AC, 1 = dissipa
                DesenharCirculo(g, Color.FromArgb((int)(220 * (1 - t)), 150, 220, 255),
                    P(118 + i % 5 * 8, 3 + t * 50, 26 - t * 20), 2f);
            }
        }

        // Jardim: terra, plantas e rega
        private void DesenharJardim(Graphics g, bool terraSeca)
        {
            Color solo = terraSeca ? Color.FromArgb(165, 125, 80) : Color.FromArgb(80, 55, 38);
            Color folha = terraSeca ? Color.FromArgb(165, 150, 70) : Color.FromArgb(70, 190, 100);

            DesenharDivisaoIso(g, 290f, 96f, 20f, 115f, 160f, 160f, solo, Color.BurlyWood);

            for (int x = 35; x <= 145; x += 27)
            {
                if (terraSeca) // fendas na terra
                {
                    DesenharLinha(g, Color.SaddleBrown, 1f, P(x - 8, 120, 0), P(x + 3, 130, 0));
                    DesenharLinha(g, Color.SaddleBrown, 1f, P(x + 3, 130, 0), P(x - 3, 155, 0));
                }

                // Planta: caule e duas folhas (caidas quando seca)
                PointF topo = P(x, 140, terraSeca ? 8 : 15);
                float queda = terraSeca ? 5f : -5f;
                DesenharLinha(g, folha, 2f, P(x, 140, 0), topo);
                DesenharLinha(g, folha, 3f, topo, new PointF(topo.X - 7, topo.Y + queda));
                DesenharLinha(g, folha, 3f, topo, new PointF(topo.X + 7, topo.Y + queda));
                if (!terraSeca) DesenharCirculo(g, Color.HotPink, new PointF(topo.X, topo.Y - 3), 2.5f); // flor
            }

            if (!terraSeca) return;

            for (int i = 0; i < 48; i++) // rega: gotas em arco
            {
                float t = (_frame * 0.03f + i / 48f) % 1f;
                double angulo = i % 8 * Math.PI / 4;
                float x = (i % 2 == 0 ? 55 : 125) + t * 28 * (float)Math.Cos(angulo);
                float y = 138 + t * 28 * (float)Math.Sin(angulo);
                DesenharCirculo(g, Color.SkyBlue, P(x, y, 110 * t * (1 - t)), 1.3f);
            }
        }

        private static bool Valido(Sensor s)
        {
            return s != null && s.EstaActivo && s.UltimaLeitura != null;
        }

        // Cartao ao lado do pino do sensor (a esquerda ou a direita)
        private void DesenharCartao(Graphics g, PointF pino, string texto, Color cor, bool aEsquerda)
        {
            int x = (int)pino.X + 12;
            if (aEsquerda)
                using (Font fnt = new Font("Segoe UI", 6.5F, FontStyle.Bold))
                    x = (int)(pino.X - 12 - g.MeasureString(texto, fnt).Width - 14);
            DesenharBadge(g, x, (int)pino.Y - 8, texto, cor, 6.5f);
        }

        // Texto deitado sobre as arestas da casa, no angulo da perspectiva
        private void DesenharTextoIso(Graphics g, string texto, PointF inicio, float angulo)
        {
            GraphicsState estado = g.Save();
            g.TranslateTransform(inicio.X, inicio.Y);
            g.RotateTransform(angulo);
            using (Font fnt = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(175, 195, 215)))
                g.DrawString(texto, fnt, brush, 0, 0);
            g.Restore(estado);
        }

        private void DesenharZonas(Graphics g)
        {
            DesenharTextoIso(g, "ZONA A - SALA", P(-16, 90, 40), -30f);
            DesenharTextoIso(g, "ZONA B - QUARTO", P(95, -16, 50), 30f);
            DesenharTextoIso(g, "ZONA C - JARDIM", P(2, 200, 0), 30f);
        }

        // Cartao "sensor selecionado" com as leituras actuais
        private void DesenharCartaoEstado(Graphics g, Sensor presenca, Sensor temp, Sensor hum)
        {
            Color verde = Color.FromArgb(60, 215, 140), ambar = Color.FromArgb(255, 170, 60);
            Color cinza = Color.FromArgb(140, 160, 180), azul = Color.FromArgb(65, 175, 245);

            bool pres = Valido(presenca) && presenca.UltimaLeitura.PresencaDetectada;
            double t = Valido(temp) ? temp.UltimaLeitura.ValorNumerico : 0;
            double h = Valido(hum) ? hum.UltimaLeitura.ValorNumerico : 0;

            string[] linhas =
            {
                !Valido(presenca) ? "Presenca: --" : pres ? "Presenca: DETETADA" : "Presenca: sem movimento",
                !Valido(temp) ? "Temp: --" : string.Format(CultureInfo.InvariantCulture, "Temp: {0:0.0} C ({1})", t, t >= 24 ? "Alta" : "Normal"),
                !Valido(hum) ? "Hum: --" : string.Format(CultureInfo.InvariantCulture, "Hum: {0:0.0}% ({1})", h, h < 50 ? "Seca" : h >= 70 ? "Chuva" : "Estavel")
            };
            Color[] cores =
            {
                pres ? verde : cinza,
                !Valido(temp) ? cinza : t >= 24 ? ambar : verde,
                !Valido(hum) ? cinza : h < 50 ? ambar : h >= 70 ? azul : verde
            };

            Rectangle cartao = new Rectangle(426, 300, 146, 68);
            using (SolidBrush fundo = new SolidBrush(Color.FromArgb(235, 18, 26, 38)))
            using (Pen borda = new Pen(Color.FromArgb(65, 150, 220), 1.4f))
            using (Font titulo = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (Font texto = new Font("Segoe UI", 7.5F))
            using (SolidBrush branco = new SolidBrush(Color.FromArgb(225, 235, 245)))
            {
                g.FillRectangle(fundo, cartao);
                g.DrawRectangle(borda, cartao);
                g.DrawString("SENSORES", titulo, branco, cartao.X + 8, cartao.Y + 6);
                for (int i = 0; i < linhas.Length; i++)
                    using (SolidBrush tinta = new SolidBrush(cores[i]))
                        g.DrawString(linhas[i], texto, tinta, cartao.X + 8, cartao.Y + 22 + i * 14);
            }
        }

        // Gateway no centro, sensores em cada zona e pacotes de dados a viajar
        private void DesenharRede(Graphics g, bool luz, bool ac, bool rega)
        {
            PointF gateway = P(90, 100, 26);
            PointF[] pinos = { P(45, 45, 66), P(135, 45, 66), P(140, 140, 36) };
            Color[] cores =
            {
                luz ? Color.Gold : Color.FromArgb(140, 160, 180),
                ac ? Color.DeepSkyBlue : Color.FromArgb(140, 160, 180),
                rega ? Color.Orange : Color.MediumSpringGreen
            };

            DesenharBloco(g, 82, 94, 16, 12, 10, Color.LightSteelBlue);   // caixa do gateway
            DesenharLinha(g, Color.White, 2f, P(90, 100, 20), gateway);   // antena
            for (int r = 0; r < 3; r++) // ondas do gateway
            {
                float t = (_frame * 0.02f + r / 3f) % 1f;
                using (Pen onda = new Pen(Color.FromArgb((int)(150 * (1 - t)), 120, 200, 255), 1.3f))
                    g.DrawEllipse(onda, gateway.X - 4 - t * 16, gateway.Y - 2 - t * 8, 8 + t * 32, 4 + t * 16);
            }

            for (int i = 0; i < pinos.Length; i++)
            {
                using (Pen tracejado = new Pen(Color.FromArgb(70, cores[i]), 1f) { DashStyle = DashStyle.Dash })
                    g.DrawLine(tracejado, gateway, pinos[i]);

                // Pacote de dados: sobe do sensor ao gateway
                float t = (_frame * 0.02f + i * 0.33f) % 1f;
                DesenharCirculo(g, Color.White, new PointF(pinos[i].X + (gateway.X - pinos[i].X) * t,
                                                           pinos[i].Y + (gateway.Y - pinos[i].Y) * t), 2f);

                // Pino do sensor com pulso
                float pulso = (_frame + i * 10) % 30 / 30f;
                DesenharLinha(g, cores[i], 2f, pinos[i], new PointF(pinos[i].X, pinos[i].Y + 14));
                DesenharCirculo(g, Color.FromArgb((int)(110 * (1 - pulso)), cores[i]), pinos[i], 6f + pulso * 9f);
                DesenharCirculo(g, cores[i], pinos[i], 5f);
                DesenharCirculo(g, Color.FromArgb(20, 28, 40), pinos[i], 2f);
            }
        }

        private void DesenharVedacao(Graphics g)
        {
            foreach (int z in new[] { 8 }) // travessa
            {
                DesenharLinha(g, Color.Tan, 1.5f, P(0, 92, z), P(0, 180, z));
                DesenharLinha(g, Color.Tan, 1.5f, P(0, 180, z), P(180, 180, z));
                DesenharLinha(g, Color.Tan, 1.5f, P(180, 180, z), P(180, 92, z));
            }
            for (int i = 0; i <= 180; i += 30) // estacas
            {
                DesenharBloco(g, i - 1.5f, 178, 3, 3, 11, Color.Tan);
                if (i < 92) continue;
                DesenharBloco(g, -1, i, 3, 3, 11, Color.Tan);
                DesenharBloco(g, 178, i, 3, 3, 11, Color.Tan);
            }
        }

        // Telhado meio transparente apoiado nas paredes, com chuva
        private void DesenharTelhado(Graphics g, bool aChover)
        {
            DesenharBloco(g, -4, 88, 4, 4, 46, CorParede);  // pilares da frente
            DesenharBloco(g, 178, 88, 4, 4, 46, CorParede);

            using (SolidBrush atras = new SolidBrush(Color.FromArgb(45, 120, 150, 195)))
            using (SolidBrush frente = new SolidBrush(Color.FromArgb(30, 160, 190, 230)))
            using (Pen borda = new Pen(Color.FromArgb(150, 170, 200, 230), 1.5f))
            {
                PointF[] a = { P(-6, -6, 46), P(186, -6, 46), P(186, 43, 72), P(-6, 43, 72) };
                PointF[] b = { P(-6, 43, 72), P(186, 43, 72), P(186, 93, 46), P(-6, 93, 46) };
                PointF[] empena = { P(186, -6, 46), P(186, 43, 72), P(186, 93, 46) };
                g.FillPolygon(atras, a);
                g.DrawPolygon(borda, a);
                g.FillPolygon(frente, b);
                g.DrawPolygon(borda, b);
                g.FillPolygon(atras, empena);
                g.DrawPolygon(borda, empena);
            }
            for (int x = 18; x < 186; x += 24) // fiadas das telhas
                DesenharLinha(g, Color.FromArgb(45, 200, 220, 245), 1f, P(x, 43, 72), P(x, 93, 46));
            DesenharLinha(g, Color.LightSteelBlue, 3f, P(-6, 43, 72), P(186, 43, 72)); // cumeeira

            if (!aChover) return;

            for (int i = 0; i < 90; i++)
            {
                // Posicoes espalhadas e repetiveis; cada gota cai ate ao telhado
                float x = i * 37 % 180;
                float y = i * 53 % 90;
                float z = 72 - Math.Abs(y - 43) * 0.52f + 45 - (_frame * 4 + i * 11) % 45;
                DesenharLinha(g, Color.FromArgb(170, 150, 200, 255), 1f, P(x, y, z), P(x, y, z + 7));
            }
        }

        // Caixa isometrica; z e a altura onde assenta
        private void DesenharBloco(Graphics g, float x, float y, float w, float d, float h, Color cor, float z = 0)
        {
            float t = z + h;
            PointF[] frente = { P(x, y + d, z), P(x + w, y + d, z), P(x + w, y + d, t), P(x, y + d, t) };
            PointF[] lado = { P(x + w, y, z), P(x + w, y + d, z), P(x + w, y + d, t), P(x + w, y, t) };
            PointF[] topo = { P(x, y, t), P(x + w, y, t), P(x + w, y + d, t), P(x, y + d, t) };

            using (SolidBrush b3 = new SolidBrush(cor))
            using (Pen aresta = new Pen(Color.FromArgb(60, 255, 255, 255)))
            {
                PreencherGradiente(g, frente, ControlPaint.Light(cor, 0.1f), ControlPaint.Dark(cor, 0.25f));
                PreencherGradiente(g, lado, ControlPaint.Dark(cor, 0.2f), ControlPaint.Dark(cor, 0.5f));
                g.FillPolygon(b3, topo);
                g.DrawPolygon(aresta, topo);
            }
        }

        // Preenche um poligono com degrade vertical (claro em cima, escuro em baixo)
        private void PreencherGradiente(Graphics g, PointF[] pontos, Color cima, Color baixo)
        {
            float minY = pontos.Min(p => p.Y), maxY = pontos.Max(p => p.Y);
            RectangleF area = new RectangleF(pontos.Min(p => p.X) - 1, minY - 1, pontos.Max(p => p.X) - pontos.Min(p => p.X) + 2, maxY - minY + 2);
            using (LinearGradientBrush brush = new LinearGradientBrush(area, cima, baixo, 90f))
            {
                g.FillPolygon(brush, pontos);
            }
        }

        // Mancha de luz no chao (elipse isometrica com degrade radial)
        private void DesenharLuzNoChao(Graphics g, float x, float y, float raio, Color centro)
        {
            PointF[] contorno = new PointF[24];
            for (int i = 0; i < contorno.Length; i++)
            {
                double a = i * Math.PI * 2 / contorno.Length;
                contorno[i] = P(x + raio * (float)Math.Cos(a), y + raio * (float)Math.Sin(a), 0);
            }
            using (GraphicsPath caminho = new GraphicsPath())
            {
                caminho.AddPolygon(contorno);
                using (PathGradientBrush brush = new PathGradientBrush(caminho))
                {
                    brush.CenterColor = centro;
                    brush.SurroundColors = new Color[] { Color.Transparent };
                    g.FillPath(brush, caminho);
                }
            }
        }

        private void DesenharLinha(Graphics g, Color cor, float espessura, PointF a, PointF b)
        {
            using (Pen pen = new Pen(cor, espessura))
            {
                g.DrawLine(pen, a, b);
            }
        }

        private void DesenharCirculo(Graphics g, Color cor, PointF centro, float raio)
        {
            using (SolidBrush brush = new SolidBrush(cor))
            {
                g.FillEllipse(brush, centro.X - raio, centro.Y - raio, raio * 2, raio * 2);
            }
        }

        private void DesenharDivisaoIso(
            Graphics g, float cx, float cy, float x1, float y1, float x2, float y2, Color preenchimento, Color borda)
        {
            Point a = Iso(cx, cy, x1, y1);
            Point b = Iso(cx, cy, x2, y1);
            Point c = Iso(cx, cy, x2, y2);
            Point d = Iso(cx, cy, x1, y2);

            using (SolidBrush brush = new SolidBrush(preenchimento))
            using (Pen pen = new Pen(borda, 1.5f))
            {
                g.FillPolygon(brush, new Point[] { a, b, c, d });
                g.DrawPolygon(pen, new Point[] { a, b, c, d });
            }
        }

        private void DesenharBadge(Graphics g, int x, int y, string texto, Color corDestaque, float tamanho = 8f)
        {
            using (SolidBrush brFundo = new SolidBrush(Color.FromArgb(18, 26, 38)))
            using (Pen penBorda = new Pen(corDestaque, 1.4f))
            using (SolidBrush brTexto = new SolidBrush(corDestaque))
            using (Font fnt = new Font("Segoe UI", tamanho, FontStyle.Bold))
            {
                int altura = (int)(tamanho * 2.6f);
                int largura = (int)Math.Ceiling(g.MeasureString(texto, fnt).Width) + 14;
                Rectangle rect = new Rectangle(x, y, largura, altura);
                g.FillRectangle(brFundo, rect);
                g.DrawRectangle(penBorda, rect);
                g.DrawString(texto, fnt, brTexto, new PointF(x + 7f, y + altura * 0.16f));
            }
        }

        private Sensor ObterUltimoSensorPorTipo(List<Sensor> sensores, TipoSensor tipo)
        {
            for (int i = sensores.Count - 1; i >= 0; i--)
            {
                if (sensores[i].Tipo == tipo)
                {
                    return sensores[i];
                }
            }
            return null;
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