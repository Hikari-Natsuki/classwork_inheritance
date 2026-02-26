using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComaSeguro.Interface
{
    public interface IVenta
    {
        double Precio_venta();
        double Calcular_total(int cantidad, double precio_venta, double impuesto);
    }
}
