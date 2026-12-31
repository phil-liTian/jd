using Mc.HF.ContractModels;
using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ThirdPartyOrder.Service;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.JDCPT;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Response;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder
{
    /// <summary>
    /// 退款成功后后续第三方流程异步处理Service
    /// </summary>
    public class ThirdPartyAfsOrderTaskService
    {

        #region Init

        /// <summary>
        /// 第三方异步交互退单任务表 仓储
        /// </summary>
        private ThirdPartyAfsOrderTaskRepository thirdPartyAfsOrderTaskRep => RepositoryContainer.Resolve<ThirdPartyAfsOrderTaskRepository>();
        #endregion

        #region Init
        /// <summary>
        /// 订单扩展表仓储
        /// </summary>
        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();


        /// <summary>
        /// 第三方订单关联关系
        /// </summary>
        private OrderSkuMappingRepository OrderSkuMappingRep
        {
            get
            {
                return RepositoryContainer.Resolve<OrderSkuMappingRepository>();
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
        /// 售后回寄地址
        /// </summary>
        private ReturnAddressRepository ReturnAddressRep { get { return RepositoryContainer.Resolve<ReturnAddressRepository>(); } }

        private JDCPTCancelOrderRequestRepository JDCPTCancelOrderRequestRep
        {
            get
            {
                return RepositoryContainer.Resolve<JDCPTCancelOrderRequestRepository>();
            }
        }
        #endregion

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int MAX_LIMIT = 3;

        /// <summary>
        /// 处理第三方退单
        /// </summary>
        public async System.Threading.Tasks.Task<JobResponse<string>> DisposeThirdPartyAfsOrder()
        {
            ThirdPartyAfsOrderTask task = thirdPartyAfsOrderTaskRep.GetOneWait(MAX_LIMIT);
            if (task == null)
            {
                return JobResponse.Ok(null, "未获取到需处理任务");
            }

            Order order = null;
            ReturnOrder returnOrder = null;
            OrderDetail returnOrderDetail = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                returnOrder = work.ReturnOrderRep.GetById(task.ReturnOrderID);
                order = work.OrderRep.GetByID(returnOrder != null ? returnOrder.OrderID : 0);
                returnOrderDetail = work.OrderDetailRep.Get(returnOrder.ReturnOrderDetailID);
            }
            if (order == null || returnOrder == null)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Fail, "未获取到对应的订单或者退单");
            }
            if (returnOrderDetail == null)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Fail, "未获取到对应的退单明细");
            }

            if (task.ProductSource3TP == Enum.ProductSource3TP.JDVOP)
            {
                return await DisposeJDVOPAfsOrder(task, returnOrder, returnOrderDetail);
            }
            var service = ThirdOrderCreateFactory.GetInstance.GetAsfService(task.ProductSource3TP);
            if (service != null)
            {
                return await service.CreateRefund(task, returnOrder, returnOrderDetail);
            }
            //逻辑调整后，售后逻辑放到了抖店的消息通知中来处理
            //if (task.ProductSource3TP == Enum.ProductSource3TP.JDCPT)
            //{
            //    return await DisposeJDCPTAfsOrder(task, order, returnOrder, returnOrderDetail);
            //}

            return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, "未找到对应任务处理逻辑，直接完成任务");
        }


        #region 处理VOP退单
        /// <summary>
        /// 处理VOP退单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="returnOrder"></param>
        /// <param name="returnOrderDetail"></param>
        private async Task<JobResponse<string>> DisposeJDVOPAfsOrder(ThirdPartyAfsOrderTask task, ReturnOrder returnOrder, OrderDetail returnOrderDetail)
        {
            OrderExpand orderExpand = orderExpandRep.GetByOrderID(task.OrderID);
            if (orderExpand == null)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Fail, "未获取到订单扩展表信息");
            }
            if (!orderExpand.OpenBudgetControl)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, "该订单未做过预算占用，无需退还预算");
            }

            //获取要退还的占用预算总金额
            decimal sumAmount = GetSettlementSumAmount(returnOrder, returnOrderDetail);

            //退还占用预算
            var preResponse = await CallSettlementPre(returnOrder.MallID, returnOrder.RefundNo, returnOrder.UpdatorID, returnOrder.Updator, sumAmount);
            if (preResponse.Code != (int)Code.CodeEnum.Success)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Fail, preResponse.Msg);
            }

            //确认退还占用预算
            await CallSettlementEnsure(returnOrder.MallID, returnOrder.RefundNo);

            return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, "处理完成");
        }

        /// <summary>
        /// 获取占用退还的总金额
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="returnOrderDetail"></param>
        /// <returns></returns>
        private static decimal GetSettlementSumAmount(ReturnOrder returnOrder, OrderDetail returnOrderDetail)
        {
            List<OrderDetail> returnOrderDetailList = new List<OrderDetail>() { returnOrderDetail };

            decimal sumAmount = 0;
            foreach (OrderDetail od in returnOrderDetailList)
            {
                sumAmount += od.CostPrice.Value * od.BackQuantity;
            }
            //看本次是否有退运费，如果有退，则需要将运费也加上
            decimal sumBackPrice = returnOrderDetailList.Sum(x => (decimal)x.BackPrice);
            if (sumBackPrice < returnOrder.ReturnAmount)
            {
                sumAmount += (returnOrder.ReturnAmount - sumBackPrice);
            }

            return sumAmount;
        }

        /// <summary>
        /// 调用清结算中心资金预占用退还接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refID"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <param name="sumAmount"></param>
        /// <returns></returns>
        private async Task<ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse>> CallSettlementPre(long mallID, string refID, long uid, string userName, decimal sumAmount)
        {
            MallSettlementPreRequest preRequest = new MallSettlementPreRequest()
            {
                MallID = mallID,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = SettlementConfig.CashBusinessID_VOP,
                Ispno = JDVOPConfig.AppKey,
                RefID = refID,
                PreType = PreType.Use_Back,
                Amount = sumAmount * 100,
                OptionTime = DateTime.Now,
                CreatorID = uid,
                Creator = userName
            };
            ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse> preResponse = await MallSettlementPreService.GetInstance.Execute(preRequest, mallID, refID);
            return preResponse;
        }

        /// <summary>
        /// 调用清结算中心资金预占用结果确认接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task CallSettlementEnsure(long mallID, string refID)
        {
            MallSettlementEnsureRequest ensureRequest = new MallSettlementEnsureRequest()
            {
                MallID = mallID,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = SettlementConfig.CashBusinessID_VOP,
                PreType = PreType.Use_Back,
                RefID = refID,
                TransactionStatus = TransactionStatus.Ensure
            };
            await MallSettlementEnsureService.GetInstance.Execute(ensureRequest, mallID, refID);
        }
        #endregion


        #region 处理京东开普勒售后单
        /// <summary>
        /// 处理京东开普勒售后单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
        /// <param name="returnOrderDetail"></param>
        /// <returns></returns>
        private async Task<JobResponse<string>> DisposeJDCPTAfsOrder(ThirdPartyAfsOrderTask task, Order order, ReturnOrder returnOrder, OrderDetail returnOrderDetail)
        {
            return JobResponse.Ok(null, "此逻辑不处理（抖店另行处理）");

            //目前仅抖店过来的订单需要特殊处理
            if (order.DataSource != DataSource.DouDian)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, "非抖店订单无需处理");
            }

            OrderDetail orderDetail;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetail = work.OrderDetailRep.Get(returnOrderDetail.SourceOrderDetailID);
            }
            OrderSkuMapping skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDCPT);
            if (skuMapping != null)
            {
                //做一次订单取消（不管结果成不成功）
                var jdcptOrderCancelResponse = CallJDCPTOrderCancel(order, orderDetail, returnOrder.ID);




                #region 发起开普勒售后申请
                var createApplyRes = JDCPTCreateAfsApply(orderDetail, skuMapping, orderDetail.BackQuantity, returnOrder.ID.ToString());
                if (createApplyRes.code == "0" && createApplyRes.result.success)
                {
                    #region 生成多条Refund3TPMapping数据，数量为backQuantity

                    List<Refund3TPMapping> refund3TPMappingList = new List<Refund3TPMapping>();
                    for (int i = 0; i < orderDetail.BackQuantity; i++)
                    {
                        refund3TPMappingList.Add(new Refund3TPMapping()
                        {
                            ThirdPartyOrderNo = skuMapping.ThirdPartyOrderNo,
                            ThirdPartySkuID = skuMapping.ThirdPartySkuID,
                            OrderID = order.ID,
                            OrderDetailID = orderDetail.ID,
                            ReturnOrderID = returnOrder.ID,
                            ReturnOrderDetailID = returnOrderDetail.ID,
                            ApplyID = createApplyRes.result.data.afsApplyId.ToString(),
                            ServiceID = "",//由售后单申请成功MQ回写
                            productSource3TP = ProductSource3TP.JDCPT,
                            ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.None
                        });
                    }
                    refund3TPMappingRep.InsertBatch(refund3TPMappingList);

                    #endregion
                }
                else
                {
                    return TaskFinish(task.ID, Enum.Task.TaskStatus.Fail, $"售后申请失败，code：{createApplyRes.code}，msg：{createApplyRes.result?.errMsg}");
                }
                #endregion
            }

            return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, "处理完成（未找到 OrderSkuMapping ）");
        }

        /// <summary>
        /// 开普勒订单 申请售后
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <param name="channelAfsApplyId"></param>
        /// <returns></returns>
        public JDCPT_Response<JDCPTResponseBase<CPT_CreateAfsApplyResponse>> JDCPTCreateAfsApply(OrderDetail orderDetail, OrderSkuMapping skuMapping, int backQuantity, string channelAfsApplyId)
        {
            long skuId = Convert.ToInt64(orderDetail.ProductSpecCode);
            long cptOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);

            //获取订单售后原因
            Tuple<int, string> applyRasonTup = JDCPTGetApplyReason(orderDetail, skuMapping, ProductSource3TP.JDCPT);

            AfsApplyParam param = new AfsApplyParam()
            {
                applyReasonName = applyRasonTup.Item2,
                applyReasonId = applyRasonTup.Item1,
                pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                channelAfsApplyId = channelAfsApplyId,
                afsType = 10,
                questionPic = "",
                orderId = cptOrderId,
                skuQuantity = new CPT_SkuQuantity()
                {
                    skuId = Convert.ToInt64(orderDetail.ProductSpecCode),
                    skuName = orderDetail.ProductName + orderDetail.PropertyValueNames,
                    quantity = backQuantity,
                    afsDetailType = 10
                }
            };

            return CreateAfsApplyService.GetInstance.InvokeSync(CreateAfsApplyService.GetInstance.GetRequest(param, ThirdApiType.JDCPT), orderDetail.MallID, cptOrderId.ToString(), ThirdApiType.JDCPT);
        }

        /// <summary>
        /// 京东开普勒 获取售后原因
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public Tuple<int, string> JDCPTGetApplyReason(OrderDetail orderDetail, OrderSkuMapping skuMapping, ProductSource3TP productSource3TP)
        {
            long skuId = Convert.ToInt64(orderDetail.ProductSpecCode);
            long cptOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);

            #region 获取售后原因

            CPT_GetApplyReasonRequest getApplyReasonRequest = new CPT_GetApplyReasonRequest()
            {
                applyReasonParam = new ApplyReasonParam()
                {
                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                    skuId = skuId,
                    orderId = cptOrderId,
                    afsType = 10,//目前我们仅支持退货，不支持换货
                },
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(JDCPTUtil.GetByProductSource3tp(productSource3TP))
            };

            var getApplyReasonResponse = GetApplyReasonService.GetInstance.InvokeSync(getApplyReasonRequest, orderDetail.MallID, cptOrderId.ToString(), JDCPTUtil.GetByProductSource3tp(productSource3TP));

            #endregion

            if (getApplyReasonResponse.code == "0" && getApplyReasonResponse.result.success)
            {
                foreach (var item in getApplyReasonResponse.result.data)
                {
                    if (!item.needUploadPic)
                    {
                        return new Tuple<int, string>(item.applyReasonId, item.applyReasonName);
                    }
                }

            }
            return new Tuple<int, string>(0, "获取售后原因失败：" + getApplyReasonResponse.result.errMsg);
        }
        #endregion


        /// <summary>
        /// 取消开普勒订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public JobResponse<string> CallJDCPTOrderCancel(Order order, OrderDetail orderDetail, long returnOrderID)
        {
            if (order.ProductSource3TP != ProductSource3TP.JDCPT)
            {
                return JobResponse.Ok(null, "非开普勒订单，无需处理");
            }

            OrderSkuMapping skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDCPT);
            if (skuMapping == null)
            {
                return JobResponse.Bad(null, "未获取到猫酷订单与第三方订单对应关系");
            }
            if (skuMapping.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Send)
            {
                return JobResponse.Bad(null, "第三方订单处于已发货状态，无法取消");
            }

            var request = CancelOrderService.GetInstance.GetRequest(long.Parse(skuMapping.ThirdPartyOrderNo), 4, ThirdApiType.JDCPT);
            var cancelOrderResponse = CancelOrderService.GetInstance.InvokeSync(request, order.MallID, skuMapping.ThirdPartyOrderNo, ThirdApiType.JDCPT);
            if (cancelOrderResponse.code == "0" && cancelOrderResponse.result.success)
            {
                #region 插入一条用户主动申请取消的记录
                JDCPTCancelOrderRequest jdcptcoRequest = new JDCPTCancelOrderRequest()
                {
                    CPTOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo),
                    ChannelOrderId = order.ID,
                    McReturnOrderId = returnOrderID,
                    requestType = 3,//用户主动申请取消（用于未发货前）
                };
                JDCPTCancelOrderRequestRep.Insert(jdcptcoRequest);
                #endregion

                return JobResponse.Ok(null, "取消开普勒订单成功");
            }

            return JobResponse.Bad(null, $"取消开普勒订单失败，code：{cancelOrderResponse.code}，msg：{cancelOrderResponse.result?.errMsg}");
        }


        /// <summary>
        /// 获取开普勒售后回寄地址
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="afsServiceId"></param>
        public void CreateJDCPTReturnAddress(ReturnOrder returnOrder, string afsServiceId)
        {
            var returnAddress = ReturnAddressRep.Get(x => x.ReturnOrderID == returnOrder.ID);

            if (returnAddress != null)
            {
                return;//近在第一个售后服务单时加入回寄地址
            }
            try
            {
                #region 获取售后服务单回寄地址, 并新建ReturnAddress

                CPT_GetLogisticsAddressRequest request = new CPT_GetLogisticsAddressRequest()
                {
                    ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                    logisticsAddressParam = new LogisticsAddressParam()
                    {
                        afsServiceId = Convert.ToInt64(afsServiceId),
                        pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"]
                    }
                };

                var response = GetLogisticsAddressService.GetInstance.InvokeSync(request, returnOrder.MallID, afsServiceId, ThirdApiType.JDCPT);

                if (response.code == "0" && response.result.success)
                {
                    #region 新建ReturnAddress

                    returnAddress = new ReturnAddress()
                    {
                        MallID = returnOrder.MallID,
                        ShopID = returnOrder.ShopID,
                        OrderID = returnOrder.OrderID,
                        ReturnOrderID = returnOrder.ID,
                        Contact = response.result.data.contactsName,
                        Mobile = response.result.data.contactsMobile,
                        Phone = "",
                        ProvinceID = 0,
                        Province = "",
                        CityID = 0,
                        City = "",
                        DistrictID = 0,
                        District = "",
                        TownID = 0,
                        Town = "",
                        Address = response.result.data.address
                    };

                    ReturnAddressRep.Insert(returnAddress);

                    #endregion
                }

                #endregion
            }
            catch (Exception)
            {
                return;
            }
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="taskStatus"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private JobResponse<string> TaskFinish(string taskID, Enum.Task.TaskStatus taskStatus, string msg)
        {
            thirdPartyAfsOrderTaskRep.Finish(taskID, taskStatus, msg);
            if (taskStatus == Enum.Task.TaskStatus.Success)
            {
                return JobResponse.Ok(null, msg);
            }
            else
            {
                return JobResponse.Bad(null, msg);
            }
        }

    }
}
