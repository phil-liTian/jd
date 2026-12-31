using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.GYYSFZ;
using Mc.Custom.ClientApp.Service.ContractModel.NXYXC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class GYYSFZController : BaseApiController
    {
        private GYYSFZService gyysfzService => new GYYSFZService();

        /// <summary>
        /// 获取商场卡等级对应的折扣信息列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        [HttpPost]
        public async Task<DiscountConfigResponse> GetDiscountConfigByMallID(DiscountConfigRequest request)
        {

            var res = await gyysfzService.GetDiscountConfigByMallID(request);
            return res;
        }
        /// <summary>
        /// 根据手机号或卡号查询对应卡级和折扣率
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        ///        
        [HttpPost]
        public async Task<DiscountInfoResponse> GetDiscountConfigByMemberInfo(DiscountConfigRequest request)
        {
            var res = await gyysfzService.GetDiscountConfigByMemberInfo(request);
            return res;
        }


        public async Task<Service.ContractModel.ResponseModel> IbdbotsQRLogin(IbdbotsQRLoginRequest request)
        {
            return await GYYSFZService.IbdbotsQRLogin(request);
        }

        #region 南翔印象城 根据商户ID 获取 折扣信息
        /// <summary>
        /// 南翔印象城 根据商户ID 获取 折扣信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        ///        
        [HttpPost]
        public async Task<ShopDiscountInfoResponse> GetDiscountConfigByShopID(GetShopDiscountConfigRequest request)
        {
            var res = await gyysfzService.GetDiscountConfigByShopID(request);
            return res;
        }
        #endregion
    }
}
