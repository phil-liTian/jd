using System;
using System.Collections.Generic;
using System.Linq;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Repository;
using Mc.Mall.Service;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    class PromotionTaskService
    {
        #region 仓储
        private static PromotionSignRepo promotionSignRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }

        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        private static ActivityPushRecordRepo activityPushRecordRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityPushRecordRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 执行job
        /// </summary>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task PromotionJob()
        {
            await ActivityStart();
            try
            {
                await ActivityStart_Old();
            }
            catch
            {

            }
        }

        #region 消息中心1.0配置

        /// <summary>
        /// 活动-活动开始提醒推送Job
        /// </summary>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task ActivityStart_Old()
        {
            //获取所有活动-活动开始提醒配置
            var activityStart = await TemplateMessageService.Instance.GetSendConfigsAsync("activity", "activitystart");

            if (activityStart == null || activityStart.Data == null || activityStart.Data.Count == 0)
            {
                return;
            }
            //获取所有活动-活动报名提醒配置(推送开启)
            List<SendConfig> activitySendConfigList = activityStart.Data.Where(x => x.Enabled == true).ToList();

            if (activitySendConfigList == null || activitySendConfigList.Count == 0)
            {
                return;
            }

            foreach (var item in activitySendConfigList)
            {
                if (item.MallBizNode == null)
                {
                    continue;
                }

                string pushDays = item.Options["PushDays"] != null ? item.Options["PushDays"].ToString() : "";
                string pushTime = item.Options["PushTime"] != null ? item.Options["PushTime"].ToString() : "";
                string pushHours = item.Options["PushHours"] != null ? item.Options["PushHours"].ToString() : "";
                //提前多少天于什么时间发送
                if (!string.IsNullOrEmpty(pushDays))
                {
                    TimeSpan pTime = DateTime.Parse(pushTime).TimeOfDay;
                    TimeSpan endTime = DateTime.Parse(pushTime).AddMinutes(5).TimeOfDay;
                    TimeSpan currentTime = DateTime.Now.TimeOfDay;
                    if (currentTime < pTime || currentTime > endTime)
                    {
                        continue;
                    }

                    double pDay = double.Parse(pushDays);
                    var promotionList = await promotionRepo.GetListAsync(x => x.MallID == item.MallBizNode.MallId && x.Status == Status.Normal && x.StartTime >= DateTime.Now.Date.AddDays(pDay) && x.StartTime <= DateTime.Now.Date.AddDays(pDay + 1).AddSeconds(-1));

                    if (promotionList == null || promotionList.Count == 0)
                    {
                        continue;
                    }

                    foreach (var promotion in promotionList)
                    {
                        var pHours = int.Parse(pushTime.Substring(0, 2));
                        var pMinute = int.Parse(pushTime.Substring(3, 2));
                        var pushDateTime = promotion.StartTime.Date.AddDays(-pDay).AddHours(pHours).AddMinutes(pMinute);
                        var activityPushRecord = await activityPushRecordRepo.GetAsync(x => x.MallID == item.MallBizNode.MallId && x.PromotionRefID == promotion.ID && x.PushDateTime == pushDateTime);
                        if (activityPushRecord != null)
                        {
                            continue;
                        }

                        var promotionSignList = await promotionSignRepo.GetListAsync(x => x.MallID == promotion.MallID && x.PromotionID == promotion.ID && x.Status == Status.Normal && promotion.StartTime.AddDays(-1) > x.SignTime && promotion.StartTime.AddDays(-pDay) > x.SignTime && true != x.IsPush && (x.AuditStatus == null || x.AuditStatus == AuditStatus.AuditYes));
                        long[] uidList = promotionSignList.Select(x => x.UID).ToArray();
                        if (uidList == null || uidList.Length < 1)
                        {
                            continue;
                        }
                        //推送消息通知
                        await PushMessage_Old(item, promotion, uidList, pushDateTime);
                    }
                }
                //提前多少小时发送
                else if (!string.IsNullOrEmpty(pushHours))
                {
                    double pHours = double.Parse(pushHours);
                    var promotionList = await promotionRepo.GetListAsync(x => x.MallID == item.MallBizNode.MallId && x.Status == Status.Normal && x.StartTime <= DateTime.Now.AddHours(pHours) && x.StartTime > DateTime.Now.AddHours(pHours).AddMinutes(-2));

                    if (promotionList == null || promotionList.Count == 0)
                    {
                        continue;
                    }

                    foreach (var promotion in promotionList)
                    {
                        var pushDateTime = promotion.StartTime.AddHours(-pHours);
                        var activityPushRecord = await activityPushRecordRepo.GetAsync(x => x.MallID == item.MallBizNode.MallId && x.PromotionRefID == promotion.ID && x.PushDateTime == pushDateTime);
                        if (activityPushRecord != null)
                        {
                            continue;
                        }

                        var promotionSignList = await promotionSignRepo.GetListAsync(x => x.MallID == promotion.MallID && x.PromotionID == promotion.ID && x.Status == Status.Normal && true != x.IsPush && (x.AuditStatus == null || x.AuditStatus == AuditStatus.AuditYes));
                        long[] uidList = promotionSignList.Select(x => x.UID).ToArray();
                        if (uidList == null || uidList.Length < 1)
                        {
                            continue;
                        }
                        //推送消息通知
                        await PushMessage_Old(item, promotion, uidList, pushDateTime);
                    }
                }
            }
        }

        /// <summary>
        /// 推送活动开始提醒给用户
        /// </summary>
        /// <param name="item">推送配置</param>
        /// <param name="promotion">活动实体信息</param>
        /// <param name="uidList">要接收信息的用户UID数组</param>
        /// <param name="pushDateTime">消息推送时间</param>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task PushMessage_Old(SendConfig item, Mall.Entity.Promotion promotion, long[] uidList, DateTime pushDateTime)
        {
            if (uidList == null || uidList.Length == 0)
            {
                return;
            }

            // 先查询推送数据--插入推送数据
            #region 先查询此条数据是否推送
            var isExists = await activityPushRecordRepo.IsExists(promotionID: promotion.ID, mallID: promotion.MallID);
            if (isExists)
            {
                return;
            }
            //添加至活动推送记录表
            ActivityPushRecord activityPR = new ActivityPushRecord()
            {
                MallID = promotion.MallID,
                PromotionRefID = promotion.ID,
                PushDateTime = pushDateTime
            };
            await activityPushRecordRepo.InsertAsync(activityPR);
            #endregion

            var mallrequest = new Promotion.Service.ContractModel.GetMallListRequest()
            {
                MallIDList = new List<long> { promotion.MallID }
            };
            var mallListResponse = await MallInfoService.GetMallList(mallrequest);
            var mallName = mallListResponse.Data?.FirstOrDefault()?.Address;

            //推送消息参数
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("activityTime", string.Format("{0:F}", promotion.StartTime));
            parameters.Add("activityId", promotion.ID.ToString());
            parameters.Add("activityName", promotion.Name);
            parameters.Add("activityAddress", mallName);
            TemplateMessage request = new TemplateMessage()
            {
                BusinessId = promotion.ID.ToString(),
                BusinessModuleId = item.MallBizNode.BusinessModuleId,
                BusinessNodeId = item.MallBizNode.BusinessNodeId,
                MallId = (int)item.MallBizNode.MallId,
                Parameters = parameters
            };
            var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
            {
                Event = item.MallBizNode.BusinessNodeId,
                Module = item.MallBizNode.BusinessModuleId,
                MallId = item.MallBizNode.MallId,
                Parameters = parameters,
                UserAuth = new MessageCenter2.Client.contract.UserAuth(),
            };

            #region 分批调用推送消息接口 每次数量500
            //每批数量500
            int batchCount = 500;
            if (uidList.Length > batchCount)
            {
                var _idList = new List<long>();
                #region 批次发消息
                for (int i = 0; i < uidList.Length; i++)
                {
                    if (_idList.Count >= batchCount)
                    {
                        try
                        {
                            TemplateMessageService.Instance.BatchSend(request, _idList.ToArray());
                            _idList = new List<long>();
                        }
                        catch
                        {

                        }
                    }
                    else
                    {
                        _idList.Add(uidList[i]);
                    }
                }
                if (_idList.Count > 0)
                {
                    try
                    {
                        TemplateMessageService.Instance.BatchSend(request, _idList.ToArray());
                    }
                    catch
                    {

                    }
                }
                #endregion
            }
            else
            {
                try
                {
                    //推送消息 不管返回结果 默认成功
                    var batchSendResult = TemplateMessageService.Instance.BatchSend(request, uidList);
                    //if (!batchSendResult.Success)
                    //{
                    //    return;
                    //}
                }
                catch
                {
                    //超时默认成功
                }
            }
            #endregion

            #region 分批调用推送消息接口 每次数量500
            //for (int i = 0; i < uidList.Length; i++)
            //{
            //    msgReq.UserAuth.UserId = uidList[i];
            //    var result = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
            //    //限流
            //    if (i % 10 == 0)
            //    {
            //        System.Threading.Thread.Sleep(300);
            //    }
            //}
            #endregion


            //修改已推送消息的用户状态
            foreach (var uid in uidList)
            {
                await promotionSignRepo.FindOneAndUpdateAsync(x => x.MallID == promotion.MallID && x.PromotionID == promotion.ID && x.UID == uid, PromotionSignRepo.Update.Set("IsPush", true));
            }
        }
        #endregion

        /// <summary>
        /// 活动-活动开始提醒推送Job
        /// </summary>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task ActivityStart()
        {
            //20220110暂时写死
            string pushHours = "24";
            if (!string.IsNullOrEmpty(pushHours))
            {
                double pHours = double.Parse(pushHours);
                var promotionList = await promotionRepo.GetListAsync(x => x.Status == Status.Normal && x.StartTime <= DateTime.Now.AddHours(pHours) && x.StartTime > DateTime.Now.AddHours(pHours).AddMinutes(-2));

                if (promotionList == null || promotionList.Count == 0)
                {
                    return;
                }

                foreach (var promotion in promotionList)
                {
                    var pushDateTime = promotion.StartTime.AddHours(-pHours);
                    var activityPushRecord = await activityPushRecordRepo.GetAsync(x => x.MallID == promotion.MallID && x.PromotionRefID == promotion.ID && x.PushDateTime == pushDateTime);
                    if (activityPushRecord != null)
                    {
                        continue;
                    }

                    var promotionSignList = await promotionSignRepo.GetListAsync(x => x.MallID == promotion.MallID && x.PromotionID == promotion.ID && x.Status == Status.Normal && true != x.IsPush && (x.AuditStatus == null || x.AuditStatus == AuditStatus.AuditYes));
                    long[] uidList = promotionSignList.Select(x => x.UID).ToArray();
                    if (uidList == null || uidList.Length < 1)
                    {
                        continue;
                    }
                    //推送消息通知
                    await PushMessage("activity", "activitystart", (int)promotion.MallID, promotion, uidList, pushDateTime);
                }
            }
        }

        /// <summary>
        /// 推送活动开始提醒给用户
        /// </summary>
        /// <param name="item">推送配置</param>
        /// <param name="promotion">活动实体信息</param>
        /// <param name="uidList">要接收信息的用户UID数组</param>
        /// <param name="pushDateTime">消息推送时间</param>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task PushMessage(string BusinessModuleId, string BusinessNodeId, int MallId, Mall.Entity.Promotion promotion, long[] uidList, DateTime pushDateTime)
        {
            if (uidList == null || uidList.Length == 0)
            {
                return;
            }

            // 先查询推送数据--插入推送数据
            #region 先查询此条数据是否推送
            var isExists = await activityPushRecordRepo.IsExists(promotionID: promotion.ID, mallID: promotion.MallID);
            if (isExists)
            {
                return;
            }
            //添加至活动推送记录表
            ActivityPushRecord activityPR = new ActivityPushRecord()
            {
                MallID = promotion.MallID,
                PromotionRefID = promotion.ID,
                PushDateTime = pushDateTime
            };
            await activityPushRecordRepo.InsertAsync(activityPR);
            #endregion

            var mallrequest = new Promotion.Service.ContractModel.GetMallListRequest()
            {
                MallIDList = new List<long> { promotion.MallID }
            };
            var mallListResponse = await MallInfoService.GetMallList(mallrequest);
            var mallName = mallListResponse.Data?.FirstOrDefault()?.Address;

            //推送消息参数
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("activityTime", string.Format("{0:F}", promotion.StartTime));
            parameters.Add("activityId", promotion.ID.ToString());
            parameters.Add("activityName", promotion.Name);
            parameters.Add("activityAddress", mallName);
            TemplateMessage request = new TemplateMessage()
            {
                BusinessId = promotion.ID.ToString(),
                BusinessModuleId = BusinessModuleId,
                BusinessNodeId = BusinessNodeId,
                MallId = MallId,
                Parameters = parameters
            };
            var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
            {
                Event = BusinessNodeId,
                Module = BusinessModuleId,
                MallId = MallId,
                Parameters = parameters,
                UserAuth = new MessageCenter2.Client.contract.UserAuth(),
            };
            #region 分批调用推送消息接口 每次数量500
            for (int i = 0; i < uidList.Length; i++)
            {
                msgReq.UserAuth.UserId = uidList[i];
                var result = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
                //限流
                if (i % 10 == 0)
                {
                    System.Threading.Thread.Sleep(300);
                }
            }
            #endregion


            //修改已推送消息的用户状态
            foreach (var uid in uidList)
            {
                await promotionSignRepo.FindOneAndUpdateAsync(x => x.MallID == promotion.MallID && x.PromotionID == promotion.ID && x.UID == uid, PromotionSignRepo.Update.Set("IsPush", true));
            }
        }


    }

    class UserTempMessage
    {
        public List<long> UserIdList { get; set; }
    }
}
