using FluentValidation;
using QuestionBank.Api.Domain.Enums;
using QuestionBank.Api.Infrastructure.Storage;

namespace QuestionBank.Api.Features.Resources;

/// <summary>আপলোডের তথ্য যাচাই (UP-01, BR-01, BR-03)।</summary>
public sealed class UploadResourceRequestValidator : AbstractValidator<UploadResourceRequest>
{
    private const int MinYear = 2000;

    public UploadResourceRequestValidator()
    {
        // ফাইল আছে কিনা ও আকার (BR-01)। ধরন (signature) যাচাই service-এ হয়, কারণ ফাইলের byte পড়া লাগে।
        RuleFor(x => x.File)
            .NotNull().WithMessage("ফাইল বাছাই করুন।")
            .DependentRules(() =>
            {
                RuleFor(x => x.File!.Length)
                    .GreaterThan(0).WithMessage("ফাইলটি খালি।")
                    .LessThanOrEqualTo(20L * 1024 * 1024).WithMessage("ফাইলের আকার সর্বোচ্চ ২০ MB হতে পারবে।")
                    .OverridePropertyName("File");

                RuleFor(x => x.File!.FileName)
                    .Must(name => FileSignature.AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
                    .WithMessage("শুধু PDF, JPG বা PNG ফাইল অনুমোদিত।")
                    .OverridePropertyName("File");
            });

        // BR-03
        RuleFor(x => x.CourseId).NotEmpty().WithMessage("কোর্স বাছাই করুন।");

        RuleFor(x => x.Type).IsInEnum().WithMessage("ধরন সঠিক নয় (Question, Note, Solution, Slide)।");

        RuleFor(x => x.Year)
            .Must(y => y >= MinYear && y <= DateTime.UtcNow.Year)
            .WithMessage($"সাল {MinYear} থেকে চলতি বছরের মধ্যে হতে হবে।");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("শিরোনাম দেওয়া বাধ্যতামূলক।")
            .MaximumLength(200).WithMessage("শিরোনাম ২০০ অক্ষরের বেশি হতে পারবে না।");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("বিবরণ ২০০০ অক্ষরের বেশি হতে পারবে না।");

        // ধরন Question হলে পরীক্ষার ধরন লাগবে (CT, Mid, Final)
        RuleFor(x => x.ExamType)
            .NotNull().WithMessage("প্রশ্নের ক্ষেত্রে পরীক্ষার ধরন (CT, Mid, Final) দিতে হবে।")
            .When(x => x.Type == ResourceType.Question);

        RuleFor(x => x.ExamType)
            .IsInEnum().WithMessage("পরীক্ষার ধরন সঠিক নয়।")
            .When(x => x.ExamType.HasValue);

        RuleFor(x => x.Tags)
            .Must(t => t is null || t.Count <= 10).WithMessage("সর্বোচ্চ ১০টা ট্যাগ দেওয়া যাবে।");

        RuleForEach(x => x.Tags)
            .Must(t => !string.IsNullOrWhiteSpace(t) && t.Trim().Length <= 50)
            .WithMessage("প্রতিটা ট্যাগ খালি নয় এবং সর্বোচ্চ ৫০ অক্ষরের হতে হবে।");
    }
}
