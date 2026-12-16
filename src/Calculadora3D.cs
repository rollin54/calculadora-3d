// Calculadora 3D - costo y precio de venta de impresiones 3D, sin internet.
// Compilar: ver build.ps1 en la raiz del repositorio.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Calculadora 3D")]
[assembly: System.Reflection.AssemblyProduct("Calculadora 3D")]
[assembly: System.Reflection.AssemblyDescription("Costo y precio de venta de impresiones 3D")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.0.0")]

namespace Calculadora3D
{
    // =================================================================== Config
    public class Config
    {
        public string Impresora = "Personalizada";
        public decimal Watts = 220;
        public decimal CostoKwh = 50;
        public decimal PrecioFilamentoKg = 25000;
        public decimal CostoImpresora = 937750;
        public decimal VidaUtilHoras = 3000;
        public decimal FactorReposicion = 1.20m;
        public string Material = "PLA";
        public decimal ManoObraFija = 0;
        public decimal ExtrasFijos = 0;
        public decimal GananciaDefecto = 4;
        public string Simbolo = "$";

        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public decimal DesgastePorHora
        {
            get { return CostoImpresora * FactorReposicion / (VidaUtilHoras <= 0 ? 1 : VidaUtilHoras); }
        }

        public static string RutaArchivo()
        {
            string dirExe = AppDomain.CurrentDomain.BaseDirectory;
            string junto = Path.Combine(dirExe, "Calculadora3D.config.txt");
            try
            {
                string prueba = Path.Combine(dirExe, ".w");
                File.WriteAllText(prueba, "");
                File.Delete(prueba);
                return junto;
            }
            catch
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Calculadora3D");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "Calculadora3D.config.txt");
            }
        }

        public static Config Cargar()
        {
            Config c = new Config();
            string ruta = RutaArchivo();
            if (!File.Exists(ruta)) return c;
            foreach (string linea in File.ReadAllLines(ruta, Encoding.UTF8))
            {
                int i = linea.IndexOf('=');
                if (i <= 0) continue;
                string k = linea.Substring(0, i).Trim();
                string v = linea.Substring(i + 1).Trim();
                decimal d;
                bool num = decimal.TryParse(v, NumberStyles.Any, Inv, out d);
                switch (k)
                {
                    case "Impresora": c.Impresora = v; break;
                    case "Material": c.Material = v; break;
                    case "Simbolo": c.Simbolo = v; break;
                    case "Watts": if (num) c.Watts = d; break;
                    case "CostoKwh": if (num) c.CostoKwh = d; break;
                    case "PrecioFilamentoKg": if (num) c.PrecioFilamentoKg = d; break;
                    case "CostoImpresora": if (num) c.CostoImpresora = d; break;
                    case "VidaUtilHoras": if (num && d > 0) c.VidaUtilHoras = d; break;
                    case "FactorReposicion": if (num) c.FactorReposicion = d; break;
                    case "ManoObraFija": if (num) c.ManoObraFija = d; break;
                    case "ExtrasFijos": if (num) c.ExtrasFijos = d; break;
                    case "GananciaDefecto": if (num) c.GananciaDefecto = d; break;
                }
            }
            return c;
        }

        public void Guardar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Configuracion de Calculadora3D (se edita desde el boton Ajustes)");
            sb.AppendLine("Impresora=" + Impresora);
            sb.AppendLine("Material=" + Material);
            sb.AppendLine("Simbolo=" + Simbolo);
            sb.AppendLine("Watts=" + Watts.ToString(Inv));
            sb.AppendLine("CostoKwh=" + CostoKwh.ToString(Inv));
            sb.AppendLine("PrecioFilamentoKg=" + PrecioFilamentoKg.ToString(Inv));
            sb.AppendLine("CostoImpresora=" + CostoImpresora.ToString(Inv));
            sb.AppendLine("VidaUtilHoras=" + VidaUtilHoras.ToString(Inv));
            sb.AppendLine("FactorReposicion=" + FactorReposicion.ToString(Inv));
            sb.AppendLine("ManoObraFija=" + ManoObraFija.ToString(Inv));
            sb.AppendLine("ExtrasFijos=" + ExtrasFijos.ToString(Inv));
            sb.AppendLine("GananciaDefecto=" + GananciaDefecto.ToString(Inv));
            File.WriteAllText(RutaArchivo(), sb.ToString(), Encoding.UTF8);
        }

        // Recargos por material
        public static decimal RecargoElectricidad(string m)
        {
            switch (m) { case "ABS": return 0.60m; case "PETG": return 0.15m; case "TPU": return 0.05m; default: return 0m; }
        }
        public static decimal RecargoDesgaste(string m)
        {
            switch (m) { case "ABS": return 0.25m; case "PETG": return 0.30m; case "TPU": return 0.35m; default: return 0m; }
        }
    }

    // ==================================================================== Tema
    static class T
    {
        // Paleta violeta / azul / gris
        public static readonly Color Bg = Color.FromArgb(15, 15, 22);
        public static readonly Color Card = Color.FromArgb(24, 24, 34);
        public static readonly Color Field = Color.FromArgb(34, 34, 48);
        public static readonly Color FieldHover = Color.FromArgb(42, 42, 60);
        public static readonly Color Border = Color.FromArgb(50, 50, 70);
        public static readonly Color BorderHover = Color.FromArgb(78, 74, 112);
        public static readonly Color Text = Color.FromArgb(236, 236, 245);
        public static readonly Color Muted = Color.FromArgb(152, 152, 178);
        public static readonly Color Dim = Color.FromArgb(110, 110, 138);
        public static readonly Color Accent = Color.FromArgb(167, 139, 250);    // violeta claro (texto/bordes)
        public static readonly Color Accent2 = Color.FromArgb(124, 58, 237);    // violeta (degradado)
        public static readonly Color Accent2Hover = Color.FromArgb(139, 92, 246);
        public static readonly Color Blue = Color.FromArgb(59, 130, 246);       // azul (degradado)
        public static readonly Color BlueHover = Color.FromArgb(96, 165, 250);
        public static readonly Color ChipText = Color.FromArgb(147, 197, 253);
        public static readonly Color ChipBg = Color.FromArgb(28, 38, 70);

        public static readonly Color CMat = Color.FromArgb(139, 92, 246);
        public static readonly Color CLuz = Color.FromArgb(34, 211, 238);
        public static readonly Color CDesg = Color.FromArgb(59, 130, 246);
        public static readonly Color CMano = Color.FromArgb(232, 121, 249);
        public static readonly Color CExtra = Color.FromArgb(148, 163, 184);

        public static readonly CultureInfo Cult = CultureInfo.GetCultureInfo("es-AR");

        public static Font F(float size) { return new Font("Segoe UI", size); }
        public static Font FS(float size) { return new Font("Segoe UI Semibold", size); }
        public static Font FB(float size) { return new Font("Segoe UI", size, FontStyle.Bold); }

        public static string Dinero(decimal v, string s) { return s + " " + v.ToString("N2", Cult); }

        public static GraphicsPath Round(RectangleF r, float rad)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Label L(string text, Font f, Color c, Color back, int x, int y)
        {
            Label l = new Label();
            l.Text = text; l.Font = f; l.ForeColor = c; l.BackColor = back;
            l.AutoSize = true; l.Location = new Point(x, y);
            return l;
        }

        // Interpreta "1.250,5", "1250.5", "1250,5", "25.000" ...
        public static decimal Parse(string s)
        {
            s = (s ?? "").Trim().Replace(" ", "").Replace("$", "");
            if (s == "") return 0;
            decimal d;
            if (s.Contains(","))
            {
                if (decimal.TryParse(s, NumberStyles.Number, Cult, out d)) return Math.Max(0, d);
            }
            else if (Regex.IsMatch(s, @"^\d{1,3}(\.\d{3})+$"))
            {
                if (decimal.TryParse(s.Replace(".", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out d)) return d;
            }
            else if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out d)) return Math.Max(0, d);
            return 0;
        }

        public static string Fmt(decimal v) { return v.ToString("#,0.##", Cult); }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);
        public static void DarkTitle(IntPtr h)
        {
            try
            {
                int on = 1;
                DwmSetWindowAttribute(h, 20, ref on, 4);
                int cap = Bg.R | (Bg.G << 8) | (Bg.B << 16);
                DwmSetWindowAttribute(h, 35, ref cap, 4);
            }
            catch { }
        }
    }

    // ====================================================== Controles propios
    public class Card : Panel
    {
        public Color Fill = T.Card;
        public Color Edge = T.Border;
        public int Radius = 14;

        public Card()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = T.Bg;
        }

        protected float Sc(Graphics g) { return g.DpiX / 96f; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = T.Round(r, Radius * Sc(g)))
            {
                using (SolidBrush b = new SolidBrush(Fill)) g.FillPath(b, p);
                if (Edge != Color.Empty) using (Pen pen = new Pen(Edge, 1)) g.DrawPath(pen, p);
            }
            base.OnPaint(e);
        }
    }

    public class InputBox : Card
    {
        public readonly TextBox Box = new TextBox();
        readonly Label suffix = new Label();
        public decimal Step = 1;
        public decimal Max = 100000000;
        public event EventHandler Changed;
        bool foco, hover;

        public InputBox(string sufijo, float fontSize)
        {
            Fill = T.Field; Edge = T.Border; Radius = 10;
            BackColor = T.Card;
            Cursor = Cursors.IBeam;

            Box.BorderStyle = BorderStyle.None;
            Box.BackColor = T.Field; Box.ForeColor = T.Text;
            Box.Font = T.FS(fontSize);
            suffix.Text = sufijo; suffix.AutoSize = true;
            suffix.Font = T.F(Math.Max(9f, fontSize * 0.62f));
            suffix.ForeColor = T.Muted; suffix.BackColor = T.Field;
            Controls.Add(Box); Controls.Add(suffix);

            Box.TextChanged += delegate { if (Changed != null) Changed(this, EventArgs.Empty); };
            Box.Enter += delegate { foco = true; Edge = T.Accent; Invalidate(); BeginInvoke((MethodInvoker)delegate { Box.SelectAll(); }); };
            Box.Leave += delegate { foco = false; Edge = T.Border; Invalidate(); };
            Box.KeyDown += delegate(object s, KeyEventArgs e) {
                if (e.KeyCode == Keys.Up) { Nudge(1); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Down) { Nudge(-1); e.SuppressKeyPress = true; }
            };
            Box.MouseWheel += delegate(object s, MouseEventArgs e) { if (foco) Nudge(e.Delta > 0 ? 1 : -1); };
            MouseDown += delegate { Box.Focus(); };
            suffix.MouseDown += delegate { Box.Focus(); };
            MouseEnter += delegate { hover = true; Pintar(); };
            MouseLeave += delegate { hover = false; Pintar(); };
            Box.MouseEnter += delegate { hover = true; Pintar(); };
            Box.MouseLeave += delegate { hover = false; Pintar(); };
        }

        void Pintar()
        {
            Color c = hover && !foco ? T.FieldHover : T.Field;
            Fill = c; Box.BackColor = c; suffix.BackColor = c; Invalidate();
        }

        void Nudge(int dir)
        {
            decimal v = Value + dir * Step;
            if (Step < 1) v = Math.Round(v / Step) * Step;
            Value = Math.Max(0, Math.Min(Max, v));
            Box.SelectAll();
        }

        public decimal Value
        {
            get { return Math.Min(Max, T.Parse(Box.Text)); }
            set { Box.Text = T.Fmt(value); }
        }

        public string Suffix { get { return suffix.Text; } set { suffix.Text = value; PerformLayout(); } }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int pad = (int)(14 * DeviceDpiScale());
            int sw = suffix.Text == "" ? 0 : suffix.PreferredWidth;
            suffix.Location = new Point(Width - pad - sw, (Height - suffix.PreferredHeight) / 2);
            Box.Location = new Point(pad, (Height - Box.Height) / 2);
            Box.Width = Math.Max(10, Width - pad * 2 - sw - (sw > 0 ? 6 : 0));
        }

        float DeviceDpiScale()
        {
            using (Graphics g = CreateGraphics()) return g.DpiX / 96f;
        }
    }

    public enum Estilo { Primario, Fantasma, Segmento, Chip }

    public class Boton : Control
    {
        public Estilo Tipo = Estilo.Fantasma;
        bool sel, hover, down;
        public Color ChipFill = T.ChipBg, ChipText = T.ChipText;

        public Boton(string texto, Estilo tipo)
        {
            Text = texto; Tipo = tipo;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            Font = T.FS(10.5f);
            Cursor = tipo == Estilo.Chip ? Cursors.Default : Cursors.Hand;
            BackColor = T.Card;
        }

        public bool Selected { get { return sel; } set { if (sel != value) { sel = value; Invalidate(); } } }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            float s = g.DpiX / 96f;
            Color fill, edge, fg;
            bool degradado = Tipo == Estilo.Primario || (Tipo == Estilo.Segmento && sel);
            switch (Tipo)
            {
                case Estilo.Chip:
                    fill = ChipFill; edge = ChipFill; fg = ChipText; break;
                default:
                    fill = hover ? T.FieldHover : T.Field; edge = hover ? T.BorderHover : T.Border; fg = T.Text; break;
            }
            if (degradado) fg = Color.White;
            if (down && !degradado && Tipo != Estilo.Chip) fill = ControlPaint.Dark(fill, 0.05f);
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float rad = Tipo == Estilo.Chip ? Height / 2f : 10 * s;
            using (GraphicsPath p = T.Round(r, rad))
            {
                if (degradado)
                {
                    Color a = hover ? T.Accent2Hover : T.Accent2, b2 = hover ? T.BlueHover : T.Blue;
                    if (down) { a = ControlPaint.Dark(a, 0.05f); b2 = ControlPaint.Dark(b2, 0.05f); }
                    using (LinearGradientBrush lg = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), a, b2, LinearGradientMode.ForwardDiagonal))
                        g.FillPath(lg, p);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                    using (Pen pen = new Pen(edge)) g.DrawPath(pen, p);
                }
            }
            using (StringFormat sf = new StringFormat())
            using (SolidBrush tb = new SolidBrush(fg))
            {
                sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Center;
                g.DrawString(Text, Font, tb, new RectangleF(0, 0, Width, Height + 1), sf);
            }
        }
    }

    // Texto grande con degradado violeta -> azul (precio) y logo
    public class TextoDegradado : Control
    {
        public bool EsLogo;
        public TextoDegradado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = T.Card;
        }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            float s = g.DpiX / 96f;
            if (EsLogo)
            {
                RectangleF r = new RectangleF(0, 0, Width - 1, Height - 1);
                using (GraphicsPath p = T.Round(r, 12 * s))
                using (LinearGradientBrush lg = new LinearGradientBrush(r, T.Accent2, T.Blue, LinearGradientMode.ForwardDiagonal))
                    g.FillPath(lg, p);
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(Text, Font, Brushes.White, new RectangleF(0, 1 * s, Width, Height), sf);
                }
                return;
            }
            SizeF tam = g.MeasureString(Text, Font);
            RectangleF zona = new RectangleF(0, 0, Math.Max(1, tam.Width), Height);
            using (LinearGradientBrush lg = new LinearGradientBrush(zona, T.Accent, T.BlueHover, LinearGradientMode.Horizontal))
                g.DrawString(Text, Font, lg, 0, (Height - tam.Height) / 2);
        }
    }

    // Selector desplegable con menu oscuro (soporta submenus por marca)
    public class Selector : Card
    {
        public readonly ContextMenuStrip Menu = new ContextMenuStrip();
        public object Valor;
        public event EventHandler Elegido;
        bool hover;

        public Selector()
        {
            Fill = T.Field; Radius = 10; BackColor = T.Card; Cursor = Cursors.Hand;
            Font = T.FS(11f);
            Menu.Renderer = new MenuOscuro();
            Menu.Font = T.F(10.5f);
            Menu.ShowImageMargin = false;
            MouseEnter += delegate { hover = true; Fill = T.FieldHover; Invalidate(); };
            MouseLeave += delegate { hover = false; Fill = T.Field; Invalidate(); };
            MouseDown += delegate { Menu.MinimumSize = new Size(Width, 0); Menu.Show(this, new Point(0, Height + 2)); };
        }

        public ToolStripMenuItem Grupo(string nombre)
        {
            ToolStripMenuItem g = new ToolStripMenuItem(nombre);
            g.ForeColor = T.Text;
            g.DropDown.BackColor = T.Field;
            ((ToolStripDropDownMenu)g.DropDown).ShowImageMargin = false;
            Menu.Items.Add(g);
            return g;
        }

        public void Opcion(string texto, object valor, ToolStripMenuItem grupo)
        {
            ToolStripMenuItem it = new ToolStripMenuItem(texto);
            it.ForeColor = T.Text;
            it.Click += delegate { Valor = valor; Text = texto; Invalidate(); if (Elegido != null) Elegido(this, EventArgs.Empty); };
            if (grupo == null) Menu.Items.Add(it); else grupo.DropDownItems.Add(it);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            float s = g.DpiX / 96f;
            int pad = (int)(14 * s);
            Rectangle tr = new Rectangle(pad, 0, Width - pad * 2 - (int)(16 * s), Height);
            TextRenderer.DrawText(g, Text, Font, tr, T.Text, Fill,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            float cx = Width - pad - 5 * s, cy = Height / 2f;
            using (Pen p = new Pen(T.Muted, 1.6f * s))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLines(p, new PointF[] { new PointF(cx - 5 * s, cy - 2.5f * s), new PointF(cx, cy + 2.5f * s), new PointF(cx + 5 * s, cy - 2.5f * s) });
            }
        }
    }

    class ColoresMenu : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return T.Field; } }
        public override Color MenuBorder { get { return T.Border; } }
        public override Color MenuItemBorder { get { return T.FieldHover; } }
        public override Color MenuItemSelected { get { return T.FieldHover; } }
        public override Color MenuItemSelectedGradientBegin { get { return T.FieldHover; } }
        public override Color MenuItemSelectedGradientEnd { get { return T.FieldHover; } }
        public override Color MenuItemPressedGradientBegin { get { return T.FieldHover; } }
        public override Color MenuItemPressedGradientEnd { get { return T.FieldHover; } }
        public override Color ImageMarginGradientBegin { get { return T.Field; } }
        public override Color ImageMarginGradientMiddle { get { return T.Field; } }
        public override Color ImageMarginGradientEnd { get { return T.Field; } }
        public override Color SeparatorDark { get { return T.Border; } }
        public override Color SeparatorLight { get { return T.Border; } }
    }

    class MenuOscuro : ToolStripProfessionalRenderer
    {
        public MenuOscuro() : base(new ColoresMenu()) { RoundedEdges = false; }
        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = T.Muted; base.OnRenderArrow(e); }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) { e.TextColor = T.Text; base.OnRenderItemText(e); }
    }

    // Barra apilada con la composicion del costo
    public class BarraCostos : Control
    {
        public decimal[] Valores = new decimal[0];
        public Color[] Colores = new Color[0];

        public BarraCostos()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = T.Card;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = T.Round(r, Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(T.Field)) g.FillPath(b, p);
                decimal tot = 0; foreach (decimal v in Valores) tot += v;
                if (tot <= 0) return;
                g.SetClip(p);
                float x = 0;
                for (int i = 0; i < Valores.Length; i++)
                {
                    float w = (float)(Valores[i] / tot) * r.Width;
                    if (w <= 0) continue;
                    using (SolidBrush b = new SolidBrush(Colores[i])) g.FillRectangle(b, x, 0, w + 1, Height);
                    x += w;
                    if (x < r.Width - 1) using (Pen sep = new Pen(T.Card, 2)) g.DrawLine(sep, x, 0, x, Height);
                }
                g.ResetClip();
            }
        }
    }

    // ===================================================== Ventana de ajustes
    public class AjustesForm : Form
    {
        Config cfg;
        Selector sImp, sMat;
        InputBox nWatts, nKwh, nFil, nImp, nVida, nFactor, nMano, nExtras, nGan, nSim;
        Label lDesgaste;

        static readonly string[,] Presets = {
            {"Bambu Lab","A1 mini","100"},{"Bambu Lab","A1","120"},{"Bambu Lab","X1 / P1S","110"},
            {"Bambu Lab","P2S","200"},{"Bambu Lab","A2L","150"},{"Bambu Lab","H2D","300"},
            {"Creality","Ender 3 / Pro","130"},{"Creality","Ender 3 V3 SE / KE","120"},{"Creality","Ender 3 V4","150"},
            {"Creality","Sparkx i7","130"},{"Creality","Hi","140"},{"Creality","K1","100"},{"Creality","K1C","200"},
            {"Creality","K1 Max","170"},{"Creality","K2 Plus","220"},
            {"Anycubic","Kobra 2 Pro","179"},{"Anycubic","Kobra 3 V2","120"},{"Anycubic","Kobra S1","130"},{"Anycubic","Kobra X","150"},
            {"Artillery","Sidewinder X2","80"},{"Artillery","Genius","150"},
            {"Elegoo","Neptune 4 Pro","140"},{"Elegoo","Neptune 4 Plus","183"},{"Elegoo","Neptune 4 Max","375"},{"Elegoo","Centauri Carbon","250"},
            {"Flashforge","AD5X","150"},{"Snapmaker","U1","125"},{"Prusa","MK4 / MK4S","110"}
        };

        public AjustesForm(Config c)
        {
            cfg = c;
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Ajustes";
            BackColor = T.Bg; ForeColor = T.Text; Font = T.F(10f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 612);

            Controls.Add(T.L("Ajustes fijos", T.FS(17f), T.Text, T.Bg, 22, 14));
            Controls.Add(T.L("Se guardan y se usan en cada cálculo. Solo los cambiás cuando cambia tu luz, filamento o impresora.", T.F(9.5f), T.Muted, T.Bg, 25, 50));

            // ---- tarjeta izquierda: impresora
            Card izq = NuevaCard(20, 84, 350, 456);
            int y = 20;
            Seccion(izq, "IMPRESORA", ref y);
            sImp = new Selector();
            sImp.Opcion("Personalizada", 0, null);
            Dictionary<string, ToolStripMenuItem> grupos = new Dictionary<string, ToolStripMenuItem>();
            for (int i = 0; i < Presets.GetLength(0); i++)
            {
                string marca = Presets[i, 0];
                if (!grupos.ContainsKey(marca)) grupos[marca] = sImp.Grupo(marca);
                sImp.Opcion(marca + " " + Presets[i, 1] + "   ·  " + Presets[i, 2] + " W", int.Parse(Presets[i, 2]), grupos[marca]);
            }
            Campo(izq, "Modelo (autocompleta el consumo)", sImp, 22, ref y, 306);
            nWatts = new InputBox("W", 12f); nWatts.Step = 10; nWatts.Max = 5000;
            Campo(izq, "Consumo", nWatts, 22, ref y, 306);
            nImp = new InputBox(c.Simbolo, 12f); nImp.Step = 10000;
            Campo(izq, "Costo de la impresora", nImp, 22, ref y, 306);
            nVida = new InputBox("h", 12f); nVida.Step = 100;
            nFactor = new InputBox("x", 12f); nFactor.Step = 0.05m; nFactor.Max = 10;
            int y2 = y;
            Campo(izq, "Vida útil", nVida, 22, ref y, 147);
            Campo(izq, "Factor reposición", nFactor, 181, ref y2, 147);
            lDesgaste = T.L("", T.FS(9.5f), T.CDesg, T.Card, 22, y - 6);
            izq.Controls.Add(lDesgaste);
            y += 26;
            Seccion(izq, "GENERAL", ref y);
            nGan = new InputBox("x", 12f); nGan.Step = 0.5m; nGan.Max = 100;
            nSim = new InputBox("", 12f);
            y2 = y;
            Campo(izq, "Ganancia al abrir", nGan, 22, ref y, 147);
            Campo(izq, "Símbolo moneda", nSim, 181, ref y2, 147);
            int altoIzq = y;

            // ---- tarjeta derecha: material, energia, fijos
            Card der = NuevaCard(390, 84, 350, 456);
            y = 20;
            Seccion(der, "MATERIAL Y ENERGÍA", ref y);
            sMat = new Selector();
            sMat.Opcion("PLA", "PLA", null);
            sMat.Opcion("PETG   ·  +15% luz / +30% desgaste", "PETG", null);
            sMat.Opcion("ABS    ·  +60% luz / +25% desgaste", "ABS", null);
            sMat.Opcion("TPU    ·  +5% luz / +35% desgaste", "TPU", null);
            Campo(der, "Material", sMat, 22, ref y, 306);
            nFil = new InputBox("/ kg", 12f); nFil.Step = 500;
            Campo(der, "Precio del filamento", nFil, 22, ref y, 306);
            nKwh = new InputBox("/ kWh", 12f); nKwh.Step = 1;
            Campo(der, "Costo de la luz", nKwh, 22, ref y, 306);
            y += 8;
            Seccion(der, "FIJOS POR TRABAJO", ref y);
            nMano = new InputBox(c.Simbolo, 12f); nMano.Step = 100;
            Campo(der, "Mano de obra", nMano, 22, ref y, 306);
            nExtras = new InputBox(c.Simbolo, 12f); nExtras.Step = 100;
            Campo(der, "Extras (embalaje, envío, etc.)", nExtras, 22, ref y, 306);
            int alto = Math.Max(altoIzq, y) + 6;
            izq.Height = alto; der.Height = alto;
            int yb = 84 + alto + 18;
            ClientSize = new Size(760, yb + 42 + 20);

            // ---- botones
            Boton bOk = new Boton("Guardar", Estilo.Primario); bOk.BackColor = T.Bg;
            bOk.SetBounds(600, yb, 140, 42);
            Boton bCancel = new Boton("Cancelar", Estilo.Fantasma); bCancel.BackColor = T.Bg;
            bCancel.SetBounds(470, yb, 120, 42);
            Controls.Add(bOk); Controls.Add(bCancel);
            ResumeLayout(false);

            // valores actuales
            sImp.Valor = 0; sImp.Text = c.Impresora;
            string mat = c.Material;
            sMat.Valor = mat; sMat.Text = mat == "PLA" ? "PLA" : mat + "   ·  +" + (Config.RecargoElectricidad(mat) * 100).ToString("0") + "% luz / +" + (Config.RecargoDesgaste(mat) * 100).ToString("0") + "% desgaste";
            nWatts.Value = c.Watts; nKwh.Value = c.CostoKwh; nFil.Value = c.PrecioFilamentoKg;
            nImp.Value = c.CostoImpresora; nVida.Value = c.VidaUtilHoras; nFactor.Value = c.FactorReposicion;
            nMano.Value = c.ManoObraFija; nExtras.Value = c.ExtrasFijos; nGan.Value = c.GananciaDefecto;
            nSim.Box.Text = c.Simbolo;

            sImp.Elegido += delegate { int w = (int)sImp.Valor; if (w > 0) nWatts.Value = w; };
            EventHandler upd = delegate { ActualizarDesgaste(); };
            nImp.Changed += upd; nVida.Changed += upd; nFactor.Changed += upd;
            nSim.Changed += delegate {
                string s = Sim(); nImp.Suffix = s; nMano.Suffix = s; nExtras.Suffix = s; ActualizarDesgaste();
            };
            ActualizarDesgaste();

            bCancel.Click += delegate { DialogResult = DialogResult.Cancel; };
            bOk.Click += delegate { Guardar(); };
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e) {
                if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel;
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Guardar(); }
            };
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); T.DarkTitle(Handle); }

        string Sim() { string s = nSim.Box.Text.Trim(); return s == "" ? "$" : s; }

        void Guardar()
        {
            cfg.Impresora = sImp.Text.Split(new string[] { "   ·" }, StringSplitOptions.None)[0].Trim();
            cfg.Material = (string)sMat.Valor;
            cfg.Watts = nWatts.Value; cfg.CostoKwh = nKwh.Value;
            cfg.PrecioFilamentoKg = nFil.Value; cfg.CostoImpresora = nImp.Value;
            cfg.VidaUtilHoras = Math.Max(1, nVida.Value); cfg.FactorReposicion = nFactor.Value;
            cfg.ManoObraFija = nMano.Value; cfg.ExtrasFijos = nExtras.Value;
            cfg.GananciaDefecto = nGan.Value;
            cfg.Simbolo = Sim();
            try { cfg.Guardar(); }
            catch (Exception ex) { MessageBox.Show(this, "No se pudo guardar: " + ex.Message); return; }
            DialogResult = DialogResult.OK;
        }

        void ActualizarDesgaste()
        {
            decimal vida = nVida.Value; if (vida <= 0) vida = 1;
            lDesgaste.Text = "Desgaste de máquina:  " + T.Dinero(nImp.Value * nFactor.Value / vida, Sim()) + " por hora";
        }

        Card NuevaCard(int x, int y, int w, int h)
        {
            Card c = new Card(); c.SetBounds(x, y, w, h); Controls.Add(c); return c;
        }

        static void Seccion(Card c, string t, ref int y)
        {
            c.Controls.Add(T.L(t, T.FB(8.5f), T.Dim, T.Card, 22, y));
            y += 28;
        }

        static void Campo(Card card, string texto, Control box, int x, ref int y, int w)
        {
            card.Controls.Add(T.L(texto, T.F(9.5f), T.Muted, T.Card, x - 1, y));
            box.SetBounds(x, y + 22, w, 42);
            card.Controls.Add(box);
            y += 76;
        }
    }

    // ================================================ Lectura de laminados
    public class Placa
    {
        public string Origen = "";
        public int Num;
        public decimal Gramos;
        public int Segundos;
        public Image Img;

        public string Resumen()
        {
            return Gramos.ToString("#,0.#", T.Cult) + " g  ·  " + Slicer.Duracion(Segundos);
        }
    }

    public static class Slicer
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static string Duracion(int seg)
        {
            int min = (int)Math.Round(seg / 60.0);
            int h = min / 60, m = min % 60;
            return h > 0 ? h + " h " + m + " min" : m + " min";
        }

        static string NombreSlicer(string carpeta)
        {
            string n = carpeta.ToLowerInvariant();
            if (n.Contains("creality")) return "Creality Print";
            if (n.Contains("orca")) return "Orca Slicer";
            if (n.Contains("bamb")) return "Bambu Studio";
            if (n.Contains("elegoo")) return "Elegoo Slicer";
            if (n.Contains("anycubic")) return "Anycubic Slicer";
            return carpeta;
        }

        // Lee peso y tiempo de los comentarios del G-code (Orca, Creality Print, Bambu, Prusa, Cura)
        public static bool ParseTexto(string txt, Placa p)
        {
            Match m = Regex.Match(txt, @";\s*total filament used \[g\]\s*[=:]\s*([\d.]+)");
            if (m.Success) p.Gramos = decimal.Parse(m.Groups[1].Value, Inv);
            else
            {
                m = Regex.Match(txt, @";\s*filament used \[g\]\s*[=:]\s*([\d., ]+)");
                if (m.Success)
                {
                    decimal s = 0, d;
                    foreach (string parte in m.Groups[1].Value.Split(','))
                        if (decimal.TryParse(parte.Trim(), NumberStyles.Number, Inv, out d)) s += d;
                    p.Gramos = s;
                }
            }

            m = Regex.Match(txt, @";\s*estimated printing time \(normal mode\)\s*[=:]\s*([^\r\n;]+)");
            if (!m.Success) m = Regex.Match(txt, @"total estimated time\s*[=:]\s*([^\r\n;]+)");
            if (m.Success) p.Segundos = ParseDuracion(m.Groups[1].Value);
            else
            {
                m = Regex.Match(txt, @";\s*TIME\s*:\s*(\d+)");
                if (m.Success) p.Segundos = int.Parse(m.Groups[1].Value);
            }
            return p.Gramos > 0 || p.Segundos > 0;
        }

        static int ParseDuracion(string s)
        {
            int total = 0;
            foreach (Match m in Regex.Matches(s, @"(\d+)\s*([dhms])"))
            {
                int v = int.Parse(m.Groups[1].Value);
                switch (m.Groups[2].Value)
                {
                    case "d": total += v * 86400; break;
                    case "h": total += v * 3600; break;
                    case "m": total += v * 60; break;
                    case "s": total += v; break;
                }
            }
            return total;
        }

        // Solo lee el principio y el final (los G-code pueden pesar 100 MB)
        static string CabezaYCola(string ruta)
        {
            using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                int n = 96 * 1024;
                byte[] a = new byte[Math.Min(n, fs.Length)];
                fs.Read(a, 0, a.Length);
                string txt = Encoding.UTF8.GetString(a);
                if (fs.Length > n)
                {
                    long desde = Math.Max(n, fs.Length - 256 * 1024);
                    fs.Seek(desde, SeekOrigin.Begin);
                    byte[] b = new byte[fs.Length - desde];
                    int leido = 0;
                    while (leido < b.Length) { int r = fs.Read(b, leido, b.Length - leido); if (r <= 0) break; leido += r; }
                    txt += "\n" + Encoding.UTF8.GetString(b, 0, leido);
                }
                return txt;
            }
        }

        static Image CargarImagen(string ruta)
        {
            try { if (File.Exists(ruta)) return Image.FromStream(new MemoryStream(File.ReadAllBytes(ruta))); }
            catch { }
            return null;
        }

        // Orca/Prusa guardan la miniatura dentro del G-code en base64 ("; thumbnail begin 300x300 12345")
        public static Image MiniaturaGcode(string ruta)
        {
            try
            {
                string txt;
                using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    byte[] a = new byte[Math.Min(2 * 1024 * 1024, fs.Length)];
                    int leido = 0;
                    while (leido < a.Length) { int r = fs.Read(a, leido, a.Length - leido); if (r <= 0) break; leido += r; }
                    txt = Encoding.ASCII.GetString(a, 0, leido);
                }
                Image mejor = null; int mejorTam = 0;
                foreach (Match m in Regex.Matches(txt,
                    @";\s*thumbnail(_PNG|_JPG)?\s+begin\s+(\d+)x(\d+)[^\n]*\n(.*?);\s*thumbnail(_PNG|_JPG)?\s+end",
                    RegexOptions.Singleline | RegexOptions.IgnoreCase))
                {
                    int tam = int.Parse(m.Groups[2].Value) * int.Parse(m.Groups[3].Value);
                    if (tam <= mejorTam) continue;
                    string b64 = Regex.Replace(m.Groups[4].Value, @"[;\s]", "");
                    try
                    {
                        Image img = Image.FromStream(new MemoryStream(Convert.FromBase64String(b64)));
                        mejor = img; mejorTam = tam;
                    }
                    catch { }
                }
                return mejor;
            }
            catch { return null; }
        }

        static int NumeroPlaca(string nombre, int porDefecto)
        {
            Match m = Regex.Match(nombre, @"\.(\d+)\.gcode$", RegexOptions.IgnoreCase);
            if (m.Success) return int.Parse(m.Groups[1].Value) + 1;    // Creality Print: .PID.0.gcode = placa 1
            m = Regex.Match(nombre, @"plate_(\d+)\.gcode$", RegexOptions.IgnoreCase);
            if (m.Success) return int.Parse(m.Groups[1].Value);
            return porDefecto;
        }

        // Busca el ultimo laminado en las carpetas temporales de los slicers
        public static List<Placa> BuscarReciente(out string origen, out DateTime cuando)
        {
            origen = ""; cuando = DateTime.MinValue;
            string mejorDir = null;
            string temp = Path.GetTempPath();
            string[] raices;
            try { raices = Directory.GetDirectories(temp, "*_model"); } catch { raices = new string[0]; }
            foreach (string raiz in raices)
            {
                try
                {
                    foreach (string f in Directory.EnumerateFiles(raiz, "*.gcode", SearchOption.AllDirectories))
                    {
                        DateTime t = File.GetLastWriteTime(f);
                        if (t > cuando) { cuando = t; mejorDir = Path.GetDirectoryName(f); origen = NombreSlicer(Path.GetFileName(raiz)); }
                    }
                }
                catch { }
            }
            List<Placa> placas = new List<Placa>();
            if (mejorDir == null) return placas;
            string[] archivos = Directory.GetFiles(mejorDir, "*.gcode");
            for (int i = 0; i < archivos.Length; i++)
            {
                Placa p = new Placa();
                p.Origen = origen;
                p.Num = NumeroPlaca(Path.GetFileName(archivos[i]), i + 1);
                try { if (!ParseTexto(CabezaYCola(archivos[i]), p)) continue; } catch { continue; }
                p.Img = CargarImagen(Path.Combine(mejorDir, "plate_" + p.Num + ".png"));
                if (p.Img == null) p.Img = MiniaturaGcode(archivos[i]);
                placas.Add(p);
            }
            placas.Sort(delegate(Placa a, Placa b) { return a.Num.CompareTo(b.Num); });
            return placas;
        }

        // Archivo elegido o arrastrado: .gcode o .gcode.3mf / .3mf
        public static List<Placa> LeerArchivo(string ruta)
        {
            List<Placa> placas = new List<Placa>();
            string nombre = Path.GetFileName(ruta);
            if (ruta.EndsWith(".3mf", StringComparison.OrdinalIgnoreCase))
            {
                using (System.IO.Compression.ZipArchive zip = System.IO.Compression.ZipFile.OpenRead(ruta))
                {
                    System.IO.Compression.ZipArchiveEntry info = zip.GetEntry("Metadata/slice_info.config");
                    if (info != null)
                    {
                        string xml;
                        using (StreamReader r = new StreamReader(info.Open())) xml = r.ReadToEnd();
                        foreach (Match bloque in Regex.Matches(xml, @"<plate>(.*?)</plate>", RegexOptions.Singleline))
                        {
                            string b = bloque.Groups[1].Value;
                            Placa p = new Placa(); p.Origen = nombre;
                            Match mi = Regex.Match(b, "key=\"index\"\\s+value=\"(\\d+)\"");
                            Match mp = Regex.Match(b, "key=\"prediction\"\\s+value=\"(\\d+)\"");
                            Match mw = Regex.Match(b, "key=\"weight\"\\s+value=\"([\\d.]+)\"");
                            p.Num = mi.Success ? int.Parse(mi.Groups[1].Value) : placas.Count + 1;
                            if (mp.Success) p.Segundos = int.Parse(mp.Groups[1].Value);
                            if (mw.Success) p.Gramos = decimal.Parse(mw.Groups[1].Value, Inv);
                            if (p.Gramos <= 0 && p.Segundos <= 0) continue;
                            p.Img = ImagenZip(zip, "Metadata/plate_" + p.Num + ".png");
                            placas.Add(p);
                        }
                    }
                    if (placas.Count == 0)
                    {
                        foreach (System.IO.Compression.ZipArchiveEntry e in zip.Entries)
                        {
                            if (!e.FullName.EndsWith(".gcode", StringComparison.OrdinalIgnoreCase)) continue;
                            StringBuilder sb = new StringBuilder();
                            using (StreamReader r = new StreamReader(e.Open()))
                            {
                                string linea;
                                while ((linea = r.ReadLine()) != null)
                                    if (linea.StartsWith(";") && (linea.Contains("filament used") || linea.Contains("estimated") || linea.Contains("TIME:")))
                                        sb.AppendLine(linea);
                            }
                            Placa p = new Placa(); p.Origen = nombre;
                            p.Num = NumeroPlaca(e.Name, placas.Count + 1);
                            if (!ParseTexto(sb.ToString(), p)) continue;
                            p.Img = ImagenZip(zip, "Metadata/plate_" + p.Num + ".png");
                            placas.Add(p);
                        }
                    }
                }
            }
            else
            {
                Placa p = new Placa(); p.Origen = nombre; p.Num = 1;
                if (ParseTexto(CabezaYCola(ruta), p)) { p.Img = MiniaturaGcode(ruta); placas.Add(p); }
            }
            placas.Sort(delegate(Placa a, Placa b) { return a.Num.CompareTo(b.Num); });
            return placas;
        }

        static Image ImagenZip(System.IO.Compression.ZipArchive zip, string nombre)
        {
            try
            {
                System.IO.Compression.ZipArchiveEntry e = zip.GetEntry(nombre);
                if (e == null) return null;
                MemoryStream ms = new MemoryStream();
                using (Stream s = e.Open()) s.CopyTo(ms);
                ms.Position = 0;
                return Image.FromStream(ms);
            }
            catch { return null; }
        }

        public static string Hace(DateTime t)
        {
            TimeSpan d = DateTime.Now - t;
            if (d.TotalMinutes < 1) return "recién";
            if (d.TotalMinutes < 60) return "hace " + (int)d.TotalMinutes + " min";
            if (d.TotalHours < 24) return "hace " + (int)d.TotalHours + " h";
            return t.ToString("dd/MM HH:mm");
        }
    }

    // Tarjeta de una placa en el selector
    public class TarjetaPlaca : Control
    {
        public Placa P;
        bool hover;

        public TarjetaPlaca(Placa p)
        {
            P = p;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = T.Bg; Cursor = Cursors.Hand;
            Size = new Size(190, 246); Margin = new Padding(6);
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            float s = g.DpiX / 96f;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = T.Round(r, 14 * s))
            {
                using (SolidBrush b = new SolidBrush(hover ? T.Field : T.Card)) g.FillPath(b, p);
                using (Pen pen = new Pen(hover ? T.Accent : T.Border, hover ? 2 : 1)) g.DrawPath(pen, p);
            }
            int pad = (int)(12 * s);
            Rectangle zona = new Rectangle(pad, pad, Width - pad * 2, Width - pad * 2);
            if (P.Img != null)
            {
                float k = Math.Min(zona.Width / (float)P.Img.Width, zona.Height / (float)P.Img.Height);
                float w = P.Img.Width * k, h = P.Img.Height * k;
                g.DrawImage(P.Img, zona.X + (zona.Width - w) / 2, zona.Y + (zona.Height - h) / 2, w, h);
            }
            else
            {
                TextRenderer.DrawText(g, "sin vista previa", T.F(9f), zona, T.Dim, Color.Transparent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            Color fondo = hover ? T.Field : T.Card;
            TextRenderer.DrawText(g, "Placa " + P.Num, T.FS(11.5f), new Point(pad, zona.Bottom + (int)(6 * s)), T.Text, fondo);
            TextRenderer.DrawText(g, P.Resumen(), T.F(9.5f), new Point(pad, zona.Bottom + (int)(30 * s)), hover ? T.Accent : T.Muted, fondo);
        }
    }

    // Ventana para elegir la placa
    public class PlacasForm : Form
    {
        public Placa Elegida;
        public bool PidioArchivo;

        public PlacasForm(List<Placa> placas, string subtitulo)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Traer del slicer";
            BackColor = T.Bg; ForeColor = T.Text; Font = T.F(10f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            int cols = Math.Min(4, Math.Max(2, placas.Count));
            int filas = Math.Min(2, (placas.Count + cols - 1) / cols);
            int anchoLista = Math.Max(cols * 202 + 24, 600);
            int altoLista = filas * 258 + 8;
            ClientSize = new Size(anchoLista + 24, 88 + altoLista + 76);

            Controls.Add(T.L("¿Qué placa querés calcular?", T.FS(16f), T.Text, T.Bg, 20, 14));
            Controls.Add(T.L(subtitulo, T.F(9.5f), T.Muted, T.Bg, 23, 50));

            FlowLayoutPanel lista = new FlowLayoutPanel();
            lista.SetBounds(12, 82, anchoLista, altoLista);
            lista.AutoScroll = true; lista.BackColor = T.Bg;
            foreach (Placa p in placas)
            {
                TarjetaPlaca t = new TarjetaPlaca(p);
                t.Click += delegate(object s, EventArgs e) { Elegida = ((TarjetaPlaca)s).P; DialogResult = DialogResult.OK; };
                lista.Controls.Add(t);
            }
            Controls.Add(lista);

            int yb = 82 + altoLista + 18;
            Boton bSumar = new Boton("Sumar todas (" + placas.Count + ")", Estilo.Fantasma); bSumar.BackColor = T.Bg;
            bSumar.SetBounds(20, yb, 170, 40);
            Boton bArchivo = new Boton("Abrir archivo…", Estilo.Fantasma); bArchivo.BackColor = T.Bg;
            bArchivo.SetBounds(200, yb, 140, 40);
            Boton bCancel = new Boton("Cancelar", Estilo.Fantasma); bCancel.BackColor = T.Bg;
            bCancel.SetBounds(ClientSize.Width - 20 - 120, yb, 120, 40);
            Controls.Add(bSumar); Controls.Add(bArchivo); Controls.Add(bCancel);
            ResumeLayout(false);

            bSumar.Click += delegate {
                Placa suma = new Placa(); suma.Origen = placas[0].Origen; suma.Num = 0;
                foreach (Placa p in placas) { suma.Gramos += p.Gramos; suma.Segundos += p.Segundos; }
                Elegida = suma; DialogResult = DialogResult.OK;
            };
            bArchivo.Click += delegate { PidioArchivo = true; DialogResult = DialogResult.Cancel; };
            bCancel.Click += delegate { DialogResult = DialogResult.Cancel; };
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); T.DarkTitle(Handle); }
    }

    // ====================================================== Ventana principal
    public class MainForm : Form
    {
        Config cfg;
        InputBox nGramos, nHoras, nMin, nGan;
        Boton[] pills;
        Boton chip;
        Label lTotal, lInfo1, lInfo2, lOrigen;
        TextoDegradado lVenta;
        Label[] lVal = new Label[5];
        BarraCostos barra;
        Card der;
        decimal total, venta, gan;
        bool sincronizando;

        static readonly string[] Nombres = { "Material", "Electricidad", "Desgaste máquina", "Mano de obra", "Extras" };
        static readonly Color[] Colores = { T.CMat, T.CLuz, T.CDesg, T.CMano, T.CExtra };
        const int FilaY0 = 222, FilaAlto = 31;

        public MainForm()
        {
            cfg = Config.Cargar();
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Calculadora 3D";
            BackColor = T.Bg; ForeColor = T.Text; Font = T.F(10f);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(820, 560);
            KeyPreview = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // ---- encabezado
            TextoDegradado logo = new TextoDegradado(); logo.EsLogo = true; logo.BackColor = T.Bg;
            logo.Text = "3D"; logo.Font = T.FB(14f); logo.SetBounds(22, 22, 50, 50);
            Controls.Add(logo);
            Controls.Add(T.L("Calculadora 3D", T.FS(19f), T.Text, T.Bg, 82, 14));
            Controls.Add(T.L("Costo y precio de venta de tus impresiones", T.F(10f), T.Muted, T.Bg, 85, 54));
            Boton bAj = new Boton("⚙   Ajustes", Estilo.Fantasma); bAj.BackColor = T.Bg;
            bAj.SetBounds(672, 24, 128, 42);
            Controls.Add(bAj);
            Boton bSlicer = new Boton("⇩   Traer del slicer", Estilo.Fantasma); bSlicer.BackColor = T.Bg;
            bSlicer.SetBounds(484, 24, 178, 42);
            Controls.Add(bSlicer);

            // ---- tarjeta izquierda: datos de la pieza
            Card izq = new Card(); izq.SetBounds(20, 92, 380, 448); Controls.Add(izq);
            izq.Controls.Add(T.L("DATOS DE LA PIEZA", T.FB(8.5f), T.Dim, T.Card, 24, 22));
            lOrigen = new Label(); lOrigen.AutoSize = false; lOrigen.TextAlign = ContentAlignment.TopRight;
            lOrigen.Font = T.FS(8.5f); lOrigen.ForeColor = T.Accent; lOrigen.BackColor = T.Card;
            lOrigen.SetBounds(156, 21, 200, 20); izq.Controls.Add(lOrigen);

            izq.Controls.Add(T.L("Peso del filamento", T.F(9.5f), T.Muted, T.Card, 23, 52));
            nGramos = new InputBox("gramos", 20f); nGramos.Step = 1; nGramos.Max = 100000;
            nGramos.SetBounds(24, 76, 332, 58); izq.Controls.Add(nGramos);

            izq.Controls.Add(T.L("Tiempo de impresión", T.F(9.5f), T.Muted, T.Card, 23, 150));
            nHoras = new InputBox("horas", 20f); nHoras.Max = 10000;
            nHoras.SetBounds(24, 174, 160, 58); izq.Controls.Add(nHoras);
            nMin = new InputBox("min", 20f); nMin.Step = 5; nMin.Max = 59;
            nMin.SetBounds(196, 174, 160, 58); izq.Controls.Add(nMin);

            izq.Controls.Add(T.L("Multiplicador de ganancia", T.F(9.5f), T.Muted, T.Card, 23, 248));
            pills = new Boton[4];
            for (int i = 0; i < 4; i++)
            {
                int m = i + 2;
                Boton b = new Boton("x" + m, Estilo.Segmento);
                b.Font = T.FS(12f);
                b.SetBounds(24 + i * 60, 272, 52, 50);
                b.Click += delegate { nGan.Value = m; nGan.Box.Focus(); };
                pills[i] = b; izq.Controls.Add(b);
            }
            nGan = new InputBox("x", 15f); nGan.Step = 0.5m; nGan.Max = 100;
            nGan.SetBounds(266, 272, 90, 50); izq.Controls.Add(nGan);

            // linea y configuracion activa
            Panel sep = new Panel(); sep.BackColor = T.Border; sep.SetBounds(24, 346, 332, 1); izq.Controls.Add(sep);
            izq.Controls.Add(T.L("CONFIGURACIÓN ACTIVA", T.FB(8.5f), T.Dim, T.Card, 24, 362));
            lInfo1 = T.L("", T.F(9.5f), T.Muted, T.Card, 23, 386);
            lInfo2 = T.L("", T.F(9.5f), T.Muted, T.Card, 23, 408);
            izq.Controls.Add(lInfo1); izq.Controls.Add(lInfo2);

            // ---- tarjeta derecha: resultado
            der = new Card(); der.SetBounds(420, 92, 380, 448); Controls.Add(der);
            der.Controls.Add(T.L("PRECIO DE VENTA", T.FB(8.5f), T.Dim, T.Card, 24, 22));
            lVenta = new TextoDegradado(); lVenta.Font = T.FB(30f);
            lVenta.SetBounds(18, 40, 345, 58);
            der.Controls.Add(lVenta);
            chip = new Boton("", Estilo.Chip); chip.Font = T.FS(9.5f);
            chip.SetBounds(24, 104, 200, 28); der.Controls.Add(chip);

            der.Controls.Add(T.L("Costo total", T.F(10.5f), T.Muted, T.Card, 23, 150));
            lTotal = new Label(); lTotal.AutoSize = false; lTotal.TextAlign = ContentAlignment.MiddleRight;
            lTotal.Font = T.FS(13f); lTotal.ForeColor = T.Text; lTotal.BackColor = T.Card;
            lTotal.SetBounds(136, 144, 222, 30); der.Controls.Add(lTotal);

            barra = new BarraCostos(); barra.Colores = Colores;
            barra.SetBounds(24, 186, 332, 10); der.Controls.Add(barra);

            for (int i = 0; i < 5; i++)
            {
                int yy = FilaY0 + i * FilaAlto;
                der.Controls.Add(T.L(Nombres[i], T.F(10f), T.Muted, T.Card, 40, yy));
                Label v = new Label(); v.AutoSize = false; v.TextAlign = ContentAlignment.TopRight;
                v.Font = T.F(10f); v.ForeColor = T.Text; v.BackColor = T.Card;
                v.SetBounds(176, yy, 182, 24); der.Controls.Add(v);
                lVal[i] = v;
            }
            der.Paint += PintarPuntos;

            Boton bCopiar = new Boton("Copiar presupuesto", Estilo.Primario);
            bCopiar.SetBounds(24, 382, 214, 44); der.Controls.Add(bCopiar);
            Boton bLimpiar = new Boton("Limpiar", Estilo.Fantasma);
            bLimpiar.SetBounds(248, 382, 108, 44); der.Controls.Add(bLimpiar);

            ResumeLayout(false);

            // ---- eventos
            InputBox[] orden = { nGramos, nHoras, nMin, nGan };
            for (int i = 0; i < orden.Length; i++)
            {
                InputBox actual = orden[i], sig = orden[(i + 1) % orden.Length];
                actual.Changed += delegate { Calcular(); };
                actual.Box.KeyDown += delegate(object s, KeyEventArgs e) {
                    if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; sig.Box.Focus(); }
                };
            }
            nGan.Value = cfg.GananciaDefecto;

            bAj.Click += delegate { AbrirAjustes(); };
            bCopiar.Click += delegate {
                Clipboard.SetText(Resumen());
                bCopiar.Text = "✓  Copiado";
                Timer tm = new Timer(); tm.Interval = 1400;
                tm.Tick += delegate { bCopiar.Text = "Copiar presupuesto"; tm.Dispose(); };
                tm.Start();
            };
            MethodInvoker limpiar = delegate { nGramos.Box.Text = ""; nHoras.Box.Text = ""; nMin.Box.Text = ""; lOrigen.Text = ""; nGramos.Box.Focus(); };
            bLimpiar.Click += delegate { limpiar(); };
            bSlicer.Click += delegate { TraerDelSlicer(); };

            // arrastrar un .gcode / .3mf sobre la ventana
            ActivarArrastre(this);

            KeyDown += delegate(object s, KeyEventArgs e) {
                if (e.KeyCode == Keys.F2) { AbrirAjustes(); e.Handled = true; }
                if (e.KeyCode == Keys.F5) { TraerDelSlicer(); e.Handled = true; }
                if (e.KeyCode == Keys.Escape) { limpiar(); }
                if (e.Control && e.KeyCode == Keys.C)
                {
                    TextBox tb = ActiveControl as TextBox;
                    if (tb == null) { InputBox ib = ActiveControl as InputBox; if (ib != null) tb = ib.Box; }
                    if (tb == null || tb.SelectionLength == 0) { Clipboard.SetText(Resumen()); e.Handled = true; }
                }
            };

            Shown += delegate {
                if (!File.Exists(Config.RutaArchivo()))
                {
                    MessageBox.Show(this, "Primera vez: cargá tus valores fijos (luz, impresora, filamento).", "Calculadora 3D");
                    AbrirAjustes();
                }
                nGramos.Box.Focus();
            };
            Calcular();
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); T.DarkTitle(Handle); }

        void PintarPuntos(object s, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float k = g.DpiX / 96f;
            for (int i = 0; i < 5; i++)
            {
                float cy = (FilaY0 + i * FilaAlto + 11) * k;
                using (SolidBrush b = new SolidBrush(Colores[i])) g.FillEllipse(b, 26 * k, cy - 4 * k, 8 * k, 8 * k);
            }
        }

        void ActivarArrastre(Control c)
        {
            c.AllowDrop = true;
            c.DragEnter += delegate(object s, DragEventArgs e) {
                if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
            };
            c.DragDrop += delegate(object s, DragEventArgs e) {
                string[] fs = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (fs != null && fs.Length > 0) BeginInvoke((MethodInvoker)delegate { CargarArchivo(fs[0]); });
            };
            foreach (Control h in c.Controls) ActivarArrastre(h);
        }

        public void TraerDelSlicer()
        {
            string origen; DateTime cuando;
            List<Placa> placas;
            Cursor = Cursors.WaitCursor;
            try { placas = Slicer.BuscarReciente(out origen, out cuando); }
            finally { Cursor = Cursors.Default; }
            if (placas.Count == 0)
            {
                if (MessageBox.Show(this,
                    "No encontré un laminado reciente.\n\nLaminá en Creality Print u Orca Slicer (dejalo abierto) y volvé a tocar el botón.\n\n¿Querés abrir un archivo .gcode o .3mf exportado?",
                    "Traer del slicer", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    AbrirArchivo();
                return;
            }
            string sub = origen + "  ·  laminado " + Slicer.Hace(cuando) + "  ·  " + placas.Count + (placas.Count == 1 ? " placa" : " placas");
            Elegir(placas, sub);
        }

        void Elegir(List<Placa> placas, string sub)
        {
            if (placas.Count == 1) { Importar(placas[0]); return; }
            using (PlacasForm f = new PlacasForm(placas, sub))
            {
                f.ShowDialog(this);
                if (f.Elegida != null) Importar(f.Elegida);
                else if (f.PidioArchivo) AbrirArchivo();
            }
        }

        void AbrirArchivo()
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Elegí el archivo laminado";
                d.Filter = "Archivos laminados (*.gcode, *.3mf)|*.gcode;*.3mf|Todos los archivos|*.*";
                if (d.ShowDialog(this) == DialogResult.OK) CargarArchivo(d.FileName);
            }
        }

        internal void CargarArchivo(string ruta)
        {
            List<Placa> placas;
            try { placas = Slicer.LeerArchivo(ruta); }
            catch (Exception ex) { MessageBox.Show(this, "No pude leer el archivo:\n" + ex.Message, "Calculadora 3D"); return; }
            if (placas.Count == 0)
            {
                MessageBox.Show(this, "El archivo no tiene datos de peso ni tiempo.\nTiene que ser un archivo ya laminado (.gcode o .gcode.3mf).", "Calculadora 3D");
                return;
            }
            Elegir(placas, Path.GetFileName(ruta) + "  ·  " + placas.Count + " placas");
        }

        void Importar(Placa p)
        {
            nGramos.Value = Math.Round(p.Gramos, 1, MidpointRounding.AwayFromZero);
            int min = (int)Math.Round(p.Segundos / 60.0);
            nHoras.Value = min / 60;
            nMin.Value = min % 60;
            lOrigen.Text = p.Origen + (p.Num > 0 ? " · Placa " + p.Num : " · todas");
            nGan.Box.Focus();
        }

        void AbrirAjustes()
        {
            using (AjustesForm f = new AjustesForm(cfg)) f.ShowDialog(this);
            Calcular();
            nGramos.Box.Focus();
        }

        void Calcular()
        {
            if (lVenta == null || nGan == null) return;
            decimal g = nGramos.Value;
            decimal horas = nHoras.Value + nMin.Value / 60m;
            gan = nGan.Value;

            decimal mat = g / 1000m * cfg.PrecioFilamentoKg;
            decimal luz = cfg.Watts / 1000m * horas * cfg.CostoKwh * (1 + Config.RecargoElectricidad(cfg.Material));
            decimal desg = cfg.DesgastePorHora * horas * (1 + Config.RecargoDesgaste(cfg.Material));
            bool vacio = g == 0 && horas == 0;
            decimal mano = vacio ? 0 : cfg.ManoObraFija;
            decimal extras = vacio ? 0 : cfg.ExtrasFijos;
            decimal[] vals = { mat, luz, desg, mano, extras };
            total = mat + luz + desg + mano + extras;
            venta = total * gan;

            string s = cfg.Simbolo;
            for (int i = 0; i < 5; i++) lVal[i].Text = T.Dinero(vals[i], s);
            lTotal.Text = T.Dinero(total, s);
            lVenta.Text = T.Dinero(venta, s);
            barra.Valores = vals; barra.Invalidate();

            chip.Text = "+ " + T.Dinero(venta - total, s) + " de ganancia";
            using (Graphics gr = chip.CreateGraphics())
                chip.Width = TextRenderer.MeasureText(gr, chip.Text, chip.Font).Width + (int)(28 * gr.DpiX / 96f);

            if (!sincronizando)
            {
                sincronizando = true;
                for (int i = 0; i < 4; i++) pills[i].Selected = gan == i + 2;
                sincronizando = false;
            }

            lInfo1.Text = cfg.Impresora + "  ·  " + cfg.Watts.ToString("N0", T.Cult) + " W  ·  " + cfg.Material;
            lInfo2.Text = "Filamento " + T.Dinero(cfg.PrecioFilamentoKg, s) + "/kg  ·  Luz " + T.Dinero(cfg.CostoKwh, s) + "/kWh";
        }

        string Resumen()
        {
            string s = cfg.Simbolo;
            return "Pieza: " + T.Fmt(nGramos.Value) + " g · " + T.Fmt(nHoras.Value) + " h " + T.Fmt(nMin.Value) + " min\r\n" +
                   "Costo total: " + T.Dinero(total, s) + "\r\n" +
                   "Ganancia x" + T.Fmt(gan) + "\r\n" +
                   "Precio de venta: " + T.Dinero(venta, s);
        }

        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }
            System.Threading.Thread.CurrentThread.CurrentCulture = T.Cult;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            MainForm f = new MainForm();
            // "Abrir con..." un .gcode / .3mf: lo carga al iniciar
            if (args.Length > 0 && File.Exists(args[0]))
            {
                string ruta = args[0];
                f.Shown += delegate { f.BeginInvoke((MethodInvoker)delegate { f.CargarArchivo(ruta); }); };
            }
            Application.Run(f);
        }
    }
}
