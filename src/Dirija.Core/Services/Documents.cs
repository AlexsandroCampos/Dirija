namespace Dirija.Core.Services;

/// <summary>Brazilian document helpers (CPF).</summary>
public static class Documents
{
    public static string OnlyDigits(string? value) => new((value ?? "").Where(char.IsAsciiDigit).ToArray());

    /// <summary>
    /// Checks the two CPF check digits and rejects sequences like 111.111.111-11. It does not prove the CPF
    /// exists or belongs to the person; it only stops typos and numbers made up at random.
    /// </summary>
    public static bool IsValidCpf(string? value)
    {
        var d = OnlyDigits(value);
        if (d.Length != 11 || d.Distinct().Count() == 1) return false;

        int Check(int length)
        {
            var sum = 0;
            for (var i = 0; i < length; i++) sum += (d[i] - '0') * (length + 1 - i);
            var rest = sum * 10 % 11;
            return rest == 10 ? 0 : rest;
        }

        return Check(9) == d[9] - '0' && Check(10) == d[10] - '0';
    }

    /// <summary>"***.982.247-**": enough for the admin to compare with a document, without exposing the whole number.</summary>
    public static string MaskCpf(string? cpf)
    {
        var d = OnlyDigits(cpf);
        return d.Length == 11 ? $"***.{d[3..6]}.{d[6..9]}-**" : "não informado";
    }

    public static int AgeOn(DateOnly birth, DateOnly today)
    {
        var age = today.Year - birth.Year;
        if (birth > today.AddYears(-age)) age--;
        return age;
    }
}
