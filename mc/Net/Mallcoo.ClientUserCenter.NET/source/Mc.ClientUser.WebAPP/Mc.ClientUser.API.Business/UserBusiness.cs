using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using ApiCModel = Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.Business
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public class UserBusiness
    {
        /// <summary>
        /// 获取会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ApiCModel.UserGetResponse> Get(long mallID = 0, string mobile = null, long uID = 0)
        {
            ApiCModel.UserGetResponse result = new ApiCModel.UserGetResponse();
            UserGetRequest reqUser = new UserGetRequest()
            {
                MallID = mallID,
                Mobile = mobile,
                UID = uID
            };
            UserGetResponse resUser = await Service.Client.APIClient.GetInstance.GetUserAsync(reqUser);
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<UserCModel, ApiCModel.UserCModel>(resUser.Data);
            result.Data.IsHasPwdUser = resUser.Data.IsHasPwd;

            return result;
        }

        /// <summary>
        /// 获取第三方会员卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ApiCModel.MallCardThirdGetResponse> GetUserCardThirdList(MallCardThirdGetRequest request)
        {
            ApiCModel.MallCardThirdGetResponse result = new ApiCModel.MallCardThirdGetResponse();
            result.Data = new ApiCModel.MallCardThirdCModel();
            MallCardThirdGetResponse res = await ClientUser.Service.Client.APIClient.GetInstance.GetUserCardThirdListAsync(request);
            
            if (res.Code == CodeEnum.Success.GetValue())
            {
                if (res.Data != null && res.Data.Count > 0)
                {
                    var list = res.Data;
                    List<Dictionary<string, string>> ovList = new List<Dictionary<string, string>>();
                    List<ApiCModel.ThirdCardInfo> cardList = new List<ApiCModel.ThirdCardInfo>();
                    for (int i = 0; i < res.Data.Count; i++)
                    {
                        var ov = new Dictionary<string, string>();
                        var cardNo = list[i].CardNO;
                        var cardTitle = list[i].CardTitle;
                        var cardPhoto = list[i].CardPhoto;
                        var userName = list[i].UserName;
                        var mobi = list[i].Mobile;

                        cardList.Add(ModelConverter.ConvertObject<MallCardThirdCModel, ApiCModel.ThirdCardInfo>(list[i]));
                        
                        ov.Add("RefID", list[i].RefID);
                        ov.Add("CardNo", cardNo);
                        ov.Add("UserName", userName);
                        ov.Add("Mobile", mobi);
                        ovList.Add(ov);
                         
                    } 
                    result.Data.ThirdCardList = cardList;
                    result.Data.OVList = JsonConvert.SerializeObject(ovList);
                }
            }
            else
            {
                result.Code = res.Code;
                result.Message = res.Message;
            }
            return result;
        }

        /// <summary>
        /// 提供给MallCard/GetThirdList专用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <summary>
        /// 获取第三方会员卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ApiCModel.MallCardThirdGetResponse> GetUserCardThirdListV2(MallCardThirdGetRequest request)
        {
            ApiCModel.MallCardThirdGetResponse result = new ApiCModel.MallCardThirdGetResponse();
            result.Data = new ApiCModel.MallCardThirdCModel();
            MallCardThirdGetResponse res = await ClientUser.Service.Client.APIClient.GetInstance.GetUserCardThirdListAsync(request);

            if (res.Code == CodeEnum.Success.GetValue())
            {
                if (res.Data != null && res.Data.Count > 0)
                {
                    var list = res.Data;
                    List<Dictionary<string, string>> ovList = new List<Dictionary<string, string>>();
                    List<ApiCModel.ThirdCardInfo> cardList = new List<ApiCModel.ThirdCardInfo>();
                    for (int i = 0; i < res.Data.Count; i++)
                    {
                        var ov = new Dictionary<string, string>();
                        var cardNo = list[i].CardNO;
                        //对cardNo进行拖敏
                        if (cardNo.Length > 3)
                        {
                            cardNo = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(cardNo, 0, 3, isReplace: true);
                            list[i].CardNO = cardNo;
                        }


                        var cardTitle = list[i].CardTitle;
                        var cardPhoto = list[i].CardPhoto;
                        var userName = list[i].UserName;
                        var mobi = list[i].Mobile;

                        cardList.Add(ModelConverter.ConvertObject<MallCardThirdCModel, ApiCModel.ThirdCardInfo>(list[i]));

                        ov.Add("RefID", list[i].RefID);
                        ov.Add("CardNo", cardNo);
                        ov.Add("UserName", userName);
                        ov.Add("Mobile", mobi);
                        ovList.Add(ov);

                    }
                    result.Data.ThirdCardList = cardList;
                    result.Data.OVList = JsonConvert.SerializeObject(ovList);
                }
            }
            else
            {
                result.Code = res.Code;
                result.Message = res.Message;
            }
            return result;
        }

        public async Task<ApiCModel.GradeMarginConditionCModelResponse> GetMallCardUpConditionAsync(ApiCModel.GradeMarginConditionCModelRequest request)
        {
            ApiCModel.GradeMarginConditionCModelResponse result = new ApiCModel.GradeMarginConditionCModelResponse();
            result.Data = new ApiCModel.GradeMarginConditionCModel();
            result.Data.GradeConditionList = new List<ApiCModel.GradeConditionCModel>();
            result.Data.GradeConditionListAnd = new List<List<ApiCModel.GradeConditionCModel>>();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 查询升级条件
            GradeMarginConditionModelRequest gmcRequest = new GradeMarginConditionModelRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID
            };

            var gradeMarginCondition = await Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(gmcRequest);
            if (gradeMarginCondition.Code == CodeEnum.Success.GetValue())
            {
                var conditionData = gradeMarginCondition.Data;

                if (conditionData != null)
                {
                    if (conditionData != null && conditionData.GradeConditionList != null && conditionData.GradeConditionList.Count > 0)
                    {
                        var list = conditionData;
                        result.Data.NextMemberCardName = list.MemberCardName;
                        result.Data.GradeConditionList = getConditionCModelList(list.GradeConditionList);
                    }

                    if (conditionData != null && conditionData.GradeConditionListAnd != null && conditionData.GradeConditionListAnd.Count > 0)
                    {
                        var list = conditionData;
                        result.Data.NextMemberCardName = list.MemberCardName;

                        foreach (var item in conditionData.GradeConditionListAnd)
                        {
                            result.Data.GradeConditionListAnd.Add(getConditionCModelList(item));
                        }
                    }
                }
            }

            // 查询是否开启自动升降级开关
            MallCardSettingGetRequest mcsRequest = new MallCardSettingGetRequest
            {
                MallID = request.MallID
            };
            var mallCardSetting = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(mcsRequest);
            if (mallCardSetting.Code == CodeEnum.Success.GetValue())
            {
                var data = mallCardSetting.Data;
                if (data != null)
                {
                    result.Data.IsCardAutoUpgrade = data.IsCardAutoUpgrade;
                    result.Data.IsCardAutoDegrade = data.IsCardAutoDegrade;
                }
            }

            // 查询会员最近一次等级变更记录
            GetGradeRecordRequest grRequest = new GetGradeRecordRequest
            {
                MallID = request.MallID,
                UserID = request.UserID
            };
            var rgResponse = await Service.Client.APIClient.GetInstance.GetLastGradeRecordAsync(grRequest);
            if (rgResponse.Code == CodeEnum.Success.GetValue())
            {
                var data = rgResponse.Data;
                if (data != null)
                {
                    result.Data.GradeChangeTime = data.CreateTime;
                    result.Data.CalculateTime = data.EndTime.HasValue ? data.EndTime : data.CreateTime;
                }
            }

            // 查询保级条件
            GetMallCardPreDeConditionRequest pdRequest = new GetMallCardPreDeConditionRequest
            {
                MallID = request.MallID,
                UserID = request.UserID
            };
            var pdResponse = await Service.Client.APIClient.GetInstance.GetNewMallCardPreDeConditionAsync(pdRequest);
            if (pdResponse.Code == CodeEnum.Success.GetValue())
            {
                var data = pdResponse.Data;
                if (data != null)
                {
                    result.Data.RunTime = data.RunTime;
                    var list = data.MallCardPreDeDetailList;
                    if (list != null && list.Count > 0)
                    {
                        //是否达到了保级条件
                        List<bool> gradeList = new List<bool>();
                        List<ApiCModel.GradeConditionCModel> conditionList = new List<ApiCModel.GradeConditionCModel>();
                        List<ApiCModel.GradeConditionCModel> conditionListAnd = new List<ApiCModel.GradeConditionCModel>();
                        list = list.Where(t => t.CardTypeAfterID == data.CardTypeAfterID).ToList();
                        foreach (var item in list)
                        {
                            var conditionTitle = string.Empty;
                            var gradeYearConditionStr = string.Empty;
                            switch (item.DeGradeTimeCondition)
                            {
                                case DeGradeTimeCondition.FiscalYear:
                                    if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                                    {
                                        conditionTitle = "本财年积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                    {
                                        conditionTitle = "本财年消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                    {
                                        conditionTitle = "本财年消费次数";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                                    {
                                        conditionTitle = "本财年消费";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                    {
                                        conditionTitle = "本财年任意一日消费金额";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                    {
                                        conditionTitle = "本财年累计基础消费积分";
                                    }                                    
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                    {
                                        conditionTitle = "本财年累计到访频次";
                                    }

                                    break;
                                case DeGradeTimeCondition.RecentlyOneYear:
                                    if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                                    {
                                        conditionTitle = "最近一年积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                    {
                                        conditionTitle = "最近一年消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                    {
                                        conditionTitle = "最近一年消费次数";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                                    {
                                        conditionTitle = "最近一年消费";
                                    }                                  
                                    else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                    {
                                        conditionTitle = $"最近一年内任意一日消费金额";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                    {
                                        conditionTitle = "最近一年累计基础消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                    {
                                        conditionTitle = "最近一年累计到访频次";
                                    }
                                    break;
                                case DeGradeTimeCondition.CurrentTotalYear:
                                    switch (item.GradeTimeYearCondition)
                                    {
                                        case GradeYearCondition.OneYear:
                                        case GradeYearCondition.TwoYear:
                                        case GradeYearCondition.ThreeYear:
                                        case GradeYearCondition.FourYear:
                                        case GradeYearCondition.FiveYear:
                                            gradeYearConditionStr = $"{item.GradeTimeYearCondition.GetValue()}年";
                                            break;
                                        case GradeYearCondition.ThreeMonth:
                                            gradeYearConditionStr = "3个月";
                                            break;
                                        case GradeYearCondition.SixMonth:
                                            gradeYearConditionStr = "6个月";
                                            break;
                                        case GradeYearCondition.NineMonth:
                                            gradeYearConditionStr = "9个月";
                                            break;
                                        case GradeYearCondition.CustomYear:
                                            gradeYearConditionStr = $"{item.CustomNumber}年";
                                            break;
                                        case GradeYearCondition.CustomMonth:
                                            gradeYearConditionStr = $"{item.CustomNumber}个月";
                                            break;
                                        case GradeYearCondition.CustomDay:
                                            gradeYearConditionStr = $"{item.CustomNumber}日";
                                            break;
                                        case GradeYearCondition.CustomYearOnDate:
                                            gradeYearConditionStr = $"{item.CustomNumber}年后{FormatCustomMonthDay(item.CustomNumber,item.CustomMonthDay)}";
                                            break;
                                    };
                                    if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内消费次数";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内消费";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内任意一日消费金额";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内累计基础消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内累计到访频次";
                                    }
                                    break;
                                default:
                                    break;
                            }

                            ApiCModel.GradeConditionCModel condition = new ApiCModel.GradeConditionCModel();
                            var conditionValue = item.ConditionValue > item.MallCardConditionValue ? ((double)item.ConditionValue - (double)item.MallCardConditionValue) : 0;
                            conditionValue = Math.Round(conditionValue, 2, MidpointRounding.AwayFromZero);
                            if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}积分";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}元";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}元";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                            {
                                condition.ConditionValue = $"还需消费{conditionValue}次";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}消费积分";
                            }                            
                            else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                            {
                                condition.ConditionValue = $"还需{conditionValue}累计基础消费积分";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                            {
                                condition.ConditionValue = $"还需{conditionValue}到访频次";
                            }
                            //condition.ConditionValueNum = conditionValue;
                            condition.CurrentValue = item.MallCardConditionValue.ToString();
                            condition.ConditionNumberValue = item.ConditionValue.ToString();
                            condition.ThatDayConsume = item.ThatDayConsume ?? 0;
                            condition.DeGradeCondition = (int)item.DeGradeCondition;
                            condition.ConditionTitle = conditionTitle;
                            condition.ProgressRate = item.ConditionValue == 0 || Math.Round((360 * item.MallCardConditionValue) / item.ConditionValue, 2) > 360 ? 360 : Math.Round((360 * item.MallCardConditionValue) / item.ConditionValue, 2);

                            condition.ConditionType = item.ConditionType == null ? 1 : (item.ConditionType.Value == 0 ? 1 : item.ConditionType.Value);
                            if (condition.ConditionType == 1)
                            {
                                conditionList.Add(condition);
                            }
                            else
                            {
                                conditionListAnd.Add(condition);
                            }
                            condition.IsGraded = (item.MallCardConditionValue >= item.ConditionValue);

                            
                            gradeList.Add(item.MallCardConditionValue >= item.ConditionValue);
                        }
                        result.Data.NextGradingMemberCardName = data.TitleAfter;
                        result.Data.GradingGradeConditionList = conditionList;
                        result.Data.GradingGradeConditionListAnd = conditionListAnd;
                        result.Data.IsGraded = gradeList.All(t => t);
                    }
                }
            }
            return result;
        }

        public async Task<ApiCModel.GradeMarginConditionCModelResponse> GetMallCardUpConditionV2Async(ApiCModel.GradeMarginConditionCModelRequest request)
        {
            ApiCModel.GradeMarginConditionCModelResponse result = new ApiCModel.GradeMarginConditionCModelResponse();
            result.Data = new ApiCModel.GradeMarginConditionCModel();
            result.Data.GradeConditionList = new List<ApiCModel.GradeConditionCModel>();
            result.Data.GradeConditionListAnd = new List<List<ApiCModel.GradeConditionCModel>>();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 查询升级条件
            GradeMarginConditionModelRequest gmcRequest = new GradeMarginConditionModelRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID
            };

            var gradeMarginCondition = await Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(gmcRequest);
            if (gradeMarginCondition.Code == CodeEnum.Success.GetValue())
            {
                var conditionData = gradeMarginCondition.Data;

                if (conditionData != null)
                {
                    if (conditionData != null && conditionData.GradeConditionList != null && conditionData.GradeConditionList.Count > 0)
                    {
                        var list = conditionData;
                        result.Data.NextMemberCardName = list.MemberCardName;
                        result.Data.GradeConditionList = getConditionCModelList(list.GradeConditionList);
                    }

                    if (conditionData != null && conditionData.GradeConditionListAnd != null && conditionData.GradeConditionListAnd.Count > 0)
                    {
                        var list = conditionData;
                        result.Data.NextMemberCardName = list.MemberCardName;

                        foreach (var item in conditionData.GradeConditionListAnd)
                        {
                            result.Data.GradeConditionListAnd.Add(getConditionCModelList(item));
                        }
                    }
                }
            }

            // 查询是否开启自动升降级开关
            MallCardSettingGetRequest mcsRequest = new MallCardSettingGetRequest
            {
                MallID = request.MallID
            };
            var mallCardSetting = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(mcsRequest);
            if (mallCardSetting.Code == CodeEnum.Success.GetValue())
            {
                var data = mallCardSetting.Data;
                if (data != null)
                {
                    result.Data.IsCardAutoUpgrade = data.IsCardAutoUpgrade;
                    result.Data.IsCardAutoDegrade = data.IsCardAutoDegrade;
                }
            }

            // 查询会员最近一次等级变更记录
            GetGradeRecordRequest grRequest = new GetGradeRecordRequest
            {
                MallID = request.MallID,
                UserID = request.UserID
            };
            var rgResponse = await Service.Client.APIClient.GetInstance.GetLastGradeRecordAsync(grRequest);
            if (rgResponse.Code == CodeEnum.Success.GetValue())
            {
                var data = rgResponse.Data;
                if (data != null)
                {
                    result.Data.GradeChangeTime = data.CreateTime;
                    result.Data.CalculateTime = data.EndTime.HasValue ? data.EndTime : data.CreateTime;
                }
            }

            // 查询保级条件
            GetMallCardPreDeConditionRequest pdRequest = new GetMallCardPreDeConditionRequest
            {
                MallID = request.MallID,
                UserID = request.UserID
            };
            var pdResponse = await Service.Client.APIClient.GetInstance.GetNewMallCardPreDeConditionAsync(pdRequest);
            if (pdResponse.Code == CodeEnum.Success.GetValue())
            {
                var data = pdResponse.Data;
                if (data != null)
                {
                    result.Data.RunTime = data.RunTime;
                    var list2 = data.MallCardPreDeDetailList;
                    if (list2 != null && list2.Count > 0)
                    {
                        var myGradeChangeRuleId = list2[0].GradeChangeRuleID;
                        var list = list2.Where(w => w.GradeChangeRuleID == myGradeChangeRuleId).ToList();

                        //是否达到了保级条件
                        List<bool> gradeList = new List<bool>();
                        List<ApiCModel.GradeConditionCModel> conditionList = new List<ApiCModel.GradeConditionCModel>();
                        List<ApiCModel.GradeConditionCModel> conditionListAnd = new List<ApiCModel.GradeConditionCModel>();
                        //list = list.Where(t => t.CardTypeAfterID == data.CardTypeAfterID).ToList();
                        foreach (var item in list)
                        {
                            var conditionTitle = string.Empty;
                            var gradeYearConditionStr = string.Empty;
                            switch (item.DeGradeTimeCondition)
                            {
                                case DeGradeTimeCondition.FiscalYear:
                                    if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                                    {
                                        conditionTitle = "本财年积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                    {
                                        conditionTitle = "本财年消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                    {
                                        conditionTitle = "本财年消费次数";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                                    {
                                        conditionTitle = "本财年消费";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                    {
                                        conditionTitle = $"本财年任意一日消费金额";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                    {
                                        conditionTitle = "本财年累计基础消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                    {
                                        conditionTitle = "本财年累计到访频次";
                                    }
                                    break;
                                case DeGradeTimeCondition.RecentlyOneYear:
                                    if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                                    {
                                        conditionTitle = "最近一年积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                    {
                                        conditionTitle = "最近一年消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                    {
                                        conditionTitle = "最近一年消费次数";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                                    {
                                        conditionTitle = "最近一年消费";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                    {
                                        conditionTitle = "最近一年任意一日消费金额";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                    {
                                        conditionTitle = "最近一年累计基础消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                    {
                                        conditionTitle = "最近一年累计到访频次";
                                    }
                                    break;
                                case DeGradeTimeCondition.CurrentTotalYear:
                                    switch (item.GradeTimeYearCondition)
                                    {
                                        case GradeYearCondition.OneYear:
                                        case GradeYearCondition.TwoYear:
                                        case GradeYearCondition.ThreeYear:
                                        case GradeYearCondition.FourYear:
                                        case GradeYearCondition.FiveYear:
                                            gradeYearConditionStr = $"{item.GradeTimeYearCondition.GetValue()}年";
                                            break;
                                        case GradeYearCondition.ThreeMonth:
                                            gradeYearConditionStr = "3个月";
                                            break;
                                        case GradeYearCondition.SixMonth:
                                            gradeYearConditionStr = "6个月";
                                            break;
                                        case GradeYearCondition.NineMonth:
                                            gradeYearConditionStr = "9个月";
                                            break;
                                        case GradeYearCondition.CustomYear:
                                            gradeYearConditionStr = $"{item.CustomNumber}年";
                                            break;
                                        case GradeYearCondition.CustomMonth:
                                            gradeYearConditionStr = $"{item.CustomNumber}个月";
                                            break;
                                        case GradeYearCondition.CustomDay:
                                            gradeYearConditionStr = $"{item.CustomNumber}日";
                                            break;
                                        case GradeYearCondition.CustomYearOnDate:
                                            gradeYearConditionStr = $"{item.CustomNumber}年后{FormatCustomMonthDay(item.CustomNumber, item.CustomMonthDay)}";
                                            break;
                                    };
                                    if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内消费次数";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内消费";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内任意一日消费金额";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内累计基础消费积分";
                                    }
                                    else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                                    {
                                        conditionTitle = $"变为当前等级之日起{gradeYearConditionStr}内累计到访频次";
                                    }
                                    break;
                                default:
                                    break;
                            }

                            ApiCModel.GradeConditionCModel condition = new ApiCModel.GradeConditionCModel();
                            var conditionValue = item.ConditionValue > item.MallCardConditionValue ? item.ConditionValue - item.MallCardConditionValue : 0;
                            conditionValue = Math.Round(conditionValue, 2, MidpointRounding.AwayFromZero);
                            if (item.DeGradeCondition == DeGradeCondition.BonusLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}积分";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.MoneyLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}元";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.DayConsumeLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}元";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.ConsumeTimeLess)
                            {
                                condition.ConditionValue = $"还需消费{conditionValue}次";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.ConsumeBonusLess)
                            {
                                condition.ConditionValue = $"还需{conditionValue}消费积分";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.CumulativeConsumeBonus)
                            {
                                condition.ConditionValue = $"还需{conditionValue}累计基础消费积分";
                            }
                            else if (item.DeGradeCondition == DeGradeCondition.CumulativeVisitrate)
                            {
                                condition.ConditionValue = $"还需{conditionValue}到访频次";
                            }
                            condition.CurrentValue = item.MallCardConditionValue.ToString();
                            condition.ConditionNumberValue = item.ConditionValue.ToString();
                            condition.ConditionTitle = conditionTitle;
                            condition.ThatDayConsume = item.ThatDayConsume ?? 0;
                            condition.DeGradeCondition = (int)item.DeGradeCondition;
                            condition.ProgressRate = item.ConditionValue == 0 || Math.Round((360 * item.MallCardConditionValue) / item.ConditionValue, 2)  > 360 ? 360 : Math.Round((360 * item.MallCardConditionValue) / item.ConditionValue, 2) ;
                            condition.ConditionType = item.ConditionType == null ? 1 : (item.ConditionType.Value == 0 ? 1 : item.ConditionType.Value);
                            if (condition.ConditionType == 1)
                            {
                                conditionList.Add(condition);
                            }
                            else
                            {
                                conditionListAnd.Add(condition);
                            }
                            condition.IsGraded = (item.MallCardConditionValue >= item.ConditionValue);
                           
                            gradeList.Add(item.MallCardConditionValue >= item.ConditionValue);
                        }
                        result.Data.NextGradingMemberCardName = data.TitleAfter;
                        result.Data.GradingGradeConditionList = conditionList;
                        result.Data.GradingGradeConditionListAnd = conditionListAnd;
                        result.Data.IsGraded = gradeList.All(t => t);
                    }
                }

            }

            return result;
        }

        private List<ApiCModel.GradeConditionCModel> getConditionCModelList(List<GradeConditionModel> list)
        {
            List<ApiCModel.GradeConditionCModel> conditionList = new List<ApiCModel.GradeConditionCModel>();
            foreach (var item in list)
            {
                var conditionTitle = string.Empty;
                switch (item.UpGradeTimeCondition)
                {
                    case UpGradeTimeCondition.AllTime:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "累计积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "累计消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "累计消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.CurrentDay:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "今日积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "今日消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "今日消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "今日累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "今日累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.CurrentMonth:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "本月积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "本月消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "本月消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "本月累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "本月累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.CurrentTotalYear:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {

                            conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.FiscalYear:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "本财年积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "本财年消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "本财年消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "本财年累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "本财年累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.ForThreeMonth:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "连续三个月积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "连续三个月消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "连续三个月消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "连续三个月累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "连续三个月累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOne180Days:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "最近180天积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "最近180天消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "最近180天消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "最近180天累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "最近180天累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOneNinetyDays:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "最近90天积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "最近90天消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "最近90天消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "最近90天累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "最近90天累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOneThirtyDays:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "最近30天积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "最近30天消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "最近30天消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "最近30天累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "最近30天累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.RecentlyOneYear:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = "最近一年积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = "最近一年消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = "最近一年消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = "最近一年累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = "最近一年累计到访频次";
                        }
                        break;
                    case UpGradeTimeCondition.TotalYear:
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内消费";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                        {
                            conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内累计基础消费积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                        {
                            conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内累计到访频次";
                        }
                        break;
                }

                ApiCModel.GradeConditionCModel condition = new ApiCModel.GradeConditionCModel();
                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                {
                    condition.ConditionValue = $"还需{item.ConditionValue}积分";
                }
                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                {
                    condition.ConditionValue = $"还需{item.ConditionValue}元";
                }
                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                {
                    condition.ConditionValue = $"还需{item.ConditionValue}消费积分";
                }
                else if (item.UpGradeCondition == UpGradeCondition.CumulativeConsumeBonus)
                {
                    condition.ConditionValue = $"还需{item.ConditionValue}累计基础消费积分";
                }
                else if (item.UpGradeCondition == UpGradeCondition.CumulativeVisitrate)
                {
                    condition.ConditionValue = $"还需{item.ConditionValue}累计到访频次";
                }
                condition.CurrentValue = item.CurrentConditionValue.ToString();
                condition.ConditionNumberValue = item.ConditionSumValue.ToString();
                condition.ConditionTitle = conditionTitle;
                condition.ProgressRate = item.ConditionSumValue == 0 || Math.Round((360 * item.CurrentConditionValue) / item.ConditionSumValue , 0) > 360 ? 360 : Math.Round((360 * item.CurrentConditionValue) / item.ConditionSumValue , 0);
                conditionList.Add(condition);
            }

            return conditionList;
        }

        /// <summary>
        /// 将MM/dd格式转为中文月日描述，如02/05→2月5日
        /// </summary>
        private static string FormatCustomMonthDay(int customNumber, string customMonthDay)
        {
            if (string.IsNullOrWhiteSpace(customMonthDay) || !customMonthDay.Contains("/"))
            {
                return customMonthDay ?? string.Empty;
            }
            string[] parts = customMonthDay.Split("/");
            if (parts.Length < 2 || !int.TryParse(parts[0], out var month) || !int.TryParse(parts[1], out var day))
            {
                return customMonthDay;
            }
            //int month = int.Parse(parts[0].Trim());
            //int day = int.Parse(parts[1].Trim());
            if (month < 1 || month > 12 || day < 1)
            {
                return string.Empty;
            }
            var year = DateTime.Now.Year + customNumber;
            int maxDay = DateTime.DaysInMonth(year, month);
            if (day > maxDay)
            {
                day = maxDay;
            }
            var myDate = new DateTime(year, month, day);
            myDate = myDate.AddDays(-1);
            return $"{myDate.Month}月{myDate.Day}日";
        }
    }
}
