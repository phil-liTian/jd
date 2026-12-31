using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Mall.Code;
using Mc.Custom.Entity;
using Mc.Mall.Code;
using Mc.Custom.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 完善会员信息
    /// </summary>
    public class PerfectUserInfoMallCardService
    {
        private static MLong_CustomRepostory<MallRelationShip> mallRelationShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<MallRelationShip>>();

        #region 卓越集团
        /// <summary>
        /// 卓越集团
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> PerfectUserInfo_ZhuoYueGroup(MQPerfectUserInfoRequest request)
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
                    { "mallId",request.Data.MallID.ToString()},
                    { "mobile",userInfo.Data.Mobile},
                    { "gender",userInfo.Data.Gender_New.HasValue ? userInfo.Data.Gender_New.GetValue().ToString() : "0"},
                    { "cardNo",mallCard.Data.CardNo},
                    { "bonus",mallCard.Data.Bonus.ToString()},
                    { "createTime",mallCard.Data.CreateTime.ToString()},
                    { "dataSource",((int)mallCard.Data.DataSource).ToString()},
                };
                if (!userInfo.Data.UserName.IsNullOrWhiteSpace())
                {
                    dic.Add("userName", userInfo.Data.UserName);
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
                var cardConfig = await CommonService.GetInstance.ClientUser_MemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.Data.MallID });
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
                    Method = "UpdateMember",
                    Args = new List<string>() { dic.ToJson() }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };

            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion

        #region 外滩壹号汇
        /// <summary>
        /// 外滩壹号汇
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> PerfectUserInfo_OneExchange(MQPerfectUserInfoRequest request)
        {
            try
            {
                if (request.Data.IsFromOpenCard)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "来自开卡不同步" };
                }
                var mallCardInfo = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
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
                string vip_pict = "";
                if (!string.IsNullOrEmpty(userInfo.Data.Avatar) && !userInfo.Data.Avatar.StartsWith("http"))
                {
                    vip_pict = $"http://i1.mallcoo.cn/{userInfo.Data.Avatar.Replace("/", "").Replace("sp_mall", "sp_mall/")}";
                }
                var memberSynch = new
                {
                    member_source = "2",
                    data_type = "2",
                    pid = "1015",
                    outside_id = mallCardInfo.Data.ID,
                    uid = mallCardInfo.Data.CardNo,
                    vip_code = mallCardInfo.Data.CardNo,
                    vip_electronic_no = mallCardInfo.Data.CardNo,
                    current_member_points = mallCardInfo.Data.Bonus + "",
                    grade_code = ((int)mallCardInfo.Data.CardLevel) + "",
                    sum_amount = mallCardInfo.Data.TotalConsume + "",
                    vip_birthday = userInfo.Data.Birthday?.ToString("yyyy-MM-dd"),
                    vip_car_no = userInfo.Data.CarNO,
                    vip_city = mallCardInfo.Data.CityID + "",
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
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "MemberDataSync",
                    Args = new List<string>() { memberSynch }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion

        #region 复地集团
        /// <summary>
        /// 会员完善资料同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> FuYuGroupPerfectUserInfo(MQPerfectUserInfoRequest request)
        {
            try
            {
                if (request.Data.IsFromOpenCard)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "来自开卡不同步" };
                }
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID,
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message,
                    };
                }
                //获取用户信息
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UserID,
                });
                if (userInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message,
                    };
                }
                ProvincialAreasModel provincialAreas = new ProvincialAreasModel();
                if (userInfo.Data.ProvincialAreas != null && !userInfo.Data.ProvincialAreas.ToString().IsNullOrWhiteSpace())
                {
                    provincialAreas = userInfo.Data.ProvincialAreas.ToString().ToObject<ProvincialAreasModel>();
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
                List<object> fields = new List<object>()
                {
                    new {ModifyField="Level", ModifyValue=cardLevel},
                    new {ModifyField="Source",ModifyValue=dataSource != 0 ? mallCard.Data.DataSource.GetDesc() : ""},
                    new {ModifyField="IsBind", ModifyValue = mallCard.Data.IsBindCard.ToString()},
                    new {ModifyField="LastModifyDate", ModifyValue = userInfo.Data.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    new {ModifyField="Status", ModifyValue = mallCard.Data.Status.GetDesc()},
                    new {ModifyField="ThirdCardNo",ModifyValue = userInfo.Data.ThirdCardNo}
                };
                if (!userInfo.Data.UserName.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "Name",
                        ModifyValue = userInfo.Data.UserName
                    });
                }
                if (userInfo.Data.Gender_New.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Gender",
                        ModifyValue = userInfo.Data.Gender_New.ToGender()
                    });
                }
                if (userInfo.Data.Birthday.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Birthday",
                        ModifyValue = userInfo.Data.Birthday.DateTimeToString()
                    });
                }
                if (!userInfo.Data.Email.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "Email",
                        ModifyValue = userInfo.Data.Email
                    });
                }
                if (!userInfo.Data.Address.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "Address",
                        ModifyValue = userInfo.Data.Address
                    });
                }
                if (!provincialAreas.Province.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "Province",
                        ModifyValue = provincialAreas.Province
                    });
                }
                if (!provincialAreas.City.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "City",
                        ModifyValue = provincialAreas.City
                    });
                }
                if (!provincialAreas.Districts.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "Region",
                        ModifyValue = provincialAreas.Districts
                    });
                }
                if (userInfo.Data.Age_New.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Age",
                        ModifyValue = userInfo.Data.Age_New.Value.ToString()
                    });
                }
                if (!userInfo.Data.Business.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "Job",
                        ModifyValue = userInfo.Data.Business
                    });
                }
                if (!userInfo.Data.IDNum.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "IdentifyNo",
                        ModifyValue = userInfo.Data.IDNum
                    });
                }
                if (userInfo.Data.ChildrenCount_New.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Children",
                        ModifyValue = userInfo.Data.ChildrenCount_New.Value.ToString()
                    });
                }
                if (!userInfo.Data.Wechat.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "WechatId",
                        ModifyValue = userInfo.Data.Wechat
                    });
                }
                if (!userInfo.Data.Reference.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "Recommender",
                        ModifyValue = userInfo.Data.Reference
                    });
                }
                if (!userInfo.Data.InviteCode.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "RecommendCode",
                        ModifyValue = userInfo.Data.InviteCode
                    });
                }
                if (userInfo.Data.IsPostal_New.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "AcceptExpress",
                        ModifyValue = userInfo.Data.IsPostal_New.Value.ToString()
                    });
                }
                if (!userInfo.Data.CarNO.IsNullOrWhiteSpace())
                {
                    fields.Add(new
                    {
                        ModifyField = "CarNumber",
                        ModifyValue = userInfo.Data.CarNO
                    });
                }
                if (userInfo.Data.Education.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Degree",
                        ModifyValue = userInfo.Data.Education.GetDesc()
                    });
                }
                if (userInfo.Data.Marital.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Marriage",
                        ModifyValue = userInfo.Data.Marital.GetDesc()
                    });
                }
                if (userInfo.Data.HasChildren.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "hasChild",
                        ModifyValue = userInfo.Data.HasChildren.GetDesc()
                    });
                }
                if (userInfo.Data.Income.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Income",
                        ModifyValue = userInfo.Data.Income.GetDesc()
                    });
                }
                if (userInfo.Data.Conveyance.HasValue)
                {
                    fields.Add(new
                    {
                        ModifyField = "Traffic",
                        ModifyValue = userInfo.Data.Conveyance.GetDesc()
                    });
                }
                if (userInfo.Data.HobbyList != null && userInfo.Data.HobbyList.Any())
                {
                    fields.Add(new
                    {
                        ModifyField = "Hobby",
                        ModifyValue = string.Join(",", userInfo.Data.HobbyList.Select(s => s.GetDesc()))
                    });
                }
                if (userInfo.Data.FocusInfoList != null && userInfo.Data.FocusInfoList.Any())
                {
                    fields.Add(new
                    {
                        ModifyField = "FollowInfo",
                        ModifyValue = string.Join(",", userInfo.Data.FocusInfoList.Select(s => s.GetDesc()))
                    });
                }
                if (userInfo.Data.AcceptInfoTypeList != null && userInfo.Data.AcceptInfoTypeList.Any())
                {
                    fields.Add(new
                    {
                        ModifyField = "ReceiveInfoType",
                        ModifyValue = string.Join(",", userInfo.Data.AcceptInfoTypeList.Select(s => s.GetDesc()))
                    });
                }
                if (userInfo.Data.ShoppingInterestList != null && userInfo.Data.ShoppingInterestList.Any())
                {
                    fields.Add(new
                    {
                        ModifyField = "ShoppingType",
                        ModifyValue = string.Join(",", userInfo.Data.ShoppingInterestList.Select(s => s.GetDesc()))
                    });
                }
                if (userInfo.Data.ActiveInterestList != null && userInfo.Data.ActiveInterestList.Any())
                {
                    fields.Add(new
                    {
                        ModifyField = "ActivityType",
                        ModifyValue = string.Join(",", userInfo.Data.ActiveInterestList.Select(s => s.GetDesc()))
                    });
                }
                var json = new
                {
                    accountNo = mallCard.Data.CardNo,
                    ModifyList = fields
                }.ToJson();
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "UpdateMemberToThird",
                    Args = new List<string>()
                    {
                      json
                    }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.InnerException?.Message };
            }
        }
        #endregion

        #region 恒泰集团
        /// <summary>
        /// 恒泰 完善资料
        /// [10451,11685]
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> PerfectUserInfo_HengTaiGroup(MQPerfectUserInfoRequest request)
        {
            if (request.Data.IsFromOpenCard)
            {
                return new MQNoResultResponse()
                {
                    Code = 1,
                    Message = "来自开卡"
                };
            }
            try
            {
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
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
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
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
                ProvincialAreasModel provincialAreas = new ProvincialAreasModel();
                if (userInfo.Data != null)
                {
                    if (userInfo.Data.ProvincialAreas != null && !userInfo.Data.ProvincialAreas.ToString().IsNullOrWhiteSpace())
                    {
                        provincialAreas = userInfo.Data.ProvincialAreas.ToString().ToObject<ProvincialAreasModel>();
                    }
                }
                string refid = mallCard.Data.CardNo;
                List<string> data = new List<string>()
                {
                    "MC",
                    refid,
                    userInfo.Data.NickName,
                    userInfo.Data.UserName,
                    userInfo.Data.Birthday.DateTimeToString(),
                    userInfo.Data.Gender_New.ToGender("M","F"),
                    userInfo.Data.IDNum,
                    userInfo.Data.Email,
                    provincialAreas?.Province,
                    provincialAreas?.City,
                    provincialAreas?.Districts,
                    userInfo.Data.Address,
                    userInfo.Data.HasChildren.McToHasChildren(),
                    userInfo.Data.ChildrenCount_New.ToString(),
                    userInfo.Data.Business,
                    userInfo.Data.Conveyance.McToConveyance(),
                    userInfo.Data.Remark1,
                    userInfo.Data.Remark2,
                    userInfo.Data.CarNO
                };
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                     new MVip.Contract.Param.AnyParam()
                     {
                         MallID = request.Data.MallID,
                         Method = "PerfectUserInfo",
                         Args = data
                     })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.InnerException?.Message
                };
            }
        }
        #endregion

        #region 绿地集团
        /// <summary>
        /// 绿地会员信息同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> PerfectUserInfo_LDGroup(MQPerfectUserInfoRequest request)
        {
            try
            {
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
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
                var userInfo = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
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
                var mallMapping = await mallRelationShipRepository.GetAsync(e => !e.IsDel && e.MallID == request.Data.MallID);
                if (mallMapping == null)
                {
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = "商场映射不存在"
                    };
                }

                var syncMem = new
                {
                    Memberid = mallCard.Data.RefID,
                    Memberidno = mallCard.Data.CardNo,
                    Name = userInfo.Data.UserName,
                    Sex = userInfo.Data.Gender_New ?? 0,
                    Birthday = userInfo.Data.Birthday.HasValue ? userInfo.Data.Birthday.Value.ToString("yyyy-MM-dd") : "",
                    Phonenumber = mallCard.Data.Mobile,
                    Membergrade = mallCard.Data.CardTypeID,
                    //Integral = mallCard.Data.Bonus,
                    Registrationtime = userInfo.Data.CreateTime.ToString("yyyy/MM/dd HH:mm:ss"),
                    Carddate = mallCard.Data.CreateTime.ToString("yyyy/MM/dd"),
                    Registerchannel = mallCard.Data.DataSource,
                    Marketid = mallMapping.CrmMallID,
                    Ispay = false
                };
                var sync_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = mallCard.Data.MallID,
                    Method = "LDSyncMemberInfo",
                    Args = new List<string> { DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), syncMem.SerializeObject() }
                });
                if (sync_res.Code == -1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = -1,
                        Message = "接口超时"
                    };
                }
                var ret_status = sync_res.Data.Response.GetXmlInnerText().ToLower().GetJsonString("status");
                return new MQNoResultResponse() { Code = ret_status == "1" ? 1 : 0, Message = sync_res.Data.Response.GetXmlInnerText().ToLower().GetJsonString("message") };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.InnerException?.Message
                };
            }
        }
        #endregion
    }

    public class ModifyFields
    {
        public string ModifyField { get; set; }
        public string ModifyValue { get; set; }
    }
}
