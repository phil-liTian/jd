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
using ShoppingMall.Task.Repository.JDCPT;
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
    /// 买家发起售后申请消息
    /// </summary>
    public class RefundCreatedMsgConsume : IMsgConsume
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
        /// 第三方订单关联关系
        /// </summary>
        private OrderSkuMappingRepository OrderSkuMappingRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OrderSkuMappingRepository>();
            }
        }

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

        /// <summary>
        /// 第三方订单退单流程异步处理Service
        /// </summary>
        private ThirdPartyAfsOrderTaskService thirdPartyAfsOrderTaskService => RepositoryContainer.Resolve<ThirdPartyAfsOrderTaskService>();

        /// <summary>
        /// 抖店订单发货任务表 仓储
        /// </summary>
        private JDCPTReturnAddressTaskRepository jdcptReturnAddressTaskRep => RepositoryContainer.Resolve<JDCPTReturnAddressTaskRepository>();


        DouDianMsgTagType IMsgConsume.GetMsgTag()
        {
            return DouDianMsgTagType.doudian_refund_RefundCreated;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianRefundRefundCreatedModel dttcModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianRefundRefundCreatedModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(dttcModel.shop_id);

            #region 获取对应售后单详情
            var afterSaleResponse = await DouDianHttpService.GetInstance.AfterSaleDetail(mallID, dttcModel.aftersale_id.ToString());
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
            DouDianOrder doudianOrder = douDianOrderRep.GetByOrderID(dttcModel.p_id.ToString());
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
                JobResponse<DouDianAfterOrder> addDDOrderResponse = AddDouDianAfterOrder(mallID, doudianOrder, afterSaleResponse.data);
                if (addDDOrderResponse.Code != (int)Code.CodeEnum.Success)
                {
                    return JobResponse.Bad(null, addDDOrderResponse.Message);
                }
                ddAfterOrder = addDDOrderResponse.Data;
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
                if (afterSkuOrderInfo.IsApplyRefund)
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

                //创建开普勒的售后申请单（防止 创建售后申请单 因为某种原因重复调用时调用不到创建售后申请单，所以此处先调用一次）
                bool isCallJDCPTAO = CreateJDCPTAfterOrder(task.MsgID, mcOrder, orderDetail, afterSkuOrderInfo.McReturnOrderID, afterSkuOrderInfo.McReturnOrderDetailID, backQuantity);

                #region 创建售后申请单
                var request = new ContractModel.ShoppingService.Refund.AutoRefundRequest()
                {
                    MallID = mallID,
                    //仅用来做 redis 分布式锁的key
                    UID = mcOrder.ID,
                    OrderID = mcOrder.ID,
                    OrderDetailID = orderDetail.ID,
                    BackQuantity = backQuantity,
                    ReturnNote = afterSaleResponse.data.ProcessInfo.AfterSaleInfo.ReasonRemark,
                    ReturnReason = afterSaleResponse.data.ProcessInfo.AfterSaleInfo.Reason,
                    IsForce = true, //开普勒可能处于已受理甚至是其它更后面的状态
                    Timestamp = DateTime.UtcNow.ToString()
                };
                request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.AddRefundOrderSigned(request);
                if (response.Code != (int)Code.CodeEnum.Success)
                {
                    return JobResponse.Bad(null, $"自动退款失败，失败原因：{response.Message}，猫酷订单ID：{doudianOrder.McOrderID}，猫酷订单明细ID：{ddSkuOrder.McOrderDetailID}");
                }
                //赋值 退单ID、退单明细ID、标志位，并保存（因为是循环调用，所以每调用一次都得保存，不然就可能会造成重复调用）
                afterSkuOrderInfo.McReturnOrderID = response.Data.ReturnOrderID;
                afterSkuOrderInfo.McReturnOrderDetailID = response.Data.ReturnOrderDetailID;
                afterSkuOrderInfo.IsApplyRefund = true;
                douDianAfterOrderRep.ComplementReturnOrderInfo(ddAfterOrder);
                #endregion

                //创建开普勒的售后申请单
                if (!isCallJDCPTAO)
                {
                    CreateJDCPTAfterOrder(task.MsgID, mcOrder, orderDetail, afterSkuOrderInfo.McReturnOrderID, afterSkuOrderInfo.McReturnOrderDetailID, backQuantity);
                }
            }

            return JobResponse.Ok(null, "买家发起售后申请处理成功");
        }

        /// <summary>
        /// 创建开普勒的售后申请单
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="returnOrderID"></param>
        /// <param name="returnOrderDetailID"></param>
        /// <param name="backQuantity"></param>
        /// <returns></returns>
        private bool CreateJDCPTAfterOrder(string msgID, Order order, OrderDetail orderDetail, long returnOrderID, long returnOrderDetailID, int backQuantity)
        {
            if (order.ProductSource3TP != ProductSource3TP.JDCPT)
            {
                return false;
            }
            //下单两小时内不会去真实创建开普勒订单，所以此处无需调用创建售后接口
            if (order.CreateTime > DateTime.Now.AddHours(-2))
            {
                Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_RefundCreated]—{msgID}—在下单两小时内，无需调用开普勒创建售后单接口");
                return false;
            }
            if (returnOrderID <= 0)
            {
                Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_RefundCreated]—{msgID}—猫酷退单ID为0");
                return false;
            }

            OrderSkuMapping skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDCPT);
            if (skuMapping == null)
            {
                Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_RefundCreated]—{msgID}—未找到对应OrderSkuMapping，orderID：{order.ID}，OrderDetailID：{orderDetail.ID}");
                return false;
            }
            if (skuMapping.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Send)
            {
                Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_RefundCreated]—{msgID}—对应OrderSkuMapping上的第三方订单状态处于{skuMapping.ThirdPartyOrderStatus}，无法创建售后单，skuMapping.ID：{skuMapping.ID}");
                return false;
            }

            var createApplyRes = thirdPartyAfsOrderTaskService.JDCPTCreateAfsApply(orderDetail, skuMapping, backQuantity, returnOrderID.ToString());

            #region 生成多条Refund3TPMapping数据，数量为backQuantity
            if (createApplyRes.code == "0" && createApplyRes.result.success)
            {
                //先查一次，防止重复添加
                List<Refund3TPMapping> r3tpListByReturnOrder = refund3TPMappingRep.GetByReturnOrderID(returnOrderID);
                if (r3tpListByReturnOrder.Count == 0)
                {
                    List<Refund3TPMapping> refund3TPMappingList = new List<Refund3TPMapping>();
                    for (int i = 0; i < backQuantity; i++)
                    {
                        refund3TPMappingList.Add(new Refund3TPMapping()
                        {
                            ThirdPartyOrderNo = skuMapping.ThirdPartyOrderNo,
                            ThirdPartySkuID = skuMapping.ThirdPartySkuID,
                            OrderID = order.ID,
                            OrderDetailID = orderDetail.ID,
                            ReturnOrderID = returnOrderID,
                            ReturnOrderDetailID = returnOrderDetailID,
                            ApplyID = createApplyRes.result.data.afsApplyId.ToString(),
                            ServiceID = "",//由售后单申请成功MQ回写
                            productSource3TP = ProductSource3TP.JDCPT,
                            ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.None
                        });
                    }
                    refund3TPMappingRep.InsertBatch(refund3TPMappingList);

                    //添加对应的商家售后退货地址补全任务
                    jdcptReturnAddressTaskRep.Add(order.ID, returnOrderID);
                }
            }
            else
            {
                Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_RefundCreated]—{msgID}—创建开普勒售后单失败，将退单的第三方退款状态标记为失败：{createApplyRes.result?.errMsg}");
                //标记第三方退款失败
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.ReturnOrderRep.UpdateTPStatus(returnOrderID, ThirdPartyReturnOrderStatus.ReturnFail);
                }
            }
            //因为是自动化创建，此处失败了没法通过程序自动处理，只能后期人工处理
            #endregion

            return true;
        }


        /// <summary>
        /// 添加抖店售后单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="doudianOrder"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private JobResponse<DouDianAfterOrder> AddDouDianAfterOrder(long mallID, DouDianOrder doudianOrder, AfterSaleDetailData data)
        {
            DouDianAfterOrder afterOrder = new DouDianAfterOrder()
            {
                DDOrderID = doudianOrder.ID,
                MallID = mallID,
                ShopID = long.Parse(data.ProcessInfo.AfterSaleInfo.StoreId),
                AfterSaleID = DouDianUtil.GetLongNull(data.ProcessInfo.AfterSaleInfo.AfterSaleId),
                AfterSaleStatus = (int)DouDianUtil.GetLongNull(data.ProcessInfo.AfterSaleInfo.AfterSaleStatus),
                RefundType = (int)DouDianUtil.GetLongNull(data.ProcessInfo.AfterSaleInfo.RefundType),
                RefundStatus = (int)DouDianUtil.GetLongNull(data.ProcessInfo.AfterSaleInfo.RefundStatus),
                RefundTotalAmount = DouDianUtil.GetLongNull(data.ProcessInfo.AfterSaleInfo.RefundTotalAmount),
                RefundPostAmount = DouDianUtil.GetLongNull(data.ProcessInfo.AfterSaleInfo.RefundPostAmount),
                AfterSaleApplyCount = (int)DouDianUtil.GetLongNull(data.ProcessInfo.AfterSaleInfo.AfterSaleApplyCount),
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                AfterOrderJson = Newtonsoft.Json.JsonConvert.SerializeObject(data)
            };

            afterOrder.OrderInfo = new Entity.DouDian.OrderInfo()
            {
                ShopOrderID = DouDianUtil.GetLongNull(data.OrderInfo.ShopOrderId),
                SkuOrderInfoList = new List<SkuOrderInfo>(data.OrderInfo.SkuOrderInfos.Count)
            };

            foreach (SkuOrderInfosItem skuOrderInfo in data.OrderInfo.SkuOrderInfos)
            {
                afterOrder.OrderInfo.SkuOrderInfoList.Add(new SkuOrderInfo()
                {
                    SkuOrderID = DouDianUtil.GetLongNull(skuOrderInfo.SkuOrderId),
                    ItemQuantity = (int)DouDianUtil.GetLongNull(skuOrderInfo.ItemQuantity),
                    OrderStatus = (int)DouDianUtil.GetLongNull(skuOrderInfo.OrderStatus),
                    ProductID = DouDianUtil.GetLongNull(skuOrderInfo.ProductId),
                    PayAmount = DouDianUtil.GetLongNull(skuOrderInfo.PayAmount),
                    PostAmount = DouDianUtil.GetLongNull(skuOrderInfo.PostAmount)
                });
            }

            Tuple<bool, string> addTup = douDianAfterOrderRep.Add(afterOrder);
            if (!addTup.Item1)
            {
                return JobResponse<DouDianAfterOrder>.Bad(null, addTup.Item2);
            }
            return JobResponse<DouDianAfterOrder>.Ok(afterOrder, "成功");
        }
    }
}
