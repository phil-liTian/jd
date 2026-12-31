using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Incentive;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.BI.Param;
using Newtonsoft.Json;
using Mc.Mall.Code;
using Newtonsoft.Json.Linq;

namespace Mc.OpenPlatform.ClientApp.Service.Customization
{
    /// <summary>
    /// 定制接口相关 今年都没有访问量，所以先不翻，by wulefu 2023-11-03
    /// </summary>
    public class CustomService
    {
        ///// <summary>
        ///// 查询优惠信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public static async Task<APIResponse<bool>> GetThirdPartyDiscount(GetForJoinParam request)
        //{
        //    var response = new APIResponse<bool> { Code = (int)ClientCode.Success };
        //    var cus_res = await Mc.Custom.Client.APIClient.GetInstance.GetOrAddThirdPartyDiscountAsync(new Mc.Custom.ClientApp.Service.ContractModel.Internal.GetOrAddThirdPartyDiscountRequest
        //    {
        //        SerialNo = request.TradeSerialNo
        //    });

        //    if (cus_res.Code == 0)
        //    {
        //        response.Code = (int)ClientCode.Fail;
        //        response.Message = cus_res.Message;
        //    }
        //    return response;
        //}

        ///// <summary>
        ///// 核销
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public static async Task<APIResponse<bool>> VerifyThirdPartyDiscount(UploadConsumeParam request)
        //{
        //    var response = new APIResponse<bool> { Code = (int)ClientCode.Success };
        //    var ver_res = await Mc.Custom.Client.APIClient.GetInstance.VerifyThirdPartyOfflineDiscountAsync(new Mc.Custom.ClientApp.Service.ContractModel.Internal.VerifyThirdPartyDiscountOfflineRequest
        //    {
        //        SerialNo = request.TradeSerialNo
        //    });

        //    if (ver_res.Code == 0)
        //    {
        //        response.Code = (int)ClientCode.Fail;
        //        response.Message = ver_res.Message;
        //    }
        //    return response;
        //}

        //#region 复星集团定制接口

        ///// <summary>
        ///// 复星BI接口
        ///// </summary>
        ///// <returns></returns>
        //public static async Task<APIResponse<object>> FXBIAPI(FXBIRequestParam request, string action)
        //{
        //    var res = await Custom.Client.APIClient.GetInstance.OpenPlatformFXBI(new Custom.ClientApp.Service.ContractModel.BI.FXBIAPIRequest()
        //    {
        //        Action = action,
        //        StartDate = request.StartDate,
        //        EndDate = request.EndDate,
        //        DateType = request.DateType
        //    });

        //    if (res.Code == 1 && res.Data != null)
        //    {
        //        return new APIResponse<object>() { Code = ClientCode.Success.GetValue(), Data = res.Data };
        //    }

        //    return new APIResponse<object>()
        //    {
        //        Code = res.Code,
        //        Message = res.Message
        //    };
        //}

        //#endregion

        #region 【招商花园城（燕子矶店）】 - 客流流水数据整合呈现

        public async Task<List<PassengerFlowBIItemModel>> GetPassengerFlowBIDic(long mallid)
        {
            var result = new List<PassengerFlowBIItemModel>();
            var res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallid,
                ConfigKey = "PassengerFlowBIDic",
            });
            if (res.Code == 1)
            {
                var json = JsonConvert.DeserializeObject<JToken>(res.Data.ConfigValue);
                foreach (var item in json.Children<JProperty>())
                {
                    result.Add(new PassengerFlowBIItemModel()
                    {
                        Name = item.Name,
                        Value = item.Value.Value<string>(),
                    });
                }
            }
            return result;
        }
        public class PassengerFlowBIItemModel
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }
        #endregion
    }
}
