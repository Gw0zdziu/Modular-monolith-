using Confab.Modules.Conferences.Core.Entities;
using Confab.Shared.Abstractions;

namespace Confab.Modules.Conferences.Core.Policies;

public class ConferenceDeletionPolicy : IConferenceDeletionPolicy
{
    private readonly IClock _clock;

    public ConferenceDeletionPolicy(IClock clock)
    {
        _clock = clock;
    }

    public async Task<bool> CanDeleteAsync(Conference conference)
    {
        //TODO Check if there are any participants
        var canDelete = _clock.CurrentDate().AddDays(7) < conference.From.Date;
        return await Task.FromResult(canDelete);
    }
}
