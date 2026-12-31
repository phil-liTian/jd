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
    public class ShopQueueConfigService
    {
        private readonly ShopQueueConfigRepo sqcRepo;

        public ShopQueueConfigService(ShopQueueConfigRepo sqcRepo)
        {
            this.sqcRepo = sqcRepo;
        }

        /// <summary>
        /// 根据mallid和shopid获取商家排号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopQueueConfigResponse> GetByMallIDAndShopID(GetShopQueueConfigRequest request)
        {
            GetShopQueueConfigResponse result = new GetShopQueueConfigResponse();
            var res = await sqcRepo.GetByMallIDAndShopID(request.MallID, request.ShopID);
            if (res == null)
            {
                result.Code = CodeEnum.ShopQueueIsNull.GetValue();
                result.Message = CodeEnum.ShopQueueIsNull.GetDesc();
                return result;
            }
            result.Data = ModelConverter.ConvertObject<ShopQueueConfig, ShopQueueConfigModel>(res);
            return result;
        }
    }
}
