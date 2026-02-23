#if NETSTANDARD2_0
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Microsoft.EntityFrameworkCore
{
    public static class NetStandard20IndexBuilderExtensions
    {
        public static IndexBuilder HasDatabaseName(this IndexBuilder indexBuilder, string name) => indexBuilder.HasName(name);
        public static IndexBuilder<TEntity> HasDatabaseName<TEntity>(this IndexBuilder<TEntity> indexBuilder, string name) where TEntity : class => indexBuilder.HasName(name);
    }
}
#endif
