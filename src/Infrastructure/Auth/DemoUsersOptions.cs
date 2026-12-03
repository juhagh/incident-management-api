using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace Infrastructure.Auth;

public sealed class DemoUsersOptions
{
    public const string SectionName = "DemoUsers";

    [MinLength(1, ErrorMessage = "At least one demo user must be configured.")]
    [ValidateEnumeratedItems]
    public List<DemoUser> Users { get; set; } = [];
}

[OptionsValidator]
public partial class DemoUsersOptionsValidator : IValidateOptions<DemoUsersOptions>;