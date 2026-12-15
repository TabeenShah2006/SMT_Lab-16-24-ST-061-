using SMT_Lab16_DependencyInjectionDP_061;

internal class Program
{
    private static void Main(string[] args)
    {
        
            // Dependency Injection
            IMessageSender sender = new EmailSender();

            MessageService service =
            new MessageService(sender);

            service.Notify();

            Console.ReadLine();
        
    }
}
