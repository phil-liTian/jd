using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Custom.ClientApp.Service
{
    public class CDDYCService
    {
        //成都大悦城  积分抵现
        public async Task<GetQRCodeResponse> GetQRCode(GetQRCodeRequest request)
        {

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });

            if (cardRes.Code != 1)
            {
                return new GetQRCodeResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GenerateQRCode",
                Args = new List<string> { cardRes.Data.CardNo }
            })).ConfigureAwait(false);


            if (member.Code == -1)
                return new GetQRCodeResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

            if (member.Code != (int)CodeEnum.Success)
                return new GetQRCodeResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };


            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<GenerateQRCodeModel>(member.Data);


            if (bindResObj.result_code != 0)
            {
                return new GetQRCodeResponse
                {
                    Code = 0,
                    Message = bindResObj.result_msg
                };
            }

            return new GetQRCodeResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }
    }
}
