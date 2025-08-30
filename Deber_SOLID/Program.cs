using Deber_SOLID.Clases;

Clientes cliente1 = new Clientes ("Juan Perez", "Marta de Roldos", "0985873636", "Productos de limpieza", "30 Unidades");
cliente1.imprimirpedido();
Clientes cliente2 = new Clientes("Maria Gomez", "Av. Amazonas", "0998765432", "Artículos de oficina", "15 Unidades");
cliente2.imprimirpedido();
Console.WriteLine();

Factura factura1 = new Factura("F001", cliente1.CalcularTotal());
factura1.Imprimir();
factura1.AgregarPedido();
factura1.PedidoDescuento();
factura1.MostrarHistorial();
factura1.Enivarpdf();
Console.ReadLine();