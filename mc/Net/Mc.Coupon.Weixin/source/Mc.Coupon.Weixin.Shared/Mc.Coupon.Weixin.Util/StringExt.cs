using System;

namespace Mc.Coupon.Weixin.Util
{
    public static class StringExt
    {
        public static DateTime ToDateTime(this string value)
        {
            DateTime date;
            if (DateTime.TryParse(value, out date))
            {
                return date;
            }
            else
            {
                return DateTime.Now;
            }
        }

        public static string RemoveStart(this string value, string c)
        {
            if (value.StartsWith(c))
            {
                return value.Remove(0, 1);
            }
            else
            {
                return value;
            }
        }
    }
}