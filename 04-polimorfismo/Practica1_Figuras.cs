class Figura
{
    public virtual string Nombre() => "Figura genérica";
    public virtual double Area() => 0;
}

class RectanguloFigura(double ancho, double alto) : Figura
{
    public override string Nombre() => "Rectángulo";
    public override double Area() => ancho * alto;
}

class Triangulo(double b, double h) : Figura
{
    public override string Nombre() => "Triángulo";
    public override double Area() => b * h / 2;
}