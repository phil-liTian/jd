using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.IMS.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.IMS.Param;

namespace Mc.OpenPlatform.ClientApp.Service.IMS
{
    /// <summary>
    /// 消费
    /// </summary>
    public class IMSConsumeService
    {
        /// <summary>
        /// 满赠追溯 1年没访问量
        /// </summary>
        private static UserService userService = new UserService();

        public async Task<APIResponse<GetConsumeRecordsResponse>> GetConsumeRecords(long mallID,GetConsumeRecordListParam param)
        {
            
            var result = new APIResponse<GetConsumeRecordsResponse>();
            GetConsumeRecordsResponse response;

            try
            {
                response = await Mc.IMS.Client.ServiceClient.GetInstance.GetConsumeRecords(new GetConsumeRecordsRequest()
                {
                    MallId = mallID,
                    Mobile = param.Mobile,
                    MemberCard = param.MallCardNo,
                    TradeID = param.TradeID,
                    EventBeginTime = param.EventBeginTime,
                    EventEndTime = param.EventEndTime,
                    PageSize = param.PageSize,
                    PageNum = param.PageIndex,
                });
            } catch (Exception  e) {
                result.Code = -1;
                result.Message = e.Message;

                return result;
            }

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }
            result.Code = 1;
            result.Data = response;
            result.Message = response.Message;


            return result;
        }

    }
}
