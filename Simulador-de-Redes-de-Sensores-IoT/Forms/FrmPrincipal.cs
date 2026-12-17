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

            // Etiquetas em tamanho normal, fora da casa
            g.Restore(semZoom);

            string badgeSala = sensorPresenca == null
                ? "LUZES: SEM SENSOR"
                : string.Format("LUZES: {0} ({1})",
                    luzLigada ? "ON" : "OFF",
                    sensorPresenca.UltimaLeitura == null ? "--" : sensorPresenca.UltimaLeitura.ValorFormatado);

            string badgeQuarto = sensorTemperatura == null
                ? "AC: SEM SENSOR"
                : string.Format("AC: {0} ({1})",
                    acLigado ? "ON" : "OFF",
                    sensorTemperatura.UltimaLeitura == null
                        ? "--"
                        : sensorTemperatura.UltimaLeitura.ValorNumerico.ToString("0.0", CultureInfo.InvariantCulture) + " C");

            string badgeJardim = sensorHumidade == null
                ? "REGA: SEM SENSOR"
                : string.Format("REGA: {0} ({1})",
                    regaLigada ? "ON" : "OFF",
                    sensorHumidade.UltimaLeitura == null
                        ? "--"
                        : sensorHumidade.UltimaLeitura.ValorNumerico.ToString("0.0", CultureInfo.InvariantCulture) + "%");

            DesenharBadge(g, 12, 60, badgeSala, luzLigada ? Color.FromArgb(235, 195, 50) : Color.FromArgb(140, 160, 180));
            DesenharBadge(g, 440, 60, badgeQuarto, acLigado ? Color.FromArgb(65, 175, 245) : Color.FromArgb(140, 160, 180));
            DesenharBadge(g, 18, 325, badgeJardim, regaLigada ? Color.FromArgb(60, 215, 140) : Color.FromArgb(135, 175, 155));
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
            }
        }

        // Sala: tapete, sofa, mesa, lampada e pessoas
        private void DesenharSala(Graphics g, bool presenca)
        {
            DesenharBloco(g, 18, 28, 58, 44, 1, Color.FromArgb(135, 80, 85));  // tapete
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

        private void DesenharVedacao(Graphics g)
        {
            foreach (int z in new[] { 7, 13 }) // travessas
            {
                DesenharLinha(g, Color.Tan, 1.5f, P(0, 92, z), P(0, 180, z));
                DesenharLinha(g, Color.Tan, 1.5f, P(0, 180, z), P(180, 180, z));
                DesenharLinha(g, Color.Tan, 1.5f, P(180, 180, z), P(180, 92, z));
            }
            for (int i = 0; i <= 180; i += 18) // estacas
            {
                DesenharBloco(g, i - 1.5f, 178, 3, 3, 17, Color.Tan);
                if (i < 92) continue;
                DesenharBloco(g, -1, i, 3, 3, 17, Color.Tan);
                DesenharBloco(g, 178, i, 3, 3, 17, Color.Tan);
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

            using (SolidBrush b1 = new SolidBrush(ControlPaint.Dark(cor, 0.02f)))
            using (SolidBrush b2 = new SolidBrush(ControlPaint.Dark(cor, 0.2f)))
            using (SolidBrush b3 = new SolidBrush(cor))
            using (Pen aresta = new Pen(Color.FromArgb(60, 255, 255, 255)))
            {
                g.FillPolygon(b1, frente);
                g.FillPolygon(b2, lado);
                g.FillPolygon(b3, topo);
                g.DrawPolygon(aresta, topo);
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

        private void DesenharBadge(Graphics g, int x, int y, string texto, Color corDestaque)
        {
            using (SolidBrush brFundo = new SolidBrush(Color.FromArgb(18, 26, 38)))
            using (Pen penBorda = new Pen(corDestaque, 1.4f))
            using (SolidBrush brTexto = new SolidBrush(corDestaque))
            using (Font fnt = new Font("Segoe UI", 8F, FontStyle.Bold))
            {
                int largura = (int)Math.Ceiling(g.MeasureString(texto, fnt).Width) + 14;
                Rectangle rect = new Rectangle(x, y, largura, 22);
                g.FillRectangle(brFundo, rect);
                g.DrawRectangle(penBorda, rect);
                g.DrawString(texto, fnt, brTexto, new PointF(x + 7f, y + 4f));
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