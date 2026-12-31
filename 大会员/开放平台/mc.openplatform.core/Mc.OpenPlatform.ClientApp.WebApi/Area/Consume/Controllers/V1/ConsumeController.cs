using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Consume.Param;
using Mc.OpenPlatform.ClientApp.Service.Consume;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Consume.Controllers.V1
{
    /// <summary>
    /// 消费
    /// </summary>
    [Route("Consume/v1")]
    public class ConsumeController : BaseController
    {

        private static ConsumeService consumeService = new ConsumeService();
        private static ShopService shopService = new ShopService();

        /// <summary>
        /// 消费数据通知 单日1600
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
            if (string.IsNullOrEmpty(param.TransID) || param.Amount <= 0 || param.TradeTime==null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            //没有传入商户时
            if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
                return ResponseBuilder.Create(ClientCode.ParamsError);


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

            result = await consumeService.DataInform(basicInfo, param);

            return result;
        }


        [HttpPost]
        [Route("Data/Inform/NotIncentive")]
        public async Task<APIResponse> DataInformNotIncentive([FromBody] DataInformNotIncentiveParam param)
        {

            var result = new APIResponse();
            //if (param == null)
            //    return ResponseBuilder.Create(ClientCode.ParamsError);
            ////
            //if (string.IsNullOrEmpty(param.TransID) || param.Amount <= 0 || param.TradeTime == null)
            //    return ResponseBuilder.Create(ClientCode.ParamsError);

            ////没有传入商户时
            //if (!param.McShopID.HasValue && string.IsNullOrEmpty(param.CrmShopID) && string.IsNullOrEmpty(param.DevShopID))
            //    return ResponseBuilder.Create(ClientCode.ParamsError);


            //result.Data = param;
            return result;
        }

    }
}
