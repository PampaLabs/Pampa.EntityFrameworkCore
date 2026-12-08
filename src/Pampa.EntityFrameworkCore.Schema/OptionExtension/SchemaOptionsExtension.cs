using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.EntityFrameworkCore;

internal class SchemaOptionsExtension : IDbContextOptionsExtension
{
    public ISchemaContext SchemaContext { get; }

    public DbContextOptionsExtensionInfo Info { get; }

    public SchemaOptionsExtension(ISchemaContext schemaContext)
    {
        SchemaContext = schemaContext;
        Info = new SchemaOptionsExtensionInfo(this);
    }

    public void ApplyServices(IServiceCollection services)
    {
        services.AddSingleton(SchemaContext);
    }

    public void Validate(IDbContextOptions options)
    {
    }
}
