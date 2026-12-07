namespace QuestionBank.Api.Features.Auth;

/// <summary>POST /auth/register-এর body (AUTH-02)।</summary>
public sealed record RegisterRequest(
    string Name,
    string Email,
    string RollNo,
    string Batch,
    string Password);

/// <summary>
/// POST /auth/login-এর body (AUTH-01)।
/// Identifier হলো ইমেইল অথবা রোল নম্বর, যেকোনো একটা।
/// </summary>
public sealed record LoginRequest(
    string Identifier,
    string Password);

/// <summary>ব্যবহারকারীর যে তথ্য frontend-কে ফেরত দেওয়া হয়। PasswordHash কখনো যায় না।</summary>
public sealed record AuthUserDto(
    Guid Id,
    string Name,
    string Email,
    string RollNo,
    string Batch,
    string Role);

/// <summary>লগইন বা নিবন্ধন সফল হলে ফেরত যাওয়া উত্তর।</summary>
public sealed record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    AuthUserDto User);
