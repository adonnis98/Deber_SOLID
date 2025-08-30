using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Deber_SOLID.Clases
{
    public abstract class Pedido
    {

        public string producto { get; set; }
        public string cantidad_producto { get; set; }


        public Pedido(string cantidad_producto, string producto)
        {
            this.cantidad_producto = cantidad_producto;
            this.producto = producto;
        }
        public abstract decimal CalcularTotal();
        public abstract void imprimirpedido();
    }
}
