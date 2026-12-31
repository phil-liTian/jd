using Mc.Mall.Entity;
using Mc.Promotion.TaskCore.Repository;
using Mc.Tuan.API.ContractModel.Order;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 异步通知
    /// </summary>
    public class ActNotifyTaskService
    {
        #region 构造
        private ActNotifyTaskRepo actNotifyTaskRepo;
        private ActNotifyTaskRecordRepo actNotifyTaskRecordRepo;
        private OrderService orderService;
        private OrderRefundService orderRefundService;
        public ActNotifyTaskService(ActNotifyTaskRepo actNotifyTaskRepo, ActNotifyTaskRecordRepo actNotifyTaskRecordRepo, OrderService orderService, 
            OrderRefundService orderRefundService)
        {
            this.actNotifyTaskRepo = actNotifyTaskRepo;
            this.actNotifyTaskRecordRepo = actNotifyTaskRecordRepo;
            this.orderService = orderService;
            this.orderRefundService = orderRefundService;
        }
        #endregion

        #region 执行方法
        public async Task Execute()
        {
            #region 是否存在
            var isExists = await actNotifyTaskRepo.IsExists();
            if (!isExists)
            {
                return;
            }
            #endregion

            #region 查询数据
            var limit = 10;
            var list = await actNotifyTaskRepo.GetQueueList(limit: limit);
            if (list == null || list.Count < 1)
            {
                return;
            }
            #endregion

            #region 执行查询数据
            foreach (var item in list)
            {
                await ExecuteItem(item);
            }
            #endregion
        }
        #endregion

        #region 执行
        private async Task ExecuteItem(ActNotifyTask item)
        {
            var model = await actNotifyTaskRepo.QueueToExecute(item.ID);
            if (model == null || model.ID < 1)
                return;
            await ExecutePayItem(model);
        }
        #endregion

        #region 执行数据
        private async Task ExecutePayItem(ActNotifyTask item)
        {
            if (string.IsNullOrEmpty(item.PayCenterOrderID))
            {
                await ChangeStatus(item: item, type: 1, mess: "没有支付订单号");
                return;
            }
            try
            {
                if (item.NotifyType == 1)
                {
                    var payResultRequest = new PayCenter.Protocol.Std.OrderQueryRequest()
                    {
                        MallId = item.MallID,
                        OrderNo = item.PayCenterOrderID
                    };
                    var payResult = await Mc.PayCenter.Client.PayService.Instance.OrderQueryAsync(payResultRequest);
                    if (payResult == null)
                    {
                        await ChangeStatus(item: item, type: 1, mess: "查询支付结果失败");
                        return;
                    }
                    else if (payResult.Code != 1)
                    {
                        await ChangeStatus(item: item, type: 1, mess: payResult.Message);
                        return;
                    }
                    else if (payResult.Data == null)
                    {
                        await ChangeStatus(item: item, type: 1, mess: "查询支付返回实体为空");
                        return;
                    }else if(payResult.Data.PayOrderState != PayCenter.Enum.Std.PayState.Success)
                    {
                        await ChangeStatus(item: item, type: 1, mess: "支付未完成");
                        return;
                    }
                    var payNotify = new Mc.PayCenter.Protocol.Std.AppPayNotify()
                    {
                        OrderNo = payResult.Data.OrderNo,
                        Amount = payResult.Data.PayOrderAmount,
                        PayOrderId = payResult.Data.PayOrderId,
                        PayChannel = payResult.Data.Channel
                    };
                    await PayResult(item, payNotify);
                }
                else if (item.NotifyType == 2)
                {
                    await ChangeStatus(item: item, type: 2, mess: "退款回调暂不支持查询判断");
                    return;
                    var refundPayParam = new PayCenter.Protocol.Std.OrderQueryRequest()
                    {
                        MallId = item.MallID,
                        OrderNo = item.OrderNo
                    };
                    var refundPayResult = await Mc.PayCenter.Client.PayService.Instance.RefundQueryAsync(refundPayParam);
                    if (refundPayResult == null)
                    {
                        await ChangeStatus(item: item, type: 1, mess: "查询退款结果失败");
                        return;
                    }
                    else if (refundPayResult.Code != 1)
                    {
                        await ChangeStatus(item: item, type: 1, mess: refundPayResult.Message);
                        return;
                    }
                    else if (refundPayResult.Data == null)
                    {
                        await ChangeStatus(item: item, type: 1, mess: "查询退款返回实体为空");
                        return;
                    }
                    //if(refundPayResult.Data.RefundState == )

                    var refundNotify = new Mc.PayCenter.Protocol.Std.AppRefundNotify()
                    {
                        RefundNo = refundPayResult.Data.RefundNo,
                        RefundTime = refundPayResult.Data.RefundTime,
                        RefundId = refundPayResult.Data.RefundId,

                    };
                    await RefundPayResult(item,refundNotify);
                }
            }
            catch (Exception ex)
            {
                await ChangeStatus(item: item, type: 1, mess: ex.Message);
            }
        }
        #endregion

        #region 支付结果查询
        /// <summary>
        /// 支付结果查询
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task PayResult(ActNotifyTask item, Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {
           var result = await orderService.PayNotify(payNotify: payNotify);
            if(result != null && result.Code == 1)
            {
                await Success(item);
            }
            else
            {
                await ChangeStatus(item, 1, mess: result == null ? "" : result.Message);
            }
        }
        #endregion

        #region 退款回调
        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="item"></param>
        /// <param name="refundNotify"></param>
        /// <returns></returns>
        private async Task RefundPayResult(ActNotifyTask item, Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify)
        {
            var result = await orderRefundService.PayRefundNotify(refundNotify: refundNotify);
            if(result!=null && (result.Code == 1 || result.Code == 3))
            {
                await Success(item);
            }
            else
            {
                await ChangeStatus(item, 1, mess: result == null ? "" : result.Message);
            }
        }
        #endregion

        #region 状态变更
        /// <summary>
        /// 状态变更
        /// </summary>
        /// <param name="item"></param>
        /// <param name="type">1、重置；2、失败；3、成功；</param>
        /// <returns></returns>
        private async Task ChangeStatus(ActNotifyTask item,int type,string mess = "")
        {
            if(type == 1)
            {
                if(item.RetryOverCount == 0)
                {
                    await Fail(item, remark: "超过重试次数");
                }
                else
                {
                    await Restar(item);
                }
            }
            else if(type == 2)
            {
                await Fail(item, mess);
            }
            else
            {
                await Success(item);
            }
        }
        #endregion

        #region 成功
        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task Success(ActNotifyTask item)
        {
            var clearNotifyEn = await actNotifyTaskRepo.QueueClear(item.ID);
            if(clearNotifyEn!=null && clearNotifyEn.ID > 0)
            {
                await actNotifyTaskRecordRepo.InsertAsync(new Mall.Entity.Activity.ActNotifyTaskRecord()
                {
                    MallID = item.MallID,
                    NotifyType = item.NotifyType,
                    PayCenterOrderID = item.PayCenterOrderID,
                    OrderNo=item.OrderNo,
                    ExecuteStatus = 3,
                    CreateTime = DateTime.Now,
                    Remark = ""
                });
            }
        }
        #endregion

        #region 失败
        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="item"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        private async Task Fail(ActNotifyTask item,string remark)
        {
            var clearNotifyEn = await actNotifyTaskRepo.QueueClear(item.ID);
            if (clearNotifyEn != null && clearNotifyEn.ID > 0)
            {
                await actNotifyTaskRecordRepo.InsertAsync(new Mall.Entity.Activity.ActNotifyTaskRecord()
                {
                    MallID = item.MallID,
                    NotifyType = item.NotifyType,
                    PayCenterOrderID = item.PayCenterOrderID,
                    OrderNo = item.OrderNo,
                    ExecuteStatus = 4,
                    CreateTime = DateTime.Now,
                    Remark = remark
                });
            }
        }
        #endregion

        #region 重置
        /// <summary>
        /// 重置
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task Restar(ActNotifyTask item)
        {
            await actNotifyTaskRepo.ExecuteToQueue(item.ID);
        }
        #endregion

    }
}
