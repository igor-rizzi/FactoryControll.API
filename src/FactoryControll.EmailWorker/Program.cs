using FactoryControll.Contracts.Mensageria;
using FactoryControll.EmailWorker.Consumo.Services;
using FactoryControll.EmailWorker.Envio.Interfaces;
using FactoryControll.EmailWorker.Envio.Models;
using FactoryControll.EmailWorker.Envio.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<RabbitMqOptions>().Bind(builder.Configuration.GetSection(RabbitMqOptions.Secao));
builder.Services.AddOptions<SmtpOptions>()
    .Bind(builder.Configuration.GetSection(SmtpOptions.Secao))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IEnviadorEmail, EnviadorEmailSmtp>();
builder.Services.AddHostedService<ConsumidorFilaEmails>();

await builder.Build().RunAsync();
