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
    public class ShopConfigService
    {
        private readonly ShopConfigRepo scRepo;

        public ShopConfigService(ShopConfigRepo scRepo)
        {
            this.scRepo = scRepo;
        }

        /// <summary>
        /// 根据mallid和shopid获取商户配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopConfigResponse> GetByMallIDAndShopID(GetShopConfigRequest request)
        {
            GetShopConfigResponse result = new GetShopConfigResponse();
            result.Data = new ShopConfigModel();
            var item = await scRepo.GetByMallIDAndShopID(request.MallID, request.ShopID);
            if (item == null)
            {
                result.Code = CodeEnum.ShopNotNormal.GetValue();
                result.Message = CodeEnum.ShopNotNormal.GetDesc();
                return result;
            }
            result.Data= ModelConverter.ConvertObject<ShopConfig, ShopConfigModel>(item);
            return result;
        }
    }
}
