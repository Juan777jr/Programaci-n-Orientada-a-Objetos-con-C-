Console.WriteLine("=== MODULO 0 ===");
var gatoM0 = new Mascota("Misu", 3);
gatoM0.Presentarse();
Console.WriteLine(new Saludo().Decir("Ana"));

Console.WriteLine("\n=== MODULO 1 ===");
var l1M1 = new Libro("Cien años de soledad", "García Márquez");
var l2M1 = new Libro("El coronel no tiene quien le escriba");
l1M1.Prestar();
Console.WriteLine(l1M1.Descripcion());
Console.WriteLine(l2M1.Descripcion());

var rM1 = new Rectangulo(3, 4);
Console.WriteLine(rM1.Area());
Console.WriteLine(rM1.Perimetro());

var aM1 = new Punto(1, 2);
var bM1 = aM1;
var cM1 = aM1.Clonar();
aM1.X = 99;
Console.WriteLine($"{bM1.X} {cM1.X}");

Console.WriteLine("\n=== MODULO 2 ===");
var cuentaM2 = new CuentaBancaria { Titular = "  Laura Gómez  " };
cuentaM2.Depositar(500_000m);
bool okM2 = cuentaM2.Retirar(700_000m);
Console.WriteLine($"{cuentaM2.Titular}|{cuentaM2.Saldo}|{okM2}");
cuentaM2.Retirar(200_000m);
Console.WriteLine(cuentaM2.Saldo);

var tM2 = new Temperatura { Celsius = 100 };
Console.WriteLine(tM2.Fahrenheit);

var uM2 = new Usuario { Email = "a@b.co" };
Console.WriteLine($"{uM2.Email} {uM2.Rol}");

Console.WriteLine("\n=== MODULO 3 ===");
Console.WriteLine(new Auto("ABC123", 4).Detalle());
Console.WriteLine(new Moto("XYZ987").Detalle());

var gM3 = new Gerente("Ana", 5_000_000m, 800_000m);
Console.WriteLine($"{gM3.Nombre}: {gM3.Total()}");

var pM3 = new Perro("Rex", "Labrador");
Console.WriteLine($"{pM3.Nombre} ({pM3.Raza})");