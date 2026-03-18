using System;
using System.Security.Cryptography.X509Certificates;


List<PRODUCTOS> producto = new List<PRODUCTOS>();
Console.WriteLine("CUANTOS PRODUCTOS  DESEA INGRESAR");
int n = int.Parse(Console.ReadLine());
for (int i = 0; i < n; i++)
{
    PRODUCTOS p = new PRODUCTOS();
    Console.WriteLine($"\nPRODUCTO NO.{1 + i}");
    Console.WriteLine("NOMBRE DEL PRODUCTO:_"); p.nombre = Console.ReadLine();
    Console.WriteLine("PRECIO:_"); p.precio = double.Parse(Console.ReadLine());
    Console.WriteLine("CANTIDAD:_");p.cantidad = int.Parse(Console.ReadLine());
    
    producto.Add(p);
}

double totalinventario = 0;
PRODUCTOS mayor =producto[0];
Console.WriteLine("\n---LISTADO DE PRODUCTOS---");
foreach (PRODUCTOS P in producto)
{
    P.mostrarinformacion();
    totalinventario += P.valortotal();
    if (P.valortotal() > mayor.valortotal()) { mayor = P; }
}
Console.WriteLine();
Console.WriteLine("-----PRODUCTO CON MAYOR PRECIO UNITARIO:------");
mayor.mostrarinformacion();
class PRODUCTOS
{
    public string nombre;
    public double precio;
    public int cantidad;
    public double valortotal()
    {
        return precio*cantidad;
    }
    public string evaluarstock()
    {

        if (cantidad == 0)
        {
            return "SIN EXISTENCIA ";
        }
        else if (cantidad <= 5)
        {
            return "STOCK BAJO";
        }
        else return "STOCK SUFICIENTE";    }
    public void mostrarinformacion()
    {
        Console.WriteLine($"PRODUCTO: {nombre}|PRECIO: Q{precio:F2}|CANTIDAD: {cantidad}| TOTAL:Q{valortotal():F2}|ESTADO:{evaluarstock()}");
    }
}