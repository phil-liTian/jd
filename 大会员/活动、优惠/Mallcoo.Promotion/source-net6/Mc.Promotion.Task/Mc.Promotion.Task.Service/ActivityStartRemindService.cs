using Mc.Mall.Entity;
using Mc.Mall.Enum;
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
    /// 活动开始提醒
    /// </summary>
    public class ActivityStartRemindService
    {
        #region 仓储与构造
        private PromotionRepo promotionRepo;
        private ActivityPushRecordRepo activityPushRecordRepo;
        private PromotionSignRepo promotionSignRepo;
        private MallInfoService mallInfoService;
        public ActivityStartRemindService(PromotionRepo promotionRep, ActivityPushRecordRepo activityPushRecordRepo,
            PromotionSignRepo promotionSignRepo, MallInfoService mallInfoService)
        {
            this.promotionRepo = promotionRep;
            this.activityPushRecordRepo = activityPushRecordRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.mallInfoService = mallInfoService;
        }
        #endregion

        #region 执行方法
        public async Task ActivityStart()
        {
            var pHours = 24;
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
        #endregion

        /// <summary>
        /// 推送活动开始提醒给用户
        /// </summary>
        /// <param name="item">推送配置</param>
        /// <param name="promotion">活动实体信息</param>
        /// <param name="uidList">要接收信息的用户UID数组</param>
        /// <param name="pushDateTime">消息推送时间</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task PushMessage(string BusinessModuleId, string BusinessNodeId, int MallId, Mall.Entity.Promotion promotion, long[] uidList, DateTime pushDateTime)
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
                BusinessModuleId = BusinessModuleId,
                BusinessNodeId = BusinessNodeId,
                MallId = MallId,
                Parameters = parameters
            };
            var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
            {
                Event = BusinessNodeId,
                Module = BusinessModuleId,
                MallId = MallId,
                Parameters = parameters,
                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth(),
            };
            #region 分批调用推送消息接口 每次数量500
            for (int i = 0; i < uidList.Length; i++)
            {
                msgReq.UserAuth.UserId = uidList[i];
                try
                {
                    var result = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);
                }
                catch { }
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
                await promotionSignRepo.ModifyPushStatus(mallID: MallId, promotionID: promotion.ID, userID: uid);
            }
        }
    }
}
