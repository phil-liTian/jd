using System;
using System.Linq;

namespace Mc.ClientUser.Util.AliPay
{
    public static class AliPayDevConfigWhitelist
    {
        public static bool IsAllowed(string csv, string account)
        {
            if (string.IsNullOrWhiteSpace(csv) || string.IsNullOrWhiteSpace(account))
            {
                return false;
            }

            return csv.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Any(x => string.Equals(x, account.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}
