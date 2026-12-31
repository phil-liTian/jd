using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.API.HostCore.Filter;
using Mc.Gift.ClientApp.API.HostCore.Util;
using Mc.Redeem.ClientApp.Service;
using Mc.Redeem.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Gift.ClientApp.API.HostCore.Controllers
{
    public class RedeemCodeController : BaseApiController
    {
        private static RedeemService redeemService = new RedeemService();
        #region 兑换接口
        /// <summary>
        /// 兑换接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<RedeemResponse> DoRedeem(RedeemRequest request)
        {
            request.UID = UID;
            var res =  await redeemService.DoRedeem(request);

            return res;
        }
        #endregion

        #region  配置
        /// <summary>
        /// 获取全局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RedeemConfigResponse> GetRedeemCodeConfig(RedeemConfigRequest request)
        {
            return await redeemService.GetRedeemCodeConfig(request);
        }
        #endregion

        #region 兑换记录
        /// <summary>
        /// 获取兑换记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<RedeemRecordResponse> GetRedeemRecords(RedeemRecordRequest request)
        {
            request.UID = UID;
            return await redeemService.GetRedeemRecords(request);
        }
        #endregion
    }
}
