using Confab.Modules.Conferences.Core.DTO;
using Confab.Modules.Conferences.Core.Entities;
using Confab.Modules.Conferences.Core.Exceptions;
using Confab.Modules.Conferences.Core.Policies;
using Confab.Modules.Conferences.Core.Repositories;
// ReSharper disable ConvertToPrimaryConstructor

namespace Confab.Modules.Conferences.Core.Services;

internal class ConferenceService : IConferenceService
{
    private readonly IConferenceRepository _conferenceRepository;
    private readonly IHostRepository _hostRepository;
    private readonly IConferenceDeletionPolicy _conferenceDeletionPolicy;

    public ConferenceService(IConferenceRepository conferenceRepository, IHostRepository hostRepository, IConferenceDeletionPolicy conferenceDeletionPolicy)
    {
        _conferenceRepository = conferenceRepository;
        _hostRepository = hostRepository;
        _conferenceDeletionPolicy = conferenceDeletionPolicy;
    }

    public async Task AddAsync(ConferenceDetailsDto dto)
    {
        if (await _hostRepository.GetAsync(dto.HostId) is null)
        {
            throw new HostNotFoundException(dto.HostId);
        }
        dto.Id = Guid.NewGuid();
        try
        {
            await _conferenceRepository.AddAsync(new Conference()
            {
                Id = dto.Id,
                HostId = dto.HostId,
                Name = dto.Name,
                Location = dto.Location,
                LogoUrl = dto.LogoUrl,
                Description = dto.Description,
                ParticipantsLimit = dto.ParticipantsLimit,
                From = dto.From,
                To = dto.To
            });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }

    public async Task<ConferenceDetailsDto> GetAsync(Guid id)
    {
        var conference = await _conferenceRepository.GetAsync(id);
        if (conference is null)
        {
            return null;
        }
        var dto = Map<ConferenceDetailsDto>(conference);
        dto.Description = conference.Description;
        return dto;
    }

    public async Task<IReadOnlyList<ConferenceDto>> BrowseAsync()
    {
        var conferences = await _conferenceRepository.BrowseAsync();
        return conferences.Select(Map<ConferenceDto>).ToList();
    }

    public async Task UpdateAsync(ConferenceDetailsDto dto)
    {
        var conference = await _conferenceRepository.GetAsync(dto.Id);
        if (conference is null)
        {
            throw new ConferenceNotFoundException(dto.Id);
        }
        conference.Name = dto.Name;
        conference.Description = dto.Description;
        conference.Location = dto.Location;
        conference.LogoUrl = dto.LogoUrl;
        conference.ParticipantsLimit = dto.ParticipantsLimit;
        conference.From = dto.From;
        conference.To = dto.To;
        await _conferenceRepository.UpdateAsync(conference);
    }

    public async Task DeleteAsync(Guid id)
    {
        var conference = await _conferenceRepository.GetAsync(id);
        if (conference is null)
        {
            throw new ConferenceNotFoundException(id);
        }

        if (!await _conferenceDeletionPolicy.CanDeleteAsync(conference))
        {
            throw new CanDeleteHostException(id);
        }
        await _conferenceRepository.DeleteAsync(conference);

    }

    private static T Map<T>(Conference conference) where T : ConferenceDto, new() => new T()
    {
        Id = conference.Id,
        HostId = conference.HostId,
        Name = conference.Name,
        Location = conference.Location,
        LogoUrl = conference.LogoUrl,
        ParticipantsLimit = conference.ParticipantsLimit,
        From = conference.From,
        To = conference.To
    };
}
