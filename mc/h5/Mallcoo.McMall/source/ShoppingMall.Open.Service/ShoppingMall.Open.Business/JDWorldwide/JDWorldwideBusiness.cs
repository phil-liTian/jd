using Mc.HF.Staging;
using Mc.HF.Staging.Client.Extensions;
using Mc.HF.Staging.Client.Factories;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Open.Business.Utils;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.OpenService.Repository.JDWorldwide;
using ShoppingMall.ThirdParty.Service.Impl.JCQ.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.JDWorldwide
{
    /// <summary>
    /// 京东全球购 业务
    /// </summary>
    public class JDWorldwideBusiness
    {
        #region GetInstance
        private static Lazy<JDWorldwideBusiness> lazy = new Lazy<JDWorldwideBusiness>(() => { return new JDWorldwideBusiness(); });
        private JDWorldwideBusiness() { }
        public static JDWorldwideBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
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

        private JDWorldwideJCQ_SkuChangeTaskRepository JCQ_SkuChangeTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDWorldwideJCQ_SkuChangeTaskRepository>();
            }
        }

        private AutoRefundTaskRepository AutoRefundTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<AutoRefundTaskRepository>();
            }
        }

        private JDWorldwideStockVerifyTaskRepository JDWorldwideStockVerifyTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDWorldwideStockVerifyTaskRepository>();
            }
        }

        private JDWorldwideCancelOrderRequestRepository JDWorldwideCancelOrderRequestRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<JDWorldwideCancelOrderRequestRepository>();
            }
        }

        /// <summary>
        /// 自动退支付任务（已有退款单的情况下， 自动退支付） 仓储
        /// </summary>
        private AutoRefundPayTaskRepository AutoRefundPayTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<AutoRefundPayTaskRepository>();
        #endregion



        #region 商品基础信息、价格信息变更MQ

        /// <summary>
        /// 云交易商品信息变更
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Sku_Change()
        {
            ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>() { };

            var messageResult = await CTSkuChangeService.GetInstance.GetMessages();
            string traceId = LogUtil.GetInstance.GetTraceId();

            if (messageResult.error != null)
            {
                //接口调用异常
                response.Code = (int)CodeEnum.Error;
                response.Message = messageResult.error.message;
                LogUtil.GetInstance.LogError($"云交易商品信息变更[JDWorldwide_Sku_Change]——异常：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;
            }
            if (messageResult.result == null || messageResult.result.messages == null)
            {
                LogUtil.GetInstance.LogInfo($"云交易商品信息变更[JDWorldwide_Sku_Change]——接口未查询数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;//未获取到数据
            }
            LogUtil.GetInstance.LogInfo($"云交易商品信息变更[JDWorldwide_Sku_Change]——接口查询数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
            var jdskuIdList = messageResult.result.messages.Select(x => x.MessageBody.skuId.ToString()).ToList();
            List<ProductSpec> productSpecList = new List<ProductSpec>();
            using (UnitOfWork work = new UnitOfWork())
            {
                productSpecList = work.ProductSpec.GetList(x => jdskuIdList.Contains(x.Code) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductSource3TP == ProductSource3TP.JDWorldwide).ToList();
            }
            if (productSpecList.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"云交易商品信息变更[JDWorldwide_Sku_Change]——不支持修改未同步过的sku", traceId);
                //不存在的商品需要ACK掉消息
                await CTSkuChangeService.GetInstance.AckMessage(messageResult.result.ackIndex);
                return response;//不支持修改未同步过的sku
            }

            List<JDWorldwideJCQ_SkuChangeTask> taskList = new List<JDWorldwideJCQ_SkuChangeTask>();
            foreach (var message in messageResult.result.messages)
            {
                long skuId = message.MessageBody.skuId;

                var productSpec = productSpecList.FirstOrDefault(x => x.Code == skuId.ToString());
                if (productSpec == null)
                {
                    LogUtil.GetInstance.LogInfo($"云交易商品信息变更[JDWorldwide_Sku_Change]——不支持修改未同步过的sku：{skuId}", traceId);
                    continue;//不支持修改未同步过的sku
                }

                if (message.MessageBody.type == 2)
                {
                    //其中，变更以下商品上的信息会发出此消息 商品基本信息、规格参数、商详信息、图片信息、上下架状态。
                    //本次只需要同步上下架状态信息，其它信息不作同步
                    //创建一个JCQ_ProductChangeTask， 由任务来进行更新
                    taskList.Add(new JDWorldwideJCQ_SkuChangeTask()
                    {
                        Type = 1,
                        skuId = message.MessageBody.skuId,
                    });
                }
                else
                {
                    //JCQ侧目前只有 type = 2 修改场景，其他暂无。
                    LogUtil.GetInstance.LogInfo($"云交易商品信息变更[JDWorldwide_Sku_Change]——类型不支持：{skuId}", traceId);
                }
            }

            if (taskList.Count > 0)
            {
                JCQ_SkuChangeTaskRep.InsertBatch(taskList);
                LogUtil.GetInstance.LogInfo($"云交易商品信息变更[JDWorldwide_Sku_Change]——插入任务表(JCQ_SkuChangeTask)数据：{JsonConvert.SerializeObject(taskList)}", traceId);
            }
            //需要ACK掉消息
            await CTSkuChangeService.GetInstance.AckMessage(messageResult.result.ackIndex);
            return response;
        }

        /// <summary>
        /// 云交易商品价格变更
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Sku_Price_Change()
        {
            ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>() { };

            var messageResult = await CTSkuPriceChangeService.GetInstance.GetMessages();
            string traceId = LogUtil.GetInstance.GetTraceId();
            if (messageResult.error != null)
            {
                //接口调用异常
                response.Code = (int)CodeEnum.Error;
                response.Message = messageResult.error.message;
                LogUtil.GetInstance.LogError($"云交易商品价格变更[JDWorldwide_Sku_Price_Change]——异常：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;
            }
            if (messageResult.result == null || messageResult.result.messages == null)
            {
                LogUtil.GetInstance.LogInfo($"云交易商品价格变更[JDWorldwide_Sku_Price_Change]——未获取数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;//未获取到数据
            }
            LogUtil.GetInstance.LogInfo($"云交易商品价格变更[JDWorldwide_Sku_Price_Change]——获取数据：{JsonConvert.SerializeObject(messageResult)}", traceId);

            #region 猫酷规格数据获取和校验

            var jdskuIdList = messageResult.result.messages.Select(x => x.MessageBody.skuId.ToString()).ToList();
            List<ProductSpec> productSpecList = new List<ProductSpec>();
            using (UnitOfWork work = new UnitOfWork())
            {
                productSpecList = work.ProductSpec.GetList(x => jdskuIdList.Contains(x.Code) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductSource3TP == ProductSource3TP.JDWorldwide).ToList();
            }
            if (productSpecList.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"云交易商品价格变更[JDWorldwide_Sku_Price_Change]——不支持修改未同步过的sku：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;//不支持修改未同步过的sku
            }

            #endregion

            List<JDWorldwideJCQ_SkuChangeTask> taskList = new List<JDWorldwideJCQ_SkuChangeTask>();
            foreach (var message in messageResult.result.messages)
            {
                long skuId = message.MessageBody.skuId;

                var productSpec = productSpecList.FirstOrDefault(x => x.Code == skuId.ToString());
                if (productSpec == null)
                {
                    LogUtil.GetInstance.LogInfo($"云交易商品价格变更[JDWorldwide_Sku_Price_Change]——不支持修改未同步过的sku：{skuId}", traceId);
                    //需要ACK掉消息
                    await CTSkuPriceChangeService.GetInstance.AckMessage(messageResult.result.ackIndex);
                    continue;//不支持修改未同步过的sku
                }

                if (message.MessageBody.type == 2)
                {
                    taskList.Add(new JDWorldwideJCQ_SkuChangeTask()
                    {
                        Type = 2,
                        skuId = message.MessageBody.skuId,
                    });
                }
                else
                {
                    //JCQ侧目前只有 type = 2 修改场景，其他暂无。
                    LogUtil.GetInstance.LogInfo($"云交易商品价格变更[JDWorldwide_Sku_Price_Change]——不支持类型：{skuId}", traceId);
                }
            }

            if (taskList.Count > 0)
            {
                JCQ_SkuChangeTaskRep.InsertBatch(taskList);
                LogUtil.GetInstance.LogInfo($"云交易商品价格变更[JDWorldwide_Sku_Price_Change]——插入任务表(JCQ_SkuChangeTask)数据：{JsonConvert.SerializeObject(taskList)}", traceId);
            }
            //需要ACK掉消息
            await CTSkuPriceChangeService.GetInstance.AckMessage(messageResult.result.ackIndex);
            return response;

        }

        #endregion

        #region 正向订单MQ

        /// <summary>
        /// 云交易订单创建成功
        /// 主要处理拆单逻辑：A拆成B和C
        /// 因为原始订单A在提单时已经返回了订单号，所以不用关心A的创建成功MQ
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Order_Create()
        {
            ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>() { };

            var messageResult = await OrderCreateService.GetInstance.GetMessages("");

            string traceId = LogUtil.GetInstance.GetTraceId();

            #region JCQ消息获取校验

            if (messageResult.error != null)
            {
                //接口调用异常
                response.Code = (int)CodeEnum.Error;
                response.Message = messageResult.error.message;
                LogUtil.GetInstance.LogError($"云交易订单创建成功[JDWorldwide_Order_Create]——异常：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;
            }
            if (messageResult.result == null || messageResult.result.messages == null || messageResult.result.messages.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"云交易订单创建成功[JDWorldwide_Order_Create]——未获取到数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;//未获取到数据
            }

            #endregion

            LogUtil.GetInstance.LogInfo($"云交易订单创建成功[JDWorldwide_Order_Create]——获取到数据：{JsonConvert.SerializeObject(messageResult)}", traceId);

            var message = messageResult.result.messages.FirstOrDefault();

            try
            {
                //仅处理拆单B、C的创建成功MQ，A不用处理
                if (message.MessageBody.dParentOrderId <= 0)
                {
                    LogUtil.GetInstance.LogInfo($"云交易订单创建成功[JDWorldwide_Order_Create]——跳过：{JsonConvert.SerializeObject(messageResult)}", traceId);
                    return response;//表示是订单A，直接跳过
                }

                string newOrderId = message.MessageBody.orderId.ToString();//拆单后的订单号B、C
                string dParentOrderId = message.MessageBody.dParentOrderId.ToString();//拆单前的订单号A
                List<long> skuIds = message.MessageBody.skuList.Select(x => x.skuId).ToList();//订单B、C所关联的商品sku集合

                var isExist = OrderSkuMappingRep.Exists(x => x.ThirdPartyOrderNo == dParentOrderId && x.ProductSource3TP == ProductSource3TP.JDWorldwide);
                if (isExist == false)
                {
                    LogUtil.GetInstance.LogInfo($"云交易订单创建成功[JDWorldwide_Order_Create]——未找到订单ThirdPartyOrderNo：{dParentOrderId}", traceId);
                    return response;//如果未找到订单，说明该MQ不是当前环境下的订单，比如正式环境下获取了测试环境的MQ
                }

                OrderSkuMappingRep.UpdateMany(x => x.ThirdPartyOrderNo == dParentOrderId && x.ProductSource3TP == ProductSource3TP.JDWorldwide && skuIds.Contains(x.ThirdPartySkuID),
                    u => u.Set(x => x.ThirdPartyOrderNo, newOrderId));

                //需要ACK掉消息
                await OrderCreateService.GetInstance.AckMessage(messageResult.result.ackIndex);
            }
            catch (Exception ex)
            {
                response.Code = (int)CodeEnum.Error;
                response.Message = ex.Message.ToString();
                LogUtil.GetInstance.LogError($"云交易订单创建成功[JDWorldwide_Order_Create]——程序报错：{ex.Message}", traceId);
                return response;
            }

            return response;
        }

        //注：京东全球购是在支付成功后才去创建订单，所以不会有订单支付成功这种消息，也不需要处理
        ///// <summary>
        ///// 云交易订单支付成功
        ///// 特别关注拆单逻辑：
        ///// A订单创建成功MQ(不用关心，可以忽略)-----A订单支付成功MQ-----B\C订单创建成功MQ-----B\C订单出库MQ】
        ///// </summary>
        ///// <returns></returns>
        //public async Task<ResponseModel<CodeEnum>> CT_Order_Pay()
        //{
        //    ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>() { };

        //    var messageResult = await OrderPayService.GetInstance.GetMessages("");

        //    string traceId = LogUtil.GetInstance.GetTraceId();

        //    #region JCQ消息获取校验

        //    if (messageResult.error != null)
        //    {
        //        //接口调用异常
        //        response.Code = (int)CodeEnum.Error;
        //        response.Message = messageResult.error.message;
        //        LogUtil.GetInstance.LogError($"云交易订单支付成功[CT_Order_Pay]——异常：{JsonConvert.SerializeObject(messageResult)}", traceId);

        //        return response;
        //    }
        //    if (messageResult.result == null || messageResult.result.messages == null || messageResult.result.messages.Count == 0)
        //    {
        //        LogUtil.GetInstance.LogInfo($"云交易订单支付成功[CT_Order_Pay]——未获取到数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
        //        return response;//未获取到数据
        //    }

        //    #endregion
        //    LogUtil.GetInstance.LogInfo($"云交易订单支付成功[CT_Order_Pay]——获取到数据：{JsonConvert.SerializeObject(messageResult)}", traceId);

        //    var message = messageResult.result.messages.FirstOrDefault();

        //    string cptOrderId = message.MessageBody.orderId.ToString();
        //    long orderId = Convert.ToInt64(message.MessageBody.channelOrderId);

        //    var isExist = OrderSkuMappingRep.Exists(x => x.ThirdPartyOrderNo == cptOrderId && x.ProductSource3TP == ProductSource3TP.JDWorldwide);
        //    if (isExist == false)
        //    {
        //        LogUtil.GetInstance.LogInfo($"云交易订单支付成功[CT_Order_Pay]——未找到订单ThirdPartyOrderNo：{cptOrderId}", traceId);
        //        return response;//如果未找到订单，说明该MQ不是当前环境下的订单，比如正式环境下获取了测试环境的MQ
        //    }

        //    OrderSkuMappingRep.UpdateMany(x => x.ThirdPartyOrderNo == cptOrderId && x.ProductSource3TP == ProductSource3TP.JDWorldwide,
        //                u => u.Set(x => x.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Payed));

        //    //需要剔除掉当前更新的数据，否则会存在同步延时的bug
        //    var orderSkuMappingList = OrderSkuMappingRep.GetList(x => x.OrderID == orderId && x.ThirdPartyOrderNo != cptOrderId);
        //    if (orderSkuMappingList.Count == 0 || orderSkuMappingList.All(x => x.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Payed || x.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Send))
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            Order order = work.OrderRep.Get(orderId);
        //            if (order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.UnPayed)
        //            {
        //                order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Payed;
        //                order.UpdateTime = DateTime.Now;
        //                order.Updator = "系统";
        //                order.UpdatorID = 0;
        //                work.OrderRep.Update(order);
        //                work.Save();
        //                LogUtil.GetInstance.LogInfo($"云交易订单支付成功[CT_Order_Pay]——更新订单Order：{JsonConvert.SerializeObject(order)}", traceId);
        //            }
        //        }
        //    }


        //    //需要ACK掉消息
        //    //JCQService.GetInstance.AckMessage(JCQTopics.ct_order_pay, "SUCCESS", messageResult.result.ackIndex);
        //    await OrderPayService.GetInstance.AckMessage(messageResult.result.ackIndex);
        //    return response;
        //}

        /// <summary>
        /// 云交易订单取消成功
        /// 1. 支付失败时取消，交由后台重试
        /// 2. 用户拒收(部分拒收)，自动退款
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Order_Cancel()
        {
            ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>() { };

            var messageResult = await OrderCancelService.GetInstance.GetMessages("");
            string traceId = LogUtil.GetInstance.GetTraceId();
            if (messageResult.error != null)
            {
                //接口调用异常
                response.Code = (int)CodeEnum.Error;
                response.Message = messageResult.error.message;
                LogUtil.GetInstance.LogError($"云交易订单取消成功[JDWorldwide_Order_Cancel]——异常：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;
            }
            if (messageResult.result == null || messageResult.result.messages == null || messageResult.result.messages.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——未获取到数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;//未获取到数据
            }
            var message = messageResult.result.messages.FirstOrDefault();

            #region 数据获取和校验

            if (message.MessageBody == null)
            {
                LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——未获取到数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;//未获取到数据
            }
            var orderId = Convert.ToInt64(message.MessageBody.channelOrderId);
            var orderSkuMappingList = OrderSkuMappingRep.GetList(x => x.ThirdPartyOrderNo == message.MessageBody.orderId.ToString() && x.ProductSource3TP == ProductSource3TP.JDWorldwide);
            if (orderSkuMappingList.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——未找到订单OrderId：{orderId}", traceId);
                return response;//如果未找到订单，说明该MQ不是当前环境下的订单，比如正式环境下获取了测试环境的MQ
            }

            var orderDetailIdList = orderSkuMappingList.Select(x => x.OrderDetailID);
            var orderDetailList = new List<OrderDetail>();
            var order = new Order();
            ReturnOrder returnOrder;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(orderId);
                orderDetailList = work.OrderDetailRep.GetList(x => orderDetailIdList.Contains(x.ID)).ToList();
                returnOrder = work.OrderReturnRep.GetByOrderId(order.MallID, order.UID, orderId);
            }

            if (orderDetailList.Count <= 0)
            {
                return response;
            }

            #endregion

            if (message.MessageBody.cancelStatus == 4)
            {
                #region 插入一条申请拒收的记录

                JDWorldwideCancelOrderRequest request = new JDWorldwideCancelOrderRequest()
                {
                    CPTOrderId = message.MessageBody.orderId,
                    ChannelOrderId = orderId,
                    requestType = 4,//申请拒收
                };
                JDWorldwideCancelOrderRequestRep.Insert(request);
                #endregion
                LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——申请拒收Order：{message.MessageBody.orderId}", traceId);
            }
            else if (message.MessageBody.cancelStatus == 1)
            {
                //优先主库读取，防止MQ同步频率太高，且主从延迟而无法获取到准确数据
                var cancelOrderRequest = JDWorldwideCancelOrderRequestRep.Get(x => x.CPTOrderId == message.MessageBody.orderId && x.ChannelOrderId == orderId, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Descending, readPreference: ReadPreference.Primary);

                if (cancelOrderRequest == null)
                {
                    #region 支付失败时的订单取消成功MQ

                    //此时肯定只有A订单的MQ，不会有B/C订单，因为只有A支付成功后，才会拆单成为B/C
                    //1. 将所有的orderSkuMapping删除
                    //2. 将order.ThirdPartyOrderStatus=PayFailed
                    OrderSkuMappingRep.DeleteMany(x => x.OrderID == orderId && x.ThirdPartyOrderNo == message.MessageBody.orderId.ToString() && x.ProductSource3TP == ProductSource3TP.JDWorldwide);

                    using (UnitOfWork work = new UnitOfWork())
                    {
                        order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.PayFailed;
                        work.OrderRep.Update(order);
                        work.Save();
                    }

                    #endregion
                    LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——支付失败时的订单取消成功OrderId：{orderId}", traceId);

                }
                else if (cancelOrderRequest.requestType == 4)
                {
                    #region 申请拒收后的取消成功通知

                    UserSuccessRefused(order, orderDetailList);

                    #endregion
                    LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——申请拒收后的取消成功Order:{JsonConvert.SerializeObject(order)}", traceId);

                }
                else
                {
                    LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——C端用户申请取消订单的成功", traceId);

                    //C端用户申请取消订单的成功MQ，暂时不做处理
                    UserSuccessCancel(order, orderDetailList, returnOrder);
                }
            }
            else
            {
                LogUtil.GetInstance.LogInfo($"云交易订单取消成功[JDWorldwide_Order_Cancel]——其它情况，此次不做处理", traceId);

                //其它情况，此次不做处理
            }

            //需要ACK掉消息
            await OrderCancelService.GetInstance.AckMessage(messageResult.result.ackIndex);
            return response;
        }

        /// <summary>
        /// 用户申请拒收成功
        /// 可能只拒收了B，而收了C,也可能全部拒收了，需要帮用户自动退款所拒收部分的OrderDetail
        /// 拒收不退运费，M_PostFee= B_PostFee+C_PostFee
        /// 如果B/C都被拒收了，那么绝壁不退运费，需要修改自动退款中退运费逻辑。
        /// 如果B拒收，C收了，因为此时还未发货，或者已妥投，order.ExpressNumber肯定不为空了，所以运费也不会退的
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="returnOrder"></param>
        private void UserSuccessRefused(Order order, List<OrderDetail> orderDetailList)
        {
            List<AutoRefundTask> tasks = new List<AutoRefundTask>();
            foreach (var orderDetail in orderDetailList)
            {
                AutoRefundTask autoRefundTask = new AutoRefundTask()
                {
                    MallID = orderDetail.MallID,
                    ShopID = orderDetail.ShopID,
                    UID = orderDetail.UID,
                    UName = orderDetail.UserName,
                    OrderID = orderDetail.OrderID,
                    OrderDetailID = orderDetail.ID,
                    BackQuantity = orderDetail.Quantity - orderDetail.BackQuantity,
                    ReturnNote = "",
                    ReturnReason = "京东全球购商品被用户拒收，系统自动退款",
                    IsForce = true,//强制退款，不校验当前订单状态
                    NoReturnPostFee = true,//绝壁不退运费
                };
                tasks.Add(autoRefundTask);
            }

            AutoRefundTaskRep.InsertBatch(tasks);

            #region  接入Hangfire SDK. Send推送任务

            var requests = tasks.Select(x => new StagingRequestString()
            {
                Data = x.ID,
                MallID = order.MallID,
                RouteUrl = "/ReturnOrder/AutoRefundTask",
                //Suffix = "autoRefundTask",//如果有不同的RouteUrl， 建议使用不同的Suffix
            });
            var result = StagingServiceFactory.Instance.SendBatchWithParallel(requests);
            result = result.RetryOnFailed(2);
            //result.GetFailedResults().Select(x => x.Exception);//高并发下，需要考虑推送失败的情况
            #endregion

            using (UnitOfWork work = new UnitOfWork())
            {
                order.OrderStatus = OrderStatus.Payed;//重置该订单状态为已支付，用于自动退款//如果不重置，会出现C端订单虽然退款了，但是仍然可以确认收货
                order.LogisticsStatus = LogisticsStatus.Refused;
                //order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Refused; //该状态由退款回调中更新为Refunded
                order.UpdateTime = DateTime.Now;
                work.Save();
            }
        }


        /// <summary>
        /// 用户取消订单成功
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="returnOrder"></param>
        private void UserSuccessCancel(Order order, List<OrderDetail> orderDetailList, ReturnOrder returnOrder)
        {
            List<AutoRefundPayTask> tasks = new List<AutoRefundPayTask>();
            foreach (var orderDetail in orderDetailList)
            {
                AutoRefundPayTask autoRefundTask = new AutoRefundPayTask()
                {
                    MallID = orderDetail.MallID,
                    ShopID = orderDetail.ShopID,
                    UID = orderDetail.UID,
                    UName = orderDetail.UserName,
                    OrderID = orderDetail.OrderID,
                    OrderDetailID = orderDetail.ID,
                    ReturnOrderID = returnOrder.ID,
                    NoReturnPostFee = true,//不退运费
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                tasks.Add(autoRefundTask);
            }

            AutoRefundPayTaskRep.InsertBatch(tasks);

            #region  接入Hangfire SDK. Send推送任务

            var requests = tasks.Select(x => new StagingRequestString()
            {
                Data = x.ID,
                MallID = order.MallID,
                RouteUrl = "/ReturnOrder/AutoRefundPayTask",
                Suffix = "AutoRefundPayTask",//如果有不同的RouteUrl， 建议使用不同的Suffix
            });
            var result = StagingServiceFactory.Instance.SendBatchWithParallel(requests);
            result = result.RetryOnFailed(2);
            //result.GetFailedResults().Select(x => x.Exception);//高并发下，需要考虑推送失败的情况
            #endregion

            using (UnitOfWork work = new UnitOfWork())
            {
                order.OrderStatus = OrderStatus.Payed;//重置该订单状态为已支付，用于自动退款//如果不重置，会出现C端订单虽然退款了，但是仍然可以确认收货
                //order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Refused; //该状态由退款回调中更新为Refunded
                order.UpdateTime = DateTime.Now;
                work.Save();
            }
        }

        /// <summary>
        /// 云交易订单出库
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Order_StockOut()
        {
            ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>() { };

            var messageResult = await OrderStockOutService.GetInstance.GetMessages();
            string traceId = LogUtil.GetInstance.GetTraceId();
            if (messageResult.error != null)
            {
                //接口调用异常
                response.Code = (int)CodeEnum.Error;
                response.Message = messageResult.error.message;
                LogUtil.GetInstance.LogError($"云交易订单出库[JDWorldwide_Order_StockOut]——异常：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;
            }
            if (messageResult.result == null || messageResult.result.messages == null || messageResult.result.messages.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"云交易订单出库[JDWorldwide_Order_StockOut]——未获取到数据：{JsonConvert.SerializeObject(messageResult)}", traceId);
                return response;//未获取到数据
            }
            var message = messageResult.result.messages.FirstOrDefault();

            LogUtil.GetInstance.LogInfo($"云交易订单出库[JDWorldwide_Order_StockOut]——JCQ消息为：{JsonConvert.SerializeObject(messageResult)}", traceId);

            #region 基础数据获取和校验

            string cptOrderId = message.MessageBody.orderId.ToString();
            long orderId = Convert.ToInt64(message.MessageBody.channelOrderId);

            var isExist = OrderSkuMappingRep.Exists(x => x.ThirdPartyOrderNo == cptOrderId && x.ProductSource3TP == ProductSource3TP.JDWorldwide);
            if (isExist == false)
            {
                LogUtil.GetInstance.LogInfo($"云交易订单出库[JDWorldwide_Order_StockOut]——未找到订单orderId：{orderId}", traceId);
                //需要ACK掉消息
                await OrderStockOutService.GetInstance.AckMessage(messageResult.result.ackIndex);
                return response;//如果未找到订单，说明该MQ不是当前环境下的订单，比如正式环境下获取了测试环境的MQ
            }
            LogUtil.GetInstance.LogInfo($"云交易订单出库[JDWorldwide_Order_StockOut]——OrderId：{orderId}", traceId);

            #endregion

            #region 更新出库对应的orderSkuMapping状态为send

            List<long> skuIds = new List<long>();
            message.MessageBody.packages.ForEach(x =>
            {
                skuIds.AddRange(x.skuList.Select(s => s.skuId));
            });

            //如果订单A拆成了B/C, 那么B/C的出库是分开的，所以需要通过ThirdPartyOrderNo区分处理B/C的出库状态
            //B包含sku a,b,c，可能{a,b} 一起出库，推送一个出库MQ； 然后c独自出库，再推送一个出库MQ。 所以需要通过ThirdPartySkuID区分处理
            OrderSkuMappingRep.UpdateMany(x => x.OrderID == orderId
                                         && x.ThirdPartyOrderNo == cptOrderId
                                         && skuIds.Contains(x.ThirdPartySkuID)
                                         && x.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Send,
                   u => u.Set(x => x.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Send));

            #endregion

            #region 更新对应猫酷订单状态 及物流信息
            using (UnitOfWork work = new UnitOfWork())
            {
                Order order = work.OrderRep.Get(orderId);
                if (order == null)
                {
                    LogUtil.GetInstance.LogInfo($"云交易订单出库[JDWorldwide_Order_StockOut]——未获取到Order数据orderId：{orderId}", traceId);
                    return response;
                }

                //1. 当前订单 只要有一个商品发货 订单状态即使变成发货状态 2022-01-06
                if (order.OrderStatus != OrderStatus.Send && order.OrderStatus != OrderStatus.Accomplished)
                {
                    order.OrderStatus = OrderStatus.Send;
                    order.LogisticsStatus = LogisticsStatus.Sent;
                    order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Send;
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                }

                //2. 更新物流信息
                var firstPackage = message.MessageBody.packages.FirstOrDefault();
                order.ExpressComCode = firstPackage != null ? firstPackage.logisticsCode : "jdcpt";
                order.ExpressComName = "京东自营";
                order.ExpressNumber = firstPackage != null ? firstPackage.waybillCode : "京东自营";

                work.OrderRep.Update(order);
                work.Save();
            }

            #endregion

            //需要ACK掉消息
            await OrderStockOutService.GetInstance.AckMessage(messageResult.result.ackIndex);
            return response;
        }
        #endregion

        #region 开普勒商品库存校验
        public ResponseModel JDWorldwideSkuScan()
        {
            ResponseModel response = new ResponseModel() { };
            string traceId = LogUtil.GetInstance.GetTraceId();
            using (UnitOfWork work = new UnitOfWork())
            {
                var specList = work.ProductSpec.GetList(x => x.ProductSource3TP == ProductSource3TP.JDWorldwide && x.IsSale && x.Status == Mallcoo.Lib.Enum.Status.Normal);

                if (specList.Count() <= 0) { return response; }
                LogUtil.GetInstance.LogInfo($"京东全球购商品库存校验[JDWorldwideSkuScan]——获取到数据specList：{specList}", traceId);

                //清空任务表
                JDWorldwideStockVerifyTaskRep.DeleteMany(x => true);

                #region 循环插入任务表

                int totalCount = specList.Count();
                int perCount = 1000;//每次插入1000条数据
                int batchCount = ((int)totalCount - 1) / perCount + 1;
                for (int i = 0; i < batchCount; i++)
                {
                    var targetList = specList.OrderBy(x => x.ID).Skip(i * perCount).Take(perCount).ToList();

                    List<JDWorldwideStockVerifyTask> tasks = new List<JDWorldwideStockVerifyTask>();
                    foreach (var spec in targetList)
                    {
                        JDWorldwideStockVerifyTask task = new JDWorldwideStockVerifyTask() { SpecID = spec.ID, SpecCode = spec.Code, };
                        tasks.Add(task);
                    }
                    JDWorldwideStockVerifyTaskRep.InsertBatch(tasks);

                    #region  接入Hangfire SDK. Send推送任务

                    var requests = tasks.Select(x => new StagingRequestString()
                    {
                        Data = x.ID,
                        MallID = 0,
                        RouteUrl = "JDWorldwide/StockVerify",
                        Suffix = "JDWorldwideStockVerify",//如果有不同的RouteUrl， 建议使用不同的Suffix
                    }).ToList();
                    LogUtil.GetInstance.LogInfo($"京东全球购商品库存校验[JDWorldwideSkuScan]——推入hangfire数据：{JsonConvert.SerializeObject(tasks)}", traceId);
                    var result = StagingServiceFactory.Instance.SendBatchWithParallel(requests);
                    result = result.RetryOnFailed(2);
                    //result.GetFailedResults().Select(x => x.Exception);//高并发下，需要考虑推送失败的情况
                    #endregion
                }

                #endregion

            }

            return response;
        }

        #endregion

    }
}
