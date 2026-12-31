using Mallcoo.Incentive.Business;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.MP.Repository;
using Mc.Incentive.MP.Repository.Record;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 订单子项
    /// </summary>
    public class IncentiveOrderItemService
    {
        #region 仓储

        /// <summary>
        /// 订单-异步仓储
        /// </summary>
        private IncentiveOrderRepositoryAsync orderSync
        {
            get { return RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>(); }
        }

        /// <summary>
        /// 基础规则-异步仓储
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync baseRuleSync
        {
            get { return RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 高级规则-异步仓储
        /// </summary>
        private IncentiveAdvancedRuleRepositoryAsync ruleSync
        {
            get { return RepositoryContainer.Resolve<IncentiveAdvancedRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠活动订单副表-异步仓储
        /// </summary>
        private IncentiveOrderItemRepositoryAsync orderItemAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveOrderItemRepositoryAsync>(); }
        }

        #endregion

        #region 根据OrderID查询
        /// <summary>
        /// 根据订单ID查询数据
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<SelOrderResponseModel> GetRuleByOrderID(long orderId, MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            SelOrderResponseModel entity = new SelOrderResponseModel();
            List<SelOrderItem> odItemList = new List<SelOrderItem>();
            bool isAllSuccess = true;//是否全部都发放成功
            var orderEn = await orderSync.GetAsync(orderId);
            var orderItemList = await orderItemAsync.GetListAsync(x => x.OrderID == orderId);
            if (orderEn != null)
            {
                //赠品内容
                OrderItemContent orderContent = new OrderItemContent();
                entity.CardNo = orderEn.CardNo;
                entity.IBRID = orderEn.IBRID;
                var baseRuleEn = await baseRuleSync.GetAsync(orderEn.IBRID);
                if (baseRuleEn != null)
                {
                    entity.IBRIDName = baseRuleEn.Name;
                }
                var ruleEn = await ruleSync.GetAsync(id: orderEn.IARID);
                if (ruleEn != null)
                {
                    if (ruleEn.IsSendScore)
                    {
                        orderContent.ScoreDesc = ruleEn.SendScore + "积分";
                    }
                    if (ruleEn.IsSendLottery && ruleEn.JoinLotteryList != null && ruleEn.JoinLotteryList.Count > 0)
                    {
                        var lotterDesc = "";
                        foreach (var lotteryItem in ruleEn.JoinLotteryList)
                        {
                            lotterDesc += "、" + lotteryItem.Name + "*" + lotteryItem.SendCount;
                        }
                        orderContent.LotteryDesc = string.IsNullOrEmpty(lotterDesc) ? "" : lotterDesc.Substring(1);
                    }

                    if (ruleEn.IsSendCoupon && ruleEn.JoinCouponList != null && ruleEn.JoinCouponList.Count > 0)
                    {
                        var couponDesc = "";
                        foreach (var couponItem in ruleEn.JoinCouponList)
                        {
                            couponDesc += "、" + couponItem.Name + "*" + couponItem.SendCount;
                        }
                        orderContent.CouponDesc = string.IsNullOrEmpty(couponDesc) ? "" : couponDesc.Substring(1);
                    }
                }
                entity.Content = orderContent;
                entity.IARID = orderEn.IARID;
                entity.IARName = orderEn.IARName;
                entity.JoinTime = orderEn.CreateTime;
                entity.MallID = orderEn.MallID;
                entity.GroupID = orderEn.GroupID;
                entity.Mobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, orderEn.Mobile, DataPermissionType.Query);
                entity.OrderID = orderId;
                entity.SendIARCount = orderEn.SendIARCount;
                entity.SendState = orderEn.SendState;
                entity.UserID = orderEn.UserID;
                entity.MallName = orderEn.MallName;
                entity.LevelType = orderEn.LevelType;
                entity.SmallTicketList = orderEn.SmallTicketList;
            }
            if (orderItemList != null && orderItemList.Count > 0)
            {
                SelOrderItem orderItem;
                foreach (var item in orderItemList)
                {
                    orderItem = new SelOrderItem();
                    orderItem.SendCouponList = item.SendCouponList;
                    if (item.SendCouponList != null && item.SendCouponList.Count > 0)
                    {
                        var sendCouponList = item.SendCouponList.Find(x => x.SendState == Enum.SendStateType.SendFail);
                        if (sendCouponList != null)
                        {
                            isAllSuccess = false;
                        }
                    }
                    orderItem.SendLotteryList = item.SendLotteryList;
                    if (item.SendLotteryList != null && item.SendLotteryList.Count > 0)
                    {
                        var sendLotteryList = item.SendLotteryList.Find(x => x.SendState == Enum.SendStateType.SendFail);
                        if (sendLotteryList != null)
                        {
                            isAllSuccess = false;
                        }
                    }
                    orderItem.SendScore = item.SendScore;
                    if (item.SendScore != null && item.SendScore.SendState == Enum.SendStateType.SendFail)
                    {
                        isAllSuccess = false;
                    }
                    odItemList.Add(orderItem);
                }
            }
            entity.IsAllSuccess = isAllSuccess;
            entity.OrderItemList = odItemList;
            return entity;
        }

        #endregion 

    }
}
