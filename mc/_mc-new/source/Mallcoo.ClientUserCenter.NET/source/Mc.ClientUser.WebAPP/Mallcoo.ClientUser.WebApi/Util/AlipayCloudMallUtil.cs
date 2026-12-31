using Mc.Mall.Code;
using Mc.Mall.Enum;
using Newtonsoft.Json;

namespace Mc.ClientUser.API.HostCore.Util
{
    public static class AlipayCloudMallUtil
    {
        public static string GetUserInfo(string userInfo)
        {
            var result = GetUserInfoDict(userInfo);
            return JsonConvert.SerializeObject(result);
        }

        public static Dictionary<string, string> GetUserInfoDict(string userInfo)
        {
            var result = new Dictionary<string, string> { };
            var userInfoDict = JsonConvert.DeserializeObject<List<IDictionary<string, string>>>(userInfo);
            if (userInfoDict.Any())
            {
                var userInfoMap = GetUserInfoMap();
                foreach (var item in userInfoDict)
                {
                    var firstItem = item.FirstOrDefault();

                    if (!string.IsNullOrWhiteSpace(firstItem.Value)
                        && userInfoMap.ContainsKey(firstItem.Key)
                        && !result.ContainsKey(userInfoMap[firstItem.Key]))
                    {
                        var value = isGender(firstItem.Key)
                            ? getGender(firstItem.Value).GetValue().ToString()
                            : firstItem.Value;
                        result.Add(userInfoMap[firstItem.Key], value);
                    }
                }
            }
            return result;
        }

        private static bool isGender(string key) => key == "OPEN_FORM_FIELD_GENDER";
        /// <summary>
        /// Map成猫酷的Gender枚举
        /// </summary>
        /// <param name="gender">男，女（来自支付宝）</param>
        /// <returns></returns>
        private static GenderType getGender(string gender)
        {
            if (gender == "男")
            {
                return GenderType.Male;
            }
            else if (gender == "女")
            {
                return GenderType.Female;
            }
            return GenderType.Unknown;
        }

        public static string GetMobile(string userInfo, string defaultMobile)
        {
            var result = new Dictionary<string, string> { };
            var userInfoDict = JsonConvert.DeserializeObject<List<IDictionary<string, string>>>(userInfo);
            if (userInfoDict.Any() && userInfoDict.Any(x => x.ContainsKey("OPEN_FORM_FIELD_MOBILE")))
            {
                var firstItem = userInfoDict.FirstOrDefault(x => x.ContainsKey("OPEN_FORM_FIELD_MOBILE")).FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(firstItem.Value))
                {
                    return firstItem.Value;
                }
            }
            return defaultMobile;
        }

        /*
         * OPEN_FORM_FIELD_MOBILE -- 手机号
         * OPEN_FORM_FIELD_GENDER -- 性别
         * OPEN_FORM_FIELD_NAME -- 姓名
         * OPEN_FORM_FIELD_BIRTHDAY -- 生日（不含年份，如：01-01）
         * OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR -- 生日（含年份，如：1988-01-01）
         * OPEN_FORM_FIELD_IDCARD -- 身份证
         * OPEN_FORM_FIELD_CERT_TYPE -- 证件类型
         * OPEN_FORM_FIELD_CERT_NO -- 证件号
         * OPEN_FORM_FIELD_EMAIL -- 邮箱
         * OPEN_FORM_FIELD_ADDRESS -- 地址
         * OPEN_FORM_FIELD_CITY -- 城市
         * OPEN_FORM_FIELD_IS_STUDENT -- 是否学生认证
         * OPEN_FORM_FIELD_MEMBER_GRADE -- 会员等级
         * **/
        public static Dictionary<string, string> GetUserInfoMap() => new Dictionary<string, string>
        {
            //{ "OPEN_FORM_FIELD_MOBILE",  },
            { "OPEN_FORM_FIELD_GENDER", "Gender" },
            { "OPEN_FORM_FIELD_NAME", "UserName" },
            //{ "OPEN_FORM_FIELD_BIRTHDAY", "" },
            { "OPEN_FORM_FIELD_BIRTHDAY_WITH_YEAR", "Birthday" },
            { "OPEN_FORM_FIELD_IDCARD", "IDNum" },
            //{ "OPEN_FORM_FIELD_CERT_TYPE", "" },
            //{ "OPEN_FORM_FIELD_CERT_NO", "" },
            { "OPEN_FORM_FIELD_EMAIL", "Email" },
            { "OPEN_FORM_FIELD_ADDRESS", "Address" },
            //{ "OPEN_FORM_FIELD_CITY", "City" },
            //{ "OPEN_FORM_FIELD_IS_STUDENT", "" },
            //{ "OPEN_FORM_FIELD_MEMBER_GRADE", "" },
        };
    }
}