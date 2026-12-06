
using SimuladorMensajeria.Models;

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
