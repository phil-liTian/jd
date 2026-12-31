using Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Custom;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository.Basic;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.CouponCenter;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.CardVoucher.TS.Service.Config;
using Mc.CardVoucher.TS.Service.Core;
using Mc.CardVoucher.TS.Service.Util;
using Mc.HF.ContractModels;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.CouponUseState
{
    /// <summary>
    /// 券状态变更通知
    /// 注：ts-couponmc.service中也有写接入hangfire的逻辑，但是对数据库并发读取操作太频繁，不想影响性能，所以改为此种方式
    /// </summary>
    public class UseStateNotifyQuickTask
    {
        #region GetInstance
        private readonly static Lazy<UseStateNotifyQuickTask> _lazy = new Lazy<UseStateNotifyQuickTask>(() => { return new UseStateNotifyQuickTask(); });
        public static UseStateNotifyQuickTask GetInstance => _lazy.Value;
        private UseStateNotifyQuickTask() { }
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
        private CouponUseStateNotifyTaskRepositoryAsync couponUseStateNotifyRepAsync = RepositoryContainer.Resolve<CouponUseStateNotifyTaskRepositoryAsync>();

        /// <summary>
        /// 券生命周期 - 异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync couponLifeRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 1000;

        #region 发消息通知
        /// <summary>
        /// 发消息通知
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Notify()
        {
            #region 获取一批待处理任务
            List<CouponUseStateNotifyTask> taskList = await couponUseStateNotifyRepAsync.GetPendingQuick(LIMIT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }
            #endregion

            #region 获取对应券信息
            var cviIDList = taskList.Select(x => x.CVIID).ToList();
            List<CardVoucherInfo> couponList = await cviRepAsync.GetByIDList(cviIDList);
            if (couponList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到对应券信息");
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

                #region 获取当前任务对应的数据实体
                CardVoucherInfo coupon = couponDic[task.CVIID];
                if (!affiliateDic.ContainsKey(coupon.CAV2ID)) { continue; }
                CouponAffiliateV2 affiliate = affiliateDic[coupon.CAV2ID].First();
                CouponChangeChannelV2 changeChannel = GetChangeChannel(picList, coupon.PutInChannelID);
                #endregion

                //执行任务
                await Handle(task, coupon, changeChannel, affiliate);
            }

            //任务执行完成后删除
            IEnumerable<string> taskIDs = taskList.Select(x => x.ID);
            await couponUseStateNotifyRepAsync.Finish(taskIDs);

            return JobResponse.Ok(null, $"处理完成，本次共处理 {taskList.Count} 条任务");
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
        private async Task Handle(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel
            , CouponAffiliateV2 affiliate)
        {
            switch (task.ChangeType)
            {
                case Enum.CouponChangeType.Use:
                    UseNotify(coupon, changeChannel, affiliate);
                    break;
                case CouponChangeType.ReturnCoupon:
                    InvalidNotify(coupon, changeChannel, task.CreateTime);
                    break;
                case CouponChangeType.CancelVerification:
                    await UseCancelNotify(coupon, changeChannel, task.CreateTime);
                    break;
            }
        }
        #endregion

        #region 核销通知
        /// <summary>
        /// 核销通知
        /// </summary>
        /// <param name="coupon">被核销的券信息</param>
        /// <param name="changeChannel">渠道</param>
        /// <param name="affiliate">券附属信息集合</param>
        /// <returns></returns>
        private void UseNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, CouponAffiliateV2 affiliate)
        {
            #region 拼接消息实体
            UseNotifyInfo unInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, UseNotifyInfo>(coupon);
            unInfo.CouponID = coupon.ID;
            unInfo.CVRID = coupon.CouponCenterRuleID;   //对外统一用券中心的券模板ID
            unInfo.ChannelEnumValue = changeChannel;
            unInfo.PICMID = coupon.PutInCouponManageID;
            unInfo.PICMIDEncrypt = CouponBusiness.PICMIDEncrypt(coupon.PutInCouponManageID);
            unInfo.SendTime = coupon.CreateTime;
            //定制功能的信息拼接
            CustomUnInfo(affiliate, unInfo);
            #endregion

            unInfo.RuleNo = affiliate.CouponCenterRuleNo;
            try
            {
                //发布消息
                MQClient.GetClient().Publish<UseNotifyInfo>(unInfo, ServiceConfig.RabbitMq_Use_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
            }
            catch (Exception ex)
            {
                LogUtil.GetInstance.LogError("UseNotify error【" + ex.ToString() + "】");
            }
        }

        /// <summary>
        /// 定制信息拼接
        /// </summary>
        /// <param name="affiliate"></param>
        /// <param name="unInfo"></param>
        private void CustomUnInfo(CouponAffiliateV2 affiliate, UseNotifyInfo unInfo)
        {
            if (affiliate.Remark1 != null && affiliate.Remark1.OriginalName == BanDaoHotelConstant.PayWayName)
            {
                if (int.TryParse(affiliate.Remark1.OriginalValue, out int payWay))
                {
                    unInfo.PayWay = payWay;
                }
            }
            if (affiliate.Remark2 != null && affiliate.Remark2.OriginalName == BanDaoHotelConstant.PayCurrencyName)
            {
                if (int.TryParse(affiliate.Remark2.OriginalValue, out int payCurrency))
                {
                    unInfo.PayCurrency = payCurrency;
                }
            }
            if (affiliate.Remark3 != null && affiliate.Remark3.OriginalName == BanDaoHotelConstant.PayRMBName)
            {
                if (decimal.TryParse(affiliate.Remark3.OriginalValue, out decimal payRMBAmount))
                {
                    unInfo.PayRMBAmount = payRMBAmount;
                }
            }
            if (affiliate.Remark4 != null && affiliate.Remark4.OriginalName == BanDaoHotelConstant.PayHKDName)
            {
                if (decimal.TryParse(affiliate.Remark4.OriginalValue, out decimal payHKDAmount))
                {
                    unInfo.PayHKDAmount = payHKDAmount;
                }
            }
        }
        #endregion

        #region 券作废通知
        /// <summary>
        /// 券作废通知
        /// </summary>
        /// <param name="coupon">券信息</param>
        /// <param name="changeChannel">渠道</param>
        /// <param name="operateTime">操作时间</param>
        private void InvalidNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, DateTime operateTime)
        {
            #region 拼接消息实体
            InvalidNotifyInfo invalidInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, InvalidNotifyInfo>(coupon);
            invalidInfo.ChannelEnumValue = changeChannel;
            invalidInfo.InvalidTime = operateTime;
            #endregion

            try
            {
                MQClient.GetClient().Publish<InvalidNotifyInfo>(invalidInfo, ServiceConfig.RabbitMq_Invalid_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
            }
            catch (Exception ex)
            {
                LogUtil.GetInstance.LogError("InvalidNotify error【" + ex.ToString() + "】");
            }
        }
        #endregion

        #region 撤销核销通知（核销回滚）
        /// <summary>
        /// 撤销核销通知（核销回滚）
        /// </summary>
        /// <param name="coupon">券信息</param>
        /// <param name="changeChannel">渠道</param>
        /// <param name="operateTime">操作时间</param>
        private async Task UseCancelNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, DateTime operateTime)
        {
            //拼接撤销核销通知实体
            UseCancelNotifyInfo useCancelInfo = await PacakageUCNotifyInfo(coupon, changeChannel, operateTime);
            try
            {
                MQClient.GetClient().Publish<UseCancelNotifyInfo>(useCancelInfo, ServiceConfig.RabbitMq_UseCancel_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
            }
            catch (Exception ex)
            {
                LogUtil.GetInstance.LogError("UseCancelNotify error【" + ex.ToString() + "】");
            }
        }

        #region 拼接撤销核销通知实体
        /// <summary>
        /// 拼接撤销核销通知实体
        /// </summary>
        /// <param name="coupon">券实体</param>
        /// <param name="changeChannel">券投放渠道</param>
        /// <param name="operateTime">操作时间</param>
        /// <returns></returns>
        private async Task<UseCancelNotifyInfo> PacakageUCNotifyInfo(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, DateTime operateTime)
        {
            //获取其对应的撤销核销的生命周期
            CouponLifeCycle couponLife = await couponLifeRepAsync.GetLatestByCouponChange(coupon.MallID, coupon.ShopID
                , coupon.CardVoucherRuleID, coupon.ID, CouponChangeType.CancelVerification);

            UseCancelNotifyInfo useCancelInfo = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, UseCancelNotifyInfo>(coupon);
            useCancelInfo.CouponID = coupon.ID;
            useCancelInfo.CVRID = coupon.CouponCenterRuleID;
            useCancelInfo.ChannelEnumValue = changeChannel;
            useCancelInfo.UseCancelTime = operateTime;
            if (couponLife != null)
            {
                useCancelInfo.CancelDesc = couponLife.CancelDesc;
                useCancelInfo.CancelTypeList = couponLife.CancelTypeList;
                useCancelInfo.OperatorName = couponLife.ChangePeople;
            }

            return useCancelInfo;
        }
        #endregion

        #endregion
    }
}
