using System;

List<Libro> libros = new List<Libro>();
Console.WriteLine("CUANTOS LIBROS DESEA INGRESAR");
int n = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    Libro L = new Libro();
    Console.WriteLine($"\nLIBRO NO.{1 + i}");
    Console.WriteLine("TITULO DEL LIBRO:"); L.Titulo = Console.ReadLine();
    Console.WriteLine("AUTOR:"); L.Autor = Console.ReadLine();
    Console.WriteLine("CATEGORIA:"); L.categoria = Console.ReadLine();
    Console.WriteLine("NUMERO DE PAGINAS:"); L.numeroPaginas = int.Parse(Console.ReadLine());
    libros.Add(L);
}
int totalPaginas = 0;
Libro mayor = libros[0];
Console.WriteLine("---INFORMACION DEL LIBRO---");
foreach (var l in libros)
{ 
   
    l.MostrarInformacion();
    if (l.numeroPaginas > mayor.numeroPaginas) { mayor = l; }
}
Console.WriteLine();
Console.WriteLine("-----LIBRO CON MAYOR NUMERO DE PAGINAS:------");
mayor.MostrarInformacion();

class Libro
{
    public string Titulo;
    public string Autor;
    public string categoria;   
    public int numeroPaginas;

    public string clasificacion()
    {
        if (numeroPaginas < 100)
        {
            return "LIBRO CORTO";
        }
        else if (numeroPaginas <= 300)
        {
            return "LIBRO MEDIO";
        }
        else return "LIBRO LARGO";
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"TITULO: {Titulo}|AUTOR: {Autor}|CATEGORIA: {categoria}|PAGINAS: {numeroPaginas}|CLASIFICACION: {clasificacion()}");
    }
}
