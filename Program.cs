using Productos;
using System.Text.Json;


string contenido = File.ReadAllText("productos1.json");

List<Producto> ListaProductos = JsonSerializer.Deserialize<List<Producto>>(contenido);

List<ReporteProducto> Reporte = new List<ReporteProducto>();

if(ListaProductos != null)
{
    foreach(var produ in ListaProductos)
    {
        Console.WriteLine($"ID: {produ.Id}");
        Console.WriteLine($"Nombre: {produ.Nombre}");
        Console.WriteLine($"Precio: {produ.Precio}");
        Console.WriteLine($"Stock: {produ.Stock}");
        Console.WriteLine($"Categoria: {produ.Categoria}");
        Console.WriteLine("-------------------------------------------");
        
        double valorTotal = produ.Precio * produ.Stock;

        bool necesitaRepo;

        if(produ.Stock < 3)
        {
            necesitaRepo = true;
        }else
        {
            necesitaRepo = false;
        }

        ReporteProducto  item = new ReporteProducto//debo crear el nuevo objeto ya que aqui modifico datos para meter en otra lista nueva
        {
            Nombre = produ.Nombre,
            ValorTotalStock = valorTotal,
            NecesitaRepo = necesitaRepo,
        };
        Reporte.Add(item);//agrego el nuevo objeto modificado a la nueva lista
    }
}else
    {
    Console.WriteLine("ERROR NO SE CARGO LA LISTA");
    }




Console.WriteLine();
Console.WriteLine("========== Reporte en Formato Json ===========");
Console.WriteLine();

string json = JsonSerializer.Serialize(Reporte,new JsonSerializerOptions{WriteIndented = true});

File.WriteAllText("Reporte.json", json);

Console.WriteLine("Archivo generado correctamente.");