using ComaSeguro.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace ComaSeguro.Clases
{
    public class Alimento : Producto, IVenta
    {
        // Constructor
        public Alimento(int codigo, string nombre, double precio_unitario, int stock) 
            : base(codigo, nombre, precio_unitario, stock)
        {
        }

        // Calcular el precio de venta
        public double Precio_venta()
        {
            return this.precio_unitario;
        }
        // Calcular el total teniendo en cuenta la cantidad, precio_venta y el impuesto
        public double Calcular_total(int cantidad, double precio_venta, double impuesto)
        {
            double base_venta = precio_venta * cantidad;
            if (cantidad >= 5)
                base_venta = base_venta - (0.05 * base_venta);

            return base_venta + ((impuesto / 100) * base_venta);
        }
        // ATRIBUTO DEL PADRE Producto
        public override void Mostrar_info()
        {
            WriteLine($"Código del producto: {this.codigo} \n" +
                $"Nombre: {this.nombre} \n" +
                $"Precio unitario: {this.precio_unitario} \n" +
                $"Stock: {this.stock}");
        }
    }
}
