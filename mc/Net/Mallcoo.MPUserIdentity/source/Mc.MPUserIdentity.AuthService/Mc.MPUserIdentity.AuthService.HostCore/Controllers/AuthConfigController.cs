using Mc.MPUserIdentity.AuthService.HostCore.Filters;
using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostCore.Controllers
{
    public class AuthConfigController : BaseApiController
    {
        private static AuthConfigService authConfigSer = new AuthConfigService();

        #region 判断用户密码是否有效
        /// <summary>
        /// 判断用户密码是否有效
        /// </summary>
        /// <param name="updateDays">密码修改时间</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="authOrgType">用户类型</param>GetAuthConfigModel
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        //public ResponseModel<bool> IsPasswordEffect(int updateDays, long mallID = 0, long groupID = 0, AuthOrgType authOrgType = 0)
        public ResponseModel<bool> IsPasswordEffect(GetAuthConfigModel getAuthConfigModel)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            var isPass = authConfigSer.DeclareIsPassForceModifyPassword(updateDays: getAuthConfigModel.UpdateDays,
                 mallID: getAuthConfigModel.MallID.HasValue ? getAuthConfigModel.MallID.Value : 0,
                 groupID: getAuthConfigModel.GroupID.HasValue ? getAuthConfigModel.GroupID.Value : 0,
                 authOrgType: getAuthConfigModel.AuthOrgType);

            result.Data = isPass;
            result.Message = "";
            result.Code = CodeEnum.Success;
            return result;
        }
        #endregion
    }
}
