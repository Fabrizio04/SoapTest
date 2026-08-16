namespace SoapTest.services
{
    public class ServizioMeteoV2 : IServizioMeteoV2
    {
        public string OttieniPrevisioni(string citta)
        {
            return $"Meteo a {citta}: Soleggiato con 24°C.";
        }
    }
}
