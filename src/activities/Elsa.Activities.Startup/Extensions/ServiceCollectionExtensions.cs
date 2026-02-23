using Elsa.Activities.Startup.HostedServices;
using Elsa.Activities.Startup.Services;
using Elsa.Options;
using Elsa.Runtime;
using Microsoft.Extensions.DependencyInjection;

namespace Elsa.Activities.Startup.Extensions
{
    public static class ServiceCollectionExtensions
    {        
        public static ElsaOptionsBuilder AddStartupActivities(this ElsaOptionsBuilder options)
        {
            options.Services.AddStartupTask<RunStartupWorkflows>();
            options.Services.AddBookmarkProvider<StartupBookmarkProvider>();
            options.AddActivity<Activities.Startup>();

            return options;
        }
    }
}
