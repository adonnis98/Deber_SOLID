using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Deber_SOLID.Clases
{
    public  class Clientes : Pedido
    {
        public string nombre { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public Clientes(string nombre, string direccion, string telefono, string producto, string cantidad_producto) : base (cantidad_producto, producto)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
        }
        public override decimal CalcularTotal()
        {
 
            return 0; 
        }

        public override void imprimirpedido()
        {
            Console.WriteLine($"Cliente: {nombre}, Dirección: {direccion}, Teléfono: {telefono}, Producto: {producto}, Cantidad: {cantidad_producto}");
        }
    }
}

