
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
