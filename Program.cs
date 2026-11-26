using System;

namespace CalculadoraPrestamos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CALCULADORA DE PRESTAMOS uwu ===");
            Console.WriteLine();

            double monto = PedirDecimal("Monto del prestamo :3 : ");
            double tasa = PedirDecimal("Tasa de interes anual D: (%): ");
            int anios = PedirEntero("Numero de años :D : ");

            double pagoMensual = CalcularPagoMensual(monto, tasa, anios);
            double pagoTotal = CalcularPagoTotal(pagoMensual, anios);

            Console.WriteLine();
            Console.WriteLine("=== CALCULOS uwu ===");
            Console.WriteLine("Pago mensual: $" + pagoMensual.ToString("N2"));
            Console.WriteLine("Pago total:   $" + pagoTotal.ToString("N2"));

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        static double CalcularPagoMensual(double monto, double tasa, int anios)
        {
            // La tasa anual en porcentaje se convierte a tasa mensual en decimal
            double tasaMensual = tasa / 100 / 12;
            int meses = anios * 12;
           // Calcula el pago mensual fijo para pagar el préstamo con intereses en el plazo elegido.
            return monto * tasaMensual / (1 - Math.Pow(1 + tasaMensual, -meses));
        }

        static double CalcularPagoTotal(double pagoMensual, int anios)
        {
            return pagoMensual * anios * 12;
        }

        static double PedirDecimal(string mensaje)
        {
            while (true)
            {
                try
                {
                    Console.Write(mensaje);
                    double valor = double.Parse(Console.ReadLine() ?? string.Empty);

                    if (valor > 0)
                    {
                        return valor;
                    }

                    Console.WriteLine("Error: el valor debe ser mayor que cero.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: ingrese un numero valido.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: el numero es demasiado grande.");
                }
            }
        }

        static int PedirEntero(string mensaje)
        {
            while (true)
            {
                try
                {
                    Console.Write(mensaje);
                    int valor = int.Parse(Console.ReadLine() ?? string.Empty);

                    if (valor > 0)
                    {
                        return valor;
                    }

                    Console.WriteLine("Error: el valor debe ser mayor que cero.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: ingrese un numero entero valido.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: el numero es demasiado grande.");
                }
            }
        }
    }
}