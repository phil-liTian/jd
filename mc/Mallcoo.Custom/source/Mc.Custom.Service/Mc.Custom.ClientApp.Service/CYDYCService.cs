using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.IdCheck;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.Service.ContractModel.Common;
using Mc.Custom.ClientApp.Service.ContractModel.CYDYC;
using Mc.Custom.ClientApp.Service.ContractModel.MemberPlus;
using Mc.Custom.Entity.DYC;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.OPService.ContractModel.WxCard;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CYDYCService : BaseBusiness
    {
        private MLong_CustomRepostory<CustomTaskActivity> CustomTaskActivityRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomTaskActivity>>();
        private MLong_CustomRepostory<CustomTaskSchedule> CustomTaskScheduleRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomTaskSchedule>>();
        private MLong_CustomRepostory<ActivityCompleted> ActivityCompletedRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ActivityCompleted>>();
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();

        //朝阳大悦城 实名认证
        public async Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "XADYC_RealNameSyncConfig",
                MallID = request.MallID
            });
            if (config.Code == 1 && config.Data != null && !string.IsNullOrEmpty(config.Data.ConfigValue) && config.Data.ConfigValue.Equals("1"))
            {
                //先查用户获取备注字段
                var userResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                });
                if (userResult.Code == (int)CodeEnum.Success && userResult.Data != null && !string.IsNullOrWhiteSpace(userResult.Data.Remark20))
                {
                    request.CardNo = userResult.Data.Remark20;
                }
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetIdCheck",
                Args = new List<string> { request.Name, request.IdCard, request.CardNo }
            })).ConfigureAwait(false);

            if (member.Code == -1)
                return new RealNameResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

            if (member.Code != (int)CodeEnum.Success)
                return new RealNameResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };


            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<RealNameModel>(member.Data);
            if (bindResObj.code == "0" && bindResObj.code == "0")
            {

                if (config.Code == 1 && config.Data != null && !string.IsNullOrEmpty(config.Data.ConfigValue) && config.Data.ConfigValue.Equals("1"))
                {
                    //西安大悦城 定制需求 2022.11.02
                    //先查会员防止注册
                    var mallcardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        ISRealBonus = false
                    });
                    if (mallcardResult.Code == (int)CodeEnum.Success)
                    {
                        //同步身份证信息
                        MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
                        {
                            UserInfo = $"{{\"UserName\":\"{request.Name}\",\"IDNum\":\"{request.IdCard}\"}}",
                            MallCardPostCModel = new MallCardPostCModel()
                            {
                                MallID = request.MallID,
                                UID = request.UID,
                                ID = mallcardResult.Data.ID,
                                BusinessSourceID = 20000,
                                BusinessSourceData = "同步身份证信息"
                            }
                        };
                        var postMallCardResult = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);
                    }
                }
            }

            return new RealNameResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }

        public async Task<ContractModel.ResponseModel<string>> GetBount(GetBountRequest request)
        {
            if (request == null)
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new ContractModel.ResponseModel<string> { Code = user.Code, Message = user.Message };
            };
            var response = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "MemberProGetBount",
                Args = new List<string> { user.Data.Mobile }
            })).ConfigureAwait(false);
            return new ContractModel.ResponseModel<string>() { Code = response.Code, Data = response.Data, Message = response.Message };
        }

        public async Task<ContractModel.ResponseModel<string>> GetMemberSalesListByTime(GetMemberSalesListByTimeRequest request)
        {
            var response = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberSalesListByTime",
                Args = new List<string> { request.trMemberCode, request.strStartDateYYYYMMDD, request.strEndDateYYYYMMDD }
            })).ConfigureAwait(false);
            return new ContractModel.ResponseModel<string>() { Code = response.Code, Data = response.Data, Message = response.Message };
        }

        /// <summary>
        /// 付费会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> GetMemberPlusSalesListByTime(GetMemberSalesListByTimeRequest request)
        {
            //检查付费会员信息
            var memberPlus = await MemberPlusService.GetMemberPlusInfo(new ContractModel.MemberPlus.GetMemberPlusInfoRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (memberPlus.Code == (int)CodeEnum.Success)
            {
                var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                    ISRealBonus = true
                });
                if (mallcard.Code == 1)
                {
                    request.trMemberCode = mallcard.Data.CardNo;
                    request.strStartDateYYYYMMDD = memberPlus.Data.FirstBuyTime.ToString("yyyy-MM-dd");
                    request.strEndDateYYYYMMDD = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                    //获取数据
                    return await GetMemberSalesListByTime(request);
                }
                else
                {
                    return new ContractModel.ResponseModel<string>() { Code = mallcard.Code, Message = mallcard.Message };
                }
            }
            return new ContractModel.ResponseModel<string>() { Code = memberPlus.Code, Message = memberPlus.Message };
        }

        public async static Task<ContractModel.ResponseModel<string>> UpdatePaymentcard(UpdatePayentardRequest request)
        {
            var response = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "UpdatePaymentcard",
                Args = new List<string> { request.Mobile, request.SuperCard, request.PaymentCardExpiredDate }
            })).ConfigureAwait(false);
            return new ContractModel.ResponseModel<string>() { Code = response.Code, Data = response.Data, Message = response.Message };
        }

        public async static Task<MemberPlusChangeStatusResponse> MemberPlusChangeStatus(MemberPlusChangeStatusModel request, ClientUser.Service.ContractModel.UserCModel userInfo = null)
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
            var anyRequest = new UpdatePayentardRequest()
            {
                MallID = request.Mallid,
                UID = request.Userid,
                Mobile = userInfo.Mobile,
                PaymentCardExpiredDate = request.ExpireTime.ToString("yyyy-MM-dd")
            };
            switch (request.ChangeType)
            {
                case 1:
                case 2:
                case 4:
                case 6:
                    anyRequest.SuperCard = "1";
                    break;
                case 3:
                case 5:
                case 10:
                    anyRequest.SuperCard = "0";
                    break;
                case 7:
                    anyRequest.SuperCard = "";
                    break;
            }
            if (string.IsNullOrWhiteSpace(anyRequest.SuperCard))
            {
                result.Code = request.ChangeType;
                result.Message = "无需更新付费会员卡信息";
                return result;
            }

            #region 邀请开通付费会员 发放奖励
            var codeMessage = "";
            //获取邀请记录
            if (request.ChangeType == 1 || request.ChangeType == 6)
            {// 开通 ，过期之后续费叫激活
                var inviteRecord = await InviteService.GetInviteMemberPlusWaitRewardRecordByUID(request.Mallid, request.Userid);
                if (inviteRecord != null)
                {
                    //检查对应的活动是否有效
                    var inviteActivity = await InviteService.GetInvitingActivity(request.Mallid, inviteRecord.ActivityID);
                    if (inviteActivity != null)
                    {
                        //result.Code = 0;
                        //result.Message = "当前无有效的邀请活动";
                        //return result;

                        //发放奖励
                        await InviteService.InviteMemberPlusChangeStatus(inviteRecord, inviteActivity, request.EventTime, userInfo.Mobile);
                    }
                    else
                    {
                        codeMessage = $"{request.Mallid}当前用户{request.Userid}当前活动ID{inviteRecord.ActivityID}无效";
                    }
                }
                else
                {
                    codeMessage = $"{request.Mallid}当前被邀请用户{request.Userid}没有相关待奖励记录";
                }

            }

            #endregion

            var anyResult = await UpdatePaymentcard(anyRequest);
            if (anyResult.Code == 1)
            {
                //解析返回结果
                var anyResultData = JsonConvert.DeserializeAnonymousType(anyResult.Data, new { code = "", result_code = 0, result_msg = "" });
                if (anyResultData.result_code != 0)
                {
                    result.Code = 0;
                    result.Message = anyResultData.result_msg;
                }
            }
            else
            {
                result.Code = anyResult.Code;
                result.Message = anyResult.Message;
            }
            if (string.IsNullOrEmpty(result.Message))
            {
                result.Message = codeMessage;
            }
            else
            {
                result.Message += $"; {codeMessage}";
            }
            return result;
        }

        /// <summary>
        /// 获取联合会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<GetUnionMemberInfoResponse> GetUnionMemberInfo(GetUnionMemberInfoRequest request)
        {

            var userInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (userInfoResult.Code != 1)
            {
                return new GetUnionMemberInfoResponse() { Code = 0, Message = userInfoResult.Message };
            }
            var userInfo = userInfoResult.Data;

            var response = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetUnionMemberInfo",
                Args = new List<string> { userInfo.Mobile, "0" }
            })).ConfigureAwait(false);
            if (response.Code == 1 && response.Data != null)
            {
                return new GetUnionMemberInfoResponse() { Code = response.Code, Data = JsonConvert.DeserializeObject<UnionMemberInfo>(response.Data), Message = response.Message };
            }
            return new GetUnionMemberInfoResponse() { Code = response.Code, Data = null, Message = response.Message };

        }

        /// <summary>
        /// 检查是否已通过实名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<IsPassIdCheckResponse> IsPassIdCheck(IsPassIdCheckRequest request)
        {
            var unionMemberInfo = await GetUnionMemberInfo(new GetUnionMemberInfoRequest() { MallID = request.MallID, UID = request.UID });
            if (unionMemberInfo.Code == 1 && unionMemberInfo.Data != null)
            {
                if (unionMemberInfo.Data.result_code == 0)
                {
                    return new IsPassIdCheckResponse()
                    {
                        Data = new IsPassIdCheck
                        {
                            IsPass = unionMemberInfo.Data.data.validated.HasValue && unionMemberInfo.Data.data.validated.Value == 1,
                            Name = unionMemberInfo.Data.data.name,
                            //IdNo = "xxxxxxxxxxxxxxxxxx"
                        }
                    };
                }
                return new IsPassIdCheckResponse() { Code = 0, Data = new IsPassIdCheck { IsPass = false }, Message = unionMemberInfo.Data.result_msg };
            }
            return new IsPassIdCheckResponse() { Code = 0, Data = new IsPassIdCheck { IsPass = false }, Message = unionMemberInfo.Message };
        }

        public async Task<ContractModel.ResponseModel> SendBonusChangeWeChatTemplateMessage(SendBonusChangeWeChatTemplateMessageRequest request)
        {
            string module = "BonusChange";
            var templateConfig = await WeiXinService.GetTemplateMessageConfig(request.MallID, module);
            if (templateConfig == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "未配置消息模板-消费积分变动"
                };
            }
            var mallInfoRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
            {
                MallID = request.MallID
            });
            if (mallInfoRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = mallInfoRes.Code,
                    Message = mallInfoRes.Message
                };
            }
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                CardNO = request.CardNo,
            });
            if (mallcardRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = mallcardRes.Code,
                    Message = mallcardRes.Message
                };
            }
            var openIdRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfoAsync(new ClientUser.Service.ContractModel.GetUserSNSInfoRequest()
            {
                MallID = request.MallID,
                UserID = mallcardRes.Data.UID,
                SNSType = Mall.Enum.SNSType.WeiXin,
            });
            if (openIdRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = openIdRes.Code,
                    Message = openIdRes.Message
                };
            }
            var replaceParams = new List<WeChatTemplateMessageParamReplaceItemModel>() {
                new WeChatTemplateMessageParamReplaceItemModel( "会员卡面号",request.CardNo),
                new WeChatTemplateMessageParamReplaceItemModel( "业务类型",request.Biz),
                new WeChatTemplateMessageParamReplaceItemModel( "销售店铺号",request.ShopNo),
                new WeChatTemplateMessageParamReplaceItemModel( "销售店铺名称",request.ShopName),
                new WeChatTemplateMessageParamReplaceItemModel( "积分变动值",request.Score),
                new WeChatTemplateMessageParamReplaceItemModel( "最新余额",request.BalanceScore),
                new WeChatTemplateMessageParamReplaceItemModel( "变动时间",request.Date),
                new WeChatTemplateMessageParamReplaceItemModel( "商场名称",mallInfoRes.Data.MallName),
                new WeChatTemplateMessageParamReplaceItemModel( "客服电话",mallInfoRes.Data.Telphone),
            };
            var result = await WeiXinService.SendCustomTemplateMessage(templateConfig, replaceParams, openIdRes.Data.OpenID);
            //返回正常-临时处理
            result.Code = 1;
            return result;
        }

        #region 朝阳大悦城定制任务活动相关接口
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CustomTaskActivityConfigResponse>> CustomTaskActivityConfig(CustomTaskActivityConfigRequest request)
        {
            CustomTaskActivityConfigAgain:
            string lookKey = $"CustomTaskActivityConfig_{request.Mallid}_{request.ActivityId}_{request.UID}";
            var look = await RedisServiceClient.CacheInstance.GetAsync<string>(lookKey);
            if (string.IsNullOrEmpty(look))
            {
                await RedisServiceClient.CacheInstance.SetAsync(lookKey, "1", TimeSpan.FromMinutes(10));
                var listActivity = await GetBaseCustomTaskActivityConfig(request.Mallid, request.ActivityId);
                var entity = listActivity.FirstOrDefault();
                if (entity == null)
                {
                    throw new Exception("活动不存在");
                }
                if (entity.PublishStatus == 0)
                {
                    throw new Exception("该活动当前状态不可参与");
                }
                if (entity.ActivityStatus != 2)
                {
                    throw new Exception("该活动当前状态不可参与");
                }
                var ActivityCompletedDetail = await ActivityCompletedRepository.GetAsync(x => x.ActivityId == entity.ID && x.UserId == request.UID && x.MallID == request.Mallid);
                if (ActivityCompletedDetail == null)
                {
                    Mc.ClientUser.Service.ContractModel.UserCModel user = null;
                    Mc.ClientUser.Service.ContractModel.MallCardCModel mallcard = null;
                    if (mallcard == null)
                    {
                        var mallcarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                        {
                            MallID = request.Mallid,
                            UserID = request.UID
                        });
                        if (mallcarddata.Code == 1 && mallcarddata.Data != null)
                        {
                            mallcard = mallcarddata.Data;
                        }
                        else
                        {
                            throw new Exception(mallcarddata.Message);
                        }
                    }
                    if (user == null)
                    {
                        var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                        {
                            MallID = request.Mallid,
                            UID = request.UID
                        });
                        if (userdata.Code == 1 && userdata.Data != null)
                        {
                            user = userdata.Data;
                        }
                        else
                        {
                            throw new Exception(userdata.Message);
                        }
                    }

                    ActivityCompletedDetail = new ActivityCompleted()
                    {
                        ActivityCompletedStatus = Enum.DYC.TaskStatus.NotStarted,
                        ActivityId = entity.ID,
                        ActivityName = entity.Name,
                        CardId = mallcard.CardTypeID.Value,
                        CardName = mallcard.CardTitle,
                        CardNo = mallcard.CardNo,
                        CollectionMethod = entity.DistributionMethod,
                        MallID = entity.MallID,
                        MallName = "",
                        Mobile = user.Mobile,
                        UserId = user.ID,
                        UserName = user.UserName,
                    };
                }
                var CompleteList = await initUserCustomTaskSchedule(request, entity, ActivityCompletedDetail);
                await RedisServiceClient.CacheInstance.RemoveAsync(lookKey);
                return new ContractModel.ResponseModel<CustomTaskActivityConfigResponse>()
                {
                    Code = 1,
                    Data = new CustomTaskActivityConfigResponse()
                    {
                        ActivityBackground = entity.ActivityBackground,
                        ActivityBegin = entity.ActivityBegin,
                        ActivityEnd = entity.ActivityEnd,
                        ActivityImg = entity.ActivityImg,
                        ActivityNo = entity.ActivityNo,
                        CouponRuleList = entity.CouponRuleList,
                        DistributionMethod = entity.DistributionMethod,
                        HasCoupon = entity.HasCoupon,
                        HasPoint = entity.HasPoint,
                        HasRewardGame = entity.HasRewardGame,
                        HasTuan = entity.HasTuan,
                        Name = entity.Name,
                        Points = entity.Points,
                        //PublishStatus = entity.PublishStatus,
                        ReachNum = entity.ReachNum,
                        Remark = entity.Remark,
                        Rewardgame = entity.Rewardgame,
                        SubTasks = entity.SubTasks.Select(x => new CompleteSubTask()
                        {
                            subTaskStatus = CompleteList.FirstOrDefault(k => k.SubtaskId == x.Id) == null ? Enum.DYC.TaskStatus.NotStarted : CompleteList.FirstOrDefault(k => k.SubtaskId == x.Id).subTaskStatus,
                            CompleteAmount = CompleteList.FirstOrDefault(k => k.SubtaskId == x.Id)?.CompleteAmount ?? 0,
                            CompleteNumber = CompleteList.FirstOrDefault(k => k.SubtaskId == x.Id)?.CompleteNumber ?? 0,
                            Id = x.Id,
                            Name = x.Name,
                            RuleId = x.RuleId,
                            TaskExplain = x.TaskExplain,
                            TaskType = x.TaskType,
                            Tlink = x.Tlink
                        }).ToList(),
                        TuanReward = entity.TuanReward,
                        activityCompleted = ActivityCompletedDetail ?? null,
                        AwardQuota = entity.AwardQuota,
                        ToAchieveNum = entity.ToAchieveNum
                    }
                };
            }
            goto CustomTaskActivityConfigAgain;
        }


        private async Task<List<CustomTaskSchedule>> initUserCustomTaskSchedule(CustomTaskActivityConfigRequest request, CustomTaskActivity entity, ActivityCompleted ActivityCompletedDetail, Mc.ClientUser.Service.ContractModel.UserCModel user = null, Mc.ClientUser.Service.ContractModel.MallCardCModel mallcard = null)
        {
            if (ActivityCompletedDetail == null)
            {
                ActivityCompletedDetail = new ActivityCompleted()
                {
                    ActivityCompletedStatus = Enum.DYC.TaskStatus.InProgress,
                    ActivityId = entity.ID,
                    ActivityName = entity.Name,
                    CardId = mallcard.CardTypeID.Value,
                    MallID = entity.MallID,
                    CardName = mallcard.CardTitle,
                    CardNo = mallcard.CardNo,
                    CollectionMethod = entity.DistributionMethod,
                    IsReceiveCoupon = false,
                    IsReceiveGame = false,
                    IsReceivePoint = false,
                    IsReceiveTuan = false,
                    Mobile = user.Mobile,
                    UserId = user.ID,
                    UserName = user.UserName
                };
            }
            try
            {
                var Listtemp = await CustomTaskScheduleRepository.GetListAsync(x => x.MallID == entity.MallID && x.UserId == request.UID && x.ActivityId == entity.ID);
                if (mallcard == null)
                {
                    var mallcarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.Mallid,
                        UserID = request.UID
                    });
                    if (mallcarddata.Code == 1 && mallcarddata.Data != null)
                    {
                        mallcard = mallcarddata.Data;
                    }
                }
                if (user == null)
                {
                    var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                    {
                        MallID = request.Mallid,
                        UID = request.UID
                    });
                    if (userdata.Code == 1 && userdata.Data != null)
                    {
                        user = userdata.Data;
                    }
                }
                var usertag = await Mc.Custom.BIAPIClient.APIClient.GetInstance.BITagsList(new BITagsRequest()
                {
                    MallID = request.Mallid,
                    Uid = request.UID
                });
                if (usertag.status == 1)
                {
                    foreach (var subtask in entity.SubTasks)
                    {
                        if (subtask.TaskType.Type == Enum.DYC.TaskType.NotProgressBar && subtask.TaskType.NeedInit && usertag.tags.Count(x => x.tag_name == subtask.TaskType.TabApi.Trim()) > 0)
                        {

                            var CustomTaskSchedule = Listtemp.FirstOrDefault(x => x.SubtaskId == subtask.Id);
                            if (CustomTaskSchedule == null)
                            {
                                CustomTaskSchedule = new CustomTaskSchedule()
                                {
                                    ActivityId = entity.ID,
                                    ActivityName = entity.Name,
                                    AmountOrNumber = subtask.TaskType.AmountOrNumber,
                                    Begin = DateTime.Now,
                                    End = DateTime.Now,
                                    CardId = mallcard.CardTypeID.Value,
                                    CardName = mallcard.CardTitle,
                                    CardNo = mallcard.CardNo,
                                    CompleteAmount = 0,
                                    CompleteNumber = 0,
                                    MallID = entity.MallID,
                                    Mobile = user.Mobile,
                                    RuleId = subtask.RuleId,
                                    SubtaskId = subtask.Id,
                                    SubTaskName = subtask.Name,
                                    subTaskStatus = Enum.DYC.TaskStatus.Completed,
                                    TargetAmount = 0,
                                    TargetNumber = 0,
                                    Type = subtask.TaskType.Type,
                                    UserName = user.UserName,
                                    UserId = request.UID,

                                };
                                var IsComplete = CustomTaskSchedule.IsComplete();
                                await CustomTaskScheduleRepository.InsertAsync(CustomTaskSchedule);
                                Listtemp.Add(CustomTaskSchedule);
                                ActivityCompletedDetail.ActivityCompletedStatus = (Listtemp.Count(x => x.subTaskStatus == Enum.DYC.TaskStatus.Completed) >= entity.ReachNum) ? Enum.DYC.TaskStatus.Completed : Enum.DYC.TaskStatus.InProgress;
                                if (ActivityCompletedDetail.ActivityCompletedStatus == Enum.DYC.TaskStatus.Completed && entity.DistributionMethod == Enum.DYC.Access.Passive)
                                {
                                    await Receive(entity, user, ActivityCompletedDetail, new int[] { 1, 2, 3, 4 });
                                }
                            }
                        }
                    }
                }
                await SaveActivityCompleted(ActivityCompletedDetail);
                return Listtemp;
            }
            catch (Exception ex)
            {
                await SaveActivityCompleted(ActivityCompletedDetail);
                throw;
            }
        }


        public async Task<List<CustomTaskActivity>> GetBaseCustomTaskActivityConfig(long mallid, long? ActivityId)
        {
            Expression<Func<CustomTaskActivity, bool>> filterExp = x => x.IsDel == false && x.MallID == mallid;
            if (ActivityId.HasValue)
            {
                filterExp = filterExp.And(x => x.ID == ActivityId.Value);
            }

            return await CustomTaskActivityRepository.GetListAsync(filterExp);
        }

        public async Task<bool> SaveActivityCompleted(ActivityCompleted entity)
        {
            await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
            {
                CreateTime = DateTime.Now,
                Exception = $"当前用户：{entity.UserId}进入更新ActivityCompleted函数当前数据为：{Newtonsoft.Json.JsonConvert.SerializeObject(entity)}",
                MallID = entity.MallID,
                Type = Enum.Logs.BusinessLogType.CYDYC,
                TypeName = "朝阳大悦城日志"
            });

            await ActivityCompletedRepository.FindOneAndUpdateAsync(x => x.MallID == entity.MallID && x.ActivityId == entity.ActivityId && x.UserId == entity.UserId, entity, true);
            return true;
        }

        public async Task<bool> SaveCustomTaskSchedule(ContractModel.MQ.MQMarketingRuleActiveModel request)
        {
            var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UserID
            });
            if (userdata.Code != 1 || userdata.Data == null)
            {
                return false;
            }
            var user = userdata.Data;

            var mallcardData = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID
            });
            if (mallcardData.Code != 1 || mallcardData.Data == null)
            {
                return false;
            }
            var mallcard = mallcardData.Data;


            var listConfig = await GetBaseCustomTaskActivityConfig(request.MallID, null);
            foreach (var customTaskActivity in listConfig)
            {
                if (customTaskActivity.PublishStatus != 1 && customTaskActivity.ActivityStatus == 2)
                {
                    continue;
                }

                var ActivityCompletedentity = await ActivityCompletedRepository.GetAsync(x => x.MallID == request.MallID && x.UserId == request.UserID && x.ActivityId == customTaskActivity.ID);
                var Listtemp = await CustomTaskScheduleRepository.GetListAsync(x => x.MallID == request.MallID && x.ActivityId == customTaskActivity.ID && x.UserId == request.UserID);
                var PlanIDSubtasks = customTaskActivity.SubTasks.Where(x => x.RuleId == request.PlanID + "");
                foreach (var subtask in PlanIDSubtasks)
                {
                    var temp = Listtemp.FirstOrDefault(x => x.SubtaskId == subtask.Id);
                    decimal CompleteAmountCount = 0;
                    int numCount = 0;
                    var IsComplete = false;
                    foreach (var detail in request.EventDetail)
                    {
                        decimal.TryParse(detail.Data.payment_amount, out decimal CompleteAmount);
                        CompleteAmountCount += CompleteAmount;
                        numCount += 1;
                    }
                    if (temp == null)
                    {
                        temp = new CustomTaskSchedule()
                        {
                            ActivityId = customTaskActivity.ID,
                            SubtaskId = subtask.Id,
                            ActivityName = customTaskActivity.Name,
                            AmountOrNumber = subtask.TaskType.AmountOrNumber,
                            Begin = DateTime.Now,
                            CardId = mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0,
                            CardName = mallcard.CardTitle,
                            CardNo = mallcard.CardNo,
                            CompleteAmount = CompleteAmountCount,
                            CompleteNumber = numCount > 0 ? numCount : 1,
                            MallID = request.MallID,
                            MallName = request.EventDetail.FirstOrDefault()?.MallName,
                            Mobile = user.Mobile,
                            RuleId = request.PlanID + "",
                            SubTaskName = subtask.Name,
                            subTaskStatus = Enum.DYC.TaskStatus.InProgress,
                            TargetAmount = subtask.TaskType.Amount,
                            TargetNumber = subtask.TaskType.Number,
                            Type = subtask.TaskType.Type,
                            UserId = request.UserID,
                            UserName = user.UserName
                        };
                        IsComplete = temp.IsComplete();
                        if (IsComplete)
                        {
                            temp.End = DateTime.Now;
                        }
                        Listtemp.Add(temp);
                        await CustomTaskScheduleRepository.InsertAsync(temp);
                    }
                    else
                    {
                        temp.CompleteNumber += numCount;
                        temp.CompleteAmount += CompleteAmountCount;
                        IsComplete = temp.IsComplete();
                        if (IsComplete)
                        {
                            temp.End = DateTime.Now;
                        }

                        var tempentity= Listtemp.FirstOrDefault(x=>x.SubtaskId==temp.SubtaskId);
                        if (tempentity != null)
                        {
                            Listtemp[Listtemp.IndexOf(tempentity)] = temp;
                        }

                        await CustomTaskScheduleRepository.FindOneAndUpdateAsync(x => x.ID == temp.ID, temp);

                    }
                    var ActivityCompletedStatus = (Listtemp.Count(x => x.subTaskStatus == Enum.DYC.TaskStatus.Completed) >= customTaskActivity.ReachNum) ? Enum.DYC.TaskStatus.Completed : Enum.DYC.TaskStatus.InProgress;

                    ActivityCompletedentity = new ActivityCompleted()
                    {
                        ActivityCompletedStatus = ActivityCompletedStatus,
                        ActivityId = customTaskActivity.ID,
                        ActivityName = customTaskActivity.Name,
                        CardId = mallcard.CardTypeID.Value,
                        CardName = mallcard.CardTitle,
                        CardNo = mallcard.CardNo,
                        CollectionMethod = customTaskActivity.DistributionMethod,
                        MallID = request.MallID,
                        MallName = request.EventDetail.FirstOrDefault()?.MallName,
                        Mobile = user.Mobile,
                        UserId = user.ID,
                        UserName = user.UserName,
                    };

                    await initUserCustomTaskSchedule(new CustomTaskActivityConfigRequest()
                    {
                        ActivityId = customTaskActivity.ID,
                        UID = request.UserID,
                        Mallid = request.MallID
                    }, customTaskActivity, ActivityCompletedentity, user, mallcard);
                };
            }

            return true;
        }

        /// <summary>
        /// 领取奖励
        /// </summary>
        /// <param name="customTaskActivity">活动</param>
        /// <param name="user">领取人</param>
        /// <param name="activityCompleted">完成概况</param>
        /// <param name="Receivetype">领取的类型[包含1:积分，包含2：券，包含3：抽奖机会，包含4：团购机会]</param>
        /// <returns></returns>
        public async Task<bool> Receive(CustomTaskActivity customTaskActivity, Mc.ClientUser.Service.ContractModel.UserCModel user, ActivityCompleted activityCompleted, int[] Receivetype)
        {
            if (customTaskActivity.AwardQuota <= customTaskActivity.ToAchieveNum)
            {
                await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
                {
                    CreateTime = DateTime.Now,
                    Exception = $"当前用户：{user.ID}已超过活动奖励总量",
                    MallID = customTaskActivity.MallID,
                    Type = Enum.Logs.BusinessLogType.CYDYC,
                    TypeName = "朝阳大悦城日志"
                });
                throw new Exception("已超过活动奖励总量");
            }
            //发放积分奖励
            if (customTaskActivity.HasPoint)
            {
                if (Receivetype.Contains(1))
                {
                    var MBonusResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        Bonus = customTaskActivity.Points,
                        BonusAction = ClientUser.Enum.BonusAction.Others,
                        BonusTime = DateTime.Now,
                        MallID = customTaskActivity.MallID,
                        UserID = user.ID,
                        PayType = ClientUser.Enum.PayType.Other,
                        RefID = $"{customTaskActivity.MallID}_{customTaskActivity.ID}_{user.ID}",
                        Reason = $"大悦城{customTaskActivity.Name}任务完成",
                        CreatorID = user.ID
                    });
                    if (MBonusResponse.Code == 1)
                    {
                        activityCompleted.IsReceivePoint = true;
                    }
                }
            }
            else
            {
                activityCompleted.IsReceivePoint = true;
            }

            await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
            {
                CreateTime = DateTime.Now,
                Exception = $"当前用户：{user.ID}积分发放执行完成结果为{ activityCompleted.IsReceivePoint}",
                MallID = customTaskActivity.MallID,
                Type = Enum.Logs.BusinessLogType.CYDYC,
                TypeName = "朝阳大悦城日志"
            });

            //发放券奖励
            if (customTaskActivity.HasCoupon)
            {
                if (Receivetype.Contains(2))
                {
                    int successCount = 0;
                    foreach (var item in customTaskActivity.CouponRuleList)
                    {
                        var ruleIndex = customTaskActivity.CouponRuleList.IndexOf(item);
                        var MSendCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam()
                        {
                            ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.CDCustomTaskSystem,
                            ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                            IsAllSuccess = true,
                            MallID = customTaskActivity.MallID,
                            ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                            UserList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>()
                                         {
                                              new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo(){
                                                CardNo = user.ThirdCardNo,
                                                Mobile = user.Mobile,
                                                PICMID = item.PutID,
                                                UserID = user.ID,
                                                UserName = user.UserName,
                                                TraceID =customTaskActivity.ActivityNo+ user.ID.ToString() + "-n" + "-" + ruleIndex ,
                                                BussinessID =customTaskActivity.ActivityNo,
                                              }
                                        }
                        });
                        if (MSendCoupon.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            foreach (var sendcoupon in MSendCoupon.Data)
                            {
                                if (sendcoupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
                                {
                                    //扣除库存
                                    await CustomTaskActivityRepository.FindOneAndUpdateAsync(k => k.ID == customTaskActivity.ID, Builders<CustomTaskActivity>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -item.RewardCount));
                                }
                            }
                            successCount += 1;
                        }
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
                        {
                            CreateTime = DateTime.Now,
                            Exception = $"当前用户：{user.ID}发放券{item.Name}",
                            MallID = customTaskActivity.MallID,
                            Type = Enum.Logs.BusinessLogType.CYDYC,
                            TypeName = "朝阳大悦城日志"
                        });
                    }
                    if (successCount == customTaskActivity.CouponRuleList.Count)
                    {
                        activityCompleted.IsReceiveCoupon = true;
                    }
                }
            }
            else
            {
                activityCompleted.IsReceiveCoupon = true;
            }

            await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
            {
                CreateTime = DateTime.Now,
                Exception = $"当前用户：{user.ID}发券执行完成发券结果为{activityCompleted.IsReceiveCoupon}",
                MallID = customTaskActivity.MallID,
                Type = Enum.Logs.BusinessLogType.CYDYC,
                TypeName = "朝阳大悦城日志"
            });

            //方法抽奖机会奖励
            if (customTaskActivity.HasRewardGame)
            {
                if (Receivetype.Contains(3))
                {
                    var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                    {
                        BiID = customTaskActivity.Rewardgame.ID,
                        ChanceType = Lottery.Enum.ChanceType.Largess,
                        Count = customTaskActivity.Rewardgame.RewardCount,
                        MallID = customTaskActivity.MallID,
                        UserID = user.ID
                    });
                    if (lotteryRes.Code == Lottery.Enum.Code.Success)
                    {
                        activityCompleted.IsReceiveGame = true;
                    }
                }
            }
            else
            {
                activityCompleted.IsReceiveGame = true;
            }

            await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
            {
                CreateTime = DateTime.Now,
                Exception = $"当前用户：{user.ID}发抽奖机会执行完成结果为{activityCompleted.IsReceiveGame}",
                MallID = customTaskActivity.MallID,
                Type = Enum.Logs.BusinessLogType.CYDYC,
                TypeName = "朝阳大悦城日志"
            });

            // 发放团购机会奖励
            if (customTaskActivity.HasTuan)
            {
                if (Receivetype.Contains(4))
                {
                    var tuanRes = await Mc.Tuan.Service.Client.APIClient.GetInstance.AddUserExtraBuyChance(new Tuan.API.ContractModel.AddUserBuyChanceRequest()
                    {
                        ActivityId = customTaskActivity.TuanReward.ID,
                        MallID = customTaskActivity.MallID,
                        BusinessCode = customTaskActivity.ActivityNo,
                        BusinessOrderId = $"{customTaskActivity.MallID}_{customTaskActivity.ID}_{user.ID}",
                        BusinessType = Tuan.Enum.BuyChanceBusinessType.IMS,
                        Count = customTaskActivity.TuanReward.RewardCount,
                        UserId = user.ID
                    });
                    if (tuanRes.Code == 1)
                    {
                        activityCompleted.IsReceiveTuan = true;
                    }
                }
            }
            else
            {
                activityCompleted.IsReceiveTuan = true;
            }
            await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
            {
                CreateTime = DateTime.Now,
                Exception = $"当前用户：{user.ID}发团购机会执行完成结果为{activityCompleted.IsReceiveTuan}",
                MallID = customTaskActivity.MallID,
                Type = Enum.Logs.BusinessLogType.CYDYC,
                TypeName = "朝阳大悦城日志"
            });

            if (activityCompleted.FirstReceive)
            {
                await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog()
                {
                    CreateTime = DateTime.Now,
                    Exception = $"当前用户：{user.ID}activityCompleted.FirstReceive{activityCompleted.FirstReceive}更新数据当前customTaskActivity.ToAchieveNum：{customTaskActivity.ToAchieveNum}",
                    MallID = customTaskActivity.MallID,
                    Type = Enum.Logs.BusinessLogType.CYDYC,
                    TypeName = "朝阳大悦城日志"
                });
                UpdateDefinition<CustomTaskActivity> update = Builders<CustomTaskActivity>.Update.Inc(x => x.ToAchieveNum, 1);
                await CustomTaskActivityRepository.FindOneAndUpdateAsync(x => x.ID == customTaskActivity.ID&&x.MallID==customTaskActivity.MallID, update);
                activityCompleted.FirstReceive = false;
            }
            activityCompleted.IsReceive = true;

            return await SaveActivityCompleted(activityCompleted);
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> Receive(ReceiveRequest request)
        {
            var customTaskActivity = await CustomTaskActivityRepository.GetAsync(x => x.ID == request.ActivityId);
            if (customTaskActivity == null)
            {
                throw new Exception("该活动不存在");
            }
            if (customTaskActivity.PublishStatus == 0)
            {
                throw new Exception("无法领取");
            }
            if (customTaskActivity.ActivityStatus != 2)
            {
                throw new Exception("无法领取");
            }
            if (customTaskActivity.DistributionMethod != Enum.DYC.Access.Active)
            {
                throw new Exception("无法主动领取");
            }

            var activityCompleted = await ActivityCompletedRepository.GetAsync(x => x.ActivityId == request.ActivityId && x.UserId == request.UID);
            if (activityCompleted.ActivityCompletedStatus != Enum.DYC.TaskStatus.Completed)
            {
                throw new Exception("未达到指定的完成任务数");
            }
            if ((request.Receivetype == 1 && activityCompleted.IsReceivePoint) || (request.Receivetype == 2 && activityCompleted.IsReceiveCoupon) || (request.Receivetype == 3 && activityCompleted.IsReceiveGame) || (request.Receivetype == 4 && activityCompleted.IsReceiveTuan))
            {
                throw new Exception("奖励已领取");
            }
            var userdata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                UID = request.UID
            });
            if (userdata.Code != 1 || userdata.Data == null)
            {
                throw new Exception("用户信息异常");
            }
            var user = userdata.Data;
            var result = await Receive(customTaskActivity, user, activityCompleted, new int[] { request.Receivetype });
            return new ContractModel.ResponseModel<bool>()
            {
                Data = result
            };
        }
        #endregion
    }
}
