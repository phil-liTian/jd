using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Web.Http;
using Mc.Custom.ClientApp.Service;
using Mc.CacheEntity;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.ContractModel.ZDGC;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 置地广场
    /// </summary>
    public class ZDGCController : BaseApiController
    {
        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <param></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> GetCode(SendCodeRequest request)
        {
            return await ZDGCService.GetCode(request);
        }
        /// <summary>
        /// 验证是否是业主
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> CheckOwner(BaseMallIdRequest request)
        {
            return await ZDGCService.CheckOwner(request, UID);
        }
        /// <summary>
        /// 绑定业主
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OwnerUser>> BindOwner(BindOwnerRequest request)
        {
            return await ZDGCService.BindOwner(request, UID, true);
        }

        /// <summary>
        /// 会员手机号-绑定业主
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<OwnerUser>> BindOwnerByMember(BindOwnerRequest request)
        {
            return await ZDGCService.BindOwner(request, UID, false);
        }

        #region 客户经理券同步
        /// <summary>
        /// 客户经理券同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CustomerManagerForMemberCouponSync(BaseMallIdRequest request)
        {
            return await ZDGCService.CustomerManagerForMemberCouponSync(request);
        }
        #endregion
    }
}
