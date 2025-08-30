using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Deber_SOLID.Interfaces
{
    public interface IHistorialPedido
    {
        public void AgregarPedido();
        public void PedidoDescuento();
        public void MostrarHistorial();
        public void LimpiarHistorial();

    }
}
