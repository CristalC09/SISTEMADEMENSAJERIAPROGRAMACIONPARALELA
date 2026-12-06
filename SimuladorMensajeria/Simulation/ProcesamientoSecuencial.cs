
using SimuladorMensajeria.Models;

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
