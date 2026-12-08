using FluentValidation;

namespace QuestionBank.Api.Features.Auth;

/// <summary>নিবন্ধনের তথ্য যাচাই (AUTH-02)।</summary>
public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("নাম দেওয়া বাধ্যতামূলক।")
            .MaximumLength(150).WithMessage("নাম ১৫০ অক্ষরের বেশি হতে পারবে না।");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("ইমেইল দেওয়া বাধ্যতামূলক।")
            .EmailAddress().WithMessage("সঠিক ইমেইল ঠিকানা দিন।")
            .MaximumLength(256).WithMessage("ইমেইল ২৫৬ অক্ষরের বেশি হতে পারবে না।");

        RuleFor(x => x.RollNo)
            .NotEmpty().WithMessage("রোল নম্বর দেওয়া বাধ্যতামূলক।")
            .MaximumLength(30).WithMessage("রোল নম্বর ৩০ অক্ষরের বেশি হতে পারবে না।");

        RuleFor(x => x.Batch)
            .NotEmpty().WithMessage("ব্যাচ দেওয়া বাধ্যতামূলক।")
            .MaximumLength(20).WithMessage("ব্যাচ ২০ অক্ষরের বেশি হতে পারবে না।");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("পাসওয়ার্ড দেওয়া বাধ্যতামূলক।")
            .MinimumLength(6).WithMessage("পাসওয়ার্ড কমপক্ষে ৬ অক্ষরের হতে হবে।")
            .MaximumLength(100).WithMessage("পাসওয়ার্ড ১০০ অক্ষরের বেশি হতে পারবে না।");
    }
}

/// <summary>লগইনের তথ্য যাচাই (AUTH-01)।</summary>
public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Identifier)
            .NotEmpty().WithMessage("ইমেইল বা রোল নম্বর দিন।");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("পাসওয়ার্ড দিন।");
    }
}
