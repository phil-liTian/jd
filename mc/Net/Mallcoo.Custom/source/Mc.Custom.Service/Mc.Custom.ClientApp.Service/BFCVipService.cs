using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Mall.Code;
using Mc.MVip.Contract.Param;
using Mc.OpenPlatform.ClientApp.Code;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service
{
    public class BFCVipService
    {
        /// <summary>
        /// 11152-BFC
        /// 开卡绑卡订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> BFCMQOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request)
        {
            try
            {
                var userInfo = new
                {
                    UserName = request.UserName,
                    Gender = request.Gender,
                    Birthday = request.Birthday,
                    Business = request.Business
                };
                long mid = 10294;
                var keyconfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "BFC_MallID" });
                if (keyconfig != null && keyconfig.Data != null)
                {
                    mid = keyconfig.Data.ConfigValue.ToLong();
                }
                CreateMallCardForOpenRequest openRequest = new CreateMallCardForOpenRequest()
                {
                    MallID = mid,
                    Mobile = request.Mobile,
                    UserInfo = userInfo.ToJson(),
                    //DataSource = request.DataSource
                };
                var mallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(openRequest);
                return new MQOpenOrBindingMallCardResponse() { Code = mallCardRes.Code, Message = mallCardRes.Message };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = ex.Message };
            }
        }

        public static DateTime StringToDate(string date)
        {
            try
            {
                return DateTime.Parse(date);
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// BFC
        /// 升降级订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> BFCMQGradeChange(MQGradeChangeRequest request)
        {
            try
            {
                #region 记录升降级信息
                var entity = new Entity.MallCard.MallCardGradeChange()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID,
                    CardNo = request.Data.CardNo,
                    EventID = request.Data.EventID,
                    Type = (Enum.MallCard.GradeChangeType)request.Data.GradeType,
                    Desc = request.Data.Desc,
                    GradeChangeTime = request.Data.CreateTime,
                    NewMallCardTitle = request.Data.TitleAfter,
                    NewMallCardTypeID = request.Data.CardTypeAfterID,
                    OldMallCardTitle = request.Data.TitleBefore,
                    OldMallCardTypeID = request.Data.CardTypeBeforeID
                };
                await MallCardService.GradeChangeSave(entity);
                #endregion
                if (request.Data.UserID == 0)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "无此会员信息" };
                }
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.Data.MallID, UID = request.Data.UserID });
                long mid = 10294;
                var keyconfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.Data.MallID, ConfigKey = "BFC_MallID" });
                var cardConfigResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.Data.MallID });
                var cardConfig = cardConfigResponse.Data.FirstOrDefault(f => f.ID == request.Data.CardTypeAfterID);
                var code = cardConfig?.Code;
                var _befcardConfig = cardConfigResponse.Data.FirstOrDefault(f => f.ID == request.Data.CardTypeBeforeID);
                if (keyconfig != null && keyconfig.Data != null)
                {
                    mid = keyconfig.Data.ConfigValue.ToLong();
                }
                if (keyValues.ContainsKey(code))
                {
                    var userInfo = new
                    {
                        UserName = user.Data.UserName,
                        Gender = user.Data.Gender_New.GetValue(),
                        Birthday = user.Data.Birthday,
                        Email = user.Data.Email,
                        Marital = user.Data.Marital,
                        VipGrade = keyValues[code]
                    };
                    var mallCardGet2 = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mid, Mobile = user.Data.Mobile });
                    UserPostRequestV2 updateMall = new UserPostRequestV2()
                    {
                        UserPostCModel = new UserPostCModel()
                        {
                            MallID = mid,
                            Mobile = user.Data.Mobile,
                            ID = mallCardGet2.Data.UID,
                        },
                        UserInfo = userInfo.ToJson()
                    };
                    await ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(updateMall);
                    UpdateMallCardRequest updateMallCard = new UpdateMallCardRequest()
                    {
                        UID = mallCardGet2.Data.UID,
                        MallID = mid,
                        Mobile = mallCardGet2.Data.Mobile,
                        Desc = request.Data.Desc,
                        UpdateDic = new Dictionary<string, string>()
                        {
                            { "VipGrade",keyValues[code]}
                        }
                    };
                    var response = await ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(updateMallCard);
                    //return new MQNoResultResponse() { Code = response.Code, Message = response.Message };
                }
                Dictionary<string, string> eventData = new Dictionary<string, string>()
                {
                    { "time", request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "member_card_id",request.Data.CardNo},
                    { "mobile",user.Data.Mobile},
                    { "card_grade_type",request.Data.GradeType==0?"卡升级":"卡降级"},
                    { "card_type",request.Data?.TitleAfter},
                    { "card_type_before",request.Data?.TitleBefore},
                    { "grade_rule_desc",request.Data.Desc},
                    { "grade_rule_id",request.Data.GradeChangeRuleID.ToString()},
                    { "grade_rule_type",request.Data.GradeChangeType==GradeChangeType.AutoGrade?"自动升降级":"手动调整"}
                };
                eventData.Add("unique_id", eventData.ToJson().MD5Encrypt());
                var data = new
                {
                    EventType = 502002,
                    EventData = HttpUtility.UrlEncode(eventData.ToJson(), Encoding.UTF8)
                };
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "EventDataImport",
                    Args = new List<string>()
                               {
                                   data.ToJson()
                               }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }

        private static Dictionary<string, string> keyValues = new Dictionary<string, string>()
        {
            { "1","3"},
            { "2","4"},
        };

        public static string DateTimeToString(DateTime? date, string format = "yyyy-MM-dd")
        {
            if (!date.HasValue)
            {
                return "";
            }

            return date.Value.ToString(format);
        }


        /// <summary>
        /// 11216-ON/OFF
        /// 开卡绑卡订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> BCFZyMQOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request)
        {
            try
            {
                //开卡时间为null的兼容处理 使用当前时间
                if (!request.ApplyTime.HasValue)
                {
                    request.ApplyTime = DateTime.Now;
                }
                var cardConfigResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.MallID });
                if (cardConfigResponse.Data != null && cardConfigResponse.Data.Any())
                {
                    var CardConfig = cardConfigResponse.Data.FirstOrDefault(f => f.ID == request.CardTypeID);
                    var defaultCardConfig = cardConfigResponse.Data.FirstOrDefault()?.Code;
                    MemberInfoTongBu memberInfo = new MemberInfoTongBu()
                    {
                        vpdm = request.CardNo,
                        vpmc = string.IsNullOrEmpty(request.UserName) ? "无" : request.UserName,
                        lbdm = CardConfig != null ? CardConfig.Code : defaultCardConfig,
                        status = "1",
                        xb = request.Gender.HasValue ? (request.Gender == Mall.Enum.GenderType.Male ? "0" : "1") : "无",
                        sr1 = StringToDate(request.Birthday) == DateTime.MinValue ? "" : StringToDate(request.Birthday).ToString("yyyy-MM-dd"),
                        vip = "2",
                        dh = request.Mobile,
                        sj = request.Mobile,
                        syfw = "0",
                        qyrq = request.ApplyTime.Value.ToString("yyyy-MM-dd"),
                        yxrq = "2049-12-31",
                        zdr = "BFC",
                        zdrq = DateTime.Now.ToString("yyyy-MM-dd"),
                        xgr = "BFC",
                        xgrq = DateTime.Now.ToString("yyyy-MM-dd"),
                    };
                    await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new AnyParam()
                    {
                        MallID = request.MallID,
                        Method = "MemberInfoSynchronization",
                        Args = new List<string>()
                        {
                              memberInfo.ToJson()
                        }
                    })).ConfigureAwait(false);
                }

                var userInfo = new
                {
                    UserName = request.UserName,
                    Gender = request.Gender,
                    Birthday = request.Birthday,
                    Business = request.Business,
                };
                long mid = 10295;
                var keyconfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "BFCZy_MallID" });
                if (keyconfig != null && keyconfig.Data != null)
                {
                    mid = keyconfig.Data.ConfigValue.ToLong();
                }
                CreateMallCardForOpenRequest openRequest = new CreateMallCardForOpenRequest()
                {
                    MallID = mid,
                    Mobile = request.Mobile,
                    UserInfo = userInfo.ToJson(),
                    //DataSource = request.DataSource,
                };
                var mallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(openRequest);
                return new MQOpenOrBindingMallCardResponse() { Code = mallCardRes.Code, Message = mallCardRes.Message };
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
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> BFCMemberSyncMQOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request)
        {
            try
            {
                //自己分支无法测试，先合并到develop
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "BFCMemberSync" });
                if (config != null && config.Data != null)
                {
                    var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(config.Data.ConfigValue) as JObject;
                    var syncToMall = configObj.Value<long>("SyncToMall");
                    var labelID = configObj.Value<long>("Label");
                    var isBFCMall = configObj.Value<bool>("IsBFCMall");
                    var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new  MallCardGetRequest
                    {
                        MallID = syncToMall,
                        UserID = request.UID
                    });
                    var userCurrentRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
                    {
                        MallID = request.MallID,
                        UID = request.UID
                    });
                    if (userRes.Code != 1)
                    {
                        var userInfo = new
                        {
                            UserName = request.UserName,
                            Gender = request.Gender,
                            Birthday = request.Birthday,
                            Business = request.Business
                        };
                        CreateMallCardForOpenRequest openRequest = new CreateMallCardForOpenRequest()
                        {
                            MallID = syncToMall,
                            Mobile = request.Mobile,
                            UserInfo = userInfo.ToJson(),
                        };
                        var mallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(openRequest);
                        if (mallCardRes.Code == 1)
                        {
                            var tagRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new AddMemberTagRequest
                            {
                                MallID = syncToMall,
                                Mobile = request.Mobile,
                                MemberTagIDList = new List<long> { labelID },
                            });
                        }
                    }
                    if (isBFCMall)
                    {
                        // 同步到书店
                        await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new AnyParam()
                        {
                            MallID = request.MallID,
                            Method = "MemberDataToSupermarket",
                            Args = new List<string>()
                            {
                                request.Mobile,
                                userCurrentRes.Data.NickName,
                                userCurrentRes.Data.CreateTime.ToString("s"),
                                ""
                            }
                        });

                        // 同步到化妆品
                        await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new AnyParam()
                        {
                            MallID = request.MallID,
                            Method = "MemberDataToCosmetics",
                            Args = new List<string>()
                            {
                                request.Mobile,
                                userCurrentRes.Data.NickName,
                                userCurrentRes.Data.CreateTime.ToString("s"),
                                ""
                            }
                        });

                        await OpenOrTieCardMallCardService.MQOpenOrBinding_BFC(request, userCurrentRes.Data);
                    }
                    return new MQOpenOrBindingMallCardResponse { Code = ClientCode.Success.GetValue() };
                }
                else
                    return new MQOpenOrBindingMallCardResponse { Code = ClientCode.Fail.GetValue(), Message = "config is not found" };
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = ex.Message };
            }
        }

        /// <summary>
        /// BFC自营
        /// 升降级订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> BFCZyMQGradeChange(MQGradeChangeRequest request)
        {
            try
            {
                if (request.Data.UserID == 0)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "无此会员信息" };
                }
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID
                });
                var mallCardInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                var cardConfigResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.Data.MallID });
                if (cardConfigResponse != null && cardConfigResponse.Data != null && cardConfigResponse.Data.Any())
                {
                    var cardConfig = cardConfigResponse.Data.FirstOrDefault(f => f.ID == request.Data.CardTypeAfterID);
                    var defaultCardConfig = cardConfigResponse.Data.FirstOrDefault()?.Code;
                    MemberInfoTongBu memberInfo = new MemberInfoTongBu()
                    {
                        vpdm = mallCardInfo.Data.CardNo,
                        vpmc = string.IsNullOrEmpty(userInfo.Data.UserName) ? "无" : userInfo.Data.UserName,
                        lbdm = cardConfig != null ? cardConfig.Code : defaultCardConfig,
                        status = "1",
                        xb = userInfo.Data.Gender_New.HasValue ? (userInfo.Data.Gender_New == Mall.Enum.GenderType.Male ? "0" : "1") : "无",
                        sr1 = DateTimeToString(userInfo.Data.Birthday),
                        vip = "2",
                        dh = userInfo.Data.Mobile,
                        sj = userInfo.Data.Mobile,
                        syfw = "0",
                        qyrq = userInfo.Data.CreateTime.ToString("yyyy-MM-dd"),
                        yxrq = "2049-12-31",
                        zdr = "BFC",
                        zdrq = DateTime.Now.ToString("yyyy-MM-dd"),
                        xgr = "BFC",
                        xgrq = DateTime.Now.ToString("yyyy-MM-dd"),
                        dz = userInfo.Data.Address,
                        education_name = userInfo.Data.Remark1,
                        email = userInfo.Data.Email,
                        job_name = userInfo.Data.Remark2,
                        sx1_name = userInfo.Data.Remark3,
                        sx2_name = userInfo.Data.Remark4
                    };
                    var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                        new AnyParam()
                        {
                            MallID = request.Data.MallID,
                            Method = "MemberInfoSynchronization",
                            Args = new List<string>() {
                                    memberInfo.ToJson()
                            }
                        })).ConfigureAwait(false);
                    return new MQNoResultResponse() { Code = response.Code, Message = response.Message };
                }
                return new MQNoResultResponse();
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }

        /// <summary>
        /// BFC自营
        /// 完善会员资料
        /// </summary>
        /// <param name="perfectUser"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> BFCZyPerfectUserInfo(MQPerfectUserInfoModel perfectUser)
        {
            if (perfectUser.IsFromOpenCard)
            {
                return new MQNoResultResponse() { Code = 0, Message = "FromOpenCard不同步" };
            }
            try
            {
                if (perfectUser.UserID == 0)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "无此会员信息" };
                }
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = perfectUser.MallID,
                    UID = perfectUser.UserID
                });
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = perfectUser.MallID,
                    UserID = perfectUser.UserID
                });
                if (userInfo.Code != 1 || mallCard.Code != 1)
                {
                    return new MQNoResultResponse() { Code = 0, Message = userInfo.Message + mallCard.Message };
                }
                var memberCardConfig = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = perfectUser.MallID });
                if (memberCardConfig != null && memberCardConfig.Data != null && memberCardConfig.Data.Any())
                {
                    var cardConfig = memberCardConfig.Data.FirstOrDefault(f => f.ID == mallCard.Data.CardTypeID);
                    var defaultCardConfig = memberCardConfig.Data.FirstOrDefault()?.Code;
                    MemberInfoTongBu memberInfo = new MemberInfoTongBu()
                    {
                        vpdm = mallCard.Data.CardNo,
                        vpmc = string.IsNullOrEmpty(userInfo.Data.UserName) ? "无" : userInfo.Data.UserName,
                        lbdm = cardConfig != null ? cardConfig.Code : defaultCardConfig,
                        status = "1",
                        xb = userInfo.Data.Gender_New.HasValue ? (userInfo.Data.Gender_New == Mall.Enum.GenderType.Male ? "0" : "1") : "无",
                        sr1 = DateTimeToString(userInfo.Data.Birthday),
                        vip = "2",
                        dh = userInfo.Data.Mobile,
                        sj = userInfo.Data.Mobile,
                        syfw = "0",
                        qyrq = userInfo.Data.CreateTime.ToString("yyyy-MM-dd"),
                        yxrq = "2049-12-31",
                        zdr = "BFC",
                        zdrq = DateTime.Now.ToString("yyyy-MM-dd"),
                        xgr = "BFC",
                        xgrq = DateTime.Now.ToString("yyyy-MM-dd"),
                        dz = userInfo.Data.Address,
                        education_name = userInfo.Data.Remark1,
                        email = userInfo.Data.Email,
                        job_name = userInfo.Data.Remark2,
                        sx1_name = userInfo.Data.Remark3,
                        sx2_name = userInfo.Data.Remark4
                    };
                    var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                        new AnyParam()
                        {
                            MallID = perfectUser.MallID,
                            Method = "MemberInfoSynchronization",
                            Args = new List<string>()
                            {
                                    memberInfo.ToJson()
                            }
                        })).ConfigureAwait(false);
                    return new MQNoResultResponse() { Code = response.Code, Message = response.Message };
                }
                return new MQNoResultResponse();
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }
    }

    public class MemberInfoTongBu
    {
        /// <summary>
        /// 来源单位（必填）
        /// </summary>
        public string wlydw { get; set; }
        /// <summary>
        /// VIP卡号（必填）
        /// </summary>
        public string vpdm { get; set; }
        /// <summary>
        /// VIP姓名（必填）（必填）
        /// </summary>
        public string vpmc { get; set; }
        /// <summary>
        /// 卡类别，等级编码（必填）
        /// </summary>
        public string lbdm { get; set; }
        /// <summary>
        /// VIP卡状态 0-未启用 1-正常 2-停用,4-挂失,5-休眠（必填）
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 性别 0-男 1-女,默认0（必填）
        /// </summary>
        public string xb { get; set; }
        /// <summary>
        /// 生日(yyyy-mm-dd)
        /// </summary>
        public string sr1 { get; set; } = "";
        /// <summary>
        /// 生日(只保存月份和日期)(例:01-02)
        /// </summary>
        public string birth { get; set; } = "";
        /// <summary>
        /// VIP会员标志 0-普通顾客 1-待发卡 2-VIP会员默认写2（必填）
        /// </summary>
        public string vip { get; set; }
        /// <summary>
        /// 婚姻状况 0-单身 1-已婚 2-其他,默认0
        /// </summary>
        public string maritalstatus { get; set; } = "";
        /// <summary>
        /// 电话
        /// </summary>
        public string dh { get; set; } = "";
        /// <summary>
        /// 地址
        /// </summary>
        public string dz { get; set; } = "";
        /// <summary>
        /// 手机（必填）
        /// </summary>
        public string sj { get; set; }
        /// <summary>
        /// 终端代码（必填）
        /// </summary>
        public string zddm { get; set; }
        /// <summary>
        /// 适用范围 0-全部 1-按组织机构 2-按终端默认0（必填）
        /// </summary>
        public string syfw { get; set; }
        /// <summary>
        /// 启用日期（必填）
        /// </summary>
        public string qyrq { get; set; }
        /// <summary>
        /// 到期日期（必填）
        /// </summary>
        public string yxrq { get; set; }
        /// <summary>
        /// 制单人（必填）
        /// </summary>
        public string zdr { get; set; }
        /// <summary>
        /// 制单日期（必填）
        /// </summary>
        public string zdrq { get; set; }
        /// <summary>
        /// 修改人（必填）
        /// </summary>
        public string xgr { get; set; }
        /// <summary>
        /// 修改日期（必填）
        /// </summary>
        public string xgrq { get; set; }
        public string email { get; set; } = "";

        /// <summary>
        /// 教育程度
        /// </summary>
        public string education_name { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string job_name { get; set; }
        /// <summary>
        /// 第一次触电
        /// </summary>
        public string sx1_name { get; set; }
        /// <summary>
        /// 兴趣爱好
        /// </summary>
        public string sx2_name { get; set; }
    }
}
