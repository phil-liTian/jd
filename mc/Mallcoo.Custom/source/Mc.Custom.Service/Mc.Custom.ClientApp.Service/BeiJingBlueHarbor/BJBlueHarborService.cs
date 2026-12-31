
using Mc.Custom.ClientApp.Service.ContractModel.BeiJingBlueHarbor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;

namespace Mc.Custom.ClientApp.Service.BeiJingBlueHarbor
{
    public class BJBlueHarborService
    {
        public static async Task<ResponseModel<string>> getTradeIdByQrCodeUrl(GetTradeIDRequest request)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Code = 1 };
            try
            {
                if (string.IsNullOrEmpty(request.QrCodeUrl))
                {
                    response.Code = 0;
                    response.Message = "请传入小票地址";
                    return response;
                }
                var param = new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "getTradeIdByQrCodeUrl",
                    Args = new List<string>() { request.QrCodeUrl }
                };
                var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(param)).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                response.Data = result.Data;
                return response;

            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }

        }
    }
}
