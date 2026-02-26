using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComaSeguro.Clases
{
    public abstract class Producto
    {
        // Atributos
        public int codigo { get; set; }
        public string nombre { get; set; } = string.Empty;
        public double precio_unitario { get; set; }
        public int stock { get; set; }

        // Constructor
        protected Producto(int codigo, string nombre, double precio_unitario, int stock)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.precio_unitario = precio_unitario;
            this.stock = stock;
        }
        //Metodo
        public abstract void Mostrar_info();
    }
}
