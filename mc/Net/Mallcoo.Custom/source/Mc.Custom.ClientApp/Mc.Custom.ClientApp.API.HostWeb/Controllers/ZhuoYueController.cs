using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Zhuoyue;
using Mc.Custom.ClientApp.Service.ZhuoYue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class ZhuoYueController : BaseController<ZhuoYueExchangeLogService>
    {
        class ZhuoYue_UseCouponConf
        {
            public string VoucherID { get; set; }
            public long MallID { get; set; }
            public long OperatorID { get; set; }
            public string OperatorName { get; set; }
            public string APPID { get; set; }
            public string pubkey { get; set; }
            public string priKey { get; set; }
        }
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Tuple<bool, string>>> exchangecode(exchangecodeRequest request)
        {
            Tuple<bool, string> tuple = null;
            var log  = new Entity.ZhuoYueGroup.ZhuoYueExchangeLog()
            {
                ReceiptNo = request.ReceiptNo,
                ShipmentsStatus = request.ShipmentsStatus,
                TID = request.TID,
                VoucherCode = request.VoucherCode,
                VoucherID = request.VoucherID,
            };
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10000,
                ConfigKey = "ZhuoYue_UseCouponConf"
            });
            if (config.Code == 1 && config.Data != null && !string.IsNullOrEmpty(config.Data.ConfigValue))
            {
                var conf = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ZhuoYue_UseCouponConf>>(config.Data.ConfigValue);
                var c = conf.FirstOrDefault(x => x.VoucherID == request.VoucherID);
                if (c != null)
                {
                    log.MallID = c.MallID;
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.UseCoupon_OP(new Coupon.API.ContractModel.DTO.V1.OpenAPI.UseCouponParam()
                    {
                        MallID = c.MallID,
                        OperatorID = c.OperatorID,
                        OperatorName = c.OperatorName,
                        OrderNo = request.ReceiptNo,
                        POSID = request.TID,
                        ThirdOperator = c.OperatorName,
                        VCode = request.VoucherCode,
                        Verification = CouponCenter.Enum.VerificationType.MallVerification
                    });
                    if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        tuple = new Tuple<bool, string>(true, "SUCCESS");
                    }
                    else
                    {
                        tuple = new Tuple<bool, string>(false, result.Message);
                    }
                }
                else
                {
                    tuple = new Tuple<bool, string>(false, $"未找到{request.VoucherID}的配置信息");
                }
            }
            else
            {
                tuple = new Tuple<bool, string>(false, "未找到配置信息");
            }
            log.Result = tuple.Item1;
            log.Msg = tuple.Item2;
            Task.Run(() =>
            {
                baseBusiness.AddLog(log);
            });
            return new Service.ContractModel.ResponseModel<Tuple<bool, string>>()
            {
                Code = 1,
                Data = tuple
            };
        }
    }
}
