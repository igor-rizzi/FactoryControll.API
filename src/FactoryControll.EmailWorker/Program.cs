using FactoryControll.Contracts.Mensageria;
using FactoryControll.EmailWorker.Consumo;
using FactoryControll.EmailWorker.Envio;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<RabbitMqOptions>().Bind(builder.Configuration.GetSection(RabbitMqOptions.Secao));
builder.Services.AddOptions<SmtpOptions>()
    .Bind(builder.Configuration.GetSection(SmtpOptions.Secao))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IEnviadorEmail, EnviadorEmailSmtp>();
builder.Services.AddHostedService<ConsumidorFilaEmails>();

await builder.Build().RunAsync();
