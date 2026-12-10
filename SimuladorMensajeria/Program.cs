
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Win32;
using SimuladorMensajeria.Models;
using SimuladorMensajeria.Simulation;

namespace SimuladorMensajeria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("==========================================");
            Console.WriteLine("     SIMULADOR DE TIEMPOS DE ENTREGA");
            Console.WriteLine("       EMPRESA DE MENSAJERIA");
            Console.WriteLine("==========================================");

            Console.WriteLine();
            Console.WriteLine("Versión secuencial - Desarrollada por: Cristal Carreras Rosario");
            Console.WriteLine("Versión paralela - Desarrollada por: Michael Custodio");

            // Informacion del procesador
            Console.WriteLine();
            Console.WriteLine($"Procesador: {ObtenerProcesador()}");
            Console.WriteLine($"Procesadores lógicos disponibles: {Environment.ProcessorCount}");

            // Validar casos conocidos
            ProbarModelo();

            Console.WriteLine("Pruebas del modelo: Correctas");

            // Cantidades de simulaciones
            int[] cantidades = { 10000, 100000, 1000000 };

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

        // Ejecutar las pruebas
        static void EjecutarPrueba(int cantidad)
        {
            const int mediciones = 5;

            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"PRUEBA CON {cantidad:N0} SIMULACIONES");
            Console.WriteLine("------------------------------------------");

            // Generar escenarios comunes
            List<Escenario> escenarios =
                GeneradorEscenarios.Generar(cantidad);

            Console.WriteLine("Escenarios generados correctamente.");

            // Calentamiento
            Resultado secuencial =
                ProcesamientoSecuencial.Ejecutar(escenarios);

            Resultado paralelo =
                EjecutarEnParalelo(escenarios);

            VerificarResultados(secuencial, paralelo, cantidad);

            Console.WriteLine("Calentamiento completado.");

            // Almacenar los tiempos
            double[] tiemposSecuenciales = new double[mediciones];
            double[] tiemposParalelos = new double[mediciones];

            Stopwatch cronometro = new Stopwatch();

            // Realizar cinco mediciones
            for (int m = 0; m < mediciones; m++)
            {
                // Alternar el orden de ejecucion
                if (m % 2 == 0)
                {
                    // Medicion secuencial
                    cronometro.Restart();

                    secuencial =
                        ProcesamientoSecuencial.Ejecutar(escenarios);

                    cronometro.Stop();

                    tiemposSecuenciales[m] =
                        cronometro.Elapsed.TotalMilliseconds;

                    // Medicion paralela
                    cronometro.Restart();

                    paralelo = EjecutarEnParalelo(escenarios);

                    cronometro.Stop();

                    tiemposParalelos[m] =
                        cronometro.Elapsed.TotalMilliseconds;
                }
                else
                {
                    // Medicion paralela
                    cronometro.Restart();

                    paralelo = EjecutarEnParalelo(escenarios);

                    cronometro.Stop();

                    tiemposParalelos[m] =
                        cronometro.Elapsed.TotalMilliseconds;

                    // Medicion secuencial
                    cronometro.Restart();

                    secuencial =
                        ProcesamientoSecuencial.Ejecutar(escenarios);

                    cronometro.Stop();

                    tiemposSecuenciales[m] =
                        cronometro.Elapsed.TotalMilliseconds;
                }

                // Validar fuera del cronometro
                VerificarResultados(
                    secuencial, paralelo, cantidad);
            }

            // Mostrar las cinco mediciones
            Console.WriteLine();
            Console.WriteLine("MEDICIONES REALIZADAS");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine(
                "Prueba | Secuencial (ms) | Paralelo (ms)");

            for (int m = 0; m < mediciones; m++)
            {
                Console.WriteLine(
                    $"{m + 1,6} | " +
                    $"{tiemposSecuenciales[m],15:F4} | " +
                    $"{tiemposParalelos[m],13:F4}");
            }

            // Ordenar los tiempos
            Array.Sort(tiemposSecuenciales);
            Array.Sort(tiemposParalelos);

            // Calcular medianas
            double medianaSecuencial =
                tiemposSecuenciales[mediciones / 2];

            double medianaParalela =
                tiemposParalelos[mediciones / 2];

            // Resultados de Cristal
            MostrarResultados(
                "Procesamiento secuencial",
                "Cristal Carreras Rosario",
                secuencial,
                medianaSecuencial);

            // Resultados de Michael
            MostrarResultados(
                "Procesamiento paralelo",
                "Michael Custodio",
                paralelo,
                medianaParalela);

            Console.WriteLine("Los resultados de ambos modos coinciden.");
            Console.WriteLine("Validación: Correcta");

            // Comparacion del rendimiento
            Console.WriteLine();
            Console.WriteLine("COMPARACION DE RENDIMIENTO");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine(
                $"Mediana secuencial: {medianaSecuencial:F4} ms");

            Console.WriteLine(
                $"Mediana paralela: {medianaParalela:F4} ms");

            // Calcular Speedup y eficiencia
            if (medianaSecuencial > 0 && medianaParalela > 0)
            {
                int p = Environment.ProcessorCount;

                double speedup =
                    medianaSecuencial / medianaParalela;

                double eficiencia = (speedup / p) * 100;

                Console.WriteLine($"Speedup: {speedup:F2}x");
                Console.WriteLine(
                    $"Eficiencia de referencia: {eficiencia:F2}%");

                // Interpretar el resultado
                if (speedup > 1)
                {
                    Console.WriteLine(
                        "La versión paralela fue más rápida.");
                }
                else if (speedup < 1)
                {
                    Console.WriteLine(
                        "La versión secuencial fue más rápida.");

                    Console.WriteLine(
                        "El overhead puede superar el beneficio del paralelismo.");
                }
                else
                {
                    Console.WriteLine(
                        "Ambas versiones obtuvieron el mismo rendimiento.");
                }
            }
            else
            {
                Console.WriteLine(
                    "Tiempo insuficiente para calcular el rendimiento.");
            }

            Console.WriteLine("------------------------------------------");
        }

        // Version paralela - Michael Custodio
        static Resultado EjecutarEnParalelo(
            List<Escenario> escenarios)
        {
            Resultado resultado = new Resultado();

            object bloqueo = new object();

            Parallel.For<Resultado>(
                0,
                escenarios.Count,

                // Inicializar acumulador local
                () => new Resultado(),

                // Procesar cada entrega
                (indice, estado, subtotal) =>
                {
                    long tiempo =
                        Simulacion.CalcularTiempoEntrega(
                            escenarios[indice]);

                    subtotal.AgregarEntrega(tiempo);

                    return subtotal;
                },

                // Combinar resultados locales
                subtotal =>
                {
                    lock (bloqueo)
                    {
                        resultado.Combinar(subtotal);
                    }
                });

            return resultado;
        }

        // Validar resultados
        static void VerificarResultados(
            Resultado secuencial,
            Resultado paralelo,
            int cantidad)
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

        // Comprobar casos conocidos
        static void ProbarModelo()
        {
            // Validar limites de trafico
            if (Simulacion.CalcularTiempoTramo(8, 0) != 480 ||
                Simulacion.CalcularTiempoTramo(8, 59) != 480 ||
                Simulacion.CalcularTiempoTramo(8, 60) != 720 ||
                Simulacion.CalcularTiempoTramo(8, 89) != 720 ||
                Simulacion.CalcularTiempoTramo(8, 90) != 960 ||
                Simulacion.CalcularTiempoTramo(8, 99) != 960)
            {
                throw new InvalidOperationException(
                    "Error en las condiciones de tráfico.");
            }

            List<Escenario> prueba = new List<Escenario>
            {
                new Escenario(1, 0, 0, 0),     // 25 minutos
                new Escenario(2, 0, 60, 90),   // 36 minutos
                new Escenario(3, 90, 90, 90),  // 50 minutos
                new Escenario(4, 0, 0, 90),    // 30 minutos
                new Escenario(5, 90, 90, 0)    // 45 minutos
            };

            long[] esperados =
            {
                1500, 2160, 3000, 1800, 2700
            };

            for (int i = 0; i < prueba.Count; i++)
            {
                if (Simulacion.CalcularTiempoEntrega(prueba[i])
                    != esperados[i])
                {
                    throw new InvalidOperationException(
                        "Error en el cálculo de una entrega.");
                }
            }

            Resultado secuencial =
                ProcesamientoSecuencial.Ejecutar(prueba);

            Resultado paralelo =
                EjecutarEnParalelo(prueba);

            VerificarResultados(secuencial, paralelo, prueba.Count);

            // Validar estadisticas conocidas
            if (secuencial.CantidadEntregas != 5 ||
                secuencial.SumaTotalSegundos != 11160 ||
                secuencial.TiempoMinimo != 1500 ||
                secuencial.TiempoMaximo != 3000 ||
                secuencial.EntregasHasta30Minutos != 2 ||
                secuencial.EntregasMas45Minutos != 1)
            {
                throw new InvalidOperationException(
                    "Error en las estadísticas del modelo.");
            }
        }

        // Mostrar resultados y autor
        static void MostrarResultados(
            string modo,
            string autor,
            Resultado resultado,
            double duracion)
        {
            Console.WriteLine();
            Console.WriteLine(
                $"RESULTADOS DE LA SIMULACION ({modo})");

            Console.WriteLine(
                $"Desarrollado por: {autor}");

            Console.WriteLine("------------------------------------------");

            Console.WriteLine(
                $"Tiempo de procesamiento (mediana): {duracion:F4} ms");

            Console.WriteLine(
                $"Cantidad de entregas: {resultado.CantidadEntregas:N0}");

            Console.WriteLine(
                $"Suma total de segundos: {resultado.SumaTotalSegundos:N0}");

            Console.WriteLine(
                $"Tiempo promedio: {resultado.PromedioMinutos:F2} minutos");

            Console.WriteLine(
                $"Tiempo mínimo: {resultado.TiempoMinimo / 60.0:F2} minutos");

            Console.WriteLine(
                $"Tiempo máximo: {resultado.TiempoMaximo / 60.0:F2} minutos");

            Console.WriteLine();

            Console.WriteLine(
                $"Entregas de hasta 30 minutos: {resultado.EntregasHasta30Minutos:N0}");

            Console.WriteLine(
                $"Porcentaje de hasta 30 minutos: {resultado.PorcentajeHasta30:F2}%");

            Console.WriteLine(
                $"Entregas de más de 45 minutos: {resultado.EntregasMas45Minutos:N0}");

            Console.WriteLine(
                $"Porcentaje de más de 45 minutos: {resultado.PorcentajeMas45:F2}%");

            Console.WriteLine();
        }

        // Obtener modelo del procesador
        static string ObtenerProcesador()
        {
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    return Registry.GetValue(
                        @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0",
                        "ProcessorNameString",
                        null)?.ToString()?.Trim()
                        ?? "No identificado";
                }
                catch (Exception)
                {
                    return "No identificado";
                }
            }

            return "No identificado automáticamente; registrar manualmente";
        }
    }
}

// Modelo de escenarios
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

// Modelo de resultados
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

        // Acumular estadisticas
        public void AgregarEntrega(long segundos)
        {
            CantidadEntregas++;

            SumaTotalSegundos += segundos;

            TiempoMinimo = Math.Min(
                TiempoMinimo, segundos);

            TiempoMaximo = Math.Max(
                TiempoMaximo, segundos);

            if (segundos <= 30 * 60)
                EntregasHasta30Minutos++;

            if (segundos > 45 * 60)
                EntregasMas45Minutos++;
        }

        // Combinar resultados locales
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

        // Calcular promedio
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

        // Porcentaje de hasta 30 minutos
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

        // Porcentaje de mas de 45 minutos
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

// Generador original de escenarios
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

// Reglas de simulacion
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

            // Trafico normal
            if (trafico >= 0 && trafico <= 59)
            {
                return tiempoBaseSegundos;
            }

            // Trafico moderado
            else if (trafico >= 60 && trafico <= 89)
            {
                return tiempoBaseSegundos * 3 / 2;
            }

            // Trafico congestionado
            else
            {
                return tiempoBaseSegundos * 2;
            }
        }

        // Calcular tiempo total de entrega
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

// Version secuencial - Cristal Carreras Rosario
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
