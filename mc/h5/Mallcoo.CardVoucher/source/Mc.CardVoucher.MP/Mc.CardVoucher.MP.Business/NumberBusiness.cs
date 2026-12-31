using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Business
{
    /// <summary>
    /// 数字 帮助类
    /// </summary>
    public static class NumberBusiness
    {
        /// <summary>
        /// double类型的小数位数检查
        /// </summary>
        /// <param name="num">double类型数字</param>
        /// <param name="digits">限制小数位数（大于）</param>
        /// <returns></returns>
        public static bool DecimalDigitsCheck(this double num, int digits = 2)
        {
            string[] insteadMoneyArray = num.ToString().Split('.');
            //有小数，并且小数位数超过限制
            if (insteadMoneyArray.Length == 2 && insteadMoneyArray[1].Length > digits)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 用户手机号加 *
        /// </summary>
        /// <param name="mobile">手机号</param>
        /// <param name="haveSensitiveDataExport">是否拥有导出敏感数据的权限（true：拥有权限）</param>
        /// <param name="coverCount">加星号位数</param>
        /// <returns></returns>
        public static string MobileCoverup(string mobile, bool haveSensitiveDataExport, int coverCount = 4)
        {
            //没有手机号 或 拥有导出敏感数据的权限 或 手机号长度不够，则无需处理
            if (string.IsNullOrWhiteSpace(mobile) || haveSensitiveDataExport || mobile.Length <= coverCount)
            {
                return mobile;
            }

            int endIndex = mobile.Length - coverCount;
            string mobileStart = mobile.Substring(0, endIndex);
            mobile = mobileStart.PadRight(mobile.Length, '*');

            return mobile;
        }
    }
}
