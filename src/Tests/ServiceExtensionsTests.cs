using Microsoft.Extensions.DependencyInjection;

public class ServiceExtensionsTests
{
    [Test]
    public void InjectClipboard()
    {
        var services = new ServiceCollection();

        services.InjectClipboard();

        Assert.AreEqual(typeof(Clipboard), Resolve(services).GetType());
    }

    [Test]
    public void InjectMockClipboard()
    {
        var services = new ServiceCollection();

        services.InjectMockClipboard();

        Assert.AreEqual(typeof(MockClipboard), Resolve(services).GetType());
    }

    // Calls the factory directly, since building a provider needs another package
    static object Resolve(ServiceCollection services)
    {
        var service = services.Single();
        Assert.AreEqual(typeof(IClipboard), service.ServiceType);
        Assert.AreEqual(ServiceLifetime.Singleton, service.Lifetime);
        return service.ImplementationFactory!(new EmptyProvider());
    }

    class EmptyProvider :
        IServiceProvider
    {
        public object? GetService(Type serviceType) =>
            null;
    }
}
