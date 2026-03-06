// See https://aka.ms/new-console-template for more information
Dictionary<int, (string nombreproducto, double precioproducto, string productoprov, string marca, string tipodeproducto)> producto = new Dictionary<int, (string, double, string, string, string)>();
int opcion;
do
{
    Console.Clear();
    Console.WriteLine("1) Agregar");
    Console.WriteLine("2 Modificar");
    Console.WriteLine("3 Eliminar");
    Console.WriteLine("4 Mostrar");
    Console.WriteLine("0 Salir");
    Console.Write("Opcion: ");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            producto.ContainsKey(id);
            if (producto.ContainsKey(id) == false)
            {
                Console.Write("Nombre del producto: ");
                string nombre = Console.ReadLine();
                Console.Write("precio del producto: ");
                double precio = double.Parse(Console.ReadLine());
                Console.Write("Pais proveniente del producto: ");
                string proveniente = Console.ReadLine();
                Console.Write("Marca del producto: ");
                string marca = Console.ReadLine();
                Console.Write("tipo de producto del producto: ");
                string tipodeproducto = Console.ReadLine();
                producto.Add(id, (nombre, precio, proveniente, marca, tipodeproducto));
            }
            else { Console.Write("el  Id ya existe "); }
            break;
        case 2:
            Console.Write("ID: ");
            int id2 = int.Parse(Console.ReadLine());
            producto.ContainsKey(id2);
            if (producto.ContainsKey(id2) == true)
            {
                Console.Write("Nuevo nombre del producto: ");
                string nombre = Console.ReadLine();
                Console.Write("Nuevo precio del producto: ");
                double precio = double.Parse(Console.ReadLine());
                Console.Write("Nuevo pais proveniente del producto: ");
                string proveniente = Console.ReadLine();
                Console.Write("Nueva Marca del producto: ");
                string marca = Console.ReadLine();
                Console.Write("Nuevotipo de producto del producto: ");
                string tipodeproducto = Console.ReadLine();
                producto.Add(id2, (nombre, precio, proveniente, marca, tipodeproducto));
            }
            else { Console.Write("el Id no existe "); }
            break;
        case 3:
            Console.Write("ID a eliminar: ");
            id = int.Parse(Console.ReadLine());
            producto.Remove(id);
            break;
        case 4:
            foreach (var item in producto)
            {
                Console.WriteLine("Id del producto: " + item.Key);
                Console.WriteLine("Nombre del producto: " + item.Value.nombreproducto);
                Console.WriteLine("Precio del prodcuto: " + item.Value.precioproducto);
                Console.WriteLine("Pais de origen del producto: " + item.Value.productoprov);
                Console.WriteLine("Marca del producto: " + item.Value.marca);
                Console.WriteLine("Marca del producto: " + item.Value.tipodeproducto);
                Console.WriteLine();
                Console.ReadKey();
            }
            break;
        default:
            Console.WriteLine("opcion no valida ");
            break;
    }
} while (opcion != 0);