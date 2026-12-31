using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MemberPlus;
using Mc.Mall.Code;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class MemberPlusService
    {
        public async static Task<MemberPlusChangeStatusResponse> MemberPlusChangeStatus(MemberPlusChangeStatusRequest request)
        {
            var result = new MemberPlusChangeStatusResponse();
            var userInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Data.Mallid,
                UID = request.Data.Userid
            });
            if (userInfoResult.Code != 1)
            {
                result.Code = 0;
                result.Message = userInfoResult.Message;
                return result;
            }
            switch (request.MallType)
            {
                case "XLC":
                    return await XLCService.MemberPlusChangeStatus(request.Data, userInfoResult.Data);
                case "CYDYC":
                    return await CYDYCService.MemberPlusChangeStatus(request.Data, userInfoResult.Data);
                case "SHDYC":
                    return await SHDYCMemberPlusChangeStatus(request.Data, userInfoResult.Data);
            }
            return new MemberPlusChangeStatusResponse() { Code = 0, Message = "未配置付费会员状态变更事件" };
        }

        public static async Task<GetMemberPlusInfoResponse> GetMemberPlusInfo(GetMemberPlusInfoRequest request)
        {
            if (request == null)
            {
                return new GetMemberPlusInfoResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            var member = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (member.Code == (int)CodeEnum.Success)
            {
                switch (member.Data.MemberPlusStatus)
                {
                    case MemberPro.Code.Common.MemberPlusStatusC.Never:
                        return new GetMemberPlusInfoResponse() { Code = (int)MemberPro.Code.CodeEnum.MemberPlusNotFound, Message = MemberPro.Code.CodeEnum.MemberPlusNotFound.GetDesc() };
                    case MemberPro.Code.Common.MemberPlusStatusC.Take_Effect:

                        var idNumber = member.Data.IDNumber;
                        if (!string.IsNullOrEmpty(member.Data.IDNumber) && member.Data.IDNumber.Length >= 15)
                        {
                            if (member.Data.IDNumber.Length == 18)
                            {
                                idNumber = member.Data.IDNumber.Substring(0, 3) + "***********" + member.Data.IDNumber.Substring(14, 4);

                            }
                            else if (member.Data.IDNumber.Length == 15)
                            {
                                idNumber = member.Data.IDNumber.Substring(0, 3) + "********" + member.Data.IDNumber.Substring(11, 4);

                            }
                        }
                        return new GetMemberPlusInfoResponse()
                        {
                            Data = new MemberPlusInfo()
                            {
                                Mobile = (!string.IsNullOrEmpty(member.Data.Mobile) && member.Data.Mobile.Length == 11) ? member.Data.Mobile.Substring(0, 3) + "****" + member.Data.Mobile.Substring(7, 4) : "",
                                RealName = member.Data.RealName,
                                IDNumber = idNumber,
                                EnableTime = member.Data.EnableTime,
                                ExpireTime = member.Data.ExpireTime,
                                FirstBuyTime = member.Data.FirstBuyTime,
                                MemberPlusStatus = (int)member.Data.MemberPlusStatus
                            }
                        };
                    case MemberPro.Code.Common.MemberPlusStatusC.Expire:
                        //已过期
                        return new GetMemberPlusInfoResponse() { Code = (int)MemberPro.Code.CodeEnum.MemberPlusNotFound, Message = MemberPro.Code.CodeEnum.MemberPlusNotFound.GetDesc() };
                    case MemberPro.Code.Common.MemberPlusStatusC.Freeze:
                        return new GetMemberPlusInfoResponse() { Code = (int)MemberPro.Code.CodeEnum.MemberPlusFreeze, Message = MemberPro.Code.CodeEnum.MemberPlusFreeze.GetDesc() };
                    default:
                        return new GetMemberPlusInfoResponse() { Code = (int)MemberPro.Code.CodeEnum.DataIsError, Message = MemberPro.Code.CodeEnum.DataIsError.GetDesc() };
                }
            }
            else
            {
                return new GetMemberPlusInfoResponse() { Code = member.Code, Message = member.Message };
            }
        }


        /// <summary>
        /// 上海大悦城付费会员状态更新
        /// </summary>
        /// <returns></returns>
        public static async Task<MemberPlusChangeStatusResponse> SHDYCMemberPlusChangeStatus(MemberPlusChangeStatusModel request, ClientUser.Service.ContractModel.UserCModel userInfo = null)
        {
            var result = new MemberPlusChangeStatusResponse();
            if (userInfo == null)
            {
                var userInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.Mallid,
                    UID = request.Userid
                });
                if (userInfoResult.Code != 1)
                {
                    result.Code = 0;
                    result.Message = userInfoResult.Message;
                    return result;
                }
                userInfo = userInfoResult.Data;
            }

            var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
            {
                MallID = request.Mallid,
                ConfigKey = "Shdyc_MemberPlusChange"
            });
            if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
            {
                List<int> Add = new List<int>() { 1, 2, 6, 4 };
                List<int> Del = new List<int>() { 3, 5, 10 };

                if (mallExtentionConfig.Data.ConfigValue == "1")
                {
                    var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.Mallid,
                        UserID = request.Userid
                    });
                    if (mallCard.Code != 1 || mallCard.Data == null)
                    {
                        result.Code = mallCard.Code;
                        result.Message = mallCard.Message;
                        return result;
                    }
                    var status = "";
                    if (Add.Contains(request.ChangeType))
                    {
                        status = "1";
                    }
                    if (Del.Contains(request.ChangeType))
                    {
                        status = "-1";
                    }
                    if (!string.IsNullOrEmpty(status))
                    {
                        var res = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                        {
                            MallID = request.Mallid,
                            Method = "MemberPlusChangeStatus",
                            Args = new List<string>() { mallCard.Data.CardNo + "," + status }
                        })).ConfigureAwait(false);
                        result.Code = res.Code;
                        result.Message = res.Message;
                        return result;
                    }
                }
            }

            var requestModel = new { mallId = "000001", request.RequestId, stringCardid = "", stringMobile = userInfo.Mobile, stringCardNo = "", stringChangeType = request.ChangeType, stringEventTime = request.EventTime.ToUnixTimestamp(), stringFirstBuyTime = request.FirstBuyTime.ToUnixTimestamp(), stringExpireTime = request.ExpireTime.ToUnixTimestamp(), stringDesc = request.Desc };
            if (request.ChangeType == 7)
            {
                result.Code = 7;
                result.Message = "无需更新付费会员卡信息";
                return result;
            }
            var anyResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(request.Mallid, "MembershipChange", new List<string>() { JsonConvert.SerializeObject(requestModel) })).ConfigureAwait(false);
            if (anyResult.m != 1)
            {
                result.Code = 0;
                result.Message = anyResult._e;
            }
            return result;
        }
    }
}
