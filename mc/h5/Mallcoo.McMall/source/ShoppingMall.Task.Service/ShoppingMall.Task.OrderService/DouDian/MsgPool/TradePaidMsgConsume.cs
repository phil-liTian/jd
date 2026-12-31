using Dop.Api.OrderBatchDecrypt.Data;
using Dop.Api.OrderOrderDetail.Data;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.General;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian.MsgPool
{
    /// <summary>
    /// 订单支付/确认
    /// </summary>
    public class TradePaidMsgConsume : IMsgConsume
    {
        /// <summary>
        /// 抖音配置仓储
        /// </summary>
        private DouDianConfigRepository douDianConfigRep => RepositoryContainer.Resolve<DouDianConfigRepository>();

        /// <summary>
        /// 抖店订单仓储
        /// </summary>
        private DouDianOrderRepository douDianOrderRep => RepositoryContainer.Resolve<DouDianOrderRepository>();

        DouDianMsgTagType IMsgConsume.GetMsgTag()
        {
            return DouDianMsgTagType.doudian_trade_TradePaid;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianTradeTradePaidModel dttpModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianTradeTradePaidModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(dttpModel.shop_id);

            //获取其记录的抖店订单信息
            DouDianOrder doudianOrder = douDianOrderRep.GetByOrderID(dttpModel.p_id.ToString());
            if (doudianOrder == null)
            {
                return JobResponse.Bad(null, "未获取到对应的抖店订单信息");
            }
            //获取其对应的猫酷订单信息
            OrderTrade orderTrade = null;
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTrade = work.OrderTradeRep.GetByID(doudianOrder.McOrderTradeID);
                order = work.OrderRep.GetByID(doudianOrder.McOrderID);
            }
            if (orderTrade == null || order == null)
            {
                return JobResponse.Bad(null, "未获取到抖店订单对应的猫酷交易单或猫酷订单信息");
            }

            #region 做用户信息补全（如果解密用户信息时订单处于待支付状态，会禁止去解密，所以可能要在此处做补全）
            if (string.IsNullOrWhiteSpace(order.ReceiverPhone) || string.IsNullOrWhiteSpace(order.ReceiveAddress))
            {
                #region 订单相关数据解密
                ShopOrderDetail rawOrder = Newtonsoft.Json.JsonConvert.DeserializeObject<ShopOrderDetail>(doudianOrder.OrderJson);
                JobResponse<OrderBatchDecryptData> decryptResponse = await DouDianService.GetInstance.OrderBatchDecrypt(mallID, task, rawOrder);
                //当抖店订单退款过快时，去解密会报错，所以此处不做强制判断（解密失败也不应该影响正常退款）
                if (decryptResponse.Code == (int)Code.CodeEnum.Success && decryptResponse.Data != null && decryptResponse.Data.DecryptInfos != null)
                {
                    //收件人详细信息补全
                    UpdReceiveInfo(order, rawOrder, decryptResponse.Data.DecryptInfos);
                }
                #endregion


            }
            #endregion

            #region 京东开普勒 获取运费
            if (order.ProductSource3TP == Enum.ProductSource3TP.JDCPT && order.JDSendPostFee <= 0)
            {
                JobResponse<decimal> getPostFeeResponse = GetJDSendPostFee(order);
                if (getPostFeeResponse.Code != (int)Code.CodeEnum.Success)
                {
                    return JobResponse.Bad(null, getPostFeeResponse.Message);
                }

                //设置京东开普勒运费
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.UpdJdSendPostFee(order.ID, getPostFeeResponse.Data);
                }
            }
            #endregion

            #region 调用支付回调进行支付动作
            var payRequest = new ContractModel.ShoppingService.Order.PayCallBackRequest()
            {
                OrderNo = orderTrade.OrderTradeNo,
                Amount = (decimal)dttpModel.pay_amount / 100,
                PaymentTime = TimeHelper.ConvertSecondToTime(dttpModel.pay_time),
                TransactionId = orderTrade.OrderTradeNo,
                PayChannel = DouDianUtil.GetPayChannel(dttpModel.pay_type)
            };
            payRequest.Sign = SignAndValidateHelper.SignRequest(payRequest, "mallcoo_paycallback");
            var payResponse = ShoppingMall.Service.Client.APIClient.GetInstance.PayNotifyBySign(payRequest);
            if (payResponse.Code != (int)Code.CodeEnum.Success)
            {
                return JobResponse.Bad(null, payResponse.Message);
            }
            #endregion

            //同步变更抖音订单上的状态
            douDianOrderRep.UpdateOrderStatus(doudianOrder.ID, (int)dttpModel.order_status);

            return JobResponse.Ok(null, "订单支付成功");
        }

        /// <summary>
        /// 获取京东运费
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        private JobResponse<decimal> GetJDSendPostFee(Order order)
        {
            //根据ProductSpec.SkuGroupCode来分组调用运费计算接口

            List<OrderDetail> orderDetailList = null;
            List<ProductSpec> specList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetailList = work.OrderDetailRep.GetOrderByOrderId(order.ID);
                //只要下单
                orderDetailList = orderDetailList.Where(x => x.Quantity > x.BackQuantity).ToList();
                if (orderDetailList.Count == 0)
                {
                    return JobResponse<decimal>.Bad(0, "未获取到任何下单商品数据（可能已经全部退单）");
                }
                specList = work.ProductSpec.GetListByPropertyValueIds(orderDetailList.Select(x => x.PropertyValueIds));
            }

            var specLookup = specList.ToLookup(x => x.SkuGroupCode);

            decimal totlPostFee = 0;
            foreach (var item in specLookup)
            {
                #region 构建运费查询请求
                List<CPT_OrderSku> cpt_skuList = new List<CPT_OrderSku>();

                foreach (ProductSpec spec in item)
                {
                    OrderDetail orderDetail = orderDetailList.FirstOrDefault(x => x.ProductSpecCode == spec.Code);
                    int quantity = orderDetail.Quantity - orderDetail.BackQuantity;

                    CPT_OrderSku cpt = cpt_skuList.FirstOrDefault(x => x.skuId == spec.Code);
                    if (cpt != null)
                    {
                        cpt.quantity += quantity;
                    }
                    else
                    {
                        cpt_skuList.Add(new CPT_OrderSku()
                        {
                            skuPrice = orderDetail.CostPrice.HasValue ? Convert.ToDouble(orderDetail.CostPrice.Value) : 0,
                            skuId = orderDetail.ProductSpecCode,
                            skuName = "mallcoo",
                            quantity = quantity
                        });
                    }
                }

                ApiFreightFeeParam apiFreightFeeParam = new ApiFreightFeeParam()
                {
                    paymentType = 2,
                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                    orderFee = Convert.ToDouble(cpt_skuList.Sum(x => Convert.ToDecimal(x.skuPrice) * x.quantity)),
                    address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address() { fullAddress = UserInfoUtil.GetDetailAddress(order) },
                    skuList = cpt_skuList
                };

                var getFreightFeeResponse = GetFreightFeeService.GetInstance.InvokeSync(GetFreightFeeService.GetInstance.GetRequest(apiFreightFeeParam, ThirdApiType.JDCPT), order.MallID
                    , order.ID.ToString(), ThirdApiType.JDCPT);

                #endregion

                if (getFreightFeeResponse.code != "0" || getFreightFeeResponse.result.success == false)
                {
                    return JobResponse<decimal>.Bad(0, "运费获取失败");
                }

                totlPostFee += Convert.ToDecimal(getFreightFeeResponse.result.data.freightFee);
            }

            return JobResponse<decimal>.Ok(totlPostFee);

            //注：此处逻辑不对，应该要根据ProductSpec.SkuGroupCode来分组调用运费计算接口才对，经与产品确认，这里直接使用抖店的运费
            //return JobResponse<decimal>.Ok(order.PostFee);

            /*
            //目前只有一个商品，所以按照只有一条订单明细来处理
            List<OrderDetail> orderDetailList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetailList = work.OrderDetailRep.GetOrderByOrderId(order.ID);
            }

            decimal totlPostFee = 0;
            foreach (OrderDetail orderDetail in orderDetailList)
            {
                #region 构建运费查询请求
                List<CPT_OrderSku> cpt_skuList = new List<CPT_OrderSku>();

                cpt_skuList.Add(new CPT_OrderSku()
                {
                    skuPrice = orderDetail.CostPrice.HasValue ? Convert.ToDouble(orderDetail.CostPrice.Value) : 0,
                    skuId = orderDetail.ProductSpecCode,
                    skuName = "mallcoo",
                    quantity = orderDetail.Quantity
                });

                ApiFreightFeeParam apiFreightFeeParam = new ApiFreightFeeParam()
                {
                    paymentType = 2,
                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                    orderFee = Convert.ToDouble(cpt_skuList.Sum(x => Convert.ToDecimal(x.skuPrice) * x.quantity)),
                    address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address() { fullAddress = UserInfoUtil.GetDetailAddress(order) },
                    skuList = cpt_skuList
                };

                var getFreightFeeResponse = GetFreightFeeService.GetInstance.InvokeSync(GetFreightFeeService.GetInstance.GetRequest(apiFreightFeeParam, ThirdApiType.JDCPT), order.MallID
                    , order.ID.ToString(), ThirdApiType.JDCPT);

                #endregion

                if (getFreightFeeResponse.code != "0" || getFreightFeeResponse.result.success == false)
                {
                    return JobResponse<decimal>.Bad(0, "运费获取失败");
                }

                totlPostFee += Convert.ToDecimal(getFreightFeeResponse.result.data.freightFee);
            }


            return JobResponse<decimal>.Ok(totlPostFee);
            */
        }

        /// <summary>
        /// 收件人详细信息补全
        /// </summary>
        /// <param name="order"></param>
        /// <param name="rawOrder"></param>
        /// <param name="decryptInfos"></param>
        private void UpdReceiveInfo(Order order, ShopOrderDetail rawOrder, List<DecryptInfosItem> decryptInfos)
        {
            //收件人详细地址
            DecryptInfosItem decryptItem = decryptInfos.FirstOrDefault(x => x.CipherText == rawOrder.PostAddr.EncryptDetail);
            if (decryptItem != null)
            {
                order.ReceiveAddress = decryptItem.DecryptText;
            }
            //收件人电话
            DecryptInfosItem postTelDecryptItem = decryptInfos.FirstOrDefault(x => x.CipherText == rawOrder.EncryptPostTel);
            if (postTelDecryptItem != null)
            {
                order.ReceiverPhone = postTelDecryptItem.DecryptText;
            }
            //收件人姓名
            DecryptInfosItem postReceiverDecryptItem = decryptInfos.FirstOrDefault(x => x.CipherText == rawOrder.EncryptPostReceiver);
            if (postReceiverDecryptItem != null)
            {
                order.Receiver = postReceiverDecryptItem.DecryptText;
            }

            //订单收货人详细信息补全
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdReceiveInfo(order.ID, order.Receiver, order.ReceiverPhone, order.ReceiveAddress);
            }
        }
    }
}
