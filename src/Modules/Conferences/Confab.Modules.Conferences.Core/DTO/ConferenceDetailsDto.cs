using System.ComponentModel.DataAnnotations;

namespace Confab.Modules.Conferences.Core.DTO;

internal class ConferenceDetailsDto : ConferenceDto
{
    [Required]
    [StringLength(maximumLength: 1000, MinimumLength = 3)]
    public string Description { get; set; }
}
