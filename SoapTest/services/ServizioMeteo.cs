namespace SoapTest.services
{
    public class ServizioMeteo : IServizioMeteo
    {
        public string OttieniPrevisioni(string citta)
        {
            return $"Meteo a {citta}: Soleggiato con 24°C.";
        }
    }
}
