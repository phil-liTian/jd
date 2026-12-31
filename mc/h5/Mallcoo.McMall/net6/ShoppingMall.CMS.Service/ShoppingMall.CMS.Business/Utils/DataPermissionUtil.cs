using Mc.MPUserIdentity.ContractModel;
using System;

namespace ShoppingMall.CMS.Business.Utils
{
    /// <summary>
    /// 数据 权限控制
    /// </summary>
    public static class DataPermissionUtil
    {
        /// <summary>
        /// 姓名
        /// </summary>
        private const string NAME = "Name";
        /// <summary>
        /// 身份证
        /// </summary>
        private const string IDCARD = "IdCardNumber";
        /// <summary>
        /// 手机号
        /// </summary>
        private const string MOBILE = "Mobile";
        /// <summary>
        /// 家庭住址
        /// </summary>
        private const string HOME_ADDRESS = "HomeAddress";
        /// <summary>
        /// 邮件地址
        /// </summary>
        private const string EMAIL = "Email";
        /// <summary>
        /// 昵称
        /// </summary>
        private const string NICK_NAME = "NickName";

        /// <summary>
        /// 用户真实姓名脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="val">脱敏字段值</param>
        /// <param name="isExport">是否为导出</param>
        /// <returns></returns>
        public static string GetDesensitizeForName(CMSUserSModel cmsUser, string val, bool isExport = false)
        {
            if (CheckDesensitize(cmsUser, NAME, isExport))
            {
                return ReplaceWithSpecialChars(val, 1, 0, isReplace: true);
            }
            return val;
        }

        /// <summary>
        /// 身份证
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="val">脱敏字段值</param>
        /// <param name="isExport">是否为导出</param>
        /// <returns></returns>
        public static string GetDesensitizeForIdCard(CMSUserSModel cmsUser, string val, bool isExport = false)
        {
            if (CheckDesensitize(cmsUser, IDCARD, isExport))
            {
                return ReplaceWithSpecialChars(val, 3, 4, isReplace: true);
            }
            return val;
        }

        /// <summary>
        /// 手机号
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="val">脱敏字段值</param>
        /// <param name="isExport">是否为导出</param>
        /// <returns></returns>
        public static string GetDesensitizeForMobile(CMSUserSModel cmsUser, string val, bool isExport = false)
        {
            if (CheckDesensitize(cmsUser, MOBILE, isExport))
            {
                return ReplaceWithSpecialChars(val, 3, 4, isReplace: true);
            }
            return val;
        }


        /// <summary>
        /// 家庭住址
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="val">脱敏字段值</param>
        /// <param name="isExport">是否为导出</param>
        /// <returns></returns>
        public static string GetDesensitizeForAddr(CMSUserSModel cmsUser, string val, bool isExport = false)
        {
            if (CheckDesensitize(cmsUser, HOME_ADDRESS, isExport))
            {
                return ReplaceWithSpecialChars(val, 3, 0, isReplace: true);
            }
            return val;
        }



        /// <summary>
        /// 邮件地址
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="val">脱敏字段值</param>
        /// <param name="isExport">是否为导出</param>
        /// <returns></returns>
        public static string GetDesensitizeForEmail(CMSUserSModel cmsUser, string val, bool isExport = false)
        {
            if (CheckDesensitize(cmsUser, EMAIL, isExport))
            {
                int endIndex = val?.IndexOf("@") ?? 0;
                return ReplaceWithSpecialChars(val, 3, endIndex, isReplace: true);
            }
            return val;
        }

        /// <summary>
        /// 昵称
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="val">脱敏字段值</param>
        /// <param name="isExport">是否为导出</param>
        /// <returns></returns>
        public static string GetDesensitizeForNickName(CMSUserSModel cmsUser, string val, bool isExport = false)
        {
            if (CheckDesensitize(cmsUser, NICK_NAME, isExport))
            {
                return ReplaceWithSpecialChars(val, 1, 0, isReplace: true);
            }
            return val;
        }


        /// <summary>
        /// 判断是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="isExport"></param>
        /// <returns></returns>
        public static bool CheckDesensitize(CMSUserSModel cmsUser, bool isExport)
        {
            if (cmsUser.DataPermission == null)
            {
                return false;
            }
            if (cmsUser.DataPermission.SensitiveFieldNameList == null || cmsUser.DataPermission.SensitiveFieldNameList.Count == 0)
            {
                return false;
            }
            if (!cmsUser.DataPermission.IsSensitiveFieldControl)
            {
                return false;
            }
            if (isExport && !cmsUser.DataPermission.IsSensitiveFieldExport)
            {
                return false;
            }
            else if (!cmsUser.DataPermission.IsSensitiveFieldQuery)
            {
                return false;
            }
            return true;
        }


        /// <summary>
        /// 检查是否脱敏 true为脱敏 false为不脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="permissionKey"></param>
        /// <returns></returns>
        private static bool CheckDesensitize(CMSUserSModel cmsUser, string permissionKey, bool isExport)
        {

            if (!CheckDesensitize(cmsUser, isExport))
            {
                return false;
            }

            if (cmsUser.DataPermission.SensitiveFieldNameList.Contains(permissionKey))
            {
                return true;
            }
            return false;
        }

        ///<summary>
        ///字符串指定位置替换成*
        ///</summary>
        ///<param name = "value" ></ param >
        /// <param name="startLen"></param>
        // / < param name="endLen"></param>
        ///<paramname="specialChar"></param>
        /// <returns></returns>
        private static string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }
    }
}
