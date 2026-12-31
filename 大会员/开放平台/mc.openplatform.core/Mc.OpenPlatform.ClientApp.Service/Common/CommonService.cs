using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Common
{
    /// <summary>
    /// 
    /// </summary>
    public class CommonService
    {
        /// <summary>
        /// 判断字符串是否包含特殊字符
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static bool ContainSpecialStr(string str)
        {
            string pattern = @"[(\ )(\~)(\!)(\！)(\#)(\$)(\￥)(\^)(\&)(\*)(\+)(\=)(\[)(\])(\|)(\')(\/)(\<)(\>)(\?)(\……)(\——)]+";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);

            return (regex.Match(str).Success);
        }

        /// <summary>
        /// UserInfo字段集合
        /// </summary>
        public static List<string> UserInfoFieldList = new List<string> {
            "UserName","Gender","Age","Birthday","Address"
        };

        /// <summary>
        /// UserInfo字段集合
        /// </summary>
        public static List<string> UserInfoFieldListAll = new List<string> {
            "UserName","Gender","Age","Birthday","IDNum","Email","Education","Marital","HasChildren","ChildrenCount",
            "Address","Business","Income","Conveyance","Wechat","Reference","InviteCode","HobbyList","ThirdCardNo","IsPostal",
            "FocusInfoList","AcceptInfoTypeList","ShoppingInterestList","ActiveInterestList","CarNO",
            "Remark1","Remark2","Remark3","Remark4","Remark5","Remark6","Remark7","Remark8","Remark9","Remark10",
            "Remark11","Remark12","Remark13","Remark14","Remark15","Remark16","Remark17","Remark18","Remark19","Remark20",
            "ProvincialAreas"
        };

        /// <summary>
        /// 筛选不包含的字段
        /// </summary>
        /// <param name="userInfoJson"></param>
        /// <returns></returns>
        public static string GetNoneContainsField(string userInfoJson)
        {
            string noFields = string.Empty;

            JToken jtoken = JToken.Parse(userInfoJson);
            foreach (JProperty jp in jtoken)
            {
                //if (!UserInfoFieldList.Contains(jp.Name))
                if (!UserInfoFieldListAll.Contains(jp.Name))
                {
                    noFields+= jp.Name+",";
                }
            }

            if (!string.IsNullOrEmpty(noFields))
            {
                noFields = noFields.Substring(0, noFields.Length-1);
            }

            return noFields;
        }

        /// <summary>
        /// 获取图片地址兼容报错
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string GetPhotoByUrl(string photoUrl) {
            try {
                return Mc.Web.Util.ImageUtility.GetPhotoByUrl(photoUrl);
            }
            catch (Exception e) {
                return "";
            }
        }

        #region 国际手机号处理
        /// <summary>
        /// 获取国际手机号区号
        /// </summary>
        /// <returns></returns>
        public static string GetInternationalMobileCode(string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return string.Empty;
            }
            if (!mobile.Contains('-'))
            {
                return string.Empty;
            }
            try
            {
                return mobile.Split('-')[0];
            }
            catch
            {
                return string.Empty;
            }

        }
        /// <summary>
        /// 获取国际手机号
        /// </summary>
        /// <returns></returns>
        public static string GetInternationalMobile(string code, string mobile)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return mobile;
            }
            if (code.Equals("86"))
            {
                return mobile;
            }
            return code + '-' + mobile;

        }
        #endregion
    }
}
