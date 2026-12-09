using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Microsoft.EntityFrameworkCore;

internal class SchemaOptionsExtensionInfo : DbContextOptionsExtensionInfo
{
    public override bool IsDatabaseProvider => false;

    public override string LogFragment => nameof(SchemaOptionsExtension);

    private new SchemaOptionsExtension Extension
        => (SchemaOptionsExtension)base.Extension;

    public SchemaOptionsExtensionInfo(SchemaOptionsExtension extension) : base(extension)
    {
    }

    public override int GetServiceProviderHashCode() => 0;

    public override void PopulateDebugInfo(IDictionary<string, string> debugInfo)
    {
    }

    public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other)
    {
        if (other is SchemaOptionsExtensionInfo schemaOther)
        {
            return Extension.SchemaContext.Schema == schemaOther.Extension.SchemaContext.Schema;
        }

        return false;
    }
}
