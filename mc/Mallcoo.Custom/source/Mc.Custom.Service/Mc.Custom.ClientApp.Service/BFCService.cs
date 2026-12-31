using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Code;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.BFC;
using Mc.Custom.Entity.BFC;
using Mc.Custom.BaseRepository.Mongo;
using MongoDB.Repository;
using Mc.Custom.ClientApp.Service.MQBusiness;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.Entity.GHHL;

namespace Mc.Custom.ClientApp.Service
{
    public class BFCService
    {
        #region 

        #endregion

        #region 数据库访问
        public static BFCReceiveFYHAwardLogRepo bFCReceiveFYHAwardLogRepo => MongoDB.Repository.RepositoryContainer.Resolve<BFCReceiveFYHAwardLogRepo>();

        private static MLong_CustomRepostory<BlackCardRights> rightsRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<BlackCardRights>>();
        private static MLong_CustomRepostory<BlackCardTagRights> tagRightsRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<BlackCardTagRights>>();

        private static BFCBlackCardCustomerServiceConfigRepo blackCardCustomerServiceConfigRepo => RepositoryContainer.Resolve<BFCBlackCardCustomerServiceConfigRepo>();

        private static MLong_CustomRepostory<BFCPayRewardBonusConfig> payRewardBonusConfigRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<BFCPayRewardBonusConfig>>();


        #endregion

        #region 领取享道奖励
        /// <summary>
        ///领取享道奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> ReceiveEnjoyRoadReward(ReceiveRewardRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel<string>
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            var rewardInfoRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetUserRewardInfo",
                Args = new List<string> { cardRes.Data.Mobile }
            })).ConfigureAwait(false);
            if (rewardInfoRes.Code != 1)
            {
                return new ResponseModel<string>
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };

            }
            var rewardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<RewardInfoModel>(rewardInfoRes.Data);
            if (rewardInfo.errCode == "0" && rewardInfo.data != null)
            {
                return new ResponseModel<string>
                {
                    Data = rewardInfo.data.rewardType
                };
            }
            else
            {
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = rewardInfo.errMsg
                };
            }
        }
        #endregion

        #region 获取用户信息用户(用户对接复游会)
        /// <summary>
        /// 获取用户信息用户(用户对接复游会)
        /// </summary>
        /// <returns></returns>
        public static async Task<MemberInfoForFYHResponse> GetMemberInfoForFYH(MemberInfoForFYHRequest request)
        {
            var result = new MemberInfoForFYH();
            ///获取user
            var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.MallID, UID = request.UID });
            if (userResponse.Code != 1)
            {
                return new MemberInfoForFYHResponse
                {
                    Code = userResponse.Code,
                    Message = userResponse.Message
                };
            }
            result.NickName = userResponse.Data.NickName;
            result.UserName = userResponse.Data.UserName;
            result.Mobile = userResponse.Data.Mobile;
            ///获取会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new MemberInfoForFYHResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            result.CardLevel = cardRes.Data.CardLevel;
            result.CardTitle = cardRes.Data.CardTitle;
            result.CardTypeID = cardRes.Data.CardTypeID;
            //获取卡配置
            var configStr = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "BFC_FYHRights_CardConfig" });
            if (configStr == null || configStr.Data == null)
            {
                return new MemberInfoForFYHResponse
                {
                    Code = 0,
                    Message = "开配置查询失败"
                };
            }
            var configValueObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FYHRightsCardConfig>>(configStr.Data.ConfigValue);
            var configValue = configValueObj.Where(x => x.bfcCardLevel == result.CardLevel).FirstOrDefault();
            if (configValue == null)
            {
                return new MemberInfoForFYHResponse
                {
                    Code = 0,
                    Message = "开配置查询失败"
                };
            }
            result.fyhCardCode = configValue.fyhCardCode;
            result.bfcCardTitle = configValue.bfcCardTitle;
            result.fyhCardTitle = configValue.fyhCardTitle;
            var log = await bFCReceiveFYHAwardLogRepo.GetLogByCode(request.MallID, request.UID, result.fyhCardCode);
            if (log == null)//当日志等于null表示未领取
            {
                var change = await MallCardService.GetLastMallCardGradeChange(new ContractModel.MallCard.GetMallCardGradeChangeRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                });
                if (change.Code != 1 || change.Data == null || change.Data.Type == Enum.MallCard.GradeChangeType.Down)//没有升降级记录或者降级
                {
                    result.RewardType = 0;//表示未领取
                }
                else
                {
                    result.RewardType = 2;//表示升级领取
                }
            }
            else//已经领取
            {
                result.RewardType = 1;//表示已领取
            }
            return new MemberInfoForFYHResponse()
            {
                Code = 1,
                Data = result
            };
        }
        #endregion

        #region 领取复游会奖励
        /// <summary>
        /// 领取复游会奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ReceiveFYHAward(ReceiveFYHAwardRequest request)
        {
            ///获取会员信息
            #region  获取会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            #endregion

            #region 拼接log
            var log = new Entity.BFC.BFCReceiveFYHAwardLog()
            {
                MallID = request.MallID,
                UID = request.UID,
                CardTypeID = cardRes.Data.CardTypeID,
                CardLevel = cardRes.Data.CardLevel,
                CardTitle = cardRes.Data.CardTitle,
                CardCode = request.CardCode,
                CreateTime = DateTime.Now
            };
            #endregion


            #region  获取默认参数
            var configStr = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "BFC_FYCommonOpenCard_Para" });
            if (configStr == null || configStr.Data == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "领取失败"
                };
            }
            var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(configStr.Data.ConfigValue) as Newtonsoft.Json.Linq.JObject;
            #endregion
            var anyrequest = new
            {
                phone = cardRes.Data.Mobile,
                memberGrade = request.CardCode,
                acceptSource = configObj.Value<string>("acceptSource"),
                memo = configObj.Value<string>("memo"),
                isFolidayMeb = configObj.Value<string>("isFolidayMeb"),
            };
            var rewardInfoRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "FYCommonOpenCard",
                Args = new List<string> { JsonConvert.SerializeObject(anyrequest) }
            })).ConfigureAwait(false);
            if (rewardInfoRes.Code != 1)
            {
                await InsertAwardLog(request, log, false, "领取奖励失败");
                return new ResponseModel
                {
                    Code = rewardInfoRes.Code,
                    Message = "领取奖励失败"
                };
            }
            var rewardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<ReceiveFYHAwardModel>(rewardInfoRes.Data);
            if (rewardInfo.errno != 0)
            {
                await InsertAwardLog(request, log, false, $"领取奖励失败:{rewardInfo.Data}:{rewardInfo.msg}");
                return new ResponseModel
                {
                    Code = 0,
                    Message = $"领取奖励失败:{rewardInfo.msg}"
                };
            }
            else  //查询卡配置插入一条log
            {
                await InsertAwardLog(request, log, true, "");
            }
            return new ResponseModel()
            {
                Code = 1
            };
        }
        #endregion

        #region  插入复游会领取奖励log
        /// <summary>
        /// 插入复游会领取奖励log
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isSuccess"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        private static async Task InsertAwardLog(ReceiveFYHAwardRequest request, Entity.BFC.BFCReceiveFYHAwardLog log, bool isSuccess, string Message)
        {
            log.IsSuccess = isSuccess;
            log.Remark = Message;
            await bFCReceiveFYHAwardLogRepo.InsertAsync(log);
        }
        #endregion

        #region 升级规则 ，顶级卡过期时间，消费积分记录总值
        public static async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ClientUser.Service.ContractModel.GradeMarginConditionModelRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallCardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = mallCardRes.Code, Message = mallCardRes.Message };
            }
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = cardRes.Code, Message = cardRes.Message };
            }


            if (mallCardRes.Data != null)
            {
                var upCondition = Mc.Util.ModelConverter.ConvertObject<Mc.ClientUser.Service.ContractModel.GradeMarginConditionModel, GetMallCardUpConditionModel>(mallCardRes.Data);

                if (mallCardRes.Data.GradeConditionList != null && mallCardRes.Data.GradeConditionList.Count > 0)
                {
                    List<ContractModel.BFC.GradeConditionModel> conditionList = upCondition.GradeConditionList.Where(x => x.UpGradeTimeCondition != 3).ToList();
                    var minCondition = conditionList.Where(x => x.ConditionValue == conditionList.Max(y => y.ConditionValue)).FirstOrDefault();
                    if (minCondition != null)
                    {
                        upCondition.ConditionSumValue = minCondition.ConditionSumValue;
                        upCondition.ConditionValue = minCondition.ConditionValue;
                        upCondition.CurrentConditionValue = minCondition.CurrentConditionValue;
                    }
                    foreach (ContractModel.BFC.GradeConditionModel cModel in upCondition.GradeConditionList)
                    {
                        switch (cModel.UpGradeTimeCondition)
                        {
                            case 1:
                                cModel.UpGradeTimeConditionDes = "再消费";
                                break;
                            case 2:
                                cModel.UpGradeTimeConditionDes = "最近一年再消费";
                                break;
                            case 3:
                                cModel.UpGradeTimeConditionDes = "今日再消费";
                                break;
                            case 4:
                                cModel.UpGradeTimeConditionDes = "当月再消费";
                                break;
                            case 5:
                                cModel.UpGradeTimeConditionDes = "本财年再消费";
                                break;
                            case 6:
                                cModel.UpGradeTimeConditionDes = "自办卡日起再消费";
                                break;
                            case 7:
                                cModel.UpGradeTimeConditionDes = "当前卡级内再消费";
                                break;
                            case 8:
                                cModel.UpGradeTimeConditionDes = "30日内再消费";
                                break;
                            case 9:
                                cModel.UpGradeTimeConditionDes = "90日内再消费";
                                break;
                            case 11:
                                cModel.UpGradeTimeConditionDes = "连续三个月内再消费";
                                break;
                            default:
                                cModel.UpGradeTimeConditionDes = "";
                                break;
                        }

                    }
                }
                mallCardRes.Data.CurrentMemberCardID = cardRes.Data.CardTypeID.HasValue ? cardRes.Data.CardTypeID.Value : mallCardRes.Data.CurrentMemberCardID;
                #region 获取卡级配置
                var BlackCardLevel = ClientUser.Enum.CardLevel.Level0;
                var HighestCardLevel = ClientUser.Enum.CardLevel.Level0;
                //打标签
                var extentionConfigRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "BFC_Components_CardConfig"
                });
                if (extentionConfigRes.Code == 1)
                {
                    try
                    {
                        BlackCardLevel = (ClientUser.Enum.CardLevel)int.Parse(extentionConfigRes.Data.ConfigValue.GetJsonString("BlackCardLevel"));
                        HighestCardLevel= (ClientUser.Enum.CardLevel)int.Parse(extentionConfigRes.Data.ConfigValue.GetJsonString("HighestCardLevel"));
                    }
                    catch (Exception ex)
                    {

                        //throw;
                    }
                }
                #endregion
                //顶级卡处理 消费总积分
                //if (mallCardRes.Data.MemberCardID == 0 && string.IsNullOrEmpty(mallCardRes.Data.MemberCardName))
                if (cardRes.Data.CardLevel == HighestCardLevel || cardRes.Data.CardLevel == BlackCardLevel)
                {  //3  白金卡 ；4 黑卡
                    GradeChangeRuleModel gcRuleModel = new GradeChangeRuleModel();
                    gcRuleModel.CurrentMemberCardConfigID = mallCardRes.Data.CurrentMemberCardID;
                    gcRuleModel.CurrentMemberCardConfigTitle = mallCardRes.Data.CurrentMemberCardName;

                    //默认到期时间
                    DateTime expirationDate = new DateTime(DateTime.Now.Year, 12, 31);

                    //顶级卡 获取最近升降级记录 计算消费总额，
                    var gradeRecordRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new ClientUser.Service.ContractModel.GetGradeRecordRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID
                    });
                    if (gradeRecordRes.Code == 1 && gradeRecordRes.Data != null && gradeRecordRes.Data.Count > 0)
                    {
                        expirationDate = gradeRecordRes.Data.Where(e=>e.CreateTime.HasValue).Max(o => o.CreateTime.Value);

                        //暂时计算全部消费金额
                        Mc.Consume.Service.ContractModel.GetConsumeListResponse consumeList;
                        int _pageSize = 100;
                        int _pageIndex = 1;
                        do
                        {
                            consumeList = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest()
                            {
                                MallID = request.MallID,
                                UserID = request.UID,
                                PageSize = _pageSize,
                                PageIndex = _pageIndex,
                                ConsumeStartTime = expirationDate,
                                ConsumeEndTime = DateTime.Now,
                            });
                            if (consumeList.Code == 1 && consumeList.Data.Count > 0)
                            {
                                foreach (var item in consumeList.Data.consumeHistoryList)
                                {
                                    gcRuleModel.TotalAmountBonus += item.Amount;
                                }
                            }
                            _pageIndex++;
                        } while (consumeList.Data != null && consumeList.Data.consumeHistoryList != null && consumeList.Data.consumeHistoryList.Count == _pageSize);

                        #region 通过用户中心客户端接口获取消费积分
                        //当前等级后，获取之后的消费积分明细
                        //var consumeBonusListRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonusListAsync(new ClientUser.Service.ContractModel.GetConsumeBonusModelRequest()
                        //{
                        //    MallID = request.MallID,
                        //    UserID = request.UID,
                        //    ConsumeStartTime = expirationDate,
                        //    PageSize = 100000
                        //});

                        //if (consumeBonusListRes.Code == 1 && consumeBonusListRes.Data != null && consumeBonusListRes.Data.Count > 0 && consumeBonusListRes.Data.ConsBonusDetailList != null && consumeBonusListRes.Data.ConsBonusDetailList.Count > 0)
                        //{
                        //    double totalAmountBonus = 0.0;
                        //    foreach (ClientUser.Service.ContractModel.ConsumeBonusDetail consumeModel in consumeBonusListRes.Data.ConsBonusDetailList)
                        //    {
                        //        totalAmountBonus += consumeModel.Amount;
                        //    }
                        //    gcRuleModel.TotalAmountBonus = totalAmountBonus;

                        //}
                        #endregion

                    }


                    //顶级卡 获取降级规则 计算卡级过期时间
                    var gradeChangeRuleRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetNewGradeChangeRuleListAsync(new ClientUser.Service.ContractModel.NewGradeChangeRuleRequest {
                        MallID = request.MallID,
                        UserID = request.UID
                    });


                    if (gradeChangeRuleRes.Code == 1)
                    {
                        if (gradeChangeRuleRes.Data != null && gradeChangeRuleRes.Data.Count > 0)
                        {
                            foreach (ClientUser.Service.ContractModel.NewGradeChangeRuleCModel ruleModel in gradeChangeRuleRes.Data)
                            {
                                if (ruleModel.CurrentMemberCardConfigID == mallCardRes.Data.CurrentMemberCardID && ruleModel.GradeType == ClientUser.Enum.GradeType.Degrade)
                                {
                                    gcRuleModel.CurrentMemberCardLevel = (int)ruleModel.PositionCardLevel;
                                    if (ruleModel.GradeConditionList != null && ruleModel.GradeConditionList.Count > 0)
                                    {
                                        ClientUser.Service.ContractModel.NewGradeCondition gradeModel = ruleModel.GradeConditionList.FirstOrDefault();
                                        if (gradeModel != null)
                                        {
                                            if (gradeModel.DeGradeTimeCondition == ClientUser.Enum.DeGradeTimeCondition.FiscalYear)
                                            {
                                                //本财年  12月31号
                                                if (expirationDate.Year < DateTime.Now.Year)
                                                {
                                                    expirationDate = expirationDate.AddYears(DateTime.Now.Year - expirationDate.Year);
                                                }
                                                else if (expirationDate.DayOfYear <= DateTime.Now.DayOfYear)
                                                {
                                                    expirationDate = expirationDate.AddYears(1);
                                                }
                                                if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                {
                                                    expirationDate = expirationDate.AddYears(1);
                                                }
                                                expirationDate = new DateTime(expirationDate.Year, 12, 31);
                                                gcRuleModel.ExpirationDate = expirationDate.Date.ToString("yyyy/MM/dd");
                                                gcRuleModel.DeGradeTimeConditionDes = "本财年再消费";
                                            }
                                            else if (gradeModel.DeGradeTimeCondition == ClientUser.Enum.DeGradeTimeCondition.RecentlyOneYear)
                                            {
                                                if (expirationDate.Year < DateTime.Now.Year)
                                                {
                                                    expirationDate = expirationDate.AddYears(DateTime.Now.Year - expirationDate.Year);
                                                }
                                                else if (expirationDate.DayOfYear <= DateTime.Now.DayOfYear)
                                                {
                                                    expirationDate = expirationDate.AddYears(1);
                                                }
                                                if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                {
                                                    expirationDate = expirationDate.AddYears(1);
                                                }
                                                gcRuleModel.ExpirationDate = expirationDate.Date.ToString("yyyy/MM/dd");
                                                gcRuleModel.DeGradeTimeConditionDes = "最近一年再消费";

                                            }
                                            else
                                            {
                                                #region 降级时间
                                                if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.OneYear)
                                                {
                                                    if (expirationDate.Year < DateTime.Now.Year)
                                                    {
                                                        expirationDate = expirationDate.AddYears(DateTime.Now.Year - expirationDate.Year);
                                                    }
                                                    else if (expirationDate.DayOfYear <= DateTime.Now.DayOfYear)
                                                    {
                                                        expirationDate = expirationDate.AddYears(1);
                                                    }
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddYears(1);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = "一年内再消费";

                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.TwoYear)
                                                {
                                                    expirationDate = expirationDate.AddYears(2);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddYears(2);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = "两年内再消费";

                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.ThreeYear)
                                                {
                                                    expirationDate = expirationDate.AddYears(3);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddYears(3);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = "三年内再消费";

                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.FourYear)
                                                {
                                                    expirationDate = expirationDate.AddYears(4);
                                                    gcRuleModel.DeGradeTimeConditionDes = "四年内再消费";

                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.FiveYear)
                                                {
                                                    expirationDate = expirationDate.AddYears(5);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddYears(5);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = "五年内再消费";

                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.ThreeMonth)
                                                {
                                                    expirationDate = expirationDate.AddMonths(3);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddMonths(3);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = "三个月内再消费";

                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.SixMonth)
                                                {
                                                    expirationDate = expirationDate.AddMonths(6);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddMonths(6);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = "六个月内再消费";
                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.NineMonth)
                                                {
                                                    expirationDate = expirationDate.AddMonths(9);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddMonths(9);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = "九个月内再消费";
                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.CustomDay)
                                                {
                                                    expirationDate = expirationDate.AddDays(gradeModel.CustomNumber);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddDays(gradeModel.CustomNumber);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = $"{gradeModel.CustomNumber}天内再消费";
                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.CustomMonth)
                                                {
                                                    expirationDate = expirationDate.AddMonths(gradeModel.CustomNumber);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddMonths(gradeModel.CustomNumber);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = $"{gradeModel.CustomNumber}个月内再消费";
                                                }
                                                else if (gradeModel.GradeTimeYearCondition == ClientUser.Enum.GradeYearCondition.CustomYear)
                                                {
                                                    expirationDate = expirationDate.AddYears(gradeModel.CustomNumber);
                                                    if (gradeModel.ConditionValue < gcRuleModel.TotalAmountBonus)//保级成功，有效期再加
                                                    {
                                                        expirationDate = expirationDate.AddYears(gradeModel.CustomNumber);
                                                    }
                                                    gcRuleModel.DeGradeTimeConditionDes = $"{gradeModel.CustomNumber}年内再消费";
                                                }
                                                #endregion
                                                gcRuleModel.ExpirationDate = expirationDate.Date.ToString("yyyy/MM/dd");
                                            }
                                            gcRuleModel.DeGradeTimeConditionDes = "有效期内再消费";
                                            gcRuleModel.BonusCondition = gradeModel.ConditionValue;
                                        }

                                    }

                                }
                            }
                        }
                    }

                    upCondition.DeGradeCondition = gcRuleModel;
                    upCondition.GradeConditionList = null;
                }


                return new GetMallCardUpConditionResponse
                {
                    Code = 1,
                    Data = upCondition
                };
            }

            return new GetMallCardUpConditionResponse { Code = 1, Data = null, Message = mallCardRes.Message };

        }
        #endregion

        #region BFC卡级信息
        public static async Task<UserAndMallCardListResponse> GetUserAndMallCardList(CommonRequest request)
        {
            var response = new UserAndMallCardListResponse();
            var resData = new UserAndMallCardListModel();

            var cardList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = request.MallID
            });
            if (cardList.Code == (int)CodeEnum.Success)
            {
                resData.MemberCardList = cardList.Data.Select(e =>
                {
                    return new ContractModel.BFC.MemberCardLevelModel
                    {
                        CardLevel = Convert.ToInt32(e.CardLevel),
                        Code = e.Code,
                        ID = e.ID,
                        Photo = e.Photo,
                        Title = e.Title
                    };
                }).ToList();
            }

            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (userResponse.Code == 1)
            {
                var data = userResponse.Data;
                resData.Avatar = data.Avatar;
            }
            else
            {
                response.Code = userResponse.Code;
                response.Message = userResponse.Message;
                return response;
            }

            if (cardList.Code != (int)CodeEnum.Success)
            {
                response.Code = cardList.Code;
                response.Message = cardList.Message;
                return response;
            }
            if (cardRes.Code == 1)
            {
                var cardData = cardRes.Data;
                resData.MallCooMemberCardID = cardData.CardTypeID.HasValue ? cardData.CardTypeID.Value : 0;
            }
            else
            {
                response.Code = cardRes.Code;
                response.Message = cardRes.Message;
                return response;
            }


            var mallCardUpCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ClientUser.Service.ContractModel.GradeMarginConditionModelRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });

            if (mallCardUpCondition.Code == 1 && mallCardUpCondition.Data != null)
            {
                var upCondition = Mc.Util.ModelConverter.ConvertObject<ClientUser.Service.ContractModel.GradeMarginConditionModel, GetMallCardUpConditionModel>(mallCardUpCondition.Data);
                resData.CurrentMemberCardID = upCondition.CurrentMemberCardID;
                resData.CurrentMemberCardName = upCondition.CurrentMemberCardName;
                resData.MemberCardID = upCondition.MemberCardID;
                resData.MemberCardName = upCondition.MemberCardName;
                if (mallCardUpCondition.Data.GradeConditionList != null && mallCardUpCondition.Data.GradeConditionList.Count > 0)
                {
                    List<ContractModel.BFC.GradeConditionModel> conditionList = upCondition.GradeConditionList.Where(x => x.UpGradeTimeCondition != 3).ToList();
                    var minCondition = conditionList.Where(x => x.ConditionValue == conditionList.Max(y => y.ConditionValue)).FirstOrDefault();
                    if (minCondition != null)
                    {
                        resData.ConditionValue = minCondition.ConditionValue;
                    }
                }
            }
            response.Code = 1;
            response.Data = resData;
            return response;
        }

        //获取用户信息及下一卡级 条件
        public static async Task<UserAndUpConditionResponse> GetUserAndUpCondition(CommonRequest request)

        {
            var response = new UserAndUpConditionResponse();
            var resData = new UserAndUpConditionModel();

            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (userResponse.Code == 1)
            {
                var data = userResponse.Data;
                resData.Avatar = data.Avatar;
            }
            else
            {
                response.Code = userResponse.Code;
                response.Message = userResponse.Message;
                return response;
            }
            if (cardRes.Code == 1)
            {
                var cardData = cardRes.Data;
                resData.MallCooMemberCardID = cardData.CardTypeID.HasValue ? cardData.CardTypeID.Value : 0;
                resData.CardLevel = (int)cardData.CardLevel;
            }
            else
            {
                response.Code = cardRes.Code;
                response.Message = cardRes.Message;
                return response;
            }

            var mallCardUpCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ClientUser.Service.ContractModel.GradeMarginConditionModelRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });

            if (mallCardUpCondition.Code == 1 && mallCardUpCondition.Data != null)
            {

                if (mallCardUpCondition.Data.GradeConditionList != null && mallCardUpCondition.Data.GradeConditionList.Count > 0)
                {
                    var upCondition = Mc.Util.ModelConverter.ConvertObject<ClientUser.Service.ContractModel.GradeMarginConditionModel, UserAndUpConditionModel>(mallCardUpCondition.Data);

                    foreach (ContractModel.BFC.UserGradeConditionModel cModel in upCondition.GradeConditionList)
                    {
                        switch (cModel.UpGradeTimeCondition)
                        {
                            case 1:
                                cModel.UpGradeTimeConditionDes = "消费满";
                                break;
                            case 2:
                                cModel.UpGradeTimeConditionDes = "最近一年消费满";// "最近一年再消费";
                                break;
                            case 3:
                                cModel.UpGradeTimeConditionDes = "今日消费满";
                                break;
                            case 4:
                                cModel.UpGradeTimeConditionDes = "当月消费满";
                                break;
                            case 5:
                                cModel.UpGradeTimeConditionDes = "本财年消费满";
                                break;
                            case 6:
                                cModel.UpGradeTimeConditionDes = "自办卡日起消费满";
                                break;
                            case 7:
                                cModel.UpGradeTimeConditionDes = "当前卡级内消费满";
                                break;
                            case 8:
                                cModel.UpGradeTimeConditionDes = "30日内消费满";
                                break;
                            case 9:
                                cModel.UpGradeTimeConditionDes = "90日内消费满";
                                break;
                            case 11:
                                cModel.UpGradeTimeConditionDes = "连续三个月内消费满";
                                break;
                            default:
                                cModel.UpGradeTimeConditionDes = "";
                                break;
                        }

                    }
                    resData.MemberCardID = upCondition.MemberCardID;
                    resData.MemberCardName = upCondition.MemberCardName;
                    resData.CurrentMemberCardName = upCondition.CurrentMemberCardName;
                    resData.GradeConditionList = upCondition.GradeConditionList;
                }
                resData.CurrentMemberCardID = cardRes.Data.CardTypeID.HasValue ? cardRes.Data.CardTypeID.Value : mallCardUpCondition.Data.CurrentMemberCardID;

            }
            response.Code = 1;
            response.Data = resData;
            return response;
        }

        #endregion


        #region 根据用户ID 获取用户标签，换取 后台配置显示标签
        public static async Task<BFCUserTagResponse> GetUserTagByUserID(BFCTagRightsRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new ClientUser.Service.ContractModel.GetMemberTagByUserIDRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new BFCUserTagResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            if (cardRes.Data == null || cardRes.Data.MemberTagList == null || cardRes.Data.MemberTagList.Count <= 0)
            {
                return new BFCUserTagResponse
                {
                    Code = 0,
                    Message = "该用户没有相应标签"
                };
            }

            List<long> tagIDs = cardRes.Data.MemberTagList.Select(o => o.ID).ToList();

            var tagInfoList = await tagRightsRepostory.GetListAsync(x => tagIDs.Contains(x.TagID) && x.IsDel == false);
            if (tagInfoList != null && tagInfoList.Count > 0)
            {
                var tagInfo = tagInfoList[0];
                //配置标签信息
                var tagData = Mc.Util.ModelConverter.ConvertObject<BlackCardTagRights, BFCUserTagModel>(tagInfo);
                if (tagInfo.TelType == 1)
                {
                    tagData.TelNum = tagInfo.PhoneNumber;
                }
                else if (tagInfo.TelType == 2)
                {
                    tagData.TelNum = "(" + tagInfo.Code + ")" + tagInfo.CodeNumber;
                }
                return new BFCUserTagResponse
                {
                    Code = 1,
                    Data = tagData
                };
            }

            return new BFCUserTagResponse
            {
                Code = 0,
                Message = "未找到该用户相应标签"
            };
        }

        #endregion

        #region 根据用户ID 获取对应标签权益
        public static async Task<BFCTagRightsResponse> GetTagRightsByUserID(BFCTagRightsRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new ClientUser.Service.ContractModel.GetMemberTagByUserIDRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new BFCTagRightsResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            if (cardRes.Data == null || cardRes.Data.MemberTagList == null || cardRes.Data.MemberTagList.Count <= 0)
            {
                return new BFCTagRightsResponse
                {
                    Code = 0,
                    Message = "该用户没有相应标签"
                };
            }

            List<long> tagIDs = cardRes.Data.MemberTagList.Select(o => o.ID).ToList();
            var tagInfoList = await tagRightsRepostory.GetListAsync(x => tagIDs.Contains(x.TagID) && x.IsDel == false);
            if (tagInfoList != null && tagInfoList.Count > 0)
            {
                var tagInfo = tagInfoList[0];
                //配置标签信息
                var tagData = Mc.Util.ModelConverter.ConvertObject<BlackCardTagRights, BFCTagRightsModel>(tagInfo);
                if (tagInfo.TelType == 1)
                {
                    tagData.TelNum = tagInfo.PhoneNumber;
                }
                else if (tagInfo.TelType == 2)
                {
                    tagData.TelNum = "(" + tagInfo.Code + ")" + tagInfo.CodeNumber;
                }
                tagData.TelPhoto = tagInfo.Photo;
                if (tagData.ClassifyRights != null && tagData.ClassifyRights.Count > 0)
                {
                    var classifyList = new List<BFCClassifyRightsModel>();
                    tagData.TagRightsList = new List<TagRightsModel>();
                    //分类标签权益
                    foreach (var classify in tagInfo.ClassifyRights)
                    {
                        var classifyRightsList = await rightsRepostory.GetListAsync(x => classify.RightsID.Contains(x.ID) && x.IsDel == false);
                        var classifyTagRightsList = Mc.Util.ModelConverter.ConvertObject<List<BlackCardRights>, List<TagRightsModel>>(classifyRightsList);
                        var ClassifyRights = new BFCClassifyRightsModel()
                        {
                            Title = classify.Title,
                            TagRightsList = classifyTagRightsList
                        };
                        classifyList.Add(ClassifyRights);

                        List<TagRightsModel> tlist = tagData.TagRightsList.Concat(classifyTagRightsList).ToList<TagRightsModel>();
                        tagData.TagRightsList = tlist;
                    }
                    tagData.ClassifyRights = classifyList;

                    return new BFCTagRightsResponse
                    {
                        Code = 1,
                        Data = tagData

                    };
                }

                var rightsList = await rightsRepostory.GetListAsync(x => tagInfo.RightsID.Contains(x.ID) && x.IsDel == false);
                var tagRightsList = Mc.Util.ModelConverter.ConvertObject<List<BlackCardRights>, List<TagRightsModel>>(rightsList);
                tagData.TagRightsList = tagRightsList;

                return new BFCTagRightsResponse
                {
                    Code = 1,
                    Data = tagData

                };
            }

            return new BFCTagRightsResponse
            {
                Code = 0,
                Message = "未找到该用户相应权益"
            };
        }

        #endregion

        #region 消息订阅
        /// <summary>
        /// 消息订阅 - 车辆出入场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> MQParkingEnterOrExitNotify(ContractModel.MQ.MQParkingEnterOrExitNotifyRequest request)
        {
            var res = new ContractModel.MQ.MQNoResultResponse();
            //仅处理入场
            if (request.Data.Action != 1)
            {
                return res;
            }
            if (request.Data.UID == 0)
            {
                return res;
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UID,
            });
            if (userRes.Code == 0)
            {
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = userRes.Code,
                    Message = userRes.Message,
                };
            }

            var list = await blackCardCustomerServiceConfigRepo.GetListByMobileAsync(request.Data.MallID, userRes.Data.Mobile);
            if (list != null && list.Count > 0)
            {
                var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UID,
                });
                if (mallcardRes.Code != 1)
                {
                    res.Code = userRes.Code;
                    res.Message = userRes.Message;
                    return res;
                }
                string businessModuleId = "CustomSMS";
                string businessNodeId = "ParkingEnterNotify";

                foreach (var item in list)
                {
                    var sendUserRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                    {
                        MallID = request.Data.MallID,
                        Mobile = item.Mobile
                    });
                    if (sendUserRes.Code != 1)
                    {
                        continue;
                    }
                    //基础参数字典
                    var parameters = new Dictionary<string, string>
                    {
                        { "SourceUserName",userRes.Data.UserName},
                        { "SourceNickName",userRes.Data.NickName},
                        { "SourceMobile",userRes.Data.Mobile},
                        { "SourceCardNo",mallcardRes.Data.CardNo},
                        { "PlateNo",request.Data.PlateNo},
                        { "CarEnterTime",DateTime.Parse(request.Data.Time).ToString("yyyy-MM-dd HH:mm:ss")},
                    };
                    //if (order.LeaseTime.HasValue)
                    //{
                    //    parameters.Add("LeaseTime", order.LeaseTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                    //}
                    //if (order.RemandLimitTime.HasValue)
                    //{
                    //    parameters.Add("RemandLimitTime", order.RemandLimitTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                    //}
                    ////归还时间
                    //if (order.RemandTime.HasValue)
                    //{
                    //    parameters.Add("RemandTime", order.RemandTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                    //}

                    //var wxRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    //{
                    //    MallId = (int)order.MallID,
                    //    UserId = order.UID,
                    //    Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                    //    // 业务模块编号
                    //    BusinessModuleId = businessModuleId,
                    //    // 节点编号
                    //    BusinessNodeId = businessNodeId,
                    //    // 参数
                    //    Parameters = parameters,
                    //});
                    //if (sendSMS == true)
                    //{
                    var smsRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    {
                        MallId = (int)request.Data.MallID,
                        Mobile = item.Mobile,
                        UserId = sendUserRes.Data.ID,

                        Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                        // 业务模块编号
                        BusinessModuleId = businessModuleId,
                        // 节点编号
                        BusinessNodeId = businessNodeId,
                        // 参数
                        Parameters = parameters,
                    });
                    //}
                }
            }
            return res;
        }

        /// <summary>
        /// 消息订阅 - 券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ContractModel.Coupons.MQCouponUseNotifyRequest request)
        {
            var config = await payRewardBonusConfigRepo.GetAsync(o => o.MallID == request.Data.MallID);
            if (config == null)
            {
                return new ContractModel.MQ.MQNoResultResponseFail("未配置积分商户");
            }
            decimal amount = 0;
            string consumeOrderNo = $"OnlinePay-{request.Data.BussinessID}";
            switch (request.Data.ChannelEnumValue)
            {
                case CouponCenter.Enum.CouponChangeChannelV2.Activity:
                case CouponCenter.Enum.CouponChangeChannelV2.Promotion:
                    if (config.IsActivity == true)
                    {
                        var orderRes = await ActivityService.GetActivityDetailByOrderNo(request.Data.MallID, request.Data.BussinessID);
                        if (orderRes.Code == 1 && orderRes.Data != null && orderRes.Data.Amount > 0)
                        {
                            //
                            amount = orderRes.Data.Amount - orderRes.Data.BenefitAmout;
                        }
                    }
                    break;
                case CouponCenter.Enum.CouponChangeChannelV2.Groupbuy:
                    if (config.IsTuan == true)
                    {
                        var order = await TuanService.GetOrderDetailByOrderNo(request.Data.MallID, request.Data.UserID, request.Data.BussinessID);
                        if (order != null)
                        {
                            //购买多份时取平均值
                            amount = order.PayCash / order.Count;
                        }
                        if (amount > 0)
                        {
                            //多张券时取平均值
                            var couponListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                            {
                                MallID = request.Data.MallID,
                                UID = request.Data.UserID,
                                BusinessIDList = new List<string> { request.Data.BussinessID },
                            });
                            if (couponListRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (couponListRes.Data != null && couponListRes.Data.GetCouponListByBusinessIDsDic != null && couponListRes.Data.GetCouponListByBusinessIDsDic.ContainsKey(request.Data.BussinessID))
                                {
                                    amount = amount / couponListRes.Data.GetCouponListByBusinessIDsDic[request.Data.BussinessID].Count;
                                    consumeOrderNo = $"{consumeOrderNo}-{request.Data.CouponID}";
                                }
                            }
                        }
                    }
                    break;
                case CouponCenter.Enum.CouponChangeChannelV2.PointsForGift:
                    if (config.IsGift == true)
                    {
                        amount = await GiftService.GetPayAmountByOrderNo(request.Data.MallID, request.Data.UserID, request.Data.BussinessID);
                        //多张券时,只有所有券都未核销过才积分
                        var _couponListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                        {
                            MallID = request.Data.MallID,
                            UID = request.Data.UserID,
                            BusinessIDList = new List<string> { request.Data.BussinessID },
                        });
                        if (_couponListRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (_couponListRes.Data != null && _couponListRes.Data.GetCouponListByBusinessIDsDic != null && _couponListRes.Data.GetCouponListByBusinessIDsDic.ContainsKey(request.Data.BussinessID))
                            {
                                if (_couponListRes.Data.GetCouponListByBusinessIDsDic[request.Data.BussinessID].Exists(o => o.CouponID != request.Data.CouponID && o.UseState == CouponCenter.Enum.UseCouponState.Used))
                                {
                                    amount = 0;
                                }
                            }
                        }
                    }
                    break;
            }
            if (amount > 0)
            {
                var consumeRequest = new Consume.Service.ContractModel.ConsumeRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID,
                    Amount = Convert.ToDouble(amount),
                    //RefID = Guid.NewGuid().ToString(),
                    TradeNO = consumeOrderNo,
                    TradeTime = request.Data.OperatorTime,
                    TotalAmount = Convert.ToDouble(amount),
                    TradeSerialNo = consumeOrderNo,
                    PayType = ClientUser.Enum.PayType.Other,
                    BusinessSourceData = "线上支付送积分",
                    BusinessSourceID = 20000,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.CRM,
                    IsComplate = true,
                    AppChannelID = "Custom_OnlinePay_Bonus",
                    AppChannelName = "定制线上送积分",
                };
                switch (request.Data.Verification)
                {
                    case CouponCenter.Enum.VerificationType.MallVerification:
                        consumeRequest.ShopID = config.ShopId;
                        break;
                    case CouponCenter.Enum.VerificationType.ShopVerification:
                        consumeRequest.ShopID = request.Data.OperatorShopID;
                        consumeRequest.OpreateUserID = request.Data.OperatorShopID;
                        consumeRequest.OpreateUserName = request.Data.OperatorShopName;
                        break;
                }
                var consumeRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = consumeRes.Code,
                    Message = consumeRes.Message,
                };
            }
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }


        /// <summary>
        /// 消息订阅 - 券过期通知
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotify(ContractModel.MQ.MQCouponExpireNotifyModel requestData)
        {
            var config = await payRewardBonusConfigRepo.GetAsync(o => o.MallID == requestData.MallID);
            if (config == null)
            {
                return new ContractModel.MQ.MQNoResultResponseFail("未配置积分商户");
            }
            decimal amount = 0;
            string pointOrderNo = requestData.BussinessID;
            switch (requestData.ChannelEnumValue)
            {
                case CouponCenter.Enum.CouponChangeChannelV2.Groupbuy:
                    if (config.IsTuan == true)
                    {
                        var order = await TuanService.GetOrderDetailByOrderNo(requestData.MallID, requestData.UserID, requestData.BussinessID);
                        if (order != null)
                        {
                            //
                            amount = order.PayCash;
                        }
                        if (amount > 0)
                        {
                            //是否支持过期退
                            var tuanRes = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetTuanListByIdsAsync(new Tuan.API.ContractModel.TuanList.GetTuanListByIdsRequest()
                            {
                                TuanIDList = new List<long> { order.TuanId }
                            });
                            if (tuanRes.Code != 1)
                            {
                                return new ContractModel.MQ.MQNoResultResponse() { Code = tuanRes.Code, Message = tuanRes.Message };
                            }
                            //支持过期退则不积分
                            if (tuanRes.Data.Tuans.First().Refundable == true)
                            {
                                return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
                            }
                            //多张券时取平均值
                            var couponListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                            {
                                MallID = requestData.MallID,
                                UID = requestData.UserID,
                                BusinessIDList = new List<string> { requestData.BussinessID },
                            });
                            if (couponListRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (couponListRes.Data != null && couponListRes.Data.GetCouponListByBusinessIDsDic != null && couponListRes.Data.GetCouponListByBusinessIDsDic.ContainsKey(requestData.BussinessID))
                                {
                                    amount = amount / couponListRes.Data.GetCouponListByBusinessIDsDic[requestData.BussinessID].Count;
                                    pointOrderNo = $"{pointOrderNo}-{requestData.CouponID}";
                                }
                            }
                        }
                    }
                    break;
            }
            if (amount > 0)
            {
                var consumeRequest = new Consume.Service.ContractModel.ConsumeRequest()
                {
                    MallID = requestData.MallID,
                    UserID = requestData.UserID,
                    Amount = Convert.ToDouble(amount),
                    //RefID = Guid.NewGuid().ToString(),
                    TradeNO = Guid.NewGuid().ToString(),
                    TradeTime = requestData.OverdueTime,
                    TotalAmount = Convert.ToDouble(amount),
                    TradeSerialNo = pointOrderNo,
                    PayType = ClientUser.Enum.PayType.Other,
                    BusinessSourceData = "线上支付送积分",
                    BusinessSourceID = 20000,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.CRM,
                    IsComplate = true,
                    AppChannelID = "Custom_OnlinePay_Bonus",
                    AppChannelName = "定制线上送积分",
                };
                consumeRequest.ShopID = config.ShopId;
                var consumeRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = consumeRes.Code,
                    Message = consumeRes.Message,
                };
            }
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }

        /// <summary>
        /// 消息订阅 - 车场缴费通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> MQPayParkFeeNotity(ContractModel.MQ.MQPayParkFeeRequest request)
        {
            await ParkOrderService.ParkOrder_FXGroup(request.Data);
            var config = await payRewardBonusConfigRepo.GetAsync(o => o.MallID == request.Data.MallID);
            if (config == null)
            {
                return new ContractModel.MQ.MQNoResultResponseFail("未配置积分商户");
            }

            if (config.IsParkPay == true)
            {
                var amount = request.Data.OrderPrice;
                var consumeRequest = new Consume.Service.ContractModel.ConsumeRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UID,
                    Amount = amount,
                    ShopID = config.ShopId,
                    TradeNO = Guid.NewGuid().ToString(),
                    TradeTime = request.Data.Time,
                    TotalAmount = amount,
                    //TradeSerialNo = $"{request.Data.PlateNo}-{request.Data.Time.ToString("yyyyMMddHHmmss")}",
                    TradeSerialNo = $"PayParkFee-{request.Data.UID}-{request.Data.Time.ToString("yyyyMMddHHmmss")}",
                    PayType = ClientUser.Enum.PayType.Other,
                    BusinessSourceData = "线上支付送积分",
                    BusinessSourceID = 20000,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.CRM,
                    IsComplate = true,
                    AppChannelID = "Custom_OnlinePay_Bonus",
                    AppChannelName = "定制线上送积分",
                };
                var consumeRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = consumeRes.Code,
                    Message = consumeRes.Message,
                };
            }
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }
        #endregion

        #region 速宾 地锁

        static MemberCarNoRepo memberCarNoRepo => RepositoryContainer.Resolve<MemberCarNoRepo>();
        static FloorLockLiftRecordRepo floorLockRecordRepo => RepositoryContainer.Resolve<FloorLockLiftRecordRepo>();

        /// <summary>
        /// 获取地锁列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<FloorLockListModelResponse> GetFloorLockList(GetMemberProfileRequest request)
        {
            var result = new FloorLockListModelResponse();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //查询会员车牌绑定关系
            var memberCarNo = await memberCarNoRepo.GetMemberCarNoAsync(request.MallID, request.UID);
            if (memberCarNo == null)
            {
                result.Code = 100000004;
                result.Message = "本功能仅对绑定车牌的会员开放，点击返回";//
                return result;
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetFloorLockList",
                Args = new List<string> { request.MallID.ToString() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new FloorLockListModelResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FloorLockListModel>>(member.Data);
            List<FloorLockListModel> data = new List<FloorLockListModel>();
            if (bindResObj.Count > 0)
            {
                Dictionary<string, Tuple<string, int>> parkingSpotConfig = new Dictionary<string, Tuple<string, int>>
                {
                    //{"C152", new Tuple<string, int>("VIP 1 (B2-C152)", 20)},
                    //{"B2-A042", new Tuple<string, int>("VIP 18 (B2-A042)", 1)}
                };

                foreach (var c in bindResObj)
                {
                    Tuple<string, int> parkItem;
                    if (parkingSpotConfig.TryGetValue(c.name, out parkItem))
                    {
                        c.name = parkItem.Item1;
                        c.rank = parkItem.Item2;
                    }
                    else
                    {
                        c.name = c.name;
                    }

                    if (c.upDownState == 0 && (c.csbState == 0 || c.csbState == 3 || c.csbState == 2) && c.onlineState == 1)
                    {
                        data.Add(c);
                    }
                }
            }
            if (data.Count <= 0)
            {
                return new FloorLockListModelResponse { Code = 0, Message = "当前无可用地锁停车位" };
            }
            data.Sort((a, b) => b.rank.CompareTo(a.rank));
            return new FloorLockListModelResponse { Code = 1, Data = data, Message = member.Message };

        }

        /// <summary>
        ///  降锁查询 地锁 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<string>>> SetFloorLockUpdownState(GetFloorLockListRequest request)
        {
            //查询当前用户手机号
            var result = new ResponseModel<List<string>>();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //查询会员车牌绑定关系
            var memberCarNo = await memberCarNoRepo.GetMemberCarNoAsync(request.MallID, request.UID);
            if (memberCarNo == null)
            {
                result.Code = 0;
                result.Message = "该会员没有绑定车牌";//
                return result;
            }
            //拿到当前用户绑定车牌列表
            result.Data = memberCarNo.CarNoList;
            return result;

        }
        /// <summary>
        ///  确认降锁 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ConfirmFloorLockUpdownState(GetFloorLockListRequest request)
        {
            //查询当前车牌号，是否在场

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "SetFloorLockUpdownState",
                Args = new List<string> { request.LockMac, "1" }
            })).ConfigureAwait(false);

            var record = new FloorLockLiftRecord
            {
                MallID = request.MallID,
                UID = request.UID,
                CarNo = request.CarNo,
                LockName = request.LockName,
                LockMac = request.LockMac

            };


            if (member.Code != (int)CodeEnum.Success)
            {
                var msg = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                record.State = 2;
                record.Message = msg;
                await floorLockRecordRepo.InsertAsync(record);

                return new ResponseModel { Code = (int)CodeEnum.Error, Message = msg };
            }

            //降锁成功，记录入表
            record.State = 1;
            await floorLockRecordRepo.InsertAsync(record);

            return new ResponseModel { Code = 1, Message = "降锁成功" };

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<FloorLockLiftRecordResponse> GetFloorLockLiftRecord(GetFloorLockListRequest request)
        {
            var result = new FloorLockLiftRecordResponse();

            var record = await floorLockRecordRepo.GetFloorLockLiftRecordAsync(request.MallID, request.UID);

            if (record == null && record.Count <= 0)
            {
                result.Code = 0;
                result.Message = "暂无数据";
                return result;
            }
            var recordData = Mc.Util.ModelConverter.ConvertObject<List<FloorLockLiftRecord>, List<FloorLockLiftRecordModel>>(record);
            result.Data = recordData;
            return result;

        }
        #endregion

    }
}
