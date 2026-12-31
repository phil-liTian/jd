using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.QT_Customized
{
    public class QTCustomizedService
    {
        #region 仓储
        private PromotionRepo promotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        private PromotionSessionRepo promotionSessionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionSessionRepo>();
            }
        }
        private PromotionOrderRepo orderRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionOrderRepo>();
            }
        }

        private PromotionSignRepo signRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }

        /// <summary>
        /// 订单日志
        /// </summary>
        private PromotionOrderLogRepo promotionOrderLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionOrderLogRepo>();
            }
        }
        /// <summary>
        /// 定制退款
        /// </summary>
        private ActivityCustomizedRefundTaskRepo refundRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ActivityCustomizedRefundTaskRepo>();
            }
        }
        #endregion

        #region 退款
        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="activityID">活动ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="orderNo">订单编号</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人账号</param>
        /// <param name="taskNo">退款单</param>
        /// <returns></returns>
        public async Task<Tuple<bool,string>> RefundOrder(long mallID,long activityID,long orderID,string orderNo,long userID,string userName,List<string> taskNoList,List<long> orderIdList)
        {
            #region 参数判断
            var activityEn = await promotionRepo.GetActivity(activityID);
            if (activityEn == null || activityEn.ID < 1 || activityEn.MallID != mallID)
            {
                return new Tuple<bool, string>(false, "活动相关参数错误");
            }

            if (orderIdList != null && orderIdList.Count > 0)
            {
                // 只要不是都失败就返回成功
                bool isAllfail = true;
                // 把失败的原因返回去
                var mess = "";
                for (var index=0; index< orderIdList.Count;index ++)
                {
                    var taskNo = taskNoList[index];
                    var tupleItem = await OrderOperate(mallID: mallID, activityID: activityID, orderID: orderIdList[index], orderNo: "", userID: userID, userName: userName, taskNo: taskNo);
                    if (tupleItem.Item1)
                    {
                        isAllfail = false;
                    }
                    else
                    {
                        mess += $"第{index+1}个订单因【{tupleItem.Item2}】失败|";
                    }
                }
                if(isAllfail)
                {
                    return new Tuple<bool, string>(false, mess);
                }
                else
                {
                    return new Tuple<bool, string>(true, mess);
                }
            }
            else
            {
                return await OrderOperate(mallID: mallID, activityID: activityID, orderID: orderID, orderNo: orderNo, userID: userID, userName: userName, taskNo: taskNoList[0]);
            }
            
            #endregion
        }
        #endregion

        #region 单个活动订单处理
        private async Task<Tuple<bool,string>> OrderOperate(long mallID, long activityID, long orderID, string orderNo, long userID, string userName, string taskNo)
        {
            var order = new PromotionOrder();
            if (orderID > 0)
            {
                order = await orderRepo.GetAsync(orderID);
            }
            else
            {
                order = await orderRepo.GetByOrderNo(orderNo);
            }
            if (order == null || order.ID < 1 || order.MallID != mallID)
            {
                return new Tuple<bool, string>(false, "订单相关参数错误");
            }
            if (order.PayType == Enum.PromotionPayType.Free)
            {
                return new Tuple<bool, string>(false, "免费订单无须退");
            }
            var signEn = await signRepo.GetAsync(order.SignID);
            if (signEn == null)
            {
                return new Tuple<bool, string>(false, "报名信息不存在");
            }
            #endregion

            #region 判断券是否可以取消
            var couponStatusRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
            {
                MallID = mallID,
                CouponID = signEn.CouponID
            };
            var couponStatusResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(couponStatusRequest);
            if (couponStatusResult.Code != Coupon.API.ClientCode.APIClientCode.Success || couponStatusResult.Data == null)
            {
                return new Tuple<bool, string>(false, $"查询券状态：{ couponStatusResult.Message}");
            }
            if (couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Normal && couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Expire)
            {
                return new Tuple<bool, string>(false, $"查询券状态：当前券为非未使用状态,无法更改场次");
            }
            #endregion

            #region 冻结券
            var freezeRequest = new FreezeAndThawParam()
            {
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                ChangePeopleID = userID,
                ChangePeople = userName,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                CouponID = signEn.CouponID,
                IsFreeze = true,
                MallID = mallID,
                UserID = order.UserID
            };
            var freezeResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
            if (freezeResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new Tuple<bool, string>(false, $"冻结券失败--{freezeResult.Message}");
            }
            #endregion

            #region 把订单退款状态改为退款中
            //orderRepo
            var orderRefundStatusEn = await orderRepo.ModifyRefundStatus(orderId: order.ID, refundTaskNo: taskNo);
            if (orderRefundStatusEn == null || orderRefundStatusEn.ID < 1)
            {
                return new Tuple<bool, string>(false, "退款正在进行中，无法再次申请退款");
            }
            #endregion

            var reason = $"订单【{order.OrderNo}】申请退款冻结券成功!{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";
            await addLog(order, userName, userID, reason);

            #region 增加退款任务
            var refundTask = new ActivityCustomizedRefundTask()
            {
                TaskNo = taskNo,
                OrderID = order.ID,
                ActivityID = activityID,
                SignID = order.SignID,
                UserID = order.UserID,
                Operater = userName,
                OperaterID = userID,
                VCode = couponStatusResult.Data.VCode,
                TryCount = 5,
                RetryOverCount = 5,
                RefundTaskNo = order.OrderNo,
                Status = Enum.PromotionTaskStatus.Queue,
                CreateTime = DateTime.Now
            };

            if (order.PayType == Enum.PromotionPayType.AllBonus)
            {
                refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                refundTask.ActionTypeDesc = "退券|退积分";
            }
            else if (order.PayType == Enum.PromotionPayType.AllMoney)
            {
                if (order.ActualPayAmount > 0)
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退钱";
                }
                else
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券";
                }
            }
            else if (order.PayType == Enum.PromotionPayType.Mixed)
            {
                if (order.ActualPayAmount > 0)
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退钱|退积分";
                }
                else
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退积分";
                }
            }
            await refundRepo.InsertAsync(refundTask);

            return new Tuple<bool, string>(true, "");
        }
        #endregion

        #region 增加订单日志
        private async Task addLog(PromotionOrder orderEn, string userName,long userID, string reason)
        {

            #region 订单日志记录
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = orderEn.OrderNo,
                PayCenterOrderID = orderEn.PayCenterOrderID,
                PromotionID = orderEn.PromotionID,
                PromotionName = orderEn.PromotionName,
                SessionID = orderEn.SessionID,
                UserID = orderEn.UserID,
                OperateDesc = $"用户[{userID}-{userName}]操作-->【{reason}】"
            };
            await promotionOrderLogRepo.InsertAsync(orderLog);
            #endregion
        }
        #endregion
    }
}
