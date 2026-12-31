using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.Repository.WxCoupon;
using Mc.Settlement.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Service.V1
{
    public class OccupyOrderService
    {
        private static OccupyOrderRepoAsync orderRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<OccupyOrderRepoAsync>(); }
        }
        private static SettlementApiLogRepoAsync settlementApiLogRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SettlementApiLogRepoAsync>(); }
        }


        /// <summary>
        /// 对比券规则前后数据，生成占用订单
        /// </summary>
        /// <param name="newRule">最新的券规则数据</param>
        /// <param name="oldRule">老的券规则数据（可以为null）</param>
        /// <returns></returns>
        public async Task CreateOccupyOrder(CardVoucherRule newRule, CardVoucherRule oldRule = null)
        {
            //更新
            if (oldRule != null)
            {
                //之前就是过期的券，本次不在生成清结算订单
                if (oldRule.StockStatus == WxStockStatus.stoped)
                {
                    return;
                }
                //券规则更新 判断是增加还是减少    
                var changeAmount = newRule.MaxAmount - oldRule.MaxAmount;
                var changeCount = newRule.StoreCount - oldRule.StoreCount;
                //没有变化不生成订单
                if (changeAmount == 0)
                {
                    return;
                }
                //新增库存 生成占用订单
                else if (changeAmount > 0)
                {
                    await orderRepo.InsertAsync(GetOccupyOrder(oldRule, OccupyType.Occupy, changeAmount, changeCount));
                }
                //减少库存 生成退还订单
                else
                {
                    await orderRepo.InsertAsync(GetOccupyOrder(oldRule, OccupyType.Return, changeAmount, changeCount));
                }
            }
            //新增
            else
            {
                await orderRepo.InsertAsync(GetOccupyOrder(newRule, OccupyType.Occupy));
            }
        }

        /// <summary>
        /// 生成清结算订单实体
        /// </summary>
        /// <param name="rule">券规则数据</param>
        /// <param name="type">清结算类型</param>
        /// <param name="changeAmount">总金额变化</param>
        /// <param name="changeCount">库存变化</param>
        /// <returns></returns>
        private OccupyOrder GetOccupyOrder(CardVoucherRule rule, OccupyType type, long? changeAmount = null, long? changeCount = null)
        {
            //获取真正的变化数据，变化值永远为正数
            changeAmount = changeAmount.HasValue ? Math.Abs(changeAmount.Value) : rule.MaxAmount;
            changeCount = changeCount.HasValue ? Math.Abs(changeCount.Value) : rule.StoreCount;

            return new OccupyOrder
            {
                MallID = rule.MallID,
                OrderNo = IdBuilder.CreateOrderId(rule.RuleNo),
                Rule_Id = rule.ID,
                RuleID = rule.RuleID,
                RuleNo = rule.RuleNo,
                RuleName = rule.RuleName,
                ChangeAmount = changeAmount.Value,
                CouponAmount = rule.CouponAmount,
                ChangeCount = changeCount.Value,
                OccupyStatus = OccupyStatus.None,
                OccupyType = type,
                CreateTime = DateTime.Now,
                Creator = "Async",
                CreatorID = 0,
                UpdateTime = DateTime.Now,
                Updator = "Async",
                UpdatorID = 0
            };
        }
        /// <summary>
        /// 清结算中心反查数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckTransactionStatusResponse> SettlementCheck(CheckTransactionStatusRequest request)
        {
            var preLog = await settlementApiLogRepo.RequestLog(request.MallID, request.RefID, "SettlementCheck", "POST", JsonConvert.SerializeObject(request), "清结算中心反查接口");
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.RefID))
            {
                var response = new CheckTransactionStatusResponse
                {
                    Code = 0,
                    Message = "参数错误"
                };
                preLog.IsSuccess = false;
                preLog.Response = JsonConvert.SerializeObject(response);
                await settlementApiLogRepo.ResponseLog(preLog);
                return response;
            }
            var orders = await GetOrders(request.MallID, request.RefID);
            if (orders == null || orders.Count == 0)
            {
                var response = new CheckTransactionStatusResponse
                {
                    Code = 0,
                    Data = Settlement.Enum.TransactionStatus.Unkonw,
                    Message = "查无数据"
                };
                preLog.IsSuccess = false;
                preLog.Response = JsonConvert.SerializeObject(response);
                await settlementApiLogRepo.ResponseLog(preLog);
                return response;
            }
            else
            {
                var response = new CheckTransactionStatusResponse
                {
                    Code = 1
                };
                var status = GetOrderStatus(orders);
                switch (status)
                {
                    //反查到待处理的订单，告知清结算中心不处理，任务会继续重新占用
                    case OccupyStatus.None:
                        response.Data = Settlement.Enum.TransactionStatus.Unkonw;
                        break;
                    //反查到预占用成功的订单，告知清结算中心提交，将此订单修改成功
                    case OccupyStatus.PreSuccess:
                        await orderRepo.SuccessMany(orders);
                        response.Data = Settlement.Enum.TransactionStatus.Commit;
                        break;
                    //反查到占用成功的订单，告知清结算中心提交
                    case OccupyStatus.Success:
                        response.Data = Settlement.Enum.TransactionStatus.Commit;
                        break;
                    //反查到失败的订单，告知清结算中心回滚，任务继续执行失败的订单
                    case OccupyStatus.Failed:
                        response.Data = Settlement.Enum.TransactionStatus.RollBack;
                        break;
                }
                preLog.IsSuccess = true;
                preLog.Response = JsonConvert.SerializeObject(response);
                await settlementApiLogRepo.ResponseLog(preLog);
                return response;
            }
        }
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <returns></returns>
        private async Task<List<OccupyOrder>> GetOrders(long mallId, string orderId)
        {
            var order = await orderRepo.GetOrder(mallId, orderId);
            if (order == null)
            {
                return null;
            }
            //是分组的订单查询出组内所有订单
            if (!string.IsNullOrWhiteSpace(order.OrderGroupNo))
            {
                return await orderRepo.GetOrderGroupList(order.OrderGroupNo);
            }
            else
            {
                return new List<OccupyOrder> { order };
            }
        }
        /// <summary>
        /// 查询订单状态
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        private OccupyStatus GetOrderStatus(List<OccupyOrder> orders)
        {
            var status = orders[0].OccupyStatus;
            if (orders.Count > 1)
            {
                //分组订单处理逻辑

                //分组订单的状态判定  当有一个订单为失败，则返回判定为失败状态，
                var faildOrder = orders.FirstOrDefault(x => x.OccupyStatus == OccupyStatus.Failed);
                if (faildOrder != null)
                {
                    return OccupyStatus.Failed;
                }
                //当有一个订单是初始状态，代表绑定商场时分组订单调用没有全部成功，相关的其他订单此也要回滚，故此处也返回失败
                var noneOrder = orders.FirstOrDefault(x => x.OccupyStatus == OccupyStatus.None);
                if (noneOrder != null)
                {
                    return OccupyStatus.Failed;
                }
                //其他情况默认返回预操作成功
                return OccupyStatus.PreSuccess;
            }
            return status;
        }

    }
}