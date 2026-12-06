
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
