using System.Text.RegularExpressions;

namespace SewingProduction.Helpers;

public static class PasswordValidator
{
    private const string SpecialChars = "!@#$%^";

    public static (bool valid, string message) Validate(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            return (false, "Пароль должен содержать минимум 6 символов.");
        if (!password.Any(char.IsUpper))
            return (false, "Пароль должен содержать минимум 1 прописную букву.");
        if (!password.Any(char.IsDigit))
            return (false, "Пароль должен содержать минимум 1 цифру.");
        if (!password.Any(c => SpecialChars.Contains(c)))
            return (false, "Пароль должен содержать минимум один символ из набора: ! @ # $ % ^");
        return (true, "");
    }
}
