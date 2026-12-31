using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 商家排号
    /// </summary>
    public class ShopCateringConfigService
    {
        private readonly ShopCateringConfigRepo sccRepo;
        private readonly MallQueueConfigRepo mqcRepo;

        public ShopCateringConfigService(ShopCateringConfigRepo sccRepo, MallQueueConfigRepo mqcRepo)
        {
            this.sccRepo = sccRepo;
            this.mqcRepo = mqcRepo;
        }


        /// <summary>
        /// 根据mallid和shopid获取商家排号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopCateringConfigResponse> GetByMallIDAndShopID(GetShopCateringConfigRequest request)
        {
            GetShopCateringConfigResponse result = new GetShopCateringConfigResponse();
            var res = await sccRepo.GetByMallIDAndShopID(request.MallID, request.ShopID);
            if (res == null)
            {
                result.Code = 0;
                result.Message = "商户未设置餐饮配置";
                return result;
            }
            var mqc = await mqcRepo.GetAsync(m => m.MallID == request.MallID);
            if (mqc == null)
            {
                result.Code = 0;
                result.Message = "商场未设置餐饮配置";
                return result;
            }

            result.Data = new ShopCateringConfigModel { HasBook = mqc.IsBook && res.IsBook, HasQueue = mqc.IsQueueUp && res.IsQueueUp, HasOrderDishes = mqc.IsOrderDishes && res.IsOrderDishes };
            return result;
        }
    }
}
