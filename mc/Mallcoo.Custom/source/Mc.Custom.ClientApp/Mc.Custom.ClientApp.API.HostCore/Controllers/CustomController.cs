using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Web.Http;
using Mc.Custom.ClientApp.Service;
using Mc.CacheEntity;
using Raven.Rpc.IContractModel;


namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CustomController : BaseApiController
    {
        /// <summary>
        /// 根据扫码字符串拼接url
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CustomResponse> GetScanUrl(CustomRequest request)
        {
            if (request.Type == OperType.JdScanPay)
            {
                var jdUrl = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "JdScanUrl" });
                if (jdUrl.Code == 0)
                {
                    return new CustomResponse { Code = 0, Message = "未正确配置京东扫一扫Url" };
                }
                var jdExtParam = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "JdScanExtParam" });
                if (jdExtParam.Code == 0)
                {
                    return new CustomResponse { Code = 0, Message = "未正确配置京东扫一扫固定的参数(ext)" };
                }
                return new CustomResponse { Data = string.Format("{0}?ext={1}&qrcode={2}", jdUrl.Data.ConfigValue, jdExtParam.Data.ConfigValue, request.Qrc) };
            }
            return new CustomResponse { Code = 0, Message = "当前商场暂未开通该功能" };
        }
    }
}
