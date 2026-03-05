using MassTransit;

using RideBookingSystem.Contracts.Contracts;

namespace PaymentService.Consumers;

public class RideCompletedConsumer : IConsumer<RideCompletedEvent>
{
    public async Task Consume(ConsumeContext<RideCompletedEvent> context)//ConsumeContext=contains event data and meta data(Event Message  ,Headers ,CorrelationId ,MessageId ,RabbitMQ metadata).
    {
        Console.WriteLine("🔥 Processing Payment for Ride: "
                          + context.Message.RideId);

        Console.WriteLine("User: " + context.Message.UserId);
        Console.WriteLine("Driver: " + context.Message.DriverId);

        await Task.CompletedTask;
    }
}