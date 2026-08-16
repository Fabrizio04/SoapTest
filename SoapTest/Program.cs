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

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// 2. Definizione dei due Binding

// Binding per HTTP (non cifrato)
var httpBinding = new BasicHttpBinding();

// Binding per HTTPS (cifrato con SSL/TLS)
var httpsBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);

// 3. Configurazione del servizio con doppio endpoint
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<ServizioMeteo>()
        // Endpoint HTTP
        .AddServiceEndpoint<ServizioMeteo, IServizioMeteo>(
            httpBinding,
            "/ServizioMeteo.svc"
        )
        // Endpoint HTTPS
        .AddServiceEndpoint<ServizioMeteo, IServizioMeteo>(
            httpsBinding,
            "/ServizioMeteo.svc"
        );
});

app.Run();
