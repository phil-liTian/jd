using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.NY;
using Mc.Custom.Code;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class NYService
    {
        public async Task<NYSalesOfFlowNOResponse> WSConvertMemSignupMethod(NYSalesOfFlowNORequest flowNORequest)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = flowNORequest.MallID,
                UserID = flowNORequest.UID
            });

            if (cardRes.Code != 1)
            {
                return new NYSalesOfFlowNOResponse()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = flowNORequest.MallID,
                Method = "GetSalesOfFlowNO",
                Args = new List<string> { flowNORequest.ShopsID, flowNORequest.FlowNO, flowNORequest.SalesTime }
            })).ConfigureAwait(false);


            if (member.Code == -1)
            {
                return new NYSalesOfFlowNOResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            if (member.Code != (int)CodeEnum.Success)
            {
                return new NYSalesOfFlowNOResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }
            string jsonret = member.Data.GetXmlString("GetSalesOfFlowNOResult");
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<NYSalesOfFlowNOModel>(jsonret);

            if (bindResObj.returnCode != "00")
            {
                if (bindResObj.returnCode == "01")
                {
                    return new NYSalesOfFlowNOResponse()
                    {
                        Code = -int.Parse(bindResObj.returnCode),
                        Message = bindResObj.errorMsg
                    };
                }
                else
                {
                    return new NYSalesOfFlowNOResponse()
                    {
                        Code = int.Parse(bindResObj.returnCode),
                        Message = bindResObj.errorMsg
                    };
                }
            }

            return new NYSalesOfFlowNOResponse { Code = 1, Message = member.Message };
        }
    }
}
