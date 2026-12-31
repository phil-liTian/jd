using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Consume.Param;
using Mc.OpenPlatform.ClientApp.Service.Consume;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Consume.Controllers.V2
{
    /// <summary>
    /// 消费
    /// </summary>
    [Route("Consume/v2")]
    public class ConsumeV2Controller : BaseController
    {

        private static ConsumeServiceV2 consumeServiceV2 = new ConsumeServiceV2();
        private static ShopService shopService = new ShopService();

        /// <summary>
        /// 消费数据通知 单日800
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Data/Inform")]
        public async Task<APIResponse> DataInform([FromBody]DataInformParam param)
        {
            var result = new APIResponse();

            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            //
            if (string.IsNullOrEmpty(param.TransID) || param.PayAmount < 0 || param.TradeTime==null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            //没有传入商户时
            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (param.TotalAmount < 0 || param.PromotionAmount < 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "订单总金额或优惠总金额格式错误");
            }

            var consumePromotionList = param.ConsumePromotionList;
            if (consumePromotionList != null && consumePromotionList.Count > 0)
            {
                foreach (var item in consumePromotionList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create(ClientCode.ParamsError, "优惠明细列表优惠金额格式错误");
                    }
                }
            }

            var consumePayList = param.ConsumePayList;
            if (consumePayList != null && consumePayList.Count > 0)
            {
                foreach (var item in consumePayList)
                {
                    if (item.Amount <= 0)
                    {
                        return ResponseBuilder.Create(ClientCode.ParamsError, "付费明细列表优惠金额格式错误");
                    }
                }
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var sid = await shopService.GetShopID(basicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, basicInfo.DevID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：未找到相关商家";
                return result;
            }

            param.McShopID = sid;

            result = await consumeServiceV2.DataInform(basicInfo, param);

            return result;
        }

    }
}
