using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.API.HostCore.Util;
using System;
using Mc.Mall.Code;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.Util;

namespace Mc.Custom.ClientApp.Service.YuYueTianCheng
{
    /// <summary>
    /// 无锡 榆樾天成 
    /// </summary>
    public class WXYYTCService
    {

        #region  开绑卡消息订阅
        /// <summary>
        /// 开绑卡消息订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCardAsync(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UID
                });
                if (mallCard.Code != 1)
                {
                    return new MQOpenOrBindingMallCardResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var userInfo = await CommonService.GetInstance.GetUserinfo(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UID
                });
                if (userInfo.Code != 1)
                {
                    return new MQOpenOrBindingMallCardResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }

                Dictionary<string, string> dic = new Dictionary<string, string>()
                {
                    { "OpenUserID", request.Data.UID.ToString() },
                    { "NickName", userInfo.Data.NickName },
                    { "Avatar", userInfo.Data.Avatar },
                    { "Mobile", request.Data.Mobile},
                    //{ "InternationalMobileCode",""},//国际电话区号
                    { "WXOpenID", mallCard.Data.OauthID },
                    { "WXUnionID", "" },
                    { "MallCardNo", mallCard.Data.CardNo },
                    { "MallCardName", mallCard.Data.CardTitle },
                    //{ "ThirdPartyCardID", mallCard.Data.RefID },//第三方会员ID
                    //{ "ThirdPartyCardNo", userInfo.Data.ThirdCardNo },//第三方会员卡号
                    { "Score",mallCard.Data.Bonus.ToString()},
                    { "Gender",userInfo.Data.Gender_New.HasValue ? userInfo.Data.Gender_New.GetValue().ToString() : "0"},
                    { "UserCreateTime",mallCard.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "MallCardApplyTime",request.Data.ToApplyTime("yyyy-MM-dd HH:mm:ss")},
                    //{ "dataSource",((int)mallCard.Data.DataSource).ToString()},
                };
                if (!mallCard.Data.RefID.IsNullOrWhiteSpace())
                {
                    dic.Add("ThirdPartyCardID", mallCard.Data.RefID);
                }
                dic = UpdateUserInfo(dic, userInfo);

                string cardCode = "";
                var cardConfig = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
                {
                    MallID = request.Data.MallID
                });
                if (cardConfig.Code == 1)
                {
                    if (mallCard.Data.CardTypeID.HasValue)
                    {
                        cardCode = cardConfig.Data.FirstOrDefault(s => s.ID == mallCard.Data.CardTypeID.Value)?.Code;
                    }
                    else
                    {
                        cardCode = cardConfig.Data.FirstOrDefault(s => s.CardLevel == mallCard.Data.CardLevel)?.Code;
                    }
                }
                dic.Add("MallCardTypeID", cardCode);

                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "AddCustomer",
                    Args = new List<string>() { dic.ToJson() }
                });

                return new MQOpenOrBindingMallCardResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.StackTrace
                };
            }
        }
        #endregion 开绑卡消息订阅

        #region 用户注销 同步
        /// <summary>
        /// 用户注销 同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQUserLoginOff(MQUserLoginOffRequest request)
        {
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "LogoutCustomer",
                    Args = new List<string>()
                    {
                        request.Data.Mobile
                    }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion 用户注销 同步

        #region  积分变更
        /// <summary>
        /// 积分变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQBonusChange(MQBonusChangeRequest request)
        {
            try
            {
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                if (mallCardInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCardInfo.Code,
                        Message = mallCardInfo.Message
                    };
                }
                Dictionary<string, string> jsonData = new Dictionary<string, string>()
                {
                    { "time", request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "unique_id", request.Data.EventID },
                    { "user_id", request.Data.UserID.ToString() },
                    { "bonus", request.Data.GetBonus.ToString() },
                    { "bonus_type",((Mc.ClientUser.Enum.BonusAction)request.Data.BonusAction).GetDesc() }
                };
                if (!request.Data.CardNo.IsNullOrWhiteSpace())
                {
                    jsonData.Add("member_card_id", request.Data.CardNo);
                }
                if (!mallCardInfo.Data.Mobile.IsNullOrWhiteSpace())
                {
                    jsonData.Add("mobile", mallCardInfo.Data.Mobile);
                }
                if (!request.Data.RefID.IsNullOrWhiteSpace())
                {
                    jsonData.Add("order_id", request.Data.RefID);
                }
                if (!request.Data.Desc.IsNullOrWhiteSpace())
                {
                    jsonData.Add("extend1", request.Data.Desc);
                }
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "PointRecordSync",
                    Args = new List<string>() { jsonData.ToJson() }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }

        #endregion 积分变更

        #region 更新会员信息

        /// <summary>
        /// 更新会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQPerfectUserInfo(MQPerfectUserInfoRequest request)
        {
            try
            {
                if (request.Data.IsFromOpenCard)
                {
                    return new MQNoResultResponse() { Code = 1, Message = "来自开卡不同步" };
                }
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var userInfo = await CommonService.GetInstance.GetUserinfo(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID
                });
                if (userInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }

                Dictionary<string, string> dic = new Dictionary<string, string>()
                {
                    { "OpenUserID", request.Data.UserID.ToString() },
                    { "NickName", userInfo.Data.NickName },
                    { "Avatar", userInfo.Data.Avatar },
                    { "Mobile", userInfo.Data.Mobile},
                    //{ "InternationalMobileCode",""},//国际电话区号
                    { "WXOpenID", mallCard.Data.OauthID },
                    { "WXUnionID", "" },
                    { "MallCardNo", mallCard.Data.CardNo },
                    { "MallCardName", mallCard.Data.CardTitle },
                    //{ "ThirdPartyCardID", mallCard.Data.RefID },//第三方会员ID
                    //{ "ThirdPartyCardNo", userInfo.Data.ThirdCardNo },//第三方会员卡号
                    { "Score",mallCard.Data.Bonus.ToString()},
                    { "Gender",userInfo.Data.Gender_New.HasValue ? userInfo.Data.Gender_New.GetValue().ToString() : "0"},
                    { "UserCreateTime",mallCard.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "MallCardApplyTime",mallCard.Data.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    //{ "dataSource",((int)mallCard.Data.DataSource).ToString()},
                };
                if (!mallCard.Data.RefID.IsNullOrWhiteSpace())
                {
                    dic.Add("ThirdPartyCardID", mallCard.Data.RefID);
                }
                dic = UpdateUserInfo(dic, userInfo);


                string cardCode = "";
                var cardConfig = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
                {
                    MallID = request.Data.MallID
                });
                if (cardConfig.Code == 1)
                {
                    if (mallCard.Data.CardTypeID.HasValue)
                    {
                        cardCode = cardConfig.Data.FirstOrDefault(s => s.ID == mallCard.Data.CardTypeID.Value)?.Code;
                    }
                    else
                    {
                        cardCode = cardConfig.Data.FirstOrDefault(s => s.CardLevel == mallCard.Data.CardLevel)?.Code;
                    }
                }
                dic.Add("MallCardTypeID", cardCode);
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "UpdateCustomer",
                    Args = new List<string>() { dic.ToJson() }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };

            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }


        #endregion 更新会员信息


        /// <summary>
        /// 
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public static Dictionary<string, string> UpdateUserInfo(Dictionary<string, string> dic, UserGetResponse userInfo)
        {
            if (!userInfo.Data.ThirdCardNo.IsNullOrWhiteSpace())
            {
                dic.Add("ThirdPartyCardNo", userInfo.Data.ThirdCardNo);
            }
            if (!userInfo.Data.UserName.IsNullOrWhiteSpace())
            {
                dic.Add("UserName", userInfo.Data.UserName);
            }
            if (userInfo.Data.Age_New.HasValue)
            {
                dic.Add("Age", userInfo.Data.Age_New.Value.ToString());
            }
            if (userInfo.Data.Birthday.HasValue)
            {
                dic.Add("Birthday", userInfo.Data.Birthday.DateTimeToString());
            }
            if (!userInfo.Data.IDNum.IsNullOrWhiteSpace())
            {
                dic.Add("IDNum", userInfo.Data.IDNum);
            }
            if (!userInfo.Data.Email.IsNullOrWhiteSpace())
            {
                dic.Add("Email", userInfo.Data.Email);
            }
            if (userInfo.Data.Education.HasValue)
            {
                dic.Add("Education", userInfo.Data.Education.GetValue().ToString());
            }
            if (userInfo.Data.Marital.HasValue)
            {
                dic.Add("Marital", userInfo.Data.Marital.GetValue().ToString());
            }
            if (userInfo.Data.HasChildren.HasValue)
            {
                dic.Add("HasChildren", userInfo.Data.HasChildren.GetValue().ToString());
            }
            if (userInfo.Data.ChildrenCount_New.HasValue)
            {
                dic.Add("ChildrenCount", userInfo.Data.ChildrenCount_New.Value.ToString());
            }
            if (userInfo.Data.ProvincialAreas != null)
            {
                dic.Add("ProvincialAreas", userInfo.Data.ProvincialAreas.ToString());
            }
            if (!userInfo.Data.Address.IsNullOrWhiteSpace())
            {
                dic.Add("Address", userInfo.Data.Address);
            }
            if (!userInfo.Data.Business.IsNullOrWhiteSpace())
            {
                dic.Add("Business", userInfo.Data.Business);
            }
            if (userInfo.Data.Income.HasValue)
            {
                dic.Add("Income", userInfo.Data.Income.GetValue().ToString());
            }
            if (userInfo.Data.Conveyance.HasValue)
            {
                dic.Add("Conveyance", userInfo.Data.Conveyance.GetValue().ToString());
            }
            if (!userInfo.Data.Wechat.IsNullOrWhiteSpace())
            {
                dic.Add("Wechat", userInfo.Data.Wechat);
            }
            if (!userInfo.Data.Reference.IsNullOrWhiteSpace())
            {
                dic.Add("Reference", userInfo.Data.Reference);
            }
            if (userInfo.Data.HobbyList != null)
            {
                dic.Add("HobbyList", string.Join(",", userInfo.Data.HobbyList.Select(s => s.GetValue().ToString())));
            }
            if (userInfo.Data.IsPostal_New.HasValue)
            {
                dic.Add("IsPostal", userInfo.Data.IsPostal_New.Value.ToString());
            }
            if (userInfo.Data.FocusInfoList != null)
            {
                dic.Add("FocusInfoList", string.Join(",", userInfo.Data.FocusInfoList.Select(s => s.GetValue().ToString())));
            }
            if (userInfo.Data.AcceptInfoTypeList != null)
            {
                dic.Add("AcceptInfoTypeList", string.Join(",", userInfo.Data.AcceptInfoTypeList.Select(s => s.GetValue().ToString())));
            }
            if (userInfo.Data.ShoppingInterestList != null)
            {
                dic.Add("ShoppingInterestList", string.Join(",", userInfo.Data.ShoppingInterestList.Select(s => s.GetValue().ToString())));
            }
            if (userInfo.Data.ActiveInterestList != null)
            {
                dic.Add("ActiveInterestList", string.Join(",", userInfo.Data.ActiveInterestList.Select(s => s.GetValue().ToString())));
            }
            if (!userInfo.Data.CarNO.IsNullOrWhiteSpace())
            {
                dic.Add("CarNO", userInfo.Data.CarNO);
            }
            if (!userInfo.Data.InviteCode.IsNullOrWhiteSpace())
            {
                dic.Add("InviteCode", userInfo.Data.InviteCode);
            }
            if (!userInfo.Data.Remark1.IsNullOrWhiteSpace())
            {
                dic.Add("extend1", userInfo.Data.Remark1);
            }
            if (!userInfo.Data.Remark2.IsNullOrWhiteSpace())
            {
                dic.Add("extend2", userInfo.Data.Remark2);
            }
            if (!userInfo.Data.Remark3.IsNullOrWhiteSpace())
            {
                dic.Add("extend3", userInfo.Data.Remark3);
            }
            if (!userInfo.Data.Remark4.IsNullOrWhiteSpace())
            {
                dic.Add("extend4", userInfo.Data.Remark4);
            }
            if (!userInfo.Data.Remark5.IsNullOrWhiteSpace())
            {
                dic.Add("extend5", userInfo.Data.Remark5);
            }
            if (!userInfo.Data.Remark6.IsNullOrWhiteSpace())
            {
                dic.Add("extend6", userInfo.Data.Remark6);
            }
            if (!userInfo.Data.Remark7.IsNullOrWhiteSpace())
            {
                dic.Add("extend7", userInfo.Data.Remark7);
            }
            if (!userInfo.Data.Remark8.IsNullOrWhiteSpace())
            {
                dic.Add("extend8", userInfo.Data.Remark8);
            }
            if (!userInfo.Data.Remark9.IsNullOrWhiteSpace())
            {
                dic.Add("extend9", userInfo.Data.Remark9);
            }
            if (!userInfo.Data.Remark10.IsNullOrWhiteSpace())
            {
                dic.Add("extend10", userInfo.Data.Remark10);
            }
            if (!userInfo.Data.Remark11.IsNullOrWhiteSpace())
            {
                dic.Add("extend11", userInfo.Data.Remark11);
            }
            if (!userInfo.Data.Remark12.IsNullOrWhiteSpace())
            {
                dic.Add("extend12", userInfo.Data.Remark12);
            }
            if (!userInfo.Data.Remark13.IsNullOrWhiteSpace())
            {
                dic.Add("extend13", userInfo.Data.Remark13);
            }
            if (!userInfo.Data.Remark14.IsNullOrWhiteSpace())
            {
                dic.Add("extend14", userInfo.Data.Remark14);
            }
            if (!userInfo.Data.Remark15.IsNullOrWhiteSpace())
            {
                dic.Add("extend15", userInfo.Data.Remark15);
            }
            if (!userInfo.Data.Remark16.IsNullOrWhiteSpace())
            {
                dic.Add("extend16", userInfo.Data.Remark16);
            }
            if (!userInfo.Data.Remark17.IsNullOrWhiteSpace())
            {
                dic.Add("extend17", userInfo.Data.Remark17);
            }
            if (!userInfo.Data.Remark18.IsNullOrWhiteSpace())
            {
                dic.Add("extend18", userInfo.Data.Remark18);
            }
            if (!userInfo.Data.Remark19.IsNullOrWhiteSpace())
            {
                dic.Add("extend19", userInfo.Data.Remark19);
            }
            if (!userInfo.Data.Remark20.IsNullOrWhiteSpace())
            {
                dic.Add("extend20", userInfo.Data.Remark20);
            }
            return dic;
        }
    }
}
