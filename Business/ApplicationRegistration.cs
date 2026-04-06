using EPiServer.Applications;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Core;
using Microsoft.Extensions.DependencyInjection;

namespace optimizely_demo.Business;

[InitializableModule]
[ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
public class ApplicationHostRegistration : IInitializableModule
{
    public void Initialize(InitializationEngine context)
    {
        var repo = context.Services.GetRequiredService<IApplicationRepository>();
        var apps = repo.List().OfType<InProcessWebsite>().ToList();

        foreach (var app in apps)
        {
            var hasLocalhost = app.Hosts.Any(h => h.Authority == "localhost:5000");
            if (!hasLocalhost)
            {
                var updatable = (InProcessWebsite)app.CreateWritableClone();
                updatable.Hosts.Add(new ApplicationHost("localhost:5000")
                {
                    Type = ApplicationHostType.Primary
                });
                repo.SaveAsync(updatable).GetAwaiter().GetResult();
            }
        }
    }

    public void Uninitialize(InitializationEngine context) { }
}
