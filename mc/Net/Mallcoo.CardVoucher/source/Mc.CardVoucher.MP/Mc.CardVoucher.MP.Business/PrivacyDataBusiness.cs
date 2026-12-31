using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Business
{
    /// <summary>
    /// 隐私数据处理逻辑
    /// </summary>
    public class PrivacyDataBusiness
    {
        #region 用户数据脱敏处理

        /// <summary>
        /// 姓名脱敏处理
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="name">需要处理的姓名</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceName(CMSUserSModel cmsUser, string name, DataPermissionType type)
        {
            return ReplaceWithSpecialChars(name, 1, 0, isReplace: CheckName(cmsUser, type));
        }

        /// <summary>
        /// 身份证号脱敏处理
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="idCardNumber">需要处理的身份证号</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceIdCardNumber(CMSUserSModel cmsUser, string idCardNumber, DataPermissionType type)
        {
            return ReplaceWithSpecialChars(idCardNumber, 3, 4, isReplace: CheckIdCardNumber(cmsUser, type));
        }

        /// <summary>
        /// 手机号脱敏处理 - 兼容老的按照权限点处理的脱敏方式
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="mobile">需要处理的手机号</param>
        /// <param name="haveSensitiveDataExport">数据权限点</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceMobile(CMSUserSModel cmsUser, string mobile, bool haveSensitiveDataExport, DataPermissionType type)
        {
            //新的数据隐私配置
            if (CheckMobile(cmsUser, type))
            {
                return ReplaceMobile(cmsUser, mobile, type);
            }


            //老的按照权限点脱敏的方式
            return NumberBusiness.MobileCoverup(mobile, haveSensitiveDataExport);
        }

        /// <summary>
        /// 手机号脱敏处理
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="mobile">需要处理的手机号</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceMobile(CMSUserSModel cmsUser, string mobile, DataPermissionType type)
        {
            return ReplaceWithSpecialChars(mobile, 3, 4, isReplace: CheckMobile(cmsUser, type));
        }

        /// <summary>
        /// 家庭住址脱敏处理
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="homeAddress">需要处理的家庭住址</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceHomeAddress(CMSUserSModel cmsUser, string homeAddress, DataPermissionType type)
        {
            return ReplaceWithSpecialChars(homeAddress, 3, 0, isReplace: CheckHomeAddress(cmsUser, type));
        }

        /// <summary>
        /// 电子邮件地址脱敏处理
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="email">需要处理的电子邮件地址</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceEmail(CMSUserSModel cmsUser, string email, DataPermissionType type)
        {
            return ReplaceWithSpecialChars(email, 3, 0, isReplace: CheckEmail(cmsUser, type));
        }

        /// <summary>
        /// 车牌号脱敏处理
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="carNumber">需要处理的车牌号</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceCarNumber(CMSUserSModel cmsUser, string carNumber, DataPermissionType type)
        {
            return ReplaceWithSpecialChars(carNumber, 3, 1, isReplace: CheckCarNumber(cmsUser, type));
        }

        /// <summary>
        /// 昵称脱敏处理
        /// </summary>
        /// <param name="cmsUser">后台登录用户</param>
        /// <param name="nickName">需要处理的昵称</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        public static string ReplaceNickName(CMSUserSModel cmsUser, string nickName, DataPermissionType type)
        {
            return ReplaceWithSpecialChars(nickName, 1, 0, isReplace: CheckNickName(cmsUser, type));
        }

        /// <summary>
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// <returns></returns>
        public static string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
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
            return value;
        }
        #endregion

        #region 用户数据隐私权限检查
        /// <summary>
        /// 检查姓名是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckName(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "Name");
        }

        /// <summary>
        /// 检查身份证号是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckIdCardNumber(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "IdCardNumber");
        }


        /// <summary>
        /// 检查手机号是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckMobile(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "Mobile");
        }

        /// <summary>
        /// 检查家庭住址是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckHomeAddress(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "HomeAddress");
        }

        /// <summary>
        /// 检查电子邮件地址是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckEmail(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "Email");
        }

        /// <summary>
        /// 检查车牌号是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckCarNumber(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "CarNumber");
        }

        /// <summary>
        /// 检查昵称是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckNickName(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "NickName");
        }

        /// <summary>
        /// 检查券码是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckCouponVCode(CMSUserSModel cmsUser, DataPermissionType type)
        {
            return CheckField(cmsUser, type, "CouponCode");
        }

        /// <summary>
        /// 检查指定字段是否需要脱敏
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="type">权限检查类型</param>
        /// <param name="fileName">要检查的字段名</param>
        /// <returns>true：需要脱敏，false：无需</returns>
        public static bool CheckField(CMSUserSModel cmsUser, DataPermissionType type, string fileName)
        {
            if (!CheckDataPermission(cmsUser, type))
            {
                return false;
            }

            if (cmsUser.DataPermission.SensitiveFieldNameList.Contains(fileName))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 数据脱敏权限基础检查
        /// </summary>
        /// <param name="cmsUser">后台用户实体信息</param>
        /// <param name="type">权限检查类型</param>
        /// <returns></returns>
        private static bool CheckDataPermission(CMSUserSModel cmsUser, DataPermissionType type)
        {
            if (type == DataPermissionType.Query)
            {
                return CheckQueryDataPermission(cmsUser);
            }
            else if (type == DataPermissionType.Export)
            {
                return CheckExportDataPermission(cmsUser);
            }

            return false;
        }

        /// <summary>
        /// 列表查看的脱敏权限基础检查
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        private static bool CheckQueryDataPermission(CMSUserSModel cmsUser)
        {
            if (cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldQuery
                && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 数据导出的脱敏权限基础检查
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        private static bool CheckExportDataPermission(CMSUserSModel cmsUser)
        {
            if (cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                return true;
            }

            return false;
        }
        #endregion
    }

    /// <summary>
    /// 数据权限类型
    /// </summary>
    public enum DataPermissionType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 列表查看 | 1
        /// </summary>
        Query = 1,

        /// <summary>
        /// 数据导出
        /// </summary>
        Export = 2,
    }
}
