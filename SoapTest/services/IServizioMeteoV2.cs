using CoreWCF;

namespace SoapTest.services
{
    [ServiceContract]
    public interface IServizioMeteoV2
    {
        [OperationContract]
        string OttieniPrevisioni(string citta);
    }
}
