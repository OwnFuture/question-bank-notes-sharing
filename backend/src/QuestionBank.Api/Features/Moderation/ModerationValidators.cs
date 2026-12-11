using FluentValidation;
using QuestionBank.Api.Domain.Enums;

namespace QuestionBank.Api.Features.Moderation;

/// <summary>বাতিলের body যাচাই: কারণ বাধ্যতামূলক (BR-04, MOD-02)।</summary>
public sealed class RejectRequestValidator : AbstractValidator<RejectRequest>
{
    public RejectRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("বাতিলের কারণ লেখা বাধ্যতামূলক।")
            .MaximumLength(1000).WithMessage("কারণ ১০০০ অক্ষরের বেশি হতে পারবে না।");
    }
}

/// <summary>তথ্য সংশোধনের নিয়ম আপলোডের মতোই (BR-03, MOD-03)।</summary>
public sealed class UpdateResourceRequestValidator : AbstractValidator<UpdateResourceRequest>
{
    private const int MinYear = 2000;

    public UpdateResourceRequestValidator()
    {
        RuleFor(x => x.Type).IsInEnum().WithMessage("ধরন সঠিক নয় (Question, Note, Solution, Slide)।");

        RuleFor(x => x.Year)
            .Must(y => y >= MinYear && y <= DateTime.UtcNow.Year)
            .WithMessage($"সাল {MinYear} থেকে চলতি বছরের মধ্যে হতে হবে।");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("শিরোনাম দেওয়া বাধ্যতামূলক।")
            .MaximumLength(200).WithMessage("শিরোনাম ২০০ অক্ষরের বেশি হতে পারবে না।");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("বিবরণ ২০০০ অক্ষরের বেশি হতে পারবে না।");

        // ধরন Question হলে পরীক্ষার ধরন লাগবে
        RuleFor(x => x.ExamType)
            .NotNull().WithMessage("প্রশ্নের ক্ষেত্রে পরীক্ষার ধরন (CT, Mid, Final) দিতে হবে।")
            .When(x => x.Type == ResourceType.Question);

        RuleFor(x => x.ExamType)
            .IsInEnum().WithMessage("পরীক্ষার ধরন সঠিক নয়।")
            .When(x => x.ExamType.HasValue);
    }
}
