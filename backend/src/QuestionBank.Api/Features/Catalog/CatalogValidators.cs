using FluentValidation;

namespace QuestionBank.Api.Features.Catalog;

/// <summary>সেমিস্টারের নম্বর ও নামের নিয়ম (CAT-01)। দুই request-এ একই নিয়ম।</summary>
internal static class SemesterRules
{
    public static IRuleBuilderOptions<T, int> ValidNumber<T>(this IRuleBuilder<T, int> rule) =>
        rule.InclusiveBetween(1, 8).WithMessage("সেমিস্টার নম্বর ১ থেকে ৮-এর মধ্যে হতে হবে।");

    public static IRuleBuilderOptions<T, string> ValidName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("সেমিস্টারের নাম দেওয়া বাধ্যতামূলক।")
            .MaximumLength(100).WithMessage("সেমিস্টারের নাম ১০০ অক্ষরের বেশি হতে পারবে না।");
}

/// <summary>কোর্সের কোড ও নামের নিয়ম (CAT-01)। দুই request-এ একই নিয়ম।</summary>
internal static class CourseRules
{
    public static IRuleBuilderOptions<T, Guid> ValidSemester<T>(this IRuleBuilder<T, Guid> rule) =>
        rule.NotEmpty().WithMessage("সেমিস্টার বাছাই করুন।");

    public static IRuleBuilderOptions<T, string> ValidCode<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("কোর্স কোড দেওয়া বাধ্যতামূলক।")
            .MaximumLength(20).WithMessage("কোর্স কোড ২০ অক্ষরের বেশি হতে পারবে না।");

    public static IRuleBuilderOptions<T, string> ValidTitle<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("কোর্সের নাম দেওয়া বাধ্যতামূলক।")
            .MaximumLength(200).WithMessage("কোর্সের নাম ২০০ অক্ষরের বেশি হতে পারবে না।");
}

public sealed class CreateSemesterRequestValidator : AbstractValidator<CreateSemesterRequest>
{
    public CreateSemesterRequestValidator()
    {
        RuleFor(x => x.Number).ValidNumber();
        RuleFor(x => x.Name).ValidName();
    }
}

public sealed class UpdateSemesterRequestValidator : AbstractValidator<UpdateSemesterRequest>
{
    public UpdateSemesterRequestValidator()
    {
        RuleFor(x => x.Number).ValidNumber();
        RuleFor(x => x.Name).ValidName();
    }
}

public sealed class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
{
    public CreateCourseRequestValidator()
    {
        RuleFor(x => x.SemesterId).ValidSemester();
        RuleFor(x => x.Code).ValidCode();
        RuleFor(x => x.Title).ValidTitle();
    }
}

public sealed class UpdateCourseRequestValidator : AbstractValidator<UpdateCourseRequest>
{
    public UpdateCourseRequestValidator()
    {
        RuleFor(x => x.SemesterId).ValidSemester();
        RuleFor(x => x.Code).ValidCode();
        RuleFor(x => x.Title).ValidTitle();
    }
}
