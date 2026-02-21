namespace ParqueaderoUTN.Services
{
    public class CalculadoraTarifa
    {
        public decimal CalcularMonto(int horas, string tipo)
        {
            if (tipo == "VIP")
            {
                // Si supera 5 horas, cobra tarifa diaria de $8 
                return (horas > 5) ? 8.00m : (horas * 2.00m);
            }
            else
            {
                // Si supera 5 horas, cobra tarifa diaria de $5 
                return (horas > 5) ? 5.00m : (horas * 1.00m);
            }
        }
    }
}
