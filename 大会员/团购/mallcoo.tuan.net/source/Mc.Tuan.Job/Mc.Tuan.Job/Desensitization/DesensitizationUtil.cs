using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Job.Desensitization
{
    /// <summary>
    /// 脱敏展示方法
    /// </summary>
    public class DesensitizationUtil
    {
        public static DesensitizationModel GetUserDesensitization(long userID)
        {
            var desensitizationModel = new DesensitizationModel();
            var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(userID);
            if (cmsUser.ID > 0 && cmsUser.DataPermission != null && cmsUser.DataPermission.IsSensitiveFieldControl &&
                cmsUser.DataPermission.IsSensitiveFieldExport && cmsUser.DataPermission.SensitiveFieldNameList != null &&
                cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                bool isSName = false;
                bool isSIdCardNumber = false;
                bool isSMobile = false;
                bool isSHomeAddress = false;
                bool isSEmail = false;
                bool isSCarNumber = false;
                bool isNickName = false;
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Name"))
                {
                    isSName = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("IdCardNumber"))
                {
                    isSIdCardNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                {
                    isSMobile = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("HomeAddress"))
                {
                    isSHomeAddress = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                {
                    isSEmail = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("CarNumber"))
                {
                    isSCarNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("NickName"))
                {
                    isNickName = true;
                }
                desensitizationModel = new DesensitizationModel
                {
                    IsSName = isSName,
                    IsSIdCardNumber = isSIdCardNumber,
                    IsSMobile = isSMobile,
                    IsSHomeAddress = isSHomeAddress,
                    IsSEmail = isSEmail,
                    IsSCarNumber = isSCarNumber,
                    IsNickName = isNickName
                };
            }

            return desensitizationModel;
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
               
            }
            return value;
        }
    }
}
