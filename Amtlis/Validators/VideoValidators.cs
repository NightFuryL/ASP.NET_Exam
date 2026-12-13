using Amtlis.DTOs;
using FluentValidation;

namespace Amtlis.Validators;

public class CreateVideoDtoValidator : AbstractValidator<CreateVideoDto>
{
    private static readonly string[] AllowedExtensions = { ".jpeg", ".jpg", ".png", ".webp" };
    private const long MaxThumbnailSize = 5 * 1024 * 1024;

    public CreateVideoDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("Description must not exceed 5000 characters.");

        RuleFor(x => x.VideoUrl)
            .NotEmpty().WithMessage("VideoUrl is required.")
            .MaximumLength(500).WithMessage("VideoUrl must not exceed 500 characters.");

        RuleFor(x => x.DurationSeconds)
            .GreaterThan(0).WithMessage("DurationSeconds must be greater than 0.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid video type.");

        When(x => x.Thumbnail != null, () =>
        {
            RuleFor(x => x.Thumbnail!.FileName)
                .Must(HasAllowedExtension)
                .WithMessage("Invalid thumbnail format. Allowed formats: .jpg, .jpeg, .png, .webp.");

            RuleFor(x => x.Thumbnail!.Length)
                .LessThanOrEqualTo(MaxThumbnailSize)
                .WithMessage("Thumbnail size must not exceed 5 MB.");
        });
    }

    private static bool HasAllowedExtension(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(ext);
    }
}

public class UpdateVideoDtoValidator : AbstractValidator<UpdateVideoDto>
{
    private static readonly string[] AllowedExtensions = { ".jpeg", ".jpg", ".png", ".webp" };
    private const long MaxThumbnailSize = 5 * 1024 * 1024;

    public UpdateVideoDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("Description must not exceed 5000 characters.");

        RuleFor(x => x.VideoUrl)
            .NotEmpty().WithMessage("VideoUrl is required.")
            .MaximumLength(500).WithMessage("VideoUrl must not exceed 500 characters.");

        RuleFor(x => x.DurationSeconds)
            .GreaterThan(0).WithMessage("DurationSeconds must be greater than 0.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid video type.");

        When(x => x.Thumbnail != null, () =>
        {
            RuleFor(x => x.Thumbnail!.FileName)
                .Must(HasAllowedExtension)
                .WithMessage("Invalid thumbnail format. Allowed formats: .jpg, .jpeg, .png, .webp.");

            RuleFor(x => x.Thumbnail!.Length)
                .LessThanOrEqualTo(MaxThumbnailSize)
                .WithMessage("Thumbnail size must not exceed 5 MB.");
        });
    }

    private static bool HasAllowedExtension(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(ext);
    }
}
