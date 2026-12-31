using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol.Std;
using Mc.Promotion.TaskCore.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 1.0的消息推送
    /// </summary>
    public class ActivityStartRemindOldService
    {
        #region 仓储与构造
        //private TemplateMessageService templateMessageService;
        private PromotionRepo promotionRepo;
        private ActivityPushRecordRepo activityPushRecordRepo;
        private PromotionSignRepo promotionSignRepo;
        private MallInfoService mallInfoService;
        public ActivityStartRemindOldService(//TemplateMessageService templateMessageService, 
            PromotionRepo promotionRepo,
            ActivityPushRecordRepo activityPushRecordRepo, PromotionSignRepo promotionSignRepo, MallInfoService mallInfoService)
        {
            //this.templateMessageService = templateMessageService;
            this.promotionRepo = promotionRepo;
            this.activityPushRecordRepo = activityPushRecordRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.mallInfoService = mallInfoService;
        }
        #endregion

        public async Task ActivityStart()
        {
            #region 20240913 咨询产品后 去掉 消息中心1.0
            try
            {
               /* //获取所有活动-活动开始提醒配置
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
                            System.Threading.Thread.Sleep(100);
                        }
                    }

                }*/
            }catch
            {

            }
            #endregion

        }

        #region 推送活动开始提醒给用户
        /// <summary>
        /// 推送活动开始提醒给用户
        /// </summary>
        /// <param name="item">推送配置</param>
        /// <param name="promotion">活动实体信息</param>
        /// <param name="uidList">要接收信息的用户UID数组</param>
        /// <param name="pushDateTime">消息推送时间</param>
        /// <returns></returns>
        private async Task PushMessage_Old(SendConfig item, Mall.Entity.Promotion promotion, long[] uidList, DateTime pushDateTime)
        {
            if (uidList == null || uidList.Length == 0)
            {
                return;
            }
            #region 20240913 咨询产品后 去掉 消息中心1.0
            /*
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
                        var mallListResponse = await mallInfoService.GetMallList(mallrequest);
                        var mallName = mallListResponse.Data?.FirstOrDefault()?.Address;

                        //推送消息参数
                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                        parameters.Add("activityTime", promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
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
                        #region 分批调用推送消息接口 每次数量500
                        //每批数量500
                        int batchCount = 50;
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
                                        System.Threading.Thread.Sleep(10);
                                    }
                                    catch
                                    {
                                        _idList = new List<long>();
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
                                    _idList = new List<long>();
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            try
                            {
                                var batchSendResult = TemplateMessageService.Instance.BatchSend(request, uidList);
                            }
                            catch
                            {
                                //超时默认成功
                            }
                        }
                        #endregion


                        //修改已推送消息的用户状态
                        foreach (var uid in uidList)
                        {
                            await promotionSignRepo.ModifyPushStatus(mallID: promotion.MallID, promotionID: promotion.ID, userID: uid);
                        }*/
            #endregion
        }
        #endregion

    }
}
