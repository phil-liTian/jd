using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.Itc;
using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.Custom.ClientApp.Service.ContractModel.FXDC;
using Mc.Custom.ClientApp.Service.ContractModel.HengTaiGroup;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 开卡 绑卡订阅事件
    /// </summary>
    public class OpenOrTieCardMallCardService
    {
        private static ItcMallCardInfoRepo ItcMallCardInfoRepo => RepositoryContainer.Resolve<ItcMallCardInfoRepo>();

        #region 复星集团
        /// <summary>
        /// 复星--星选
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public static async Task MQOpenOrBinding_FXGroup(MQOpenOrBindingMallCardModel model, UserGetResponse userInfo)
        {
            try
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = model.MallID, ConfigKey = "FxGroup_DataSync_Config" });
                if (config == null || config.Data == null)
                {
                    return;
                }
                var syncParam = config.Data.ConfigValue.ToJsonObject<FxDataSyncParam>();
                if (syncParam == null)
                {
                    return;
                }
                if (!syncParam.IsEnable)
                {
                    return;
                }
                Dictionary<string, object> dic = new Dictionary<string, object>()
                {
                    { "customNo",model.CardNo},
                    { "industryCode",syncParam.IndustryCode},
                    { "mobileNumber",model.Mobile},
                };
                if (userInfo.Data.Gender_New.HasValue)
                {
                    dic.Add("gender", userInfo.Data.Gender_New.HasValue ? userInfo.Data.Gender_New.GetValue() : 0);
                }
                if (!userInfo.Data.UserName.IsNullOrWhiteSpace())
                {
                    dic.Add("name", userInfo.Data.UserName);
                }
                if (userInfo.Data.Birthday.HasValue)
                {
                    dic.Add("birthDay", userInfo.Data.Birthday);
                }
                if (!userInfo.Data.IDNum.IsNullOrWhiteSpace())
                {
                    dic.Add("idCardNumber", userInfo.Data.IDNum);
                }
                var getUserForOpen = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest()
                {
                    MallID = model.MallID,
                    MallCardSNStype = Mall.Enum.SNSType.WeiXin,
                    UID = userInfo.Data.ID
                });
                if (getUserForOpen.Code == 1 && getUserForOpen.Data != null)
                {
                    if (!getUserForOpen.Data.WXOPenID.IsNullOrWhiteSpace())
                    {
                        dic.Add("customOpenId", getUserForOpen.Data.WXOPenID);
                    }
                }
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = model.MallID,
                    Method = "Fx_ExternalCrm_Register",
                    Args = new List<string>() { dic.ToJson() }
                });
                if (result.Code == 1)
                {
                    await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(new UserPostRequestV2()
                    {
                        UserPostCModel = new UserPostCModel()
                        {
                            MallID = model.MallID,
                            ID = userInfo.Data.ID
                        },
                        UserInfo = new
                        {
                            ThirdCardNo = result.Data
                        }.ToJson()
                    });
                }
            }
            catch (Exception ex)
            {

            }
        }
        #endregion

        #region BFC

        /// <summary>
        /// bfc 自营同步至百盛
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public static async Task MQOpenOrBinding_BFCZY(MQOpenOrBindingMallCardModel model, UserGetResponse userInfo)
        {
            try
            {
                if (!model.ApplyTime.HasValue)
                {
                    model.ApplyTime = DateTime.Now;
                }
                var cardConfigResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = model.MallID });
                if (cardConfigResponse.Data != null && cardConfigResponse.Data.Any())
                {
                    var CardConfig = cardConfigResponse.Data.FirstOrDefault(f => f.ID == model.CardTypeID);
                    var defaultCardConfig = cardConfigResponse.Data.FirstOrDefault()?.Code;
                    MemberInfoTongBu memberInfo = new MemberInfoTongBu()
                    {
                        vpdm = model.CardNo,
                        vpmc = userInfo.Data.UserName.IsNullOrWhiteSpace() ? "无" : userInfo.Data.UserName,
                        lbdm = CardConfig != null ? CardConfig.Code : defaultCardConfig,
                        status = "1",
                        xb = userInfo.Data.Gender_New.HasValue ? (userInfo.Data.Gender_New == Mall.Enum.GenderType.Male ? "0" : "1") : "无",
                        sr1 = userInfo.Data.Birthday.DateTimeToString(),
                        vip = "2",
                        dh = model.Mobile,
                        sj = model.Mobile,
                        syfw = "0",
                        qyrq = model.ApplyTime.Value.ToString("yyyy-MM-dd"),
                        yxrq = "2049-12-31",
                        zdr = "BFC",
                        zdrq = DateTime.Now.ToString("yyyy-MM-dd"),
                        xgr = "BFC",
                        xgrq = DateTime.Now.ToString("yyyy-MM-dd"),
                    };
                    await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = model.MallID,
                        Method = "MemberInfoSynchronization",
                        Args = new List<string>()
                        {
                              memberInfo.ToJson()
                        }
                    })).ConfigureAwait(false);
                }
            }
            catch (Exception)
            {

            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_BFC(MQOpenOrBindingMallCardModel model)
        {
            try
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = model.MallID, ConfigKey = "MemberSync" });
                if (config == null || config.Data == null)
                {
                    return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "MemberSync：参数未配置" };
                }
                var syncConfig = config.Data.ConfigValue.ToJsonObject<MemberSyncConfig>();
                if (syncConfig == null)
                {
                    return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "MemberSync：参数配置异常" };
                }
                if (!syncConfig.IsEnable)
                {
                    return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = $"{model.MallID}：数据同步未启用" };
                }
                var userCurrentRes = await CommonService.GetInstance.GetUserinfo(new UserGetRequest
                {
                    MallID = model.MallID,
                    UID = model.UID
                });
                foreach (var item in syncConfig.MallTagConfigs)
                {
                    if (!item.IsEnable)
                    {
                        continue;
                    }
                    var userRes = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest
                    {
                        MallID = item.SyncToMall,
                        Mobile = model.Mobile
                    });

                    if (userRes.Code != 1)
                    {
                        var userInfo = new
                        {
                            UserName = userCurrentRes.Data?.UserName,
                            Gender = userCurrentRes.Data?.Gender_New.ToGender("1", "2", "0"),
                            Birthday = userCurrentRes.Data?.Birthday.DateTimeToString(),
                        };
                        CreateMallCardForOpenRequest openRequest = new CreateMallCardForOpenRequest()
                        {
                            MallID = item.SyncToMall,
                            Mobile = model.Mobile,
                            UserInfo = userInfo.ToJson(),
                            BusinessSourceData = model.BusinessSourceData,
                            BusinessSourceID = model.BusinessSourceID,
                            DataSource = model.DataSource.HasValue ? model.DataSource.Value : Mall.Enum.DataSource.MiniWeixin,
                        };
                        var mallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(openRequest);
                        if (mallCardRes.Code == 1)
                        {
                            var tagRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new AddMemberTagRequest
                            {
                                MallID = item.SyncToMall,
                                Mobile = model.Mobile,
                                MemberTagIDList = item.MemberTag,
                            });
                        }
                    }
                }
                new Task(async () =>
                {
                    try
                    {
                        if (syncConfig.MemberDataTo)
                        {
                            // 同步到书店
                            await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                            {
                                MallID = model.MallID,
                                Method = "MemberDataToSupermarket",
                                Args = new List<string>()
                                {
                                    model.Mobile,
                                    userCurrentRes.Data.NickName,
                                    userCurrentRes.Data.CreateTime.ToString("s"),
                                    ""
                                }
                            });
                            // 同步到化妆品
                            await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                            {
                                MallID = model.MallID,
                                Method = "MemberDataToCosmetics",
                                Args = new List<string>()
                                {
                                    model.Mobile,
                                    userCurrentRes.Data.NickName,
                                    userCurrentRes.Data.CreateTime.ToString("s"),
                                    ""
                                }
                            });
                            // 同步至超市
                            await MQOpenOrBinding_BFC(model, userCurrentRes.Data);
                            // 同步至健身房
                            await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                            {
                                MallID = model.MallID,
                                Method = "MemberDataToGYM",
                                Args = new List<string>()
                                {
                                    model.Mobile,
                                    userCurrentRes.Data.Birthday.DateTimeToString(),
                                    userCurrentRes.Data.NickName,
                                    userCurrentRes.Data.Gender_New.ToGender("1","0","2")
                                }
                            });
                            // 复星星选
                            await MQOpenOrBinding_FXGroup(model, userCurrentRes);
                        }
                        if (syncConfig.IsBaiSheng)
                        {
                            await MQOpenOrBinding_BFCZY(model, userCurrentRes);
                        }
                    }
                    catch(Exception ex)
                    {

                    }
                    
                }).Start();

                return new MQOpenOrBindingMallCardResponse();
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = ex.Message };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task MQOpenOrBinding_BFC(MQOpenOrBindingMallCardModel request, Mc.ClientUser.Service.ContractModel.UserCModel model)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (mallCard.Code == 1 && mallCard.Data != null)
                {
                    Dictionary<string, string> dic = new Dictionary<string, string>()
                    {
                        { "memberMobile",mallCard.Data.Mobile}
                    };
                    if (model != null)
                    {
                        if (!string.IsNullOrWhiteSpace(model.InviteCode))
                        {
                            dic.Add("inviteCode", model.InviteCode);
                        }
                        if (!string.IsNullOrWhiteSpace(model.UserName))
                        {
                            dic.Add("memberName", model.UserName);
                        }
                        if (model.Birthday.HasValue)
                        {
                            dic.Add("memberBrithday", model.Birthday.DateTimeToString());
                        }
                        if (!string.IsNullOrWhiteSpace(model.NickName))
                        {
                            dic.Add("nickName", model.NickName);
                        }
                        if (!string.IsNullOrWhiteSpace(model.Email))
                        {
                            dic.Add("memberEmail", model.Email);
                        }
                        if (!string.IsNullOrWhiteSpace(model.Address))
                        {
                            dic.Add("memberAddress", model.Address);
                        }
                        if (model.ProvincialAreas != null)
                        {
                            dic.Add("memberArea", model.ProvincialAreas.ToString());
                        }
                        if (model.Gender_New.HasValue)
                        {
                            dic.Add("sex", model.Gender_New.ToGender("1", "2"));
                        }
                    }
                    await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = request.MallID,
                        Method = "MemberDataToBookStore",
                        Args = new List<string>() { dic.ToJson() }
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region 卓越集团
        /// <summary>
        /// 卓越集团
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_ZhuoYueGroup(MQOpenOrBindingMallCardRequest request)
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
                    { "mallId",request.Data.MallID.ToString()},
                    { "mobile",request.Data.Mobile},
                    { "gender",userInfo.Data.Gender_New.HasValue ? userInfo.Data.Gender_New.GetValue().ToString() : "0"},
                    { "cardNo",mallCard.Data.CardNo},
                    { "bonus",mallCard.Data.Bonus.ToString()},
                    { "createTime",mallCard.Data.CreateTime.ToString()},
                    { "dataSource",((int)mallCard.Data.DataSource).ToString()},
                    { "mallCardApplytime",request.Data.ToApplyTime("yyyy-MM-dd HH:mm:ss")},
                };
                if (!request.Data.UserName.IsNullOrWhiteSpace())
                {
                    dic.Add("userName", request.Data.UserName);
                }
                if (userInfo.Data.Age_New.HasValue)
                {
                    dic.Add("age", userInfo.Data.Age_New.Value.ToString());
                }
                if (userInfo.Data.Birthday.HasValue)
                {
                    dic.Add("birthday", userInfo.Data.Birthday.DateTimeToString());
                }
                if (!userInfo.Data.IDNum.IsNullOrWhiteSpace())
                {
                    dic.Add("idNum", userInfo.Data.IDNum);
                }
                if (!userInfo.Data.Email.IsNullOrWhiteSpace())
                {
                    dic.Add("email", userInfo.Data.Email);
                }
                if (userInfo.Data.Education.HasValue)
                {
                    dic.Add("Education", userInfo.Data.Education.GetValue().ToString());
                }
                if (userInfo.Data.Marital.HasValue)
                {
                    dic.Add("marital", userInfo.Data.Marital.GetValue().ToString());
                }
                if (userInfo.Data.ChildrenCount_New.HasValue)
                {
                    dic.Add("childrenCount", userInfo.Data.ChildrenCount_New.Value.ToString());
                }
                if (userInfo.Data.ProvincialAreas != null)
                {
                    dic.Add("provincialAreas", userInfo.Data.ProvincialAreas.ToString());
                }
                if (!userInfo.Data.Address.IsNullOrWhiteSpace())
                {
                    dic.Add("address", userInfo.Data.Address);
                }
                if (!userInfo.Data.Business.IsNullOrWhiteSpace())
                {
                    dic.Add("business", userInfo.Data.Business);
                }
                if (userInfo.Data.Income.HasValue)
                {
                    dic.Add("income", userInfo.Data.Income.GetValue().ToString());
                }
                if (userInfo.Data.Conveyance.HasValue)
                {
                    dic.Add("conveyance", userInfo.Data.Conveyance.GetValue().ToString());
                }
                if (!userInfo.Data.Wechat.IsNullOrWhiteSpace())
                {
                    dic.Add("wechat", userInfo.Data.Wechat);
                }
                if (userInfo.Data.HobbyList != null)
                {
                    dic.Add("hobbyList", string.Join(",", userInfo.Data.HobbyList.Select(s => s.GetValue().ToString())));
                }
                if (userInfo.Data.FocusInfoList != null)
                {
                    dic.Add("focusinfoList", string.Join(",", userInfo.Data.FocusInfoList.Select(s => s.GetValue().ToString())));
                }
                if (userInfo.Data.ShoppingInterestList != null)
                {
                    dic.Add("shoppinginterestList", string.Join(",", userInfo.Data.ShoppingInterestList.Select(s => s.GetValue().ToString())));
                }
                if (userInfo.Data.ActiveInterestList != null)
                {
                    dic.Add("activeinterestList", string.Join(",", userInfo.Data.ActiveInterestList.Select(s => s.GetValue().ToString())));
                }
                if (!userInfo.Data.NickName.IsNullOrWhiteSpace())
                {
                    dic.Add("nickName", userInfo.Data.NickName);
                }
                if (!userInfo.Data.CarNO.IsNullOrWhiteSpace())
                {
                    dic.Add("carNo", userInfo.Data.CarNO);
                }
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
                dic.Add("cardTypeId", cardCode);
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "RegisterMember",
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
        #endregion

        #region 12046-外滩壹号汇
        /// <summary>
        /// 外滩壹号汇
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_OneExchange(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UID
                });
                if (mallCardInfo.Code != 1)
                {
                    return new MQOpenOrBindingMallCardResponse()
                    {
                        Code = mallCardInfo.Code,
                        Message = mallCardInfo.Message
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
                string vip_pict = "";
                if (!string.IsNullOrEmpty(userInfo.Data.Avatar) && !userInfo.Data.Avatar.StartsWith("http"))
                {
                    vip_pict = $"http://i1.mallcoo.cn/{userInfo.Data.Avatar.Replace("/", "").Replace("sp_mall", "sp_mall/")}";
                }
                var memberSynch = new
                {
                    member_source = "2",
                    data_type = "1",
                    current_member_points = mallCardInfo.Data.Bonus + "",
                    grade_code = ((int)mallCardInfo.Data.CardLevel) + "",
                    outside_id = mallCardInfo.Data.ID,
                    pid = "1015",
                    sum_amount = mallCardInfo.Data.TotalConsume + "",
                    uid = mallCardInfo.Data.CardNo,
                    vip_birthday = userInfo.Data.Birthday?.ToString("yyyy-MM-dd"),
                    vip_car_no = userInfo.Data.CarNO,
                    vip_city = mallCardInfo.Data.CityID + "",
                    vip_code = mallCardInfo.Data.CardNo,
                    vip_contact_letter = (userInfo.Data.IsPostal_New.HasValue ? userInfo.Data.IsPostal_New.Value : false) ? "1" : "0",
                    vip_area = userInfo.Data.AddressDetail()?["Districts"] + "",
                    vip_culture = userInfo.Data.EducationStr(),
                    vip_duty = userInfo.Data.Business,
                    vip_email = userInfo.Data.Email,
                    vip_id_number = userInfo.Data.IDNum,
                    vip_id_number_type = "0",
                    vip_income = userInfo.Data.IncomeStr(),
                    vip_manager = "",
                    vip_name = userInfo.Data.UserName,
                    vip_nickname = userInfo.Data.NickName,
                    vip_phone = userInfo.Data.Mobile,
                    vip_pict = vip_pict,
                    vip_status = mallCardInfo.Data.StatusStr(),
                    vip_registration_time = mallCardInfo.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    vip_profession = userInfo.Data.Business,
                    vip_province = userInfo.Data.AddressDetail()?["ProvinceID"] + "",
                    vip_sex = userInfo.Data.GenderStr(),
                    vip_street = "",
                    vip_type = "",
                    vip_workspace = "",
                    vip_year_date = "",
                    vip_zip_code = "",
                    year_amount = "",
                    year_grow_value = "",
                    year_qty = "",
                    vip_nation = "",
                    vip_nationality = "",
                    vip_memo = "",
                    vip_last_consume_time = "",
                    vip_first_consume_time = "",
                    vip_effective_date = "",
                    vip_electronic_no = mallCardInfo.Data.CardNo,
                    vip_channel = "",
                    vip_constellation = "",
                    vip_contact_wechat = "",
                    vip_contact_message = "",
                    vip_contact_phone = "",
                    channel_code = mallCardInfo.Data.DataSourceStr(),
                    vip_contact_address = "",
                    vip_contact_email = "",
                    vip_blood_type = "",
                    vip_charge = "",
                    store_code = "",
                    sum_grow_value = "",
                    sum_member_points = "",
                    sum_qty = "",
                };

                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "MemberDataSync",
                    Args = new List<string>() { memberSynch.ToJson() }
                });

                return new MQOpenOrBindingMallCardResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.InnerException?.Message
                };
            }
        }
        #endregion

        #region [11247]-贵阳花果园
        /// <summary>
        /// [key]GyFlowerOrchard
        /// [11247]贵阳花果园
        /// 填写身份证解析出出生年月日并更新到会员的生日信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_GyFlowerOrchard(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UID,
                });

                if (user.Code != 1)
                {
                    return new MQOpenOrBindingMallCardResponse()
                    {
                        Code = user.Code,
                        Message = user.Message,
                    };
                }
                var IDNum = user.Data.Credentials;
                if (!string.IsNullOrEmpty(IDNum))
                {
                    string reg = @"(?<=(\d{6}))[12]\d{3}\S*(?=(\d{4}))";
                    var str = new Regex(reg);
                    var match = str.Match(IDNum);
                    if (!match.Success || string.IsNullOrEmpty(match.Value))
                    {
                        return new MQOpenOrBindingMallCardResponse() { Code = 3, Message = IDNum + "身份证解析失败" };
                    }
                    var tt = DateTime.ParseExact(match.Value, "yyyyMMdd", System.Globalization.CultureInfo.CurrentCulture);
                    var userInfo = new
                    {
                        Birthday = tt.ToString("yyyy-MM-dd HH:mm:ss"),
                    };
                    UserPostRequestV2 updateMall = new UserPostRequestV2()
                    {
                        UserPostCModel = new UserPostCModel()
                        {
                            MallID = request.Data.MallID,
                            Mobile = request.Data.Mobile,
                            ID = request.Data.UID,
                        },
                        UserInfo = userInfo.ToJson()
                    };
                    var response = await ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(updateMall);

                    return new MQOpenOrBindingMallCardResponse() { Code = response.Code, Message = response.Message };
                }
                else
                {
                    return new MQOpenOrBindingMallCardResponse() { Code = 2, Message = "未填写身份证" };
                }

            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = ex.Message };
            }
        }
        #endregion

        #region [11398]-京都之家
        /// <summary>
        /// [key]JingDuHome
        /// [11398]-京都之家
        /// 开绑卡同步给BFC
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_JingDuHome(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                //兼容处理DataSource为null的情况
                if (request.Data.DataSource.HasValue == false)
                {
                    return new MQOpenOrBindingMallCardResponse()
                    {
                        Code = 500,
                        Message = "开卡来源【DataSource】为null"
                    };
                }
                var userInfo = new
                {
                    UserName = request.Data.UserName,
                    Gender = request.Data.Gender,
                    Birthday = request.Data.Birthday,
                    Business = request.Data.Business,
                    DataSource = request.Data.DataSource.Value.GetValue().ToString()
                };
                long mid = 11152;
                var keyconfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.Data.MallID, ConfigKey = "JdHomeOpenToMallID" });
                if (keyconfig != null && keyconfig.Data != null)
                {
                    mid = keyconfig.Data.ConfigValue.ToLong();
                }
                CreateMallCardForOpenRequest openRequest = new CreateMallCardForOpenRequest()
                {
                    MallID = mid,
                    Mobile = request.Data.Mobile,
                    UserInfo = userInfo.ToJson(),
                    DataSource = request.Data.DataSource.Value,
                };
                var mallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(openRequest);
                return new MQOpenOrBindingMallCardResponse() { Code = mallCardRes.Code, Message = mallCardRes.Message };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion

        #region ITC会员注册
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_ItcCardRegister(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 1, Message = "成功" };
                //var itcMallCardInfo = await ItcMallCardInfoRepo.GetAsync(o => o.MallID == request.Data.MallID
                //    && o.UID == request.Data.UID && !o.IsClear);
                //if (itcMallCardInfo == null)
                //{
                //    itcMallCardInfo = new ItcMallCardInfo
                //    {
                //        MallID = request.Data.MallID,
                //        UID = request.Data.UID,
                //        IsClear = false
                //    };
                //}
                //itcMallCardInfo.Mobile = request.Data.Mobile;
                //itcMallCardInfo.CardNo = request.Data.CardNo;
                //itcMallCardInfo.CreateTime = request.Data.CreateTime;
                //itcMallCardInfo.ClearTime = request.Data.CreateTime.AddYears(1);

                //await ItcMallCardInfoRepo.FindOneAndUpdateAsync(o => o.MallID == request.Data.MallID
                //   && o.UID == request.Data.UID && !o.IsClear, itcMallCardInfo, true);
                //return new MQOpenOrBindingMallCardResponse() { Code = 1, Message = "成功" };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion

        #region 复地集团
        /// <summary>
        /// 会员同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_FuYuGroup(MQOpenOrBindingMallCardRequest request)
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
                string cardLevel = "", cardTitle = "";
                var mallCardSetting = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
                {
                    MallID = request.Data.MallID
                });
                if (mallCardSetting.Code == 1)
                {
                    var memberCard = mallCardSetting.Data.FirstOrDefault(s => s.CardLevel == mallCard.Data.CardLevel);
                    cardLevel = memberCard?.Code;
                    cardTitle = memberCard?.Title;
                }
                var dataSource = 0;
                if (mallCard.Data.DataSource.HasValue)
                {
                    dataSource = (int)mallCard.Data.DataSource;
                }
                var memberProperty = new List<object>()
                {
                    new {
                        PropertyCode="Level",PropertyName="会员等级",
                        PropertyValue=cardLevel,
                        PropertyValueText=cardTitle
                    },
                    new {
                        PropertyCode="Source",PropertyName="开卡来源",
                        PropertyValue=dataSource != 0 ? mallCard.Data.DataSource.GetDesc() : "",
                        PropertyValueText=dataSource != 0 ? mallCard.Data.DataSource.GetDesc() : ""
                    },
                    new {
                         PropertyCode = "WechatId", PropertyName = "微信号",
                         PropertyValue = userInfo.Data.Wechat.ToNullTrim(),
                         PropertyValueText = userInfo.Data.Wechat.ToNullTrim()
                     },
                    new {
                           PropertyCode = "IsBind", PropertyName = "是否绑定",
                           PropertyValue = mallCard.Data.IsBindCard.ToString(),
                           PropertyValueText = mallCard.Data.IsBindCard.ToString()
                       },
                       new {
                           PropertyCode = "LastModifyDate", PropertyName = "最后修改日期",
                           PropertyValue = userInfo.Data.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                           PropertyValueText = userInfo.Data.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")
                       },
                       new {
                           PropertyCode = "Status", PropertyName = "状态",
                           PropertyValue = mallCard.Data.Status.GetDesc(),
                           PropertyValueText = mallCard.Data.Status.GetDesc()
                       },
                       new {
                           PropertyCode = "ThirdCardNo", PropertyName = "第三方卡号",
                           PropertyValue = userInfo.Data.ThirdCardNo.ToNullTrim(),
                           PropertyValueText = userInfo.Data.ThirdCardNo.ToNullTrim()
                       }
                };
                if (userInfo.Data.ChildrenCount_New.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Children",
                        PropertyName = "子女个数",
                        PropertyValue = userInfo.Data.ChildrenCount_New.Value.ToString(),
                        PropertyValueText = userInfo.Data.ChildrenCount_New.Value.ToString()
                    });
                }
                if (!userInfo.Data.Business.IsNullOrWhiteSpace())
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Job",
                        PropertyName = "职业",
                        PropertyValue = userInfo.Data.Business,
                        PropertyValueText = userInfo.Data.Business
                    });
                }
                if (!userInfo.Data.Reference.IsNullOrWhiteSpace())
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Recommender",
                        PropertyName = "推荐人",
                        PropertyValue = userInfo.Data.Reference,
                        PropertyValueText = userInfo.Data.Reference
                    });
                }
                if (!userInfo.Data.InviteCode.IsNullOrWhiteSpace())
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "RecommendCode",
                        PropertyName = "邀请码",
                        PropertyValue = userInfo.Data.InviteCode,
                        PropertyValueText = userInfo.Data.InviteCode
                    });
                }
                if (userInfo.Data.IsPostal_New.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "AcceptExpress",
                        PropertyName = "是否接受邮递",
                        PropertyValue = userInfo.Data.IsPostal_New.Value.ToString(),
                        PropertyValueText = userInfo.Data.IsPostal_New.Value.ToString()
                    });
                }
                if (!userInfo.Data.CarNO.IsNullOrWhiteSpace())
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "CarNumber",
                        PropertyName = "车牌号",
                        PropertyValue = userInfo.Data.CarNO,
                        PropertyValueText = userInfo.Data.CarNO
                    });
                }
                if (!userInfo.Data.IDNum.IsNullOrWhiteSpace())
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "IdentifyNo",
                        PropertyName = "身份证",
                        PropertyValue = userInfo.Data.IDNum,
                        PropertyValueText = userInfo.Data.IDNum
                    });
                }
                if (userInfo.Data.Age_New.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Age",
                        PropertyName = "年龄",
                        PropertyValue = userInfo.Data.Age_New.Value.ToString(),
                        PropertyValueText = userInfo.Data.Age_New.Value.ToString()
                    });
                }
                if (userInfo.Data.Education.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Degree",
                        PropertyName = "学历",
                        PropertyValue = userInfo.Data.Education.GetDesc(),
                        PropertyValueText = userInfo.Data.Education.GetDesc()
                    });
                }
                if (userInfo.Data.Marital.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Marriage",
                        PropertyName = "婚姻状况",
                        PropertyValue = userInfo.Data.Marital.GetDesc(),
                        PropertyValueText = userInfo.Data.Marital.GetDesc()
                    });
                }
                if (userInfo.Data.HasChildren.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "hasChild",
                        PropertyName = "是否有子女",
                        PropertyValue = userInfo.Data.HasChildren.GetDesc(),
                        PropertyValueText = userInfo.Data.HasChildren.GetDesc()
                    });
                }
                if (userInfo.Data.Income.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Income",
                        PropertyName = "收入",
                        PropertyValue = userInfo.Data.Income.GetDesc(),
                        PropertyValueText = userInfo.Data.Income.GetDesc()
                    });
                }
                if (userInfo.Data.Conveyance.HasValue)
                {
                    memberProperty.Add(new
                    {
                        PropertyCode = "Traffic",
                        PropertyName = "交通工具",
                        PropertyValue = userInfo.Data.Conveyance.GetDesc(),
                        PropertyValueText = userInfo.Data.Conveyance.GetDesc()
                    });
                }
                if (userInfo.Data.HobbyList != null && userInfo.Data.HobbyList.Any())
                {
                    string hobby = string.Join(",", userInfo.Data.HobbyList.Select(s => s.GetDesc()));
                    memberProperty.Add(new
                    {
                        PropertyCode = "Hobby",
                        PropertyName = "业余爱好",
                        PropertyValue = hobby,
                        PropertyValueText = hobby
                    });
                }
                if (userInfo.Data.FocusInfoList != null && userInfo.Data.FocusInfoList.Any())
                {
                    string focusInfoList = string.Join(",", userInfo.Data.FocusInfoList.Select(s => s.GetDesc()));
                    memberProperty.Add(new
                    {
                        PropertyCode = "FollowInfo",
                        PropertyName = "关注信息",
                        PropertyValue = focusInfoList,
                        PropertyValueText = focusInfoList
                    });
                }
                if (userInfo.Data.AcceptInfoTypeList != null && userInfo.Data.AcceptInfoTypeList.Any())
                {
                    string receiveInfo = string.Join(",", userInfo.Data.AcceptInfoTypeList.Select(s => s.GetDesc()));
                    memberProperty.Add(new
                    {
                        PropertyCode = "ReceiveInfoType",
                        PropertyName = "接收信息方式",
                        PropertyValue = receiveInfo,
                        PropertyValueText = receiveInfo
                    });
                }
                if (userInfo.Data.ShoppingInterestList != null && userInfo.Data.ShoppingInterestList.Any())
                {
                    string shoppingInteres = string.Join(",", userInfo.Data.ShoppingInterestList.Select(s => s.GetDesc()));
                    memberProperty.Add(new
                    {
                        PropertyCode = "ShoppingType",
                        PropertyName = "购物喜好",
                        PropertyValue = shoppingInteres,
                        PropertyValueText = shoppingInteres
                    });
                }
                if (userInfo.Data.ActiveInterestList != null && userInfo.Data.ActiveInterestList.Any())
                {
                    string activity = string.Join(",", userInfo.Data.ActiveInterestList.Select(s => s.GetDesc()));
                    memberProperty.Add(new
                    {
                        PropertyCode = "ActivityType",
                        PropertyName = "活动喜好",
                        PropertyValue = activity,
                        PropertyValueText = activity
                    });
                }
                var json = new
                {
                    Phone = mallCard.Data.Mobile,
                    StoreCode = request.Data.MallID.ToString(),
                    Birthday = userInfo.Data.Birthday.DateTimeToString(),
                    Name = userInfo.Data.UserName.ToNullTrim(),
                    Gender = userInfo.Data.Gender_New.ToGender(),
                    OpenId = "",
                    RegisterChannel = "channel_Miniprogram",
                    Email = email,
                    Address = userInfo.Data.Address.ToNullTrim(),
                    Province = provincialAreas.Province.ToNullTrim(),
                    City = provincialAreas.City.ToNullTrim(),
                    Region = provincialAreas.Districts.ToNullTrim(),
                    AccountNo = mallCard.Data.CardNo,
                    ExternalID = request.Data.UID.ToString(),
                    IsMember = "1",
                    MemberProperty = memberProperty.ToJson()
                }.ToJson();

                await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "CreateMemberToThird",
                    Args = new List<string>() { json }
                });

                await MQOpenOrBinding_FXGroup(request.Data, userInfo);

                return new MQOpenOrBindingMallCardResponse() { };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.InnerException?.Message
                };
            }
        }

        #endregion

        #region 恒泰集团
        /// <summary>
        /// 恒泰 开绑卡
        /// [10451,11685]
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_HengTaiGroup(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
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
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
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
                List<HTCardLevelEntity> hTCardLevels = new List<HTCardLevelEntity>();
                var CardExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = "HengTaiGroup_CardLevel"
                });
                if (CardExtention.Code == 1 && CardExtention.Data != null)
                {
                    hTCardLevels = ExtensionMethod.ToJsonObject<List<HTCardLevelEntity>>(CardExtention.Data.ConfigValue);
                }
                string CardLevel = "";
                if (hTCardLevels != null && hTCardLevels.Any())
                {
                    CardLevel = hTCardLevels.FirstOrDefault(s => s.MCCardLevel == mallCard.Data.CardTypeID.ToString())?.CrmCardLevel;
                }
                string refid = request.Data.CardNo;
                var json = new
                {
                    channel_id = "MC",
                    batch_register = new List<object>()
                    {
                        new {
                            custid=refid,
                            cid=refid,
                            cust_type=CardLevel,
                            cmmobile1=request.Data.Mobile,
                            cmmkt=cmmkt,
                            mktid=cmmkt,
                            reg_method="2",
                            reg_keyword=request.Data.Mobile,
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
                            cmkhdate=request.Data.ToApplyTime(),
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
                return new MQOpenOrBindingMallCardResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.InnerException?.Message
                };
            }
        }
        #endregion

        #region 合景集团
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBinding_HeJingGroup(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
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
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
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
                long mid = 0;
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = "HJ_OpenMallCard"
                });
                if (mallExtention.Code != 1 || mallExtention.Data == null)
                {
                    return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "未找到同步商场配置" };
                }
                else
                {
                    mid = mallExtention.Data.ConfigValue.ToLong();
                }
                var json = new
                {
                    userInfo.Data.UserName,
                    userInfo.Data.NickName,
                    Gender = userInfo.Data.Gender_New.ToGender("M", "F", "U"),
                    Birthday = userInfo.Data.Birthday.DateTimeToString(),
                    userInfo.Data.Email,
                    userInfo.Data.Address,
                    userInfo.Data.ProvincialAreas,
                    userInfo.Data.CarNO,
                    userInfo.Data.CredentialsType,
                    userInfo.Data.Credentials
                }.ToJson();
                var openResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new CreateMallCardForOpenRequest
                {
                    MallID = mid,
                    Mobile = request.Data.Mobile,
                    UserInfo = json
                });
                return new MQOpenOrBindingMallCardResponse() { Code = openResponse.Code, Message = openResponse.Message };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.InnerException?.Message
                };
            }
        }
        #endregion
    }
}

/// <summary>
/// 省市区
/// </summary>
public class ProvincialAreasModel
{
    public string ProvinceID { get; set; }
    public string CityID { get; set; }
    public string DistrictsID { get; set; }
    /// <summary>
    /// 省
    /// </summary>
    public string Province { get; set; }
    /// <summary>
    /// 市
    /// </summary>
    public string City { get; set; }
    /// <summary>
    /// 区
    /// </summary>
    public string Districts { get; set; }
}

