using System;
using UnityEngine;

namespace IdleFishing.Utilities
{
    /// <summary>
    /// Utility class for formatting large numbers in idle games.
    /// Provides various formatting options for displaying currency and statistics.
    /// </summary>
    public static class NumberFormatter
    {
        // Suffixes for large numbers
        private static readonly string[] suffixes = new string[]
        {
            "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc",
            "UDc", "DDc", "TDc", "QaDc", "QiDc", "SxDc", "SpDc", "OcDc", "NoDc", "Vg"
        };

        /// <summary>
        /// Formats a number with suffix notation (K, M, B, etc.)
        /// </summary>
        /// <param name="number">Number to format</param>
        /// <param name="decimals">Number of decimal places</param>
        /// <returns>Formatted string</returns>
        public static string FormatNumber(double number, int decimals = 2)
        {
            if (number == 0)
                return "0";

            // Handle negative numbers
            bool isNegative = number < 0;
            number = Math.Abs(number);

            int suffixIndex = 0;

            // Find appropriate suffix
            while (number >= 1000 && suffixIndex < suffixes.Length - 1)
            {
                number /= 1000;
                suffixIndex++;
            }

            // Format with appropriate decimal places
            string formatted = number.ToString($"F{decimals}");

            // Remove unnecessary trailing zeros
            formatted = formatted.TrimEnd('0').TrimEnd('.');

            // Add suffix
            string result = formatted + suffixes[suffixIndex];

            return isNegative ? "-" + result : result;
        }

        /// <summary>
        /// Formats a number with exact notation (with commas)
        /// </summary>
        public static string FormatExact(double number)
        {
            return number.ToString("N0");
        }

        /// <summary>
        /// Formats currency specifically for display
        /// </summary>
        public static string FormatCurrency(double amount, bool showDecimals = true)
        {
            if (amount < 1000 && showDecimals)
            {
                return amount.ToString("F1");
            }

            return FormatNumber(amount, 2);
        }

        /// <summary>
        /// Formats time in seconds to readable format (1h 30m 45s)
        /// </summary>
        public static string FormatTime(double seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            if (time.TotalHours >= 1)
            {
                return $"{(int)time.TotalHours}h {time.Minutes}m";
            }
            else if (time.TotalMinutes >= 1)
            {
                return $"{time.Minutes}m {time.Seconds}s";
            }
            else
            {
                return $"{time.Seconds}s";
            }
        }

        /// <summary>
        /// Formats percentage (0.5 -> 50%)
        /// </summary>
        public static string FormatPercentage(double value, int decimals = 1)
        {
            return $"{(value * 100).ToString($"F{decimals}")}%";
        }

        /// <summary>
        /// Formats multiplier (1.5 -> x1.5)
        /// </summary>
        public static string FormatMultiplier(double value, int decimals = 2)
        {
            return $"x{value.ToString($"F{decimals}")}";
        }

        /// <summary>
        /// Parses formatted number back to double (for save/load)
        /// </summary>
        public static double ParseFormattedNumber(string formatted)
        {
            if (string.IsNullOrEmpty(formatted))
                return 0;

            // Remove any non-numeric characters except decimal point and suffix
            string cleaned = formatted.Trim();

            // Find suffix
            int suffixIndex = 0;
            for (int i = 1; i < suffixes.Length; i++)
            {
                if (cleaned.EndsWith(suffixes[i]))
                {
                    suffixIndex = i;
                    cleaned = cleaned.Substring(0, cleaned.Length - suffixes[i].Length);
                    break;
                }
            }

            // Parse base number
            if (double.TryParse(cleaned, out double baseNumber))
            {
                // Apply multiplier based on suffix
                return baseNumber * Math.Pow(1000, suffixIndex);
            }

            return 0;
        }

        /// <summary>
        /// Shortens very large numbers for compact display
        /// </summary>
        public static string FormatCompact(double number)
        {
            return FormatNumber(number, 1);
        }

        /// <summary>
        /// Formats number with + prefix if positive
        /// </summary>
        public static string FormatWithSign(double number)
        {
            string formatted = FormatNumber(number);
            return number > 0 ? "+" + formatted : formatted;
        }
    }
}
