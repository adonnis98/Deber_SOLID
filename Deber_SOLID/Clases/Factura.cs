using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Deber_SOLID.Interfaces;

namespace Deber_SOLID.Clases
{
    public  class Factura : IHistorialPedido
    {
        public string numerofactura { get; set; }
        public decimal total { get; set; }
        public Factura(string numerofactra, decimal total)
        {
            this.numerofactura = numerofactra;
            this.total = total;
        }

        public void AgregarPedido()
        {
            Console.WriteLine($"Pedido agregado a la factura {numerofactura} con exito.");
        }
        public void PedidoDescuento()
        {
            Console.WriteLine($"Se aplico un descuento en la factura {numerofactura}.");
        }
        public void MostrarHistorial()
        {
            Console.WriteLine($"Mostrando historial de la factura {numerofactura}.");
        }
        public void Imprimir()
        {
            Console.WriteLine($"Factura Número: {numerofactura}, Total: {total}");
        }
        public void Enivarpdf()
        {
            Console.WriteLine($"Factura {numerofactura} enviada en formato PDF.");
        }

        void IHistorialPedido.LimpiarHistorial()
        {
            Console.WriteLine($"Historial de la factura {numerofactura} limpiado.");
        }
    }
}
