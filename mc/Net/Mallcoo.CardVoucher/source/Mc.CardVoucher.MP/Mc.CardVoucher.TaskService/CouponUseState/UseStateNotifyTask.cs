using Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Basic;
using Mc.CardVoucher.TaskService.Core;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.CouponUseState
{
    /// <summary>
    /// 券状态变更通知
    /// TODO 应该要用接口统一封装不同的状态推送，但时间来不及
    /// </summary>
    /*public class UseStateNotifyTask
    {
        #region GetInstance
        private readonly static Lazy<UseStateNotifyTask> _lazy = new Lazy<UseStateNotifyTask>(() => { return new UseStateNotifyTask(); });
        public static UseStateNotifyTask GetInstance => _lazy.Value;
        private UseStateNotifyTask() { }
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

        ///// <summary>
        ///// 券中心券附属信息表 - 异步仓储
        ///// </summary>
        //private CouponAffiliateRepositoryAsync ccRuleRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        /// <summary>
        /// 券中心券附属信息表V2 - 异步仓储
        /// </summary>
        private CouponAffiliateV2RepositoryAsync ccRuleV2RepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 券状态变更通知任务 - 异步仓储
        /// </summary>
        private CouponUseStateNotifyTaskRepositoryAsync couponUseStateNotifyRepAsync = RepositoryContainer.Resolve<CouponUseStateNotifyTaskRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 2000;

        #region 发消息通知
        /// <summary>
        /// 发消息通知
        /// </summary>
        /// <returns></returns>
        public async Task Notify()
        {
            List<CouponUseStateNotifyTask> taskList = await couponUseStateNotifyRepAsync.GetPendingLarge(LIMIT);
            if (taskList == null || taskList.Count == 0) { return; }

            #region 获取对应券信息
            var cviIDList = taskList.Select(x => x.CVIID).ToList();
            List<CardVoucherInfo> couponList = await cviRepAsync.GetByIDList(cviIDList);
            if (couponList == null || couponList.Count == 0) { return; }
            Dictionary<long, CardVoucherInfo> couponDic = couponList.ToDictionary(x => x.ID);
            #endregion

            #region 获取对应发放渠道信息
            IEnumerable<long> picIDs = couponList.Select(x => x.PutInChannelID).Distinct();
            List<PutInChannel> picList = await putInChannelRepAsync.GetListAsync(x => picIDs.Contains(x.ID));
            #endregion

            #region 获取对应券附属基本信息
            IEnumerable<long> cav2IDs = couponList.Select(x => x.CAV2ID).Distinct();
            //List<CouponAffiliate> affiliateList = await ccRuleRepAsync.GetListAsync(x => couponIDs.Contains(x.CouponID), m => new { m.CouponID, m.CouponCenterRuleNo, m.SingleCosts, m.Subsidy, m.ShowType });
            List<CouponAffiliateV2> affiliateList = await ccRuleV2RepAsync.GetListAsync(x => cav2IDs.Contains(x.ID), m => new { m.ID, m.CouponCenterRuleNo, m.SingleCosts, m.Subsidy, m.ShowType });
            var affiliateDic = affiliateList.GroupBy(x => x.ID).ToDictionary(x => x.Key);
            #endregion

            foreach (var task in taskList)
            {
                if (!couponDic.ContainsKey(task.CVIID)) { continue; }

                    #region 获取当前任务对应的数据实体
                CardVoucherInfo coupon = couponDic[task.CVIID];
                CouponAffiliateV2 affiliate = affiliateDic.ContainsKey(coupon.CAV2ID) ? affiliateDic[coupon.CAV2ID].First() : null;
                CouponChangeChannelV2 changeChannel = GetChangeChannel(picList, coupon.PutInChannelID);
                #endregion

                //执行任务
                Handle(task, coupon, changeChannel, affiliate);
            }

            //任务执行完成后删除
            IEnumerable<string> taskIDs = taskList.Select(x => x.ID);
            await couponUseStateNotifyRepAsync.Finish(taskIDs);
        }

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

        #endregion

        #region 通知处理
        /// <summary>
        /// 通知处理
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="coupon">券实体</param>
        /// <param name="changeChannel">渠道</param>
        /// <param name="affiliate">券附属信息集合</param>
        /// <returns></returns>
        private void Handle(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel,
            CouponAffiliateV2 affiliate)
        {
            switch (task.ChangeType)
            {
                case Enum.CouponChangeType.Receive:
                    SendNotify(coupon, changeChannel, affiliate);
                    break;
                case CouponChangeType.Expire:
                    ExpireNotify(coupon, changeChannel);
                    break;
            }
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
            sendInfo.VCode = string.Empty;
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
                //发布消息
                MQClient.GetClient().Publish<SendNotifyInfo>(sendInfo, ConfigHelper.RabbitMq_Send_RouteKey, ConfigHelper.RabbitMq_Send_Exchange);
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("SendNotify error【" + ex.ToString() + "】");
            }
        }
        #endregion

        #region 券过期通知
        /// <summary>
        /// 券过期通知
        /// </summary>
        /// <param name="coupon">券实体</param>
        /// <param name="changeChannel">渠道</param>
        private void ExpireNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel)
        {
            #region 拼接消息实体
            ExpireNotifyInfo expireInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, ExpireNotifyInfo>(coupon);
            expireInfo.CouponID = coupon.ID;
            expireInfo.ChannelEnumValue = changeChannel;
            #endregion

            try
            {
                MQClient.GetClient().Publish<ExpireNotifyInfo>(expireInfo, ConfigHelper.RabbitMq_Expire_RouteKey, ConfigHelper.RabbitMq_Use_Exchange);
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("ExpireNotify error【" + ex.ToString() + "】");
            }
        }
        #endregion
    }*/
}
