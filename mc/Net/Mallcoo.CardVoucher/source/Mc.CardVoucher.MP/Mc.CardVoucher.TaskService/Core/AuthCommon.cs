using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Core
{
    public class AuthCommon
    {
        #region GetInstance
        private static Lazy<AuthCommon> _lazy = new Lazy<AuthCommon>(() => { return new AuthCommon(); });
        public static AuthCommon GetInstance => _lazy.Value;
        private AuthCommon() { }
        #endregion


        #region 验证用户是否有导出敏感数据的权限
        /// <summary>
        /// 验证用户是否有导出敏感数据的权限
        /// </summary>
        /// <param name="userID">导出操作的用户ID</param>
        /// <returns></returns>
        public Tuple<bool, string> SensitiveDataExportCheck(long userID)
        {
            string errMsg = string.Empty;
            bool havaSensitiveDataExport = false;
            try
            {
                //判断当前导出用户是否有 导出敏感数据 的权限
                havaSensitiveDataExport = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.AppointHavePermission(userID, ConfigHelper.SensitiveDataExportPermission, ConfigHelper.MPStandardEditionSiteID);
            }
            catch (Exception ex)
            {
                errMsg = string.Format("验证用户权限异常（{0}）", ex.Message);
                //Mc.Log.Log4Helper.GetInstance.Error("SensitiveDataExportCheck error：{0}", ex);
            }

            return new Tuple<bool, string>(havaSensitiveDataExport, errMsg);
        }
        #endregion

        #region 根据用户ID获取其对应的后台用户信息
        /// <summary>
        /// 根据用户ID获取其对应的后台用户信息
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public CMSUserSModel GetCmsUserByID(long userID)
        {
            return Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(userID);
        }
        #endregion
    }
}
