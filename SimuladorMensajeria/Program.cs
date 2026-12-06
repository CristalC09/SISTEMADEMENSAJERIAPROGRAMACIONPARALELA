
using SimuladorMensajeria.Models;
using SimuladorMensajeria.Simulation;

namespace SimuladorMensajeria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding =
                System.Text.Encoding.UTF8;

            Console.WriteLine("==========================================");
            Console.WriteLine("     SIMULADOR DE TIEMPOS DE ENTREGA");
            Console.WriteLine("       EMPRESA DE MENSAJERIA");
            Console.WriteLine("==========================================");

            Console.WriteLine();
            Console.WriteLine("Desarrollado por: Cristal Carreras Rosario");
            Console.WriteLine("Version: Procesamiento secuencial");
            Console.WriteLine();

            // Cantidades de simulaciones solicitadas
            int[] cantidades =
            {
                10000,
                100000,
                1000000
            };

            foreach (int cantidad in cantidades)
            {
                EjecutarPrueba(cantidad);
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("   TODAS LAS PRUEBAS HAN FINALIZADO");
            Console.WriteLine("==========================================");

            Console.ReadKey();
        }

        static void EjecutarPrueba(int cantidad)
        {
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine(
                $"PRUEBA CON {cantidad:N0} SIMULACIONES");
            Console.WriteLine("------------------------------------------");

            // 1. Generar escenarios
            List<Escenario> escenarios =
                GeneradorEscenarios.Generar(cantidad);

            Console.WriteLine(
                "Escenarios generados correctamente.");

            // 2. Ejecutar procesamiento secuencial
            Resultado resultado =
                ProcesamientoSecuencial.Ejecutar(escenarios);

            // 3. Mostrar resultados
            MostrarResultados(resultado);
        }

        static void MostrarResultados(Resultado resultado)
        {
            Console.WriteLine();
            Console.WriteLine("RESULTADOS DE LA SIMULACION");
            Console.WriteLine();

            Console.WriteLine(
                $"Cantidad de entregas: {resultado.CantidadEntregas:N0}");

            Console.WriteLine(
                $"Suma total de segundos: {resultado.SumaTotalSegundos:N0}");

            Console.WriteLine(
                $"Tiempo promedio: {resultado.PromedioMinutos:F2} minutos");

            Console.WriteLine(
                $"Tiempo minimo: {resultado.TiempoMinimo / 60.0:F2} minutos");

            Console.WriteLine(
                $"Tiempo maximo: {resultado.TiempoMaximo / 60.0:F2} minutos");

            Console.WriteLine();

            Console.WriteLine(
                $"Entregas de hasta 30 minutos: {resultado.EntregasHasta30Minutos:N0}");

            Console.WriteLine(
                $"Porcentaje de hasta 30 minutos: {resultado.PorcentajeHasta30:F2}%");

            Console.WriteLine(
                $"Entregas de mas de 45 minutos: {resultado.EntregasMas45Minutos:N0}");

            Console.WriteLine(
                $"Porcentaje de mas de 45 minutos: {resultado.PorcentajeMas45:F2}%");

            Console.WriteLine();
        }
    }
}
