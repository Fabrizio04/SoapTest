using CoreWCF;
using CoreWCF.Channels;
using CoreWCF.Configuration;
using CoreWCF.Description;
using SoapTest.services;

var builder = WebApplication.CreateBuilder(args);

// 1. Aggiungi i servizi CoreWCF al container DI
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

// Abilita l'esposizione del WSDL sia via HTTP che via HTTPS
builder.Services.AddSingleton<ServiceMetadataBehavior>(new ServiceMetadataBehavior
{ 
    HttpGetEnabled = true,
    HttpsGetEnabled = true 
});

// Registra l'implementazione del servizio
builder.Services.AddTransient<ServizioMeteo>();
builder.Services.AddTransient<ServizioMeteoV2>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// 2. Definizione dei due Binding

// Binding per HTTP (non cifrato)
var httpBinding = new BasicHttpBinding();

// Binding per HTTPS (cifrato con SSL/TLS)
var httpsBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);

// Soap 1.2 HTTP
var soap12Binding = new CustomBinding(
    new TextMessageEncodingBindingElement(MessageVersion.Soap12, System.Text.Encoding.UTF8),//Soap12WSAddressing10
    new HttpTransportBindingElement()
);

// Soap 1.2 HTTPS
var soap12HttpsBinding = new CustomBinding(
    new TextMessageEncodingBindingElement(MessageVersion.Soap12, System.Text.Encoding.UTF8),
    new HttpsTransportBindingElement()
);

//var wsBinding = new WSHttpBinding(SecurityMode.Transport);
//wsBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;

// 3. Configurazione del servizio con doppio endpoint
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<ServizioMeteo>()
        // Endpoint HTTP
        .AddServiceEndpoint<ServizioMeteo, IServizioMeteo>(
            httpBinding,
            "/v1.1/ServizioMeteo.svc"
        )
        // Endpoint HTTPS
        .AddServiceEndpoint<ServizioMeteo, IServizioMeteo>(
            httpsBinding,
            "/v1.1/ServizioMeteo.svc"
        );

    serviceBuilder.AddService<ServizioMeteoV2>()
       // Soap 1.2 HTTP
       .AddServiceEndpoint<ServizioMeteoV2, IServizioMeteoV2>(
           soap12Binding,
           "/v1.2/ServizioMeteoNew.svc"
       )

       // Soap 1.2 HTTPS
       .AddServiceEndpoint<ServizioMeteoV2, IServizioMeteoV2>(
           soap12HttpsBinding,
           "/v1.2/ServizioMeteoNew.svc"
       );
});

app.Run();
