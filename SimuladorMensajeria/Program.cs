
using System.Diagnostics;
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
            Console.WriteLine("Versión: Procesamiento secuencial y paralelo");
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

            if (!Console.IsInputRedirected)
                Console.ReadKey(intercept: true);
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

            Stopwatch cronometro = Stopwatch.StartNew();
            Resultado secuencial = ProcesamientoSecuencial.Ejecutar(escenarios);
            cronometro.Stop();
            TimeSpan tiempoSecuencial = cronometro.Elapsed;

            cronometro.Restart();
            Resultado paralelo = EjecutarEnParalelo(escenarios);
            cronometro.Stop();
            TimeSpan tiempoParalelo = cronometro.Elapsed;

            VerificarResultados(secuencial, paralelo, cantidad);
            MostrarResultados("Procesamiento secuencial", secuencial, tiempoSecuencial);
            MostrarResultados("Procesamiento paralelo", paralelo, tiempoParalelo);
            Console.WriteLine("Los resultados de ambos modos coinciden.");
        }

        static Resultado EjecutarEnParalelo(List<Escenario> escenarios)
        {
            Resultado resultado = new Resultado();
            object bloqueo = new object();

            // Cada trabajador acumula sus entregas antes de combinar el subtotal.
            Parallel.For(
                0,
                escenarios.Count,
                () => new Resultado(),
                (indice, _, subtotal) =>
                {
                    long tiempo = Simulacion.CalcularTiempoEntrega(escenarios[indice]);
                    subtotal.AgregarEntrega(tiempo);
                    return subtotal;
                },
                subtotal =>
                {
                    lock (bloqueo)
                    {
                        resultado.Combinar(subtotal);
                    }
                });

            return resultado;
        }

        static void VerificarResultados(Resultado secuencial, Resultado paralelo, int cantidad)
        {
            if (secuencial.CantidadEntregas != cantidad ||
                paralelo.CantidadEntregas != cantidad ||
                secuencial.SumaTotalSegundos != paralelo.SumaTotalSegundos ||
                secuencial.TiempoMinimo != paralelo.TiempoMinimo ||
                secuencial.TiempoMaximo != paralelo.TiempoMaximo ||
                secuencial.EntregasHasta30Minutos != paralelo.EntregasHasta30Minutos ||
                secuencial.EntregasMas45Minutos != paralelo.EntregasMas45Minutos)
            {
                throw new InvalidOperationException(
                    $"Los resultados no coinciden para {cantidad:N0} simulaciones.");
            }
        }

        static void MostrarResultados(string modo, Resultado resultado, TimeSpan duracion)
        {
            Console.WriteLine();
            Console.WriteLine($"RESULTADOS DE LA SIMULACION ({modo})");
            Console.WriteLine($"Tiempo de procesamiento: {duracion.TotalMilliseconds:F3} ms");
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

namespace SimuladorMensajeria.Models
{
    public class Escenario
    {
        public int Id { get; set; }

        public int TraficoTramo1 { get; set; }

        public int TraficoTramo2 { get; set; }

        public int TraficoTramo3 { get; set; }

        public Escenario(
            int id,
            int traficoTramo1,
            int traficoTramo2,
            int traficoTramo3)
        {
            Id = id;
            TraficoTramo1 = traficoTramo1;
            TraficoTramo2 = traficoTramo2;
            TraficoTramo3 = traficoTramo3;
        }
    }
}

namespace SimuladorMensajeria.Models
{
    public class Resultado
    {
        public long CantidadEntregas { get; private set; }

        public long SumaTotalSegundos { get; private set; }

        public long TiempoMinimo { get; private set; }

        public long TiempoMaximo { get; private set; }

        public long EntregasHasta30Minutos { get; private set; }

        public long EntregasMas45Minutos { get; private set; }

        public Resultado()
        {
            CantidadEntregas = 0;
            SumaTotalSegundos = 0;
            TiempoMinimo = long.MaxValue;
            TiempoMaximo = 0;
            EntregasHasta30Minutos = 0;
            EntregasMas45Minutos = 0;
        }

        public void AgregarEntrega(long segundos)
        {
            CantidadEntregas++;

            SumaTotalSegundos += segundos;

            TiempoMinimo = Math.Min(TiempoMinimo, segundos);

            TiempoMaximo = Math.Max(TiempoMaximo, segundos);

            if (segundos <= 30 * 60)
                EntregasHasta30Minutos++;

            if (segundos > 45 * 60)
                EntregasMas45Minutos++;
        }

        public void Combinar(Resultado otro)
        {
            if (otro.CantidadEntregas == 0)
                return;

            if (CantidadEntregas == 0)
            {
                TiempoMinimo = otro.TiempoMinimo;
                TiempoMaximo = otro.TiempoMaximo;
            }
            else
            {
                TiempoMinimo = Math.Min(
                    TiempoMinimo, otro.TiempoMinimo);

                TiempoMaximo = Math.Max(
                    TiempoMaximo, otro.TiempoMaximo);
            }

            CantidadEntregas += otro.CantidadEntregas;

            SumaTotalSegundos += otro.SumaTotalSegundos;

            EntregasHasta30Minutos +=
                otro.EntregasHasta30Minutos;

            EntregasMas45Minutos +=
                otro.EntregasMas45Minutos;
        }

        public decimal PromedioMinutos
        {
            get
            {
                if (CantidadEntregas == 0)
                    return 0;

                return (decimal)SumaTotalSegundos
                    / CantidadEntregas / 60;
            }
        }

        public decimal PorcentajeHasta30
        {
            get
            {
                if (CantidadEntregas == 0)
                    return 0;

                return (decimal)EntregasHasta30Minutos
                    * 100 / CantidadEntregas;
            }
        }

        public decimal PorcentajeMas45
        {
            get
            {
                if (CantidadEntregas == 0)
                    return 0;

                return (decimal)EntregasMas45Minutos
                    * 100 / CantidadEntregas;
            }
        }
    }
}

namespace SimuladorMensajeria.Simulation
{
    public static class GeneradorEscenarios
    {
        private static uint GenerarValor(int id, uint tramo)
        {
            unchecked
            {
                uint x = (uint)id + 0x9E3779B9u * (tramo + 1);

                x ^= x >> 16;
                x *= 0x7FEB352Du;

                x ^= x >> 15;
                x *= 0x846CA68Bu;

                x ^= x >> 16;

                return x % 100;
            }
        }

        public static List<Escenario> Generar(int cantidad)
        {
            List<Escenario> escenarios =
                new List<Escenario>(cantidad);

            for (int i = 0; i < cantidad; i++)
            {
                int trafico1 = (int)GenerarValor(i + 1, 0);
                int trafico2 = (int)GenerarValor(i + 1, 1);
                int trafico3 = (int)GenerarValor(i + 1, 2);

                escenarios.Add(
                    new Escenario(
                        i + 1,
                        trafico1,
                        trafico2,
                        trafico3
                    )
                );
            }

            return escenarios;
        }
    }
}

namespace SimuladorMensajeria.Simulation
{
    public static class Simulacion
    {
        public static long CalcularTiempoTramo(
            int tiempoBaseMinutos,
            int trafico)
        {
            long tiempoBaseSegundos =
                tiempoBaseMinutos * 60L;

            if (trafico >= 0 && trafico <= 59)
            {
                return tiempoBaseSegundos;
            }
            else if (trafico >= 60 && trafico <= 89)
            {
                return tiempoBaseSegundos * 3 / 2;
            }
            else
            {
                return tiempoBaseSegundos * 2;
            }
        }

        public static long CalcularTiempoEntrega(
            Escenario escenario)
        {
            long tramo1 = CalcularTiempoTramo(
                8, escenario.TraficoTramo1);

            long tramo2 = CalcularTiempoTramo(
                12, escenario.TraficoTramo2);

            long tramo3 = CalcularTiempoTramo(
                5, escenario.TraficoTramo3);

            return tramo1 + tramo2 + tramo3;
        }
    }
}

namespace SimuladorMensajeria.Simulation
{
    public static class ProcesamientoSecuencial
    {
        public static Resultado Ejecutar(
            List<Escenario> escenarios)
        {
            Resultado resultado = new Resultado();

            foreach (Escenario escenario in escenarios)
            {
                long tiempo =
                    Simulacion.CalcularTiempoEntrega(escenario);

                resultado.AgregarEntrega(tiempo);
            }

            return resultado;
        }
    }
}
