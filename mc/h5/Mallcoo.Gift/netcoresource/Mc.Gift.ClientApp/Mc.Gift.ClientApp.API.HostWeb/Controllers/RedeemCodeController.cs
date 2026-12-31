using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.API.HostCore.Util;
using Mc.Redeem.ClientApp.Service;
using Mc.Redeem.ClientApp.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;
using Mc.Mobile.API.Util.Filters;

namespace Mc.Gift.ClientApp.API.HostCore.Controllers
{
    public class RedeemCodeController : BaseApiController
    {
        private  RedeemService _redeemService ;
        public RedeemCodeController(RedeemService redeemService) {
            this._redeemService = redeemService;
        }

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
            var res =  await _redeemService.DoRedeem(request);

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
            return await _redeemService.GetRedeemCodeConfig(request);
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
            return await _redeemService.GetRedeemRecords(request);
        }
        #endregion
    }
}
