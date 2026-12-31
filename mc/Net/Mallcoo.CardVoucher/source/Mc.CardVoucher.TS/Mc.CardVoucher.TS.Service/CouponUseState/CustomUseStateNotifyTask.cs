using Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository.Basic;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.CouponCenter;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.CardVoucher.TS.Service.Config;
using Mc.CardVoucher.TS.Service.Core;
using Mc.CardVoucher.TS.Service.Util;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.CouponUseState
{
    /// <summary>
    /// 券状态变更通知 - 定制（即时）
    /// </summary>
    public class CustomUseStateNotifyTask
    {
        #region GetInstance
        private readonly static Lazy<CustomUseStateNotifyTask> _lazy = new Lazy<CustomUseStateNotifyTask>(() => { return new CustomUseStateNotifyTask(); });
        public static CustomUseStateNotifyTask GetInstance => _lazy.Value;
        private CustomUseStateNotifyTask() { }
        #endregion

        #region RepositoryInit

        /// <summary>
        /// 投放渠道仓储
        /// </summary>
        private PutInChannelRepositoryAsync putInChannelRepAsync => RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();

        /// <summary>
        /// 券 - 异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券中心券附属信息表 - 异步仓储
        /// </summary>
        //private CouponAffiliateRepositoryAsync ccRuleRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();
        private CouponAffiliateV2RepositoryAsync ccRuleRepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 券状态变更通知任务 - 异步仓储
        /// </summary>
        private CouponUseStateNotifyCustomTaskRepository couponUseStateNotifyCustomRepAsync = RepositoryContainer.Resolve<CouponUseStateNotifyCustomTaskRepository>();
        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 2000;

        #region 发券通知任务 - 定制（即时）
        /// <summary>
        /// 券过期通知任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> NotifyCustom()
        {
            var taskList = await couponUseStateNotifyCustomRepAsync.GetPendingReceive(LIMIT);
            return await ProcessNotifyTask(taskList, (coupon, channel, affiliate) => SendNotify(coupon, channel, affiliate));
        }
        #endregion

        #region 通知任务公共处理
        /// <summary>
        /// 通知任务公共处理
        /// </summary>
        /// <param name="taskList">待处理任务集合</param>
        /// <param name="notifyAction">通知执行委托</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> ProcessNotifyTask(List<CouponUseStateNotifyCustomTask> taskList,
            Action<CardVoucherInfo, CouponChangeChannelV2, CouponAffiliateV2> notifyAction)
        {
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }

            #region 获取对应券信息
            var cviIDList = taskList.Select(x => x.CVIID).ToList();
            List<CardVoucherInfo> couponList = await cviRepAsync.GetByIDList(cviIDList);
            if (couponList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到对应券数据");
            }
            Dictionary<long, CardVoucherInfo> couponDic = couponList.ToDictionary(x => x.ID);
            #endregion

            #region 获取对应发放渠道信息
            IEnumerable<long> picIDs = couponList.Select(x => x.PutInChannelID).Distinct();
            List<PutInChannel> picList = await putInChannelRepAsync.GetListAsync(x => picIDs.Contains(x.ID));
            #endregion

            #region 获取对应券附属基本信息
            IEnumerable<long> cav2IDs = couponList.Select(x => x.CAV2ID).Distinct();
            List<CouponAffiliateV2> affiliateList = await ccRuleRepAsync.GetListForUseStateNotify(cav2IDs);
            var affiliateDic = affiliateList.GroupBy(x => x.ID).ToDictionary(x => x.Key);
            #endregion

            foreach (var task in taskList)
            {
                if (!couponDic.ContainsKey(task.CVIID)) { continue; }

                CardVoucherInfo coupon = couponDic[task.CVIID];
                if (!affiliateDic.ContainsKey(coupon.CAV2ID)) { continue; }
                CouponAffiliateV2 affiliate = affiliateDic[coupon.CAV2ID].First();
                CouponChangeChannelV2 changeChannel = GetChangeChannel(picList, coupon.PutInChannelID);

                notifyAction(coupon, changeChannel, affiliate);
            }

            //任务执行完成后删除
            IEnumerable<string> taskIDs = taskList.Select(x => x.ID);
            await couponUseStateNotifyCustomRepAsync.Finish(taskIDs);

            return JobResponse.Ok(null, $"处理完成，本次共处理 {taskList.Count} 条任务");
        }
        #endregion

        #region 获取渠道
        /// <summary>
        /// 获取渠道
        /// </summary>
        /// <param name="picList">渠道集合</param>
        /// <param name="picID">券上面的渠道ID</param>
        /// <returns></returns>
        private CouponChangeChannelV2 GetChangeChannel(List<PutInChannel> picList, long picID)
        {
            PutInChannel putInChannel = picList.FirstOrDefault(x => x.ID == picID);
            CouponChangeChannelV2 change = putInChannel == null ? CouponChangeChannelV2.None : putInChannel.ChannelEnumValue;

            return change;
        }
        #endregion

        #region 发券通知
        /// <summary>
        /// 发券通知
        /// </summary>
        /// <param name="coupon">发放的券信息</param>
        /// <param name="changeChannel">渠道</param>
        /// <param name="affiliate">券附属信息集合</param>
        /// <returns></returns>
        private void SendNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, CouponAffiliateV2 affiliate)
        {
            SendNotifyInfo sendInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, SendNotifyInfo>(coupon);
            sendInfo.SendTime = coupon.CreateTime;

            #region 券码处理
            sendInfo.VCode = coupon.VCode;
            if (coupon.IsThirdVCode.HasValue && coupon.IsThirdVCode.Value)
            {
                sendInfo.VCode = CouponBusiness.GetVCodeByShowType(coupon.VCode, affiliate.ShowType);
            }
            #endregion

            #region 券模板数据
            sendInfo.CardVoucherRuleID = coupon.CouponCenterRuleID; //对外统一用券中心的券模板ID
            sendInfo.RuleNo = affiliate.CouponCenterRuleNo;
            sendInfo.SingleCosts = affiliate.SingleCosts;
            sendInfo.Subsidy = affiliate.Subsidy;
            #endregion

            sendInfo.ChannelEnumValue = changeChannel;
            try
            {
                //发布消息 -V2 topic exchange 模式
                string routekey = ServiceConfig.Custom_RabbitMq_Send_RouteKey.Replace("[business]", coupon.PutInChannelID.ToString()).Replace("[mallid]", coupon.MallID.ToString());
                MQClientTopic.GetClient(ServiceConfig.Custom_RabbitMq_Send_Exchange).Publish<SendNotifyInfo>(sendInfo, routekey, ServiceConfig.Custom_RabbitMq_Send_Exchange);
            }
            catch (Exception ex)
            {
                LogUtil.GetInstance.LogError($"SendNotify error【{ex.ToString()}】");
            }
        }
        #endregion
    }
}
