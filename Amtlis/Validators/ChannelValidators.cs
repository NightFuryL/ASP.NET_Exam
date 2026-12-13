using Amtlis.DTOs;
using FluentValidation;

namespace Amtlis.Validators;

public class UpdateChannelDtoValidator : AbstractValidator<UpdateChannelDto>
{
    private static readonly string[] AllowedExtensions = { ".jpeg", ".jpg", ".png", ".webp" };
    private const long MaxAvatarSize = 2 * 1024 * 1024;
    private const long MaxBannerSize = 5 * 1024 * 1024;

    public UpdateChannelDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Channel name is required.")
            .MaximumLength(100).WithMessage("Channel name must not exceed 100 characters.");

        RuleFor(x => x.Handle)
            .NotEmpty().WithMessage("Handle is required.")
            .MaximumLength(50).WithMessage("Handle must not exceed 50 characters.")
            .Matches("^@?[a-zA-Z0-9_.-]+$").WithMessage("Handle can contain only letters, digits, '_', '.', and '-'.");

        RuleFor(x => x.Bio)
            .MaximumLength(1000).WithMessage("Bio must not exceed 1000 characters.");

        When(x => !string.IsNullOrWhiteSpace(x.AccentColorHex), () =>
        {
            RuleFor(x => x.AccentColorHex!)
                .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("AccentColorHex must be a valid hex color (e.g. #6366F1).");
        });

        When(x => x.Avatar != null, () =>
        {
            RuleFor(x => x.Avatar!.FileName)
                .Must(HasAllowedExtension)
                .WithMessage("Invalid avatar format. Allowed formats: .jpg, .jpeg, .png, .webp.");

            RuleFor(x => x.Avatar!.Length)
                .LessThanOrEqualTo(MaxAvatarSize)
                .WithMessage("Avatar size must not exceed 2 MB.");
        });

        When(x => x.Banner != null, () =>
        {
            RuleFor(x => x.Banner!.FileName)
                .Must(HasAllowedExtension)
                .WithMessage("Invalid banner format. Allowed formats: .jpg, .jpeg, .png, .webp.");

            RuleFor(x => x.Banner!.Length)
                .LessThanOrEqualTo(MaxBannerSize)
                .WithMessage("Banner size must not exceed 5 MB.");
        });
    }

    private static bool HasAllowedExtension(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(ext);
    }
}
