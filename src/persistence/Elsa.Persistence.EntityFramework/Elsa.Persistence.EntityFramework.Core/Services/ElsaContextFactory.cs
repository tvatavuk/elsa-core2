using System;
#if NETSTANDARD2_0
using Microsoft.Extensions.DependencyInjection;
#else
using Microsoft.EntityFrameworkCore;
#endif

namespace Elsa.Persistence.EntityFramework.Core.Services
{
    public class ElsaContextFactory<TElsaContext> : IElsaContextFactory where TElsaContext : ElsaContext
    {
#if NETSTANDARD2_0
        private readonly IServiceProvider _serviceProvider;
        public ElsaContextFactory(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;
        public ElsaContext CreateDbContext() => _serviceProvider.GetRequiredService<TElsaContext>();
#else
        private readonly IDbContextFactory<TElsaContext> _contextFactory;
        public ElsaContextFactory(IDbContextFactory<TElsaContext> contextFactory) => _contextFactory = contextFactory;
        public ElsaContext CreateDbContext() => _contextFactory.CreateDbContext();
#endif
    }
}
