using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TagRfidBusiness;
using TagRfidModel.Entities;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

public class MotoEventListener : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly string _queueNameCreate = "motoQueue";
    private readonly string _queueNameUpdate = "motoUpdatedQueue";
    private IConnection _connection;
    private IModel _channel;

    public MotoEventListener(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Fila de criação
        _channel.QueueDeclare(
            queue: _queueNameCreate,
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        // Fila de atualização
        _channel.QueueDeclare(
            queue: _queueNameUpdate,
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        StartConsumerCreate();
        StartConsumerUpdate();
        return Task.CompletedTask;
    }

    private void StartConsumerCreate()
    {
        var consumerCreate = new EventingBasicConsumer(_channel);
        consumerCreate.Received += async (model, ea) =>
        {
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());
            try
            {
                var moto = JsonSerializer.Deserialize<MotoModel>(message);
                if (moto != null)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var motoService = scope.ServiceProvider.GetRequiredService<MotoService>();

                    // Verifica se a moto já existe antes de cadastrar
                    var existente = await motoService.BuscarPorIdAsync(moto.id);
                    if (existente == null)
                    {
                        await motoService.CadastrarMotoAsync(moto);
                        Console.WriteLine($"[x] Moto cadastrada: {moto.id}");
                    }
                    else
                    {
                        Console.WriteLine($"[!] Moto já existe, ignorando criação: {moto.id}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar mensagem de criação: {ex.Message}");
            }
        };

        _channel.BasicConsume(queue: _queueNameCreate, autoAck: true, consumer: consumerCreate);
    }

private void StartConsumerUpdate()
{
    var consumerUpdate = new EventingBasicConsumer(_channel);
    consumerUpdate.Received += async (model, ea) =>
    {
        var message = Encoding.UTF8.GetString(ea.Body.ToArray());
        try
        {
            var updateRequest = JsonSerializer.Deserialize<UpdateMoto>(message);
            if (updateRequest != null)
            {
                using var scope = _serviceProvider.CreateScope();
                var motoService = scope.ServiceProvider.GetRequiredService<MotoService>();

                var updateDto = new UpdateMoto
                {
                    TipoMoto = updateRequest.TipoMoto,
                    Placa = updateRequest.Placa,
                    NumChassi = updateRequest.NumChassi,
                    Tag = updateRequest.Tag
                };

                await motoService.AtualizarAsync(updateRequest.id, updateDto);
                Console.WriteLine($"[x] Moto atualizada: {updateRequest.id}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao processar mensagem de atualização: {ex.Message}");
        }
    };

    _channel.BasicConsume(queue: _queueNameUpdate, autoAck: true, consumer: consumerUpdate);
}
    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
