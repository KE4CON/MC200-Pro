// SPDX-License-Identifier: AGPL-3.0-only
using System.Text;
using System.Text.RegularExpressions;

namespace MC200.Engine.Deployments;

/// <summary>Tidies typed text and recognises the usual shape of an amateur callsign.</summary>
public static partial class TextRules
{
    /// <summary>
    /// Usual callsign shape: a prefix of 1–3 letters or digits, one digit, a suffix of 1–4 letters,
    /// with an optional "/portable" part before or after (for example KE4CON, W1AW, 9A1A, KE4CON/M).
    /// Based on the ITU Radio Regulations Article 19 call sign structure, simplified. It is deliberately loose
    /// and only ever produces a warning, never a block, because real callsigns vary (D32).
    /// </summary>
    [GeneratedRegex("^(?:[A-Z0-9]{1,4}/)?[A-Z0-9]{1,3}[0-9][A-Z]{1,4}(?:/[A-Z0-9]{1,4})?$", RegexOptions.CultureInvariant)]
    private static partial Regex UsualCallsign();

    /// <summary>"Practice", "PRACTICE -", "practice-practice" and so on at the start of a name.</summary>
    [GeneratedRegex(@"^(?:practice(?:[\s:\-]+|$))+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex LeadingPracticeWords();

    public static string StripLeadingPracticeWords(string name) => LeadingPracticeWords().Replace(name, "").Trim();

    public static bool LooksLikeCallsign(string callsign) => UsualCallsign().IsMatch(callsign);

    /// <summary>Upper case, no spaces, no control characters.</summary>
    public static string TidyCallsign(string? typed)
    {
        var text = Tidy(typed).ToUpperInvariant();
        return string.Concat(text.Where(c => !char.IsWhiteSpace(c)));
    }

    /// <summary>Trims, turns tabs and line breaks into spaces and drops other control characters.</summary>
    public static string Tidy(string? typed)
    {
        if (string.IsNullOrEmpty(typed))
        {
            return "";
        }

        var text = new StringBuilder(typed.Length);
        foreach (var c in typed)
        {
            if (c is '\t' or '\r' or '\n')
            {
                text.Append(' ');
            }
            else if (!char.IsControl(c))
            {
                text.Append(c);
            }
        }

        return text.ToString().Trim();
    }

    /// <summary>As <see cref="Tidy"/>, but empty becomes null (the field was left blank).</summary>
    public static string? TidyOptional(string? typed)
    {
        var text = Tidy(typed);
        return text.Length == 0 ? null : text;
    }
}
