using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class DRCService
    {
        public static async Task<MQUserMobileChangeResponse> MQUserMobileChange(MQUserMobileChangeRequest request) {
            #region 获取外部编号
            var mallCardReq = new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.Data.MallID, UserID = request.Data.UserID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                return new MQUserMobileChangeResponse()
                {
                    Code = mallCardRes.Code,
                    Message = mallCardRes.Message
                };
            }
            #endregion
            var ModifyMobileRes = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.Data.MallID,
                Method = "ModifyMobile",
                Args = new List<string> { mallCardRes.Data.RefID, request.Data.NewMobile }
            })).ConfigureAwait(false);
            return new MQUserMobileChangeResponse()
            {

                Code = ModifyMobileRes.Code,
                Message = $"{ModifyMobileRes.Message}:{ModifyMobileRes.Data}"
            };
        }
    }
}
