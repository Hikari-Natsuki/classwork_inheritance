using ComaSeguro.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace ComaSeguro
{
    public class Program
    {
        static void Main(string[] args)
        {
            int cant_bebidas = 0, cant_alimento = 0;
            int cantidad, codigo, opcion_menu;
            string nombre, tipo;
            double precio_unitario, impuestos;
            int stock;


            WriteLine("=========== REGISTRO DE PRODUCTOS ===========\n");
            // INGRESAR LA CANTIDAD DE BEBIDAS QUE SE VA A REGISTRAR
            WriteLine("Ingrese la cantidad de bebidas que va a ingresar: ");
            cant_bebidas = int.Parse(ReadLine());

            WriteLine("Ingrese la cantidad de Alimentos que va a ingresar: ");
            cant_alimento = int.Parse(ReadLine());

            // Si se inicia como Producto[] No toma los metodos que calculan el precio
            Bebida[] bebidas = new Bebida[cant_bebidas];
            Alimento[] alimento = new Alimento[cant_alimento];

            // Recorrer bebidas
            for (int i = 0; i < cant_bebidas; i++)
            {
                WriteLine($"\n--------- Registrar bebida: {i + 1} ---------");
                WriteLine("Codigo: ");
                codigo = int.Parse(ReadLine());

                WriteLine("Nombre: ");
                nombre = ReadLine();

                WriteLine("Tipo (Lacteo, licor, gaseosa, etc): ");
                tipo = ReadLine();

                WriteLine("Precio unitario: ");
                precio_unitario = double.Parse(ReadLine());

                WriteLine("Stock: ");
                stock = int.Parse(ReadLine());

                // GENERAR OBJETO
                bebidas[i] = new Bebida(tipo, codigo, nombre, precio_unitario, stock);
            }

            // Recorrer alimentos
            for (int i = 0; i < cant_alimento; i++)
            {
                WriteLine($"\n--------- Registrar alimento: {i + 1} ---------");
                WriteLine("Codigo: ");
                codigo = int.Parse(ReadLine());

                WriteLine("Nombre: ");
                nombre = ReadLine();

                WriteLine("Precio unitario: ");
                precio_unitario = double.Parse(ReadLine());

                WriteLine("Stock: ");
                stock = int.Parse(ReadLine());

                // GENERAR OBJETO
                alimento[i] = new Alimento(codigo, nombre, precio_unitario, stock);
            }
            Menu_compra();
            opcion_menu = int.Parse(ReadLine());

            // SWITCH
            switch (opcion_menu)
            {
                // Caso bebidas
                case 1:
                    for (int i = 0; i < bebidas.Length; i++)
                    {
                        bebidas[i].Mostrar_info();
                        WriteLine("");
                    }
                    WriteLine("ID del producto a comprar: ");
                    codigo = int.Parse(ReadLine());
                    WriteLine("Cantidad: ");
                    cantidad = int.Parse(ReadLine());
                    WriteLine("Impuestos: ");
                    impuestos = double.Parse(ReadLine());
                    for(int i = 0; i < bebidas.Length; i++)
                    {
                        if (codigo == bebidas[i].codigo) 
                        {
                            double precio_venta = bebidas[i].Precio_venta();
                            WriteLine("Total: " + bebidas[i].Calcular_total(cantidad, precio_venta, impuestos));
                        }
                    }

                    break;

                // Caso alimentos
                case 2:
                    
                    for (int i = 0; i < alimento.Length; i++)
                    {
                        alimento[i].Mostrar_info();
                        WriteLine("");
                    }
                    WriteLine("ID del producto a comprar: ");
                    codigo = int.Parse(ReadLine());
                    WriteLine("Cantidad: ");
                    cantidad = int.Parse(ReadLine());
                    WriteLine("Impuestos: ");
                    impuestos = double.Parse(ReadLine());
                    for (int i = 0; i < alimento.Length; i++)
                    {
                        if (codigo == alimento[i].codigo)
                        {
                            double precio_venta = alimento[i].Precio_venta();
                            WriteLine ("--- Total: " + alimento[i].Calcular_total(cantidad, precio_venta, impuestos));
                        }
                    }
                    break;
            }
        }

        static void Menu_compra()
        {
            WriteLine("========== TIENDA ==========\n" +
                "1. Comprar bebida\n" +
                "2. Comprar alimento");
        }
    }
}
