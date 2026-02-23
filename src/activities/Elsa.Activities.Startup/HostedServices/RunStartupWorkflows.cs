using System.Threading;
using System.Threading.Tasks;
using Elsa.Services;

namespace Elsa.Activities.Startup.HostedServices
{
    public class RunStartupWorkflows : IStartupTask
    {
        private readonly IFindsAndStartsWorkflows _workflowStarter;

        public RunStartupWorkflows(IFindsAndStartsWorkflows workflowStarter)
        {
            _workflowStarter = workflowStarter;
        }

        public int Order => 1000;

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            await _workflowStarter.FindAndStartWorkflowsAsync(nameof(Activities.Startup), NullBookmark.Instance, null, cancellationToken: cancellationToken);
        }
    }
}
