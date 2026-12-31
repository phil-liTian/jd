using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin
{
    public static class WeiXinEnumExtension
    {
        /// <summary>
        /// 微信会员卡开卡字段枚举
        /// </summary>
        private static Dictionary<WeiXinEnumMemberCard_CommonField_NameType, string> WeiXinEnumMemberCard_CommonField_NameType_Dic = new Dictionary<WeiXinEnumMemberCard_CommonField_NameType, string>()
        {
            { WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_MOBILE,WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_MOBILE.GetNamePrivate() },
            { WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_SEX,WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_SEX.GetNamePrivate() },
            { WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_NAME,WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_NAME.GetNamePrivate() },
            { WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_BIRTHDAY,WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_BIRTHDAY.GetNamePrivate() },
            { WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_IDCARD,WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_IDCARD.GetNamePrivate() },
            { WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_EMAIL,WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_EMAIL.GetNamePrivate() },
        };

        /// <summary>
        /// 微信会员卡开卡字段枚举
        /// <param name="item"></param>
        /// </summary>
        public static string GetName(this WeiXinEnumMemberCard_CommonField_NameType item)
        {
            if (WeiXinEnumMemberCard_CommonField_NameType_Dic.ContainsKey(item))
            {
                return WeiXinEnumMemberCard_CommonField_NameType_Dic[item];
            }
            else
            {
                return item.GetNamePrivate();
            }
        }
        /// <summary>
        /// 微信会员卡开卡字段枚举
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static WeiXinEnumMemberCard_CommonField_NameType? GetWeiXinEnumMemberCard_CommonField_NameTypeEnum(this string item)
        {
            WeiXinEnumMemberCard_CommonField_NameType result;
            if (System.Enum.TryParse(item, out result))
            {
                return result;
            }
            return null;
        }

        private static string GetNamePrivate<T>(this T item)
        {
            return System.Enum.GetName(typeof(T), item);
        }
    }
}
