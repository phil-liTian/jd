using Mc.Mall.Entity;
using Mc.Promotion.TaskCore.Repository;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ActivityItemEntity = Mc.Mall.Entity.Promotion;


namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 
    /// </summary>
    public class ActivityCouponTaskService
    {
        #region 仓储与构造
        private int limit = 10;
        private ActivityCouponTaskRepo activityCouponTaskRepo;
        private PromotionRepo promotionRepo;
        private ActivityCouponTaskRecordRepo activityCouponTaskRecordRepo;
        public ActivityCouponTaskService(ActivityCouponTaskRepo activityCouponTaskRepo, ActivityCouponTaskRecordRepo activityCouponTaskRecordRepo, 
            PromotionRepo promotionRepo)
        {
            this.activityCouponTaskRepo = activityCouponTaskRepo;
            this.promotionRepo = promotionRepo;
            this.activityCouponTaskRecordRepo = activityCouponTaskRecordRepo;
        }
        #endregion

        #region 执行
        public async Task Execute()
        {
            #region 查询是否有数据
            var isExists = await activityCouponTaskRepo.IsExists();
            if(isExists)
            {
                return;
            }
            #endregion

            #region 获取一批数据
            var list = await activityCouponTaskRepo.GetList(limit);
            if(list == null || list.Count < 1)
            {
                return;
            }
            #endregion

            #region 执行
            foreach (var item in list)
            {
                await ExecuteItem(item);
            }
            #endregion

        }
        #endregion

        #region 执行任务数据
        private async Task ExecuteItem(ActivityCouponTask task)
        {
            var item = await activityCouponTaskRepo.ExecuteOne(task.ID);
            if(item == null || item.ID < 1)
            {
                return;
            }
            var actEn = await promotionRepo.GetAsync(task.ActID);
            if(actEn == null || actEn.ID < 1)
            {
                return;
            }
            var actRemark = actEn.UsedForType == Mall.Enum.PromotionUsedForType.Promotion ? "优惠" : "活动";
            if(actEn.MallID != task.MallID)
            {
                await activityCouponTaskRecordRepo.InsertAsync(new ActivityCouponTaskRecord()
                {
                    ActCouponTask = task.ID,
                    Status = 2,
                    Desc = $"任务商场【{task.MallID}】与{actRemark}商场【{actEn.MallID}】不一致",
                    CreateTime = DateTime.Now
                });
                await ExecuteFail(taskID:task.ID);
                return;
            }
            if(!actEn.IsUseScope)
            {
                await activityCouponTaskRecordRepo.InsertAsync(new ActivityCouponTaskRecord()
                {
                    ActCouponTask = task.ID,
                    Status = 2,
                    Desc = $"{actRemark}-{actEn.ID}不支持消费AI配置",
                    CreateTime = DateTime.Now
                });
                await ExecuteSuccess(taskID: task.ID);
                return;
            }
            if(actEn.UsedForType == Mall.Enum.PromotionUsedForType.Promotion)
            {
                await ExecuteCouponPromotion(actEn: actEn, taskID: task.ID);
            }
            else
            {
                await ExecuteCouponActivity(actEn: actEn,taskID:task.ID);
            }
        }
        #endregion

        #region 执行查询券数据

        #region 活动
        private async Task ExecuteCouponActivity(ActivityItemEntity actEn,long taskID)
        {
            // 如果不需要报名默认为商场活动
            if (!actEn.IsNeedSign)
            {
                await DefaultMallActivity(actEn: actEn);
                await ExecuteSuccess(taskID: taskID);
                return;
            }
            if(actEn.RewardPlanList == null || actEn.RewardPlanList.Count < 1)
            {
                await activityCouponTaskRecordRepo.InsertAsync(new ActivityCouponTaskRecord()
                {
                    ActCouponTask = taskID,
                    Status = 2,
                    Desc = $"活动-{actEn.ID}未配置入场券",
                    CreateTime = DateTime.Now
                });
                await ExecuteFail(taskID: taskID);
                return;
            }
            // 活动只有一张入场券
            var couponRuleIDList = actEn.RewardPlanList.Select(o => o.CardVoucherID).ToList();
            try
            {
                var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRulesAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                {
                    MallID = actEn.MallID,
                    RuleIDList = couponRuleIDList
                });
                if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null)
                {
                    var couponData = couponResult.Data.FirstOrDefault();
                    if (couponData.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        actEn.ScopeType = 2;
                        actEn.PromotionCoupons = new List<PromotionCoupon>()
                                {
                                    new PromotionCoupon()
                                    {
                                        CouponRuleID = couponRuleIDList.FirstOrDefault(),
                                        ShopIDList = couponData.JoinShopList.Select(o => o.ID).ToList(),
                                        IsMallCoupon = false
                                    }
                                };
                        actEn.ShopIDList = couponData.JoinShopList.Select(o => o.ID).ToList();
                    }
                    else
                    {
                        actEn.ScopeType = 1;
                        actEn.PromotionCoupons = new List<PromotionCoupon>()
                                {
                                    new PromotionCoupon()
                                    {
                                        CouponRuleID = couponRuleIDList.FirstOrDefault(),
                                        ShopIDList = new List<long>(),
                                        IsMallCoupon = true
                                    }
                                };
                        actEn.ShopIDList = new List<long>();
                    }

                    await promotionRepo.ModifyCouponScope(actEn: actEn);
                }
            }
            catch
            {
               await ExecuteReset(taskID: taskID);
            }
        }
        #endregion

        #region 优惠 
        private async Task ExecuteCouponPromotion(ActivityItemEntity actEn, long taskID)
        {
            if(actEn.RewardPlanList!= null && actEn.RewardPlanList.Count>0)
            {
                // 获取券规则集合
                var couponRuleIDList = actEn.RewardPlanList.Select(o => o.CardVoucherID).ToList();
                // 券模板ID集合分组，每组最多20
                var couponIdGroupList = GetPromotionCouponIDList(couponIdList: couponRuleIDList, maxLength: 20);
                // 判断是否有券为商家核销，如果是 则范围类型改为商家并且筛选出所有的商家集合
                var couponTuple = await ExecutePromotion(mallID: actEn.MallID, couponList: couponIdGroupList);
                if (couponTuple.Item1.Count < 1)
                {
                    await ExecuteReset(taskID: taskID);
                    return;
                }
                actEn.CouponRuleIdList = couponRuleIDList;
                actEn.ScopeType = couponTuple.Item2.Count > 0 ? 2 : 1;
                actEn.PromotionCoupons = couponTuple.Item1;
                actEn.ShopIDList = GetDistinctShopIDList(couponTuple.Item2);

                await promotionRepo.ModifyCouponScope(actEn: actEn);
            }
            else
            {
                await DefaultMallActivity(actEn: actEn);
                await ExecuteSuccess(taskID: taskID);
                return;
            }
        }
        #endregion

        #region 优惠配置券规则
        /// <summary>
        /// 优惠配置券规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="couponList"></param>
        /// <returns></returns>
        private async Task<Tuple<List<PromotionCoupon>, List<long>>> ExecutePromotion(long mallID, List<List<long>> couponList)
        {
            var promotionCouponList = new List<PromotionCoupon>();
            var shopList = new List<long>();
            try
            {
                if (couponList == null || couponList.Count < 1)
                {
                    return new Tuple<List<PromotionCoupon>, List<long>>(promotionCouponList, shopList);
                }
                foreach (var couponIds in couponList)
                {
                    var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRulesAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                    {
                        MallID = mallID,
                        RuleIDList = couponIds
                    });
                    if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null && couponResult.Data.Count > 0)
                    {
                        foreach (var item in couponResult.Data)
                        {
                            promotionCouponList.Add(new PromotionCoupon()
                            {
                                IsMallCoupon = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? false : true,
                                CouponRuleID = item.RuleID,
                                ShopIDList = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            });
                            if (item.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                            {
                                shopList.AddRange(item.JoinShopList.Select(o => o.ID).ToList());
                            }
                        }
                    }
                }
            }
            catch
            {
                promotionCouponList = new List<PromotionCoupon>();
                shopList = new List<long>();
            }
            return new Tuple<List<PromotionCoupon>, List<long>>(promotionCouponList, shopList);
        }

        private List<List<long>> GetPromotionCouponIDList(List<long> couponIdList, int maxLength)
        {
            List<List<long>> list = new List<List<long>>();
            if (couponIdList.Count > maxLength)
            {
                var promotionCouponIDList = new List<long>();
                foreach (var couponId in couponIdList)
                {
                    if (promotionCouponIDList.Count == maxLength)
                    {
                        list.Add(promotionCouponIDList);
                        promotionCouponIDList = new List<long>();
                    }
                    promotionCouponIDList.Add(couponId);
                }
                if (promotionCouponIDList.Count > 0)
                {
                    list.Add(promotionCouponIDList);
                }
            }
            else
            {
                list.Add(couponIdList);
            }
            return list;
        }
        /// <summary>
        /// 去重
        /// </summary>
        /// <param name="shops"></param>
        /// <returns></returns>
        private List<long> GetDistinctShopIDList(List<long> shops)
        {
            HashSet<long> uniqueNumbers = new HashSet<long>(shops);
            // 将去重后的结果转回List
            List<long> distinctNumbers = new List<long>(uniqueNumbers);

            return distinctNumbers;
        }
        #endregion

        #endregion

        #region 执行失败
        /// <summary>
        /// 执行失败
        /// </summary>
        /// <param name="taskID">任务ID</param>
        /// <returns></returns>
        private async Task ExecuteFail(long taskID)
        {
            var executeEn = await activityCouponTaskRepo.ExecuteFail(taskID);
            if (executeEn != null && executeEn.ID > 0)
            {
                await activityCouponTaskRepo.DelExecuteSuccess(taskID);
            }
        }
        #endregion

        #region 执行成功
        /// <summary>
        /// 执行成功
        /// </summary>
        /// <param name="taskID">任务ID</param>
        /// <returns></returns>
        private async Task ExecuteSuccess(long taskID)
        {
            var executeEn = await activityCouponTaskRepo.ExecuteSuccess(taskID);
            if (executeEn != null && executeEn.ID > 0)
            {
                await activityCouponTaskRepo.DelExecuteSuccess(taskID);
            }
        }
        #endregion

        #region 执行重置
        private async Task ExecuteReset(long taskID)
        {
            var executeEn = await activityCouponTaskRepo.ResetExecuteOne(id: taskID);
            if(executeEn != null && executeEn.ID > 0 && executeEn.TryCount >=9)
            {
                // 增加记录
                await activityCouponTaskRecordRepo.InsertAsync(new ActivityCouponTaskRecord()
                {
                    ActCouponTask = taskID,
                    Status = 2,
                    Desc = $"{executeEn.ActID}-执行超过次数",
                    CreateTime = DateTime.Now
                });
                // 删除
                await activityCouponTaskRepo.DelExecuteSuccess(taskID);
            }
        }
        #endregion

        #region 默认商场核销-商场活动
        private async Task DefaultMallActivity(ActivityItemEntity actEn)
        {
            actEn.ScopeType = 1;
            actEn.ShopIDList = new List<long>();
            actEn.CouponRuleIdList = new List<long>();
            actEn.PromotionCoupons = new List<PromotionCoupon>();
            await promotionRepo.ModifyCouponScope(actEn: actEn);
        }
        #endregion

    }
}
