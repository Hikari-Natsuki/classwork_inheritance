using ComaSeguro.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace ComaSeguro.Clases
{
    public class Bebida: Producto, IVenta
    {
        // Atributos
        public string tipo {  get; set; } = string.Empty;

        // Constructor
        public Bebida(string tipo, int codigo, string nombre, double precio_unitario, int stock) 
            : base(codigo, nombre, precio_unitario, stock)
        {
            this.tipo = tipo;
        }
        // Metodo del "padre"
        // Calcular el precio de venta
        public double Precio_venta()
        {
            double precio_venta = 0;

            if (this.tipo.ToUpper() == "LICOR")
                precio_venta = this.precio_unitario + (0.5 * precio_unitario);

            if(this.tipo.ToUpper() == "GASEOSA")
                precio_venta = precio_unitario + (0.35 * precio_unitario);

            if (this.tipo.ToUpper() == "LACTEO")
                precio_venta = this.precio_unitario + (0.2 * precio_unitario);
            
            else 
                precio_venta = this.precio_unitario;

            return precio_venta;
        }
        // Calcular total teniendo en cuenta la cantidad, precio_venta, impuesto
        public double Calcular_total(int cantidad, double precio_venta, double impuesto)
        {
            double base_venta = cantidad * precio_venta;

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
