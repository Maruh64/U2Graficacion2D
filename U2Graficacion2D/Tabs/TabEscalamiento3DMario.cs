using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace U2Graficacion2D;

public struct Point3D
{
    public float X, Y, Z;
    public Point3D(float x, float y, float z) { X = x; Y = y; Z = z; }
}

public class TabEscalamiento3DMario : UserControl
{
    private readonly Point3D[] _cubeVertices = {
        new(-40, -40, -40),
        new( 40, -40, -40),
        new( 40,  40, -40),
        new(-40,  40, -40),
        new(-40, -40,  40),
        new( 40, -40,  40),
        new( 40,  40,  40),
        new(-40,  40,  40)
    };

    private readonly int[,] _cubeEdges = {
        {0,1}, {1,2}, {2,3}, {3,0},
        {4,5}, {5,6}, {6,7}, {7,4},
        {0,4}, {1,5}, {2,6}, {3,7}
    };

    private float _sx = 1f, _sy = 1f, _sz = 1f;
    private readonly TrackBar _tbSx, _tbSy, _tbSz;
    private readonly Label _lblInfo;
    private readonly Panel _canvas;

    public TabEscalamiento3DMario()
    {
        _canvas = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 20, 20) };
        _canvas.Paint += OnPaint;

        var panel = new Panel { Dock = DockStyle.Bottom, Height = 120, BackColor = Color.WhiteSmoke };

        _tbSx = CrearTrack(1, 40, 10);
        _tbSy = CrearTrack(1, 40, 10);
        _tbSz = CrearTrack(1, 40, 10);

        _tbSx.ValueChanged += (_, _) => { _sx = _tbSx.Value / 10f; Actualizar(); };
        _tbSy.ValueChanged += (_, _) => { _sy = _tbSy.Value / 10f; Actualizar(); };
        _tbSz.ValueChanged += (_, _) => { _sz = _tbSz.Value / 10f; Actualizar(); };

        _lblInfo = new Label { AutoSize = true, Font = new Font("Consolas", 9), ForeColor = Color.Black };

        var ly = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        ly.Controls.Add(Etiqueta("Escala X:")); ly.Controls.Add(_tbSx);
        ly.Controls.Add(Etiqueta("Escala Y:")); ly.Controls.Add(_tbSy);
        ly.Controls.Add(Etiqueta("Escala Z:")); ly.Controls.Add(_tbSz);
        ly.Controls.Add(_lblInfo);
        panel.Controls.Add(ly);

        Controls.Add(_canvas);
        Controls.Add(panel);
        Actualizar();
    }

    private void Actualizar()
    {
        _lblInfo.Text = $"Factores -> Sx: {_sx:F1}  Sy: {_sy:F1}  Sz: {_sz:F1}";
        _canvas.Invalidate();
    }

    private void OnPaint(object? s, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float cx = _canvas.Width / 2f;
        float cy = _canvas.Height / 2f;

        g.DrawLine(Pens.DarkRed, cx - 100, cy, cx + 100, cy);
        g.DrawLine(Pens.DarkGreen, cx, cy - 100, cx, cy + 100);

        DibujarCubo(g, _cubeVertices, 1f, 1f, 1f, cx, cy, DashStyle.Dash, Color.Gray);

        DibujarCubo(g, _cubeVertices, _sx, _sy, _sz, cx, cy, DashStyle.Solid, Color.Cyan);
    }

    private void DibujarCubo(Graphics g, Point3D[] vertices, float sx, float sy, float sz, float cx, float cy, DashStyle estilo, Color color)
    {
        using var pen = new Pen(color, 2) { DashStyle = estilo };
        PointF[] puntos2D = new PointF[vertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            float xEscalado = vertices[i].X * sx;
            float yEscalado = vertices[i].Y * sy;
            float zEscalado = vertices[i].Z * sz;

            puntos2D[i] = ProyectarOblicuo(xEscalado, yEscalado, zEscalado, cx, cy);
        }

        for (int i = 0; i < _cubeEdges.GetLength(0); i++)
        {
            int p1 = _cubeEdges[i, 0];
            int p2 = _cubeEdges[i, 1];
            g.DrawLine(pen, puntos2D[p1], puntos2D[p2]);
        }
    }

    private PointF ProyectarOblicuo(float x, float y, float z, float cx, float cy)
    {
        double alfa = Math.PI / 4.0;
        float factorZ = 0.5f;

        float screenX = cx + x + (z * (float)Math.Cos(alfa) * factorZ);
        float screenY = cy - (y + (z * (float)Math.Sin(alfa) * factorZ));
        return new PointF(screenX, screenY);
    }

    private static TrackBar CrearTrack(int min, int max, int val)
        => new() { Minimum = min, Maximum = max, Value = val, Width = 120, TickFrequency = 5 };

    private static Label Etiqueta(string t)
        => new() { Text = t, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
}