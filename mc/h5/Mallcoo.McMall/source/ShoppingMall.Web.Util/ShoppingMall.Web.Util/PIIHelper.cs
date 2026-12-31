using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 敏感信息泄露处理帮助类
    /// </summary>
    public class PIIHelper
    {
        #region 收货地址的用户敏感信息处理
        /// <summary>
        /// 收货地址的用户敏感信息处理【单条】
        /// </summary>
        /// <param name="userAddresses"></param>
        public static void HandleUserAddress(UserAddress userAddresse)
        {
            if(userAddresse == null)
            {
                return;
            }
            //用户手机号加 *
            userAddresse.Mobile = MobileCoverup(userAddresse.Mobile);
        }

        /// <summary>
        /// 收货地址的用户敏感信息处理【批量】
        /// </summary>
        /// <param name="userAddresses"></param>
        public static void HandleUserAddressList(List<UserAddress> userAddresses)
        {
            if (userAddresses == null || userAddresses.Count == 0)
            {
                return;
            }

            foreach (var address in userAddresses)
            {
                //用户手机号加 *
                address.Mobile = MobileCoverup(address.Mobile);
            }
        }

        #endregion

        #region 用户手机号加 *
        /// <summary>
        /// 用户手机号加 *
        /// </summary>
        /// <param name="mobile">手机号</param>
        /// <returns></returns>
        public static string MobileCoverup(string mobile)
        {
            //没有手机号 或 手机号长度不够，则无需处理
            if (string.IsNullOrWhiteSpace(mobile) || mobile.Length < 11)
            {
                return mobile;
            }
            
            mobile = Regex.Replace(mobile, "(\\d{3})(\\d{5})(\\d{3})", "$1*****$3");
            return mobile;
        }
        #endregion
    }
}
