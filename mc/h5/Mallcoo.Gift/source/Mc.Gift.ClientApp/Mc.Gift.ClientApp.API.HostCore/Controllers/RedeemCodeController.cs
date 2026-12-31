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
        private static readonly RedisCacheBase RedisCacheBase = new RedisCacheBase();

        #region 兑换接口
        /// <summary>
        /// 兑换接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<RedeemResponse> DoRedeem(RedeemRequest request)
        {
            request.UID = UID;
            var res =  await redeemService.DoRedeem(request);
            
            return res;
        }
        #endregion
    }
}
