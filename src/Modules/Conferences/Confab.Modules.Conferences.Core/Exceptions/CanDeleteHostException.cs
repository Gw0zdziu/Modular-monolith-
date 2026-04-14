using Confab.Shared.Abstractions.Exceptions;

namespace Confab.Modules.Conferences.Core.Exceptions;

public class CanDeleteHostException : ConfabException
{
    public Guid Id {get; set;}
    public CanDeleteHostException(Guid id) : base($"Host with ID: {id} can not be deleted because it has conferences.")
    {
        Id = id;
    }
}
