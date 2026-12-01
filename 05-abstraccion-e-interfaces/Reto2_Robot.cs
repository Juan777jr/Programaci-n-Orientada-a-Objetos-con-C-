interface IMovible { void Mover(); }
interface IHablante { void Hablar(); }

class Robot : IMovible, IHablante
{
    public void Mover() => Console.WriteLine("Avanzo");
    public void Hablar() => Console.WriteLine("Hola, soy Robot");
}