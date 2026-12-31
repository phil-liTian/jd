using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Code;
using Newtonsoft.Json;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.ThirdPartAgent;
using MongoDB.Bson;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Business;
using Mc.Mall.Enum;

namespace Mc.ClientUser.EBService.UpdateBonusCallBackTacticCenter
{
    using ResponseModel = ClientUser.Service.ContractModel.ResponseModel;
    public class UpdateBonusCallBackManager
    {
        #region
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static BatchBonusTaskRepo batchBonusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchBonusTaskRepo>();
            }
        }

        private static EventBusTaskLogRepo eventBusTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskLogRepo>();
            }
        }
        private static GroupBonusHistoryUserRepo groupbonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<GroupBonusHistoryUserRepo>();
            }
        }
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }

        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 添加异步任务log &&操作 异步任务表
        /// </summary>
        /// <param name="isSucess"></param>
        /// <param name="ebTask"></param>
        /// <param name="eventBusTaskLog"></param>
        /// <param name="errCode"></param>
        /// <param name="errMessage"></param>
        /// <param name="backCallCode"></param>
        /// <param name="backCallMessage"></param>
        /// <returns></returns>
        private static async Task addEventBusTaskLog(bool isSucess, Mc.ClientUser.Entity.Task.EventBusTask ebTask, Entity.Task.EventBusTaskLog eventBusTaskLog, string errCode, string errMessage, string backCallCode = "", string backCallMessage = "")
        {
            if (isSucess)
            {
                eventBusTaskLog.IsSucess = true;
                eventBusTaskLog.Code = "1";
                eventBusTaskLog.ErrMessage = "";
                eventBusTaskLog.BackCallCode = "1";
                eventBusTaskLog.BackCallErrMessage = "";
                eventBusTaskLog.ExecuteAfterTime = DateTime.Now;

                await eventBusTaskRepo.FindOneAndDeleteAsync(t => t.ID == ebTask.ID);
            }
            else
            {
                eventBusTaskLog.IsSucess = false;
                eventBusTaskLog.Code = errCode;
                eventBusTaskLog.ErrMessage = errMessage;
                eventBusTaskLog.BackCallCode = backCallCode;
                eventBusTaskLog.BackCallErrMessage = backCallMessage;
                eventBusTaskLog.ExecuteAfterTime = DateTime.Now;

                //修改任务数据(或者当积分超上限时不执行重试操作直接失败)
                if (ebTask.RunNumber >= 2 || errCode == BonusCodeEnum.AboveLimit.GetValue().ToString())
                {
                    await eventBusTaskRepo.FindOneAndUpdateAsync(t => t.ID == ebTask.ID, EventBusTaskRepo.Update.Set(t => t.ProcessState, ProcessState.Fail).Set(t => t.ErrMessage, eventBusTaskLog.ErrMessage).Set(t => t.UpdateTime, DateTime.Now));
                }
            }
            await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);
        }

        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
        {
            var res = new ResponseModel();
            if (ebTask == null)
            {
                return res;
            }

            try
            {
                bool isvalidate = true;
                var mall = await mallRepo.GetAsync(t => t.ID == ebTask.MallID && t.Status == Mall.Enum.Status.Normal);
                if (mall == null)
                {
                    res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                    res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                    return res;
                }

                var bounsHisttoryUser = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.Entity.BonusHistoryUser>(ebTask.BusData.ToBsonDocument());

                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(bounsHisttoryUser.MallID));

                #region new 判重验证
                long businessPoolID = 0;
                var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mall.ID);

                if (mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM2.GetValue() || mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM.GetValue())
                {
                    //判断操作是否重复提交
                    var groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.UserID == bounsHisttoryUser.UserID && t.BonusAction == bounsHisttoryUser.BonusAction && t.RefID == bounsHisttoryUser.RefID);
                    if (groupBousHistory != null)
                    {
                        res.Code = CodeEnum.RepeatSubmit.GetValue();
                        res.Message = CodeEnum.RepeatSubmit.GetDesc();
                        return res;
                    }

                    //新用户奖励或者完善个人资料需要再跟进手机号进行判断
                    if (bounsHisttoryUser.BonusAction == BonusAction.NewUser || bounsHisttoryUser.BonusAction == BonusAction.PersonInfo)
                    {
                        if (!string.IsNullOrWhiteSpace(bounsHisttoryUser.Mobile))
                        {
                            //判断操作是否重复提交
                            groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.Mobile == bounsHisttoryUser.Mobile && t.BonusAction == bounsHisttoryUser.BonusAction);
                            if (groupBousHistory != null)
                            {
                                res.Code = CodeEnum.RepeatSubmit.GetValue();
                                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                                return res;
                            }
                        }
                    }
                }
                else if (mallcardsetting.CRMType == Mall.Enum.CRMType.PrivateGroupCRM3.GetValue() || mallcardsetting.CRMType == Mall.Enum.CRMType.CloudGroupCRM3.GetValue())
                {
                    var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                    businessPoolID = userBusinessBonusPool.ID;
                    //判断操作是否重复提交
                    var groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.BusinessPoolID == userBusinessBonusPool.ID && t.UserID == bounsHisttoryUser.UserID && t.BonusAction == bounsHisttoryUser.BonusAction && t.RefID == bounsHisttoryUser.RefID);
                    if (groupBousHistory != null)
                    {
                        res.Code = CodeEnum.RepeatSubmit.GetValue();
                        res.Message = CodeEnum.RepeatSubmit.GetDesc();
                        return res;
                    }
                    //新用户奖励或者完善个人资料需要再跟进手机号进行判断
                    if (bounsHisttoryUser.BonusAction == BonusAction.NewUser || bounsHisttoryUser.BonusAction == BonusAction.PersonInfo)
                    {
                        if (!string.IsNullOrWhiteSpace(bounsHisttoryUser.Mobile))
                        {
                            //判断操作是否重复提交
                            groupBousHistory = await groupbonushistoryuserrep.GetAsync(t => t.GroupID == mall.GroupID && t.BusinessPoolID == userBusinessBonusPool.ID && t.Mobile == bounsHisttoryUser.Mobile && t.BonusAction == bounsHisttoryUser.BonusAction);
                            if (groupBousHistory != null)
                            {
                                res.Code = CodeEnum.RepeatSubmit.GetValue();
                                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                                return res;
                            }
                        }
                    }
                }


                //判断操作是否重复提交
                var bousHistory = await bonushistoryuserrep.GetAsync(t => t.MallID == bounsHisttoryUser.MallID && t.UserID == bounsHisttoryUser.UserID && t.BonusAction == bounsHisttoryUser.BonusAction && t.RefID == bounsHisttoryUser.RefID);
                if (bousHistory != null)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }
                //新用户奖励需要再跟进手机号进行判断
                if (bounsHisttoryUser.BonusAction == BonusAction.NewUser || bounsHisttoryUser.BonusAction == BonusAction.PersonInfo)
                {
                    if (!string.IsNullOrWhiteSpace(bounsHisttoryUser.Mobile))
                    {
                        //判断操作是否重复提交
                        bousHistory = await bonushistoryuserrep.GetAsync(t => t.MallID == bounsHisttoryUser.MallID && t.Mobile == bounsHisttoryUser.Mobile && t.BonusAction == bounsHisttoryUser.BonusAction);
                        if (bousHistory != null)
                        {
                            res.Code = CodeEnum.RepeatSubmit.GetValue();
                            res.Message = CodeEnum.RepeatSubmit.GetDesc();
                            return res;
                        }
                    }
                }

                #endregion
                //判断积分上限
                var historylimit = await Business.BonusTacticCenter.Tactics.BasicTac.BonusHistoryLimitCheck(bounsHisttoryUser.MallID, bounsHisttoryUser.UserID, bounsHisttoryUser.BonusAction, bounsHisttoryUser.Bonus, bounsHisttoryUser.BonusTime, 0);
                if (!historylimit)
                {
                    res.Code = BonusCodeEnum.AboveLimit.GetValue();
                    res.Message = BonusCodeEnum.AboveLimit.GetDesc();
                    return res;
                }
                if (isvalidate)
                {
                    //更改积分
                    var userhelper = await ThirdPartContext.GetUserHelper(ebTask.MallID);
                    var result = await userhelper.UpdateBonus(bounsHisttoryUser.MallID, bounsHisttoryUser.UserID, bounsHisttoryUser.Bonus, "", bounsHisttoryUser.BonusAction, reason: bounsHisttoryUser.Desc, refID: bounsHisttoryUser.RefID, other: bounsHisttoryUser.Other, businessSourceID: bounsHisttoryUser.BusinessSourceID, businessSourceData: bounsHisttoryUser.BusinessSourceData,BonusTime: bounsHisttoryUser.BonusTime, creatorID: bounsHisttoryUser.CreatorID, creator: bounsHisttoryUser.Creator, bonusClearTime: bounsHisttoryUser.BusBonusClearTime);
                    //接口返回失败并且返回不等于11（风控中心待审核）不等于12（异步积分处理中）
                    if (result.DStatus != CodeEnum.Success.GetValue() && result.DStatus != 11 && result.DStatus != 12)
                    {
                        res.Code = result.DStatus;
                        res.Message = result.Message;
                        return res;
                    }

                    //会员积分历史
                    bounsHisttoryUser.UsableBonus = result.MallCard.Bonus;
                    bounsHisttoryUser.MallCardID = result.MallCard.ID;
                    bounsHisttoryUser.CardNo = result.MallCard.CardNo;
                    bounsHisttoryUser.OpenCardNo = result.MallCard.RefID;
                    bounsHisttoryUser.Mobile = result.MallCard.Mobile;
                    bounsHisttoryUser.CardTypeID = result.CardTypeID;
                    //接口返回11（风控中心待审核）
                    if (result.DStatus == 11)
                    {
                        bounsHisttoryUser.AuditStatus = BonusVerifyStatus.WaitVerify;
                    }
                    //接口返回512（异步积分处理中）
                    if (result.DStatus == 12)
                    {
                        bounsHisttoryUser.BonusAsyncStatus = BonusAsyncStatus.Processing;
                    }

                    await bonusHistoryUserRepo.InsertAsync(bounsHisttoryUser);

                    if (bounsHisttoryUser.BonusAction == BonusAction.NewUser || bounsHisttoryUser.BonusAction == BonusAction.PersonInfo)
                    {
                        //活跃积分记录集团能商场积分记录
                        //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(bounsHisttoryUser.MallID));
                        //if (projectconfig != null)
                        //{
                        var groupbonushistoryuser = new GroupBonusHistoryUser()
                        {
                            ProjectType = projectconfig != null ? projectconfig.ID : 0,
                            BonusAction = bounsHisttoryUser.BonusAction,
                            BonusChannel = bounsHisttoryUser.BonusChannel,
                            BonusChannelName = bounsHisttoryUser.BonusChannelName,
                            BonusTime = bounsHisttoryUser.BonusTime,
                            RefID = bounsHisttoryUser.RefID,
                            UserID = bounsHisttoryUser.UserID,
                            Mobile = bounsHisttoryUser.Mobile,
                            GroupID = mall.GroupID,
                            SubGroupID = mall.SubGroupID,
                            BusinessPoolID = businessPoolID
                        };
                        await groupbonushistoryuserrep.InsertAsync(groupbonushistoryuser);
                        //}
                    }

                    //积分上限历史
                    await Business.BonusTacticCenter.Tactics.BasicTac.UpdateBonusHistoryLimit(bounsHisttoryUser.MallID, bounsHisttoryUser.UserID, bounsHisttoryUser.BonusAction, bounsHisttoryUser.Bonus, bounsHisttoryUser.BonusTime, 0);

                    #region 触发通知第三方平台积分变更
                    //2.0-saas、2.0私有化、3.0-saas、3.0私有化 不会推，交由积分相关的推送事件来完成
                    if (mallcardsetting!=null && mallcardsetting.CRMType != 3 && mallcardsetting.CRMType != 4 && mallcardsetting.CRMType != 5 && mallcardsetting.CRMType != 6)
                    {
                        if (bounsHisttoryUser.Bonus != 0)
                        {
                            await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = bounsHisttoryUser.UserID, MallID = bounsHisttoryUser.MallID, Bonus = bounsHisttoryUser.Bonus, RefID = bounsHisttoryUser.RefID });
                        }
                    }
                    #endregion

                    return res;
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "系统异常：" + ex.Message;
                return res;
            }

            return res;
        }

        public static async Task<string> Exec(Mc.ClientUser.Entity.Task.BatchBonusTask ebTask)
        {
            if (ebTask == null)
            {
                return "";
            }

            var eventBusTaskLog = new Entity.Task.EventBusTaskLog();
            eventBusTaskLog.MallID = ebTask.MallID;
            eventBusTaskLog.BusinessType = ebTask.BusinessType;
            eventBusTaskLog.RefID = ebTask.RefID.ToString();
            eventBusTaskLog.ExternalRefID = ebTask.ExternalRefID;
            eventBusTaskLog.EventBusTaskID = ebTask.ID;
            eventBusTaskLog.RunNumber = ebTask.RunNumber;
            eventBusTaskLog.ExecuteBeforeTime = DateTime.Now;
            eventBusTaskLog.IsSucess = true;

            try
            {
                bool isvalidate = true;
                //string errcode = "";
                //string errmsg = "";
                //var bonusDataJson = JsonConvert.SerializeObject(ebTask.BusData);
                //var bounsHisttoryUser = JsonConvert.DeserializeObject<Mc.ClientUser.Entity.BonusHistoryUser>(bonusDataJson, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                var bounsHisttoryUser = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.Entity.BonusHistoryUser>(ebTask.BusData.ToBsonDocument());

                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(bounsHisttoryUser.MallID));

                if (projectconfig != null && projectconfig.IsGroupMember)
                {
                    var boushistory1 = await groupbonushistoryuserrep.GetAsync(t => t.ProjectType == projectconfig.ID && t.UserID == bounsHisttoryUser.UserID && t.BonusAction == bounsHisttoryUser.BonusAction && t.RefID == bounsHisttoryUser.RefID);
                    if (boushistory1 != null)
                    {
                        eventBusTaskLog.IsSucess = false;
                        eventBusTaskLog.Code = CodeEnum.RepeatSubmit.GetValue().ToString();
                        eventBusTaskLog.ErrMessage = CodeEnum.RepeatSubmit.GetDesc();
                        eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
                        //await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);
                        isvalidate = false;
                        //errcode = eventBusTaskLog.Code;
                        //errmsg = eventBusTaskLog.ErrMessage;
                    }
                }
                else
                {
                    //判断操作是否重复提交
                    var boushistory = await bonushistoryuserrep.GetAsync(t => t.MallID == bounsHisttoryUser.MallID && t.UserID == bounsHisttoryUser.UserID && t.BonusAction == bounsHisttoryUser.BonusAction && t.RefID == bounsHisttoryUser.RefID);
                    if (boushistory != null)
                    {
                        eventBusTaskLog.IsSucess = false;
                        eventBusTaskLog.Code = CodeEnum.RepeatSubmit.GetValue().ToString();
                        eventBusTaskLog.ErrMessage = CodeEnum.RepeatSubmit.GetDesc();
                        eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
                        //await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);
                        isvalidate = false;
                        //errcode = eventBusTaskLog.Code;
                        //errmsg = eventBusTaskLog.ErrMessage;
                    }
                }


                //判断积分上限
                var historylimit = await Business.BonusTacticCenter.Tactics.BasicTac.BonusHistoryLimitCheck(bounsHisttoryUser.MallID, bounsHisttoryUser.UserID, bounsHisttoryUser.BonusAction, bounsHisttoryUser.Bonus, bounsHisttoryUser.BonusTime, 0);
                if (!historylimit)
                {
                    eventBusTaskLog.IsSucess = false;
                    eventBusTaskLog.Code = BonusCodeEnum.AboveLimit.GetValue().ToString();
                    eventBusTaskLog.ErrMessage = BonusCodeEnum.AboveLimit.GetDesc();
                    eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
                    //await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);
                    isvalidate = false;
                    //errcode = eventBusTaskLog.Code;
                    //errmsg = eventBusTaskLog.ErrMessage;
                }
                if (isvalidate)
                {
                    //更改积分
                    var userhelper = await ThirdPartContext.GetUserHelper(ebTask.MallID);
                    var result = await userhelper.UpdateBonus(bounsHisttoryUser.MallID, bounsHisttoryUser.UserID, bounsHisttoryUser.Bonus, "", bounsHisttoryUser.BonusAction, reason: bounsHisttoryUser.Desc, refID: bounsHisttoryUser.RefID, other: bounsHisttoryUser.Other, businessSourceID: bounsHisttoryUser.BusinessSourceID, businessSourceData: bounsHisttoryUser.BusinessSourceData,bonusClearTime: bounsHisttoryUser.BusBonusClearTime);

                    if (result.DStatus == CodeEnum.Success.GetValue())
                    {
                        //UpdateBonusCallBackTacticContext context = new UpdateBonusCallBackTacticContext(ebTask.MallID, ebTask.BusinessChannel);
                        //var callbackres = await context.CallBackTactic(bonusData.TradeSerialNo);

                        //会员积分历史
                        bounsHisttoryUser.UsableBonus = result.MallCard.Bonus;
                        bounsHisttoryUser.MallCardID = result.MallCard.ID;
                        bounsHisttoryUser.CardNo = result.MallCard.CardNo;
                        bounsHisttoryUser.OpenCardNo = result.MallCard.RefID;
                        bounsHisttoryUser.Mobile = result.MallCard.Mobile;
                        bounsHisttoryUser.CardTypeID = result.CardTypeID;
                        await bonusHistoryUserRepo.InsertAsync(bounsHisttoryUser);

                        if (bounsHisttoryUser.BonusAction == BonusAction.NewUser || bounsHisttoryUser.BonusAction == BonusAction.PersonInfo)
                        {
                            //活跃积分记录集团能商场积分记录
                            //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(bounsHisttoryUser.MallID));
                            if (projectconfig != null && projectconfig.IsGroupMember)
                            {
                                var groupbonushistoryuser = new GroupBonusHistoryUser()
                                {
                                    ProjectType = projectconfig.ID,
                                    BonusAction = bounsHisttoryUser.BonusAction,
                                    BonusChannel = bounsHisttoryUser.BonusChannel,
                                    BonusChannelName = bounsHisttoryUser.BonusChannelName,
                                    BonusTime = bounsHisttoryUser.BonusTime,
                                    RefID = bounsHisttoryUser.RefID,
                                    UserID = bounsHisttoryUser.UserID,
                                };
                                await groupbonushistoryuserrep.InsertAsync(groupbonushistoryuser);
                            }
                        }

                        //积分上限历史
                        await Business.BonusTacticCenter.Tactics.BasicTac.UpdateBonusHistoryLimit(bounsHisttoryUser.MallID, bounsHisttoryUser.UserID, bounsHisttoryUser.BonusAction, bounsHisttoryUser.Bonus, bounsHisttoryUser.BonusTime, 0);
                        await eventBusTaskRepo.FindOneAndDeleteAsync(t => t.ID == ebTask.ID);

                        eventBusTaskLog.Code = "1";
                        eventBusTaskLog.ErrMessage = "";
                        eventBusTaskLog.BackCallCode = "1";
                        eventBusTaskLog.BackCallErrMessage = "";
                        eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
                        eventBusTaskLog.IsSucess = true;

                        await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);

                        #region 触发通知第三方平台积分变更
                        //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { Act = 2, UserID = bounsHisttoryUser.UserID, MallID = bounsHisttoryUser.MallID, Bonus = bounsHisttoryUser.Bonus, RefID = bounsHisttoryUser.RefID });
                        await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = bounsHisttoryUser.UserID, MallID = bounsHisttoryUser.MallID, Bonus = bounsHisttoryUser.Bonus, RefID = bounsHisttoryUser.RefID });
                        #endregion
                        //修改任务数据
                        await batchBonusTaskRepo.DeleteOneAsync(t => t.ID == ebTask.ID);

                        return "";
                    }
                    else
                    {
                        eventBusTaskLog.Code = result.DStatus.ToString();
                        eventBusTaskLog.ErrMessage = result.Message;
                        eventBusTaskLog.BackCallCode = result.DStatus.ToString();
                        eventBusTaskLog.BackCallErrMessage = result.Message;
                        eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
                        eventBusTaskLog.IsSucess = false;

                        //errcode = result.DStatus.ToString();
                        //errmsg = result.Message;
                        //修改任务数据
                        await batchBonusTaskRepo.FindOneAndUpdateAsync(t => t.ID == ebTask.ID, BatchBonusTaskRepo.Update.Set(t => t.ProcessState, ProcessState.Fail).Set(t => t.ErrMessage, eventBusTaskLog.ErrMessage).Set(t => t.UpdateTime, DateTime.Now).Inc(t => t.RunNumber, 1));

                        return result.Message;
                    }
                }

                //修改任务数据
                await batchBonusTaskRepo.FindOneAndUpdateAsync(t => t.ID == ebTask.ID, BatchBonusTaskRepo.Update.Set(t => t.ProcessState, ProcessState.Fail).Set(t => t.ErrMessage, eventBusTaskLog.ErrMessage).Set(t => t.UpdateTime, DateTime.Now).Inc(t => t.RunNumber, 1));

                //eventBusTaskLog.IsSucess = false;
                //eventBusTaskLog.Code = errcode;
                //eventBusTaskLog.ErrMessage = errmsg;
                //eventBusTaskLog.ExecuteAfterTime = DateTime.Now;

            }
            catch (Exception ex)
            {
                eventBusTaskLog.IsSucess = false;
                eventBusTaskLog.Code = "-1";
                eventBusTaskLog.ErrMessage = ex.Message;
                eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
                return ex.Message;
            }

            await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);
            return eventBusTaskLog.ErrMessage;
        }
    }
}
