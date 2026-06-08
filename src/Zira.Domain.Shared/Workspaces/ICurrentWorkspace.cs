using System;

namespace Zira.Workspaces;

public interface ICurrentWorkspace
{
    bool IsAvailable { get; }

    Guid? Id { get; }

    string? Name { get; }

    IDisposable Change(Guid? id, string? name = null);
}
