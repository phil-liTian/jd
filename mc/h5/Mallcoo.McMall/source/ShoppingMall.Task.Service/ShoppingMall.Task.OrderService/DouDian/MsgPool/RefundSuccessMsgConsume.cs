using Dop.Api.AfterSaleDetail.Data;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.Task.OrderService.ThirdPartyOrder;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian.MsgPool
{
    /// <summary>
    /// 退款成功消息
    /// </summary>
    public class RefundSuccessMsgConsume : IMsgConsume
    {
        /// <summary>
        /// 抖音配置仓储
        /// </summary>
        private DouDianConfigRepository douDianConfigRep => RepositoryContainer.Resolve<DouDianConfigRepository>();

        /// <summary>
        /// 抖店订单仓储
        /// </summary>
        private DouDianOrderRepository douDianOrderRep => RepositoryContainer.Resolve<DouDianOrderRepository>();

        /// <summary>
        /// 抖店售后单表 仓储
        /// </summary>
        private DouDianAfterOrderRepository douDianAfterOrderRep => RepositoryContainer.Resolve<DouDianAfterOrderRepository>();

        /// <summary>
        /// 第三方退款单关联关系表
        /// </summary>
        Refund3TPMappingRepository refund3TPMappingRep
        {
            get
            {
                return RepositoryContainer.Resolve<Refund3TPMappingRepository>();
            }
        }


        private ThirdPartyAfsOrderTaskService thirdPartyAfsOrderTaskService = new ThirdPartyAfsOrderTaskService();


        DouDianMsgTagType IMsgConsume.GetMsgTag()
        {
            return DouDianMsgTagType.doudian_refund_RefundSuccess;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianRefundRefundSuccessModel drrsModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianRefundRefundSuccessModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(drrsModel.shop_id);

            #region 获取对应售后单详情
            var afterSaleResponse = await DouDianHttpService.GetInstance.AfterSaleDetail(mallID, drrsModel.aftersale_id.ToString());
            if (!afterSaleResponse.IsSuccess)
            {
                return JobResponse.Bad(null, "查询售后单详情异常：" + afterSaleResponse.msg);
            }
            if (afterSaleResponse.data == null || afterSaleResponse.data.OrderInfo == null || afterSaleResponse.data.ProcessInfo == null)
            {
                return JobResponse.Bad(null, "查询售后单接口返回的 data 或 OrderInfo 或 ProcessInfo 为null");
            }
            #endregion

            //获取其记录的抖店订单信息
            DouDianOrder doudianOrder = douDianOrderRep.GetByOrderID(drrsModel.p_id.ToString());
            if (doudianOrder == null)
            {
                return JobResponse.Bad(null, "未获取到对应的抖店订单信息");
            }
            //获取其对应的猫酷订单信息
            Order mcOrder = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                mcOrder = work.OrderRep.GetByID(doudianOrder.McOrderID);
            }
            if (mcOrder == null)
            {
                return JobResponse.Bad(null, "未获取到对应的猫酷订单信息");
            }

            //保存抖店售后单信息（重复执行校验）
            DouDianAfterOrder ddAfterOrder = douDianAfterOrderRep.GetByAfterSaleID(DouDianUtil.GetLongNull(afterSaleResponse.data.ProcessInfo.AfterSaleInfo.AfterSaleId));
            if (ddAfterOrder == null)
            {
                return JobResponse.Bad(null, "未获取到对应的抖店退单信息");
            }


            /*
             * 关于抖店售后订单，有两种：
               1、整单发起，会包含多个sku商品信息（售前才存在整单退）
               2、单个sku商品发起。如果一个订单3个商品，一次发起两个商品的售后，那么会有两个售后单，因为只能sku单维度单个发起售后。
             */
            foreach (SkuOrderInfosItem returnSkuOrder in afterSaleResponse.data.OrderInfo.SkuOrderInfos)
            {
                DouDianSkuOrder ddSkuOrder = doudianOrder.SkuOrderList.First(x => x.OrderID == returnSkuOrder.SkuOrderId.ToString());
                SkuOrderInfo afterSkuOrderInfo = ddAfterOrder.OrderInfo.SkuOrderInfoList.First(x => x.SkuOrderID == returnSkuOrder.SkuOrderId.Value);
                //不要重复执行（重复执行可能会造成新的售后单被退款）
                if (afterSkuOrderInfo.IsRefund)
                {
                    continue;
                }
                OrderDetail orderDetail;
                using (UnitOfWork work = new UnitOfWork())
                {
                    orderDetail = work.OrderDetailRep.Get(ddSkuOrder.McOrderDetailID);
                }

                //商品售后数量
                int backQuantity = (int)returnSkuOrder.ItemQuantity.Value;

                //尝试取消开普勒订单（仅已支付订单可以取消）
                var jdcptOrderCancelResult = thirdPartyAfsOrderTaskService.CallJDCPTOrderCancel(mcOrder, orderDetail, afterSkuOrderInfo.McReturnOrderID);
                //记录开普勒订单取消结果
                Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_RefundSuccess]—{task.MsgID}—执行取消开普勒订单操作完成，code：{jdcptOrderCancelResult.Code}，msg：{jdcptOrderCancelResult.Message}");

                //将退单审核通过（简易流程）
                Approve(mcOrder, orderDetail, afterSkuOrderInfo.McReturnOrderID);

                #region 自动退款
                ContractModel.ResponseModel refundResponse = CallAutoRefund(mallID, mcOrder, afterSkuOrderInfo.McReturnOrderID, ddSkuOrder);
                if (refundResponse.Code != (int)Code.CodeEnum.Success)
                {
                    return JobResponse.Bad(null, $"自动退款失败，失败原因：{refundResponse.Message}，猫酷订单ID：{doudianOrder.McOrderID}，猫酷订单明细ID：{ddSkuOrder.McOrderDetailID}");
                }
                //赋值 标志位，并保存（因为是循环调用，所以每调用一次都得保存，不然就可能会造成重复调用）
                afterSkuOrderInfo.IsRefund = true;
                douDianAfterOrderRep.ComplementReturnOrderInfo(ddAfterOrder);
                #endregion
            }

            return JobResponse.Ok(null, "退款成功");
        }

        /// <summary>
        /// 退单审核通过（简易审核）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="returnOrderID"></param>
        private void Approve(Order order, OrderDetail orderDetail, long returnOrderID)
        {
            #region 处理其对应的退单数据
            ReturnOrder returnOrder;
            using (UnitOfWork work = new UnitOfWork())
            {
                returnOrder = work.ReturnOrderRep.GetById(returnOrderID);
                if (returnOrder == null)
                {
                    return;
                }
                if (returnOrder.ReturnOrderStatus != ReturnOrderStatus.Request)
                {
                    return;
                }

                returnOrder.ReturnOrderStatus = ReturnOrderStatus.WaitReturn;
                if (returnOrder.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Request)
                {
                    returnOrder.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.WaitReturn;
                }
                returnOrder.CheckReturnTime = DateTime.Now;
                returnOrder.UpdatorID = 1;
                returnOrder.Updator = "抖店售后成功消息";
                returnOrder.UpdateTime = DateTime.Now;
                work.ReturnOrderRep.Update(returnOrder);
                work.Save();
            }
            #endregion

            #region 处理其对应的第三方映射数据
            List<Refund3TPMapping> refund3tpMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == returnOrderID);
            //有映射数据则可以认为创建售后单成功，没有则表示创建售后单失败（订单处于“已支付”时就会失败）
            foreach (Refund3TPMapping r3tpMapping in refund3tpMappings)
            {
                //第三方退单 状态已经变更 不需要再去调用接口校验是否审核通过
                if (r3tpMapping.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Returned)
                {
                    continue;
                }
                refund3TPMappingRep.UpdateTPROStatus(r3tpMapping.ID, ThirdPartyReturnOrderStatus.Approve);
            }
            #endregion
        }


        /// <summary>
        /// 调用自动退款（适用于已有退款单时，去创建支付单及做后续流程处理）接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mcOrder"></param>
        /// <param name="returnOrderID"></param>
        /// <param name="ddSkuOrder"></param>
        /// <returns></returns>
        private ContractModel.ResponseModel CallAutoRefund(long mallID, Order mcOrder, long returnOrderID, DouDianSkuOrder ddSkuOrder)
        {
            var request = new ContractModel.ShoppingService.Refund.AutoRefundPayRequest()
            {
                MallID = mallID,
                ShopID = mcOrder.ShopID,
                OrderDetailID = ddSkuOrder.McOrderDetailID,
                OrderID = mcOrder.ID,
                UID = mcOrder.UID,
                UName = "任务退款完成",
                Timestamp = DateTime.UtcNow.ToString(),
                ReturnOrderID = returnOrderID
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
            return ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundPaySigned(request);
        }
    }
}
