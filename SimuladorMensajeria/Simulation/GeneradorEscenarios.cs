
using SimuladorMensajeria.Models;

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
