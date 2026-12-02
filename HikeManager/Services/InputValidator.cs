using System;

namespace HikeManager.Services
{
    public static class InputValidator
    {
        public static string RequireText(string? value, string fieldName, int maxLength)
        {
            string trimmed = value?.Trim() ?? string.Empty;

            if (trimmed.Length == 0)
                throw new ValidationException($"Поле «{fieldName}» є обов'язковим.");

            CheckText(trimmed, fieldName, maxLength);
            return trimmed;
        }

        public static string? OptionalText(string? value, string fieldName, int maxLength)
        {
            string trimmed = value?.Trim() ?? string.Empty;

            if (trimmed.Length == 0)
                return null;

            CheckText(trimmed, fieldName, maxLength);
            return trimmed;
        }

        public static void RequirePositiveId(int id, string message)
        {
            if (id <= 0)
                throw new ValidationException(message);
        }

        public static void RequireRange(int value, int min, int max, string fieldName)
        {
            if (value < min || value > max)
                throw new ValidationException($"Поле «{fieldName}» повинно бути в межах від {min} до {max}.");
        }

        public static void RequireFinite(double value, string fieldName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ValidationException($"Поле «{fieldName}» містить некоректне число.");
        }

        public static bool ContainsControlCharacters(string value)
        {
            foreach (char c in value)
            {
                if (char.IsControl(c))
                    return true;
            }

            return false;
        }

        private static void CheckText(string value, string fieldName, int maxLength)
        {
            if (value.Length > maxLength)
                throw new ValidationException($"Поле «{fieldName}» не може перевищувати {maxLength} символів.");

            if (ContainsControlCharacters(value))
                throw new ValidationException($"Поле «{fieldName}» містить недопустимі службові символи.");
        }
    }
}
