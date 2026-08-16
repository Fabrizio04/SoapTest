using CoreWCF;

namespace SoapTest.services
{
    [ServiceContract]
    public interface IServizioMeteo
    {
        [OperationContract]
        string OttieniPrevisioni(string citta);
    }
}
