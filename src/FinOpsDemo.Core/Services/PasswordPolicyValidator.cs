using FinOpsDemo.Core.Models;

namespace FinOpsDemo.Core.Services;

/// <summary>
/// Kiểm tra độ mạnh và tính hợp lệ của mật khẩu người dùng.
/// </summary>
public sealed class PasswordPolicyValidator
{
    private const int MinimumAcceptableLength = 8;
    private const int MinimumStrongLength = 12;

    public PasswordStrength EvaluateStrength(string? password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return PasswordStrength.Weak;
        }

        if (password.Length < MinimumAcceptableLength)
        {
            return PasswordStrength.Weak;
        }

        if (char.IsWhiteSpace(password[0]) || char.IsWhiteSpace(password[^1]))
        {
            return PasswordStrength.Weak;
        }

        if (password.Contains('\0'))
        {
            return PasswordStrength.Weak;
        }

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;
        bool hasSpecial = false;

        foreach (char ch in password)
        {
            if (char.IsUpper(ch))
            {
                hasUpper = true;
            }
            else if (char.IsLower(ch))
            {
                hasLower = true;
            }
            else if (char.IsDigit(ch))
            {
                hasDigit = true;
            }
            else if (!char.IsWhiteSpace(ch))
            {
                hasSpecial = true;
            }
        }

        if (!hasUpper || !hasLower || !hasDigit)
        {
            return PasswordStrength.Weak;
        }

        if (password.Length >= MinimumStrongLength && hasSpecial)
        {
            return PasswordStrength.Strong;
        }

        return PasswordStrength.Medium;
    }

    public bool IsAcceptable(string? password)
        => EvaluateStrength(password) >= PasswordStrength.Medium;
}
