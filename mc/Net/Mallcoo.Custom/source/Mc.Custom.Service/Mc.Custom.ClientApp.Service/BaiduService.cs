using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service
{
    public class BaiduService
    {
        #region 配置Key
        const string ParkSyncPaySecretConfigKey = "Baidu_Secret_ParkSyncPay";
        const string ParkSyncParkIDConfigKey = "Baidu_ParkID_ParkSyncPay";
        #endregion
        public static async Task<MQNoResultResponse> MQPayParkFee(MQPayParkFeeRequest request)
        {
            //获取百度secret
            var secretRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Data.MallID,
                ConfigKey = ParkSyncPaySecretConfigKey,
            });
            if (secretRes.Code != 1)
            {
                return new MQNoResultResponse() { Code = secretRes.Code, Message = secretRes.Message };
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UID,
            });
            if (userRes.Code != 1)
            {
                return new MQNoResultResponse() { Code = userRes.Code, Message = userRes.Message };
            }
            //获取车场ID
            var parkIDRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.Data.MallID,
                ConfigKey = ParkSyncParkIDConfigKey,
            });
            string parkId = request.Data.ParkName;
            if (parkIDRes.Code == 1)
            {
                var parkIDDic = JsonConvert.DeserializeObject<Dictionary<string, string>>(parkIDRes.Data.ConfigValue);
                if (parkIDDic != null)
                {
                    if (parkIDDic.ContainsKey(request.Data.ParkName))
                    {
                        parkId = parkIDDic[request.Data.ParkName];
                    }
                }
            }
            var anyRequest = new ContractModel.Baidu.ParkingParkSyncPayRequest()
            {
                mobile = userRes.Data.Mobile,
                plate = request.Data.PlateNo,
                park_orderid = $"{request.Data.MallID}{request.Data.Time.ToString("yyyyMMddHHmmssfff")}{Mc.Custom.Code.RandomHelper.GetCSPRNGNumberString(4)}",
                order_price = (int)(request.Data.OrderPrice * 100),
                order_discount_price = (int)(request.Data.FreeAmount * 100),
                order_status = 2,
                park_id = parkId,
                pay_time = request.Data.Time.ToSeconds(),
            };
            string jsonData = JsonConvert.SerializeObject(anyRequest);
            //加密参数
            string requestString = Mc.Custom.Code.EncryptHelper.AES128ECBEncryptBase64(jsonData, secretRes.Data.ConfigValue);
            //Url编码
            requestString = HttpUtility.UrlEncode(requestString);
            //调用3rd - ParkingApiParkSyncPay
            var trdRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.Data.MallID,
                Method = "ParkingParkSyncPay",
                Args = new List<string>()
                {
                    requestString
                }
            });
            if (trdRes.Code != 1)
            {
                return new MQNoResultResponse()
                {
                    Code = trdRes.Code,
                    Message = trdRes.Message
                };
            }

            return MQNoResultResponse.MQNoResultResponseSuccess();
        }
    }
}
