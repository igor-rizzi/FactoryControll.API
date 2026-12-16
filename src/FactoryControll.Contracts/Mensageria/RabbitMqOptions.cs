using RabbitMQ.Client;

namespace FactoryControll.Contracts.Mensageria;

/// <summary>Conexão com o RabbitMQ (seção "RabbitMQ"), compartilhada entre publicadores e consumidores.</summary>
public sealed class RabbitMqOptions
{
    public const string Secao = "RabbitMQ";

    public string Host { get; init; } = "localhost";

    public int Porta { get; init; } = 5672;

    public string Usuario { get; init; } = "guest";

    public string Senha { get; init; } = "guest";

    public string VirtualHost { get; init; } = "/";

    public ConnectionFactory CriarConnectionFactory(string nomeCliente) => new()
    {
        HostName = Host,
        Port = Porta,
        UserName = Usuario,
        Password = Senha,
        VirtualHost = VirtualHost,
        ClientProvidedName = nomeCliente,
        AutomaticRecoveryEnabled = true,
    };
}
