namespace U2Graficacion2D;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        AgregarTab("2.1.1 Traslación",    new TabTraslacion());
        AgregarTab("2.1.2 Escalamiento",  new TabEscalamiento());
        AgregarTab("2.1.3 Rotación",      new TabRotacion());
        AgregarTab("2.1.4 Sesgado",       new TabSesgado());
        AgregarTab("2.2 Matrices",        new TabMatrices());
        AgregarTab("2.3.1 Bézier",        new TabBezier());
        AgregarTab("2.3.2 B-Spline",      new TabBSpline());
        AgregarTab("2.4 Fractales",       new TabFractales());
        AgregarTab("2.5 Fuentes",         new TabFuentes());
        AgregarTab("Escalamiento 3d Mario", new TabEscalamiento3DMario());
        AgregarTab("Interpolado Mario", new TabInterpolacionMario());
    }

    private void AgregarTab(string titulo, Control contenido)
    {
        var page = new TabPage(titulo);
        contenido.Dock = DockStyle.Fill;
        page.Controls.Add(contenido);
        tabControl.TabPages.Add(page);
    }
}
