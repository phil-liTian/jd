using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 验证
    /// </summary>
    public static class Verifyer
    {
        /// <summary>
        /// 判断字符串是否为EMAIL格式
        /// </summary>
        /// <param name="email">邮箱字符串</param>
        /// <returns></returns>
        public static bool IsEmail(String email)
        {
            String EmailPattern = @"^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$";
            Regex regex = new Regex(EmailPattern, RegexOptions.IgnoreCase);

            return (regex.Match(email).Success);
        }

        /// <summary>
        /// 判断字符串是否为证件号码格式，允许数字、字母和-
        /// </summary>
        /// <param name="idCard">证件号码字符串</param>
        /// <returns></returns>
        public static bool IsIDCard(string idCard)
        {
            String idCardPattern = @"^[0-9A-Za-z\-]+$";
            Regex regex = new Regex(idCardPattern, RegexOptions.IgnoreCase);

            return (regex.Match(idCard).Success);
        }

        /// <summary>
        /// 是否为IP
        /// </summary>
        /// <param name="ip"></param>
        /// <returns></returns>
        public static bool IsIP(string ip)
        {
            String idCardPattern = @"^[(\d+)\.(\d+)\.(\d+)\.(\d+)]+$";
            Regex regex = new Regex(idCardPattern, RegexOptions.IgnoreCase);

            return (regex.Match(ip).Success);
        }

        /// <summary>
        /// 判断字符串是否为手机号码格式
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static bool IsMobile(string mobile)
        {
            String mobilePattern = @"^[1-9][0-9]{10}$";
            Regex regex = new Regex(mobilePattern, RegexOptions.IgnoreCase);

            return (regex.Match(mobile).Success);
        }

        /// <summary>
        /// 判断用户是否合法，6到20位且不能包含特殊字符
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <returns></returns>
        public static bool IsUserName(string userName)
        {
            String mobilePattern = @"^[\u4E00-\u9FA5A-Za-z0-9_.@@]{6,20}$";
            Regex regex = new Regex(mobilePattern, RegexOptions.IgnoreCase);

            return (regex.Match(userName).Success);
        }
    }
}
