using System;

namespace infra.Utils
{
    public static class Validators
    {
        public static bool TryParseInt(string s, out int value)
        {
            return int.TryParse(s, out value);
        }

        public static bool TryParseDecimal(string s, out decimal value)
        {
            return decimal.TryParse(s, out value);
        }
    }
}
