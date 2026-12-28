namespace TajerBox.Application.Authentication;

public static class PhoneNumberNormalizer
{
    public static string Normalize(string phoneNumber)
    {
        var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());

        digits = digits.TrimStart('0');

        if (digits.StartsWith("20") && digits.Length > 10)
        {
            digits = digits.Substring(2);
        }

        return digits;
    }
}
