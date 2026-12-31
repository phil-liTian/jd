using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 恒泰 手机号变更
    /// </summary>
    public class UserMobileChangeService
    {
        /// <summary>
        /// 恒泰 手机号变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQUserMobileChangeResponse> UserMobileChange_HengTaiGroup(MQUserMobileChangeRequest request)
        {
            try
            {
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQUserMobileChangeResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID
                });
                if (userInfo.Code != 1)
                {
                    return new MQUserMobileChangeResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }
                ProvincialAreasModel provincialAreas = new ProvincialAreasModel();
                string email = "";
                if (userInfo.Data != null)
                {
                    if (userInfo.Data.ProvincialAreas != null && !userInfo.Data.ProvincialAreas.ToString().IsNullOrWhiteSpace())
                    {
                        provincialAreas = userInfo.Data.ProvincialAreas.ToString().ToObject<ProvincialAreasModel>();
                    }
                    email = userInfo.Data.Email.ToNullTrim();
                }
                // 查询会员所属店铺
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = "HengTaiGroup_MallCardShop"
                });
                string cmmkt = "";
                if (mallExtention.Code == 1 && mallExtention.Data != null)
                {
                    cmmkt = mallExtention.Data.ConfigValue;
                }
                var memberCardConfig = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = request.Data.MallID
                });
                if (memberCardConfig.Code != 1 || memberCardConfig.Data == null)
                {
                    return new MQUserMobileChangeResponse()
                    {
                        Code = memberCardConfig.Code,
                        Message = memberCardConfig.Message
                    };
                }
                string CardLevel = "";
                if (memberCardConfig.Data.Any())
                {
                    CardLevel = memberCardConfig.Data.FirstOrDefault(f => f.ID == mallCard.Data.CardTypeID.ToLong())?.Code;
                }
                var openMallCard = mallCard.Data;
                string refid = openMallCard.RefID.IsNullOrWhiteSpace() ? openMallCard.CardNo : openMallCard.RefID;
                var json = new
                {
                    channel_id = "MC",
                    batch_register = new List<object>()
                    {
                        new {
                            custid=refid,
                            cid=refid,
                            cust_type=CardLevel,
                            cmmobile1=openMallCard.Mobile,
                            cmmobile2=request.Data.NewMobile,
                            cmmkt=cmmkt,
                            mktid=cmmkt,
                            reg_method="2",
                            reg_keyword=openMallCard.Mobile,
                            cmidtype=userInfo.Data.CredentialsType.ToCredentialsType("6","1","5","2","6","6","6","6"),
                            cmidno=userInfo.Data.Credentials.ToNullTrim(refid),
                            cmname=userInfo.Data.UserName.ToNullTrim("不详"),
                            cmsex=userInfo.Data.Gender_New.ToGender("M","F","M","M"),
                            cmbirthtype="1",
                            cmbirthday=userInfo.Data.Birthday.HasValue?userInfo.Data.Birthday.Value.ToString("yyyy-MM-dd"):"",
                            cmnickname=userInfo.Data.NickName.ToNullTrim("不详"),
                            cmflag2="04",
                            cchr1=userInfo.Data.CarNO,
                            cmadd1=provincialAreas?.Province,
                            cmadd2=provincialAreas?.City,
                            cmadd3=provincialAreas?.Districts,
                            cmaddr=userInfo.Data.Address,
                            cmkhdate=mallCard.Data.CreateTime.ToString("yyyy-MM-dd"),
                            cmtotjf=mallCard.Data.Bonus,
                            cmxfje=mallCard.Data.TotalConsume,
                            reg_password="123456",
                            Cmpaypwd="123456"
                        }
                }
                }.ToJson();
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                     new MVip.Contract.Param.AnyParam()
                     {
                         MallID = request.Data.MallID,
                         Method = "MallCardOpenOrBind",
                         Args = new List<string>()
                         {
                             json
                         }
                     })).ConfigureAwait(false);
                return new MQUserMobileChangeResponse()
                {
                    Code = result.Code,
                    Message = $"{result.Message}:{result.Data}"
                };
            }
            catch (Exception)
            {

                throw;
            }


        }
    }
}
