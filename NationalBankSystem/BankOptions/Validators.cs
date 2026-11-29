using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace NationalBankSystem.BankOptions
{
    internal class Validators
    {

        private static bool AllDigits(string text) => text.All(ch => ch >= '0' && ch <= '9');

        public static bool IsValidFullName(string text) =>
        text.Length >= 3 && text.Length <= 100 && text.Any(char.IsLetter);

        public static bool IsValidNationalId(string text) =>
        text.Length == 14 && AllDigits(text);

        public static bool IsValidEmail(string text)
        {
            if (text.Length > 150 || text.Contains(' ')) return false;

            string[] parts = text.Split('@');
            if (parts.Length != 2 || parts[0].Length == 0) return false;

            string domain = parts[1];
            return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.');
        }

        public static bool IsValidPhone(string text) =>
            text.Length >= 10 && text.Length <= 15 && AllDigits(text);

        public static bool IsValidAddress(string text) =>
            text.Length >= 5 && text.Length <= 200;

        public static bool IsValidAccountNumber(string text) =>
            text.Length >= 1 && text.Length <= 20 && text.All(ch => char.IsLetterOrDigit(ch) || ch == '-');

        public static bool IsValidBranchCode(string text) =>
            text.Length >= 1 && text.Length <= 10;

        // ---------- Dates ----------
        public static bool TryParseDate(string? text, out DateTime date) =>
            DateTime.TryParseExact(text?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

        public static bool IsValidBirthDate(DateTime date) =>
            date <= DateTime.Today && date.Year >= 1900;

        // ---------- Numbers ----------
        public static bool TryParsePositiveInt(string? text, out int value) =>
            int.TryParse(text?.Trim(), out value) && value > 0;

        /// <summary>Used for the main menu and for every "1) ... 2) ..." choice.</summary>
        public static bool TryParseChoice(string? text, int min, int max, out int choice) =>
            int.TryParse(text?.Trim(), out choice) && choice >= min && choice <= max;
    }
}
