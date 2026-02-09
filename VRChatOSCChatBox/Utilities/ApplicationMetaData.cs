using System;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace VRChatOSCChatBox.Utilities;

public class ApplicationMetadata
{
    private Assembly? EntryAssembly { get; }

    [NotNullIfNotNull(nameof(EntryAssembly))]
    private FrozenDictionary<string, string>? Metadata { get; }

    public ApplicationMetadata()
    {
        EntryAssembly = Assembly.GetEntryAssembly();
        if (EntryAssembly is null) return;
        Metadata = EntryAssembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Where(attr => attr.Value is not null)
            .ToDictionary(m => m.Key, m => m.Value!)
            .ToFrozenDictionary();
    }

    public Version? Version => EntryAssembly?.GetName().Version;

    public string? BuildDate => Metadata?.GetOrNull("BuildDate");
}
