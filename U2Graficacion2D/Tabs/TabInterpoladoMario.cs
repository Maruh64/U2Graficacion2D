using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace U2Graficacion2D;

public class TabInterpolacionMario : UserControl
{
    private readonly Panel _canvas;
    private readonly TrackBar _tbMezcla;
    private readonly Label _lblInfo;
    
    // Variables de control interactivo
    private Color _colorA = Color.DeepSkyBlue;
    private Color _colorB = Color.HotPink;
    private bool _es3D = false;
    private float _factorMezcla = 0.5f;

    public TabInterpolacionMario()
    {
        // Configurar Lienzo
        _canvas = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
        _canvas.Paint += OnPaint;

        // Panel de Controles inferior
        var panelControles = new Panel { Dock = DockStyle.Bottom, Height = 130, BackColor = Color.WhiteSmoke };
        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) };

        // Botones de Selección de Color
        var btnColorA = new Button { Text = "Color Inicial", BackColor = _colorA, AutoSize = true };
        var btnColorB = new Button { Text = "Color Final", BackColor = _colorB, AutoSize = true };
        
        btnColorA.Click += (_, _) => { using var cd = new ColorDialog(); if(cd.ShowDialog() == DialogResult.OK) { _colorA = cd.Color; btnColorA.BackColor = cd.Color; _canvas.Invalidate(); } };
        btnColorB.Click += (_, _) => { using var cd = new ColorDialog(); if(cd.ShowDialog() == DialogResult.OK) { _colorB = cd.Color; btnColorB.BackColor = cd.Color; _canvas.Invalidate(); } };

        // Botón para Cambiar entre 2D y 3D (Puntos Extra)
        var btnDimension = new Button { Text = "Cambiar a 3D", AutoSize = true };
        btnDimension.Click += (_, _) => {
            _es3D = !_es3D;
            btnDimension.Text = _es3D ? "Cambiar a 2D" : "Cambiar a 3D";
            _canvas.Invalidate();
        };

        // TrackBar para controlar la razón/nivel de la interpolación lineal
        _tbMezcla = new TrackBar { Minimum = 0, Maximum = 100, Value = 50, Width = 150 };
        _tbMezcla.ValueChanged += (_, _) => { _factorMezcla = _tbMezcla.Value / 100f; _canvas.Invalidate(); };

        _lblInfo = new Label { Text = "Nivel de Mezcla: 50%", AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

        // Agregar elementos al panel
        layout.Controls.Add(btnColorA);
        layout.Controls.Add(btnColorB);
        layout.Controls.Add(btnDimension);
        layout.Controls.Add(new Label { Text = "  Interpolación (0-1):", AutoSize = true });
        layout.Controls.Add(_tbMezcla);
        layout.Controls.Add(_lblInfo);
        panelControles.Controls.Add(layout);

        Controls.Add(_canvas);
        Controls.Add(panelControles);
    }

    private void OnPaint(object? s, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = _canvas.Width / 2f, cy = _canvas.Height / 2f;

        _lblInfo.Text = $"Nivel de Mezcla: {(_factorMezcla * 100):F0}%";

        if (!_es3D)
        {
            // --- MODO 2D: Cuadrado con Interpolación de Color ---
            var rect = new RectangleF(cx - 75, cy - 75, 150, 150);
            
            // Usamos un LinearGradientBrush para interpolar los colores elegidos en el plano 2D
            using var br = new LinearGradientBrush(rect, _colorA, _colorB, _factorMezcla * 360f);
            g.FillRectangle(br, rect);
            g.DrawRectangle(Pens.White, rect.X, rect.Y, rect.Width, rect.Height);
        }
        else
        {
            // --- MODO 3D: Cubo con aristas interpoladas ---
            // Vértices 3D del cubo
            var v3D = new[] {
                new {X=-50f,Y=-50f,Z=-50f}, new {X=50f,Y=-50f,Z=-50f}, new {X=50f,Y=50f,Z=-50f}, new {X=-50f,Y=50f,Z=-50f},
                new {X=-50f,Y=-50f,Z=50f},  new {X=50f,Y=-50f,Z=50f},  new {X=50f,Y=50f,Z=50f},  new {X=-50f,Y=50f,Z=50f}
            };

            int[,] aristas = {
                {0,1}, {1,2}, {2,3}, {3,0}, {4,5}, {5,6}, {6,7}, {7,4}, {0,4}, {1,5}, {2,6}, {3,7}
            };

            // Proyectar puntos a 2D
            var pts2D = new PointF[v3D.Length];
            double angulo = Math.PI / 4.0;
            float fZ = 0.5f;

            for (int i = 0; i < v3D.Length; i++)
            {
                float sx = cx + v3D[i].X + (v3D[i].Z * (float)Math.Cos(angulo) * fZ);
                float sy = cy - (v3D[i].Y + (v3D[i].Z * (float)Math.Sin(angulo) * fZ));
                pts2D[i] = new PointF(sx, sy);
            }

            // Dibujar aristas interpolando el color basado en el TrackBar
            Color colorInterpolado = InterpolarColor(_colorA, _colorB, _factorMezcla);
            using var penCubo = new Pen(colorInterpolado, 3);

            for (int i = 0; i < aristas.GetLength(0); i++)
            {
                g.DrawLine(penCubo, pts2D[aristas[i,0]], pts2D[aristas[i,1]]);
            }
        }
    }

    // ALGORITMO MATEMÁTICO: Interpolación Lineal (LERP) para componentes RGB
    private static Color InterpolarColor(Color c1, Color c2, float t)
    {
        // Fórmula: Valor = Inicial + t * (Final - Inicial)
        int r = (int)(c1.R + t * (c2.R - c1.R));
        int g = (int)(c1.G + t * (c2.G - c1.G));
        int b = (int)(c1.B + t * (c2.B - c1.B));
        return Color.FromArgb(255, Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255));
    }
}