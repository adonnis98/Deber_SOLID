using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Deber_SOLID.Clases
{
    public  class Promocion : Pedido
    {
        public string CodigoPromocion { get; set; }
        public decimal Descuento { get; set; }
        public Promocion(string codigoPromocion, decimal descuento, string producto, string cantidad_producto) : base(producto, cantidad_producto)
        {
            CodigoPromocion = codigoPromocion;
            Descuento = descuento;
        }
        public override decimal CalcularTotal()
        {
            return 0;
        }
        public override void imprimirpedido()
        {
            Console.WriteLine($"Código de Promoción: {CodigoPromocion}, Descuento: {Descuento}%, Producto: {producto}, Cantidad: {cantidad_producto}");
        }


    }
}
