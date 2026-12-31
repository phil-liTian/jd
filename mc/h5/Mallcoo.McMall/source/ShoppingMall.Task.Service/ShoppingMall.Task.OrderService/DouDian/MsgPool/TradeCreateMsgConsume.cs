using Dop.Api.OrderBatchDecrypt.Data;
using Dop.Api.OrderBatchDecrypt.Param;
using Dop.Api.OrderOrderDetail.Data;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.Task.OrderService.Model.Orders;
using ShoppingMall.Task.OrderService.Orders;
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
    /// 订单创建
    /// </summary>
    internal class TradeCreateMsgConsume : IMsgConsume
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
            return DouDianMsgTagType.doudian_trade_TradeCreate;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianTradeTradeCreateModel dttcModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianTradeTradeCreateModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(dttcModel.shop_id);

            #region 获取其对应的订单详情
            BaseDouYinResponse<OrderOrderDetailData> orderDetailResponse = await DouDianHttpService.GetInstance.OrderDetail(mallID, dttcModel.p_id);
            if (!orderDetailResponse.IsSuccess)
            {
                return JobResponse.Bad(null, "查询订单详情异常：" + orderDetailResponse.msg);
            }
            if (orderDetailResponse.data == null || orderDetailResponse.data.ShopOrderDetail == null)
            {
                return JobResponse.Bad(null, "查询订单接口返回的 data 或 ShopOrderDetail 为null");
            }
            var order = orderDetailResponse.data.ShopOrderDetail;
            #endregion

            #region 订单相关数据解密
            JobResponse<OrderBatchDecryptData> decryptResponse = await DouDianService.GetInstance.OrderBatchDecrypt(mallID, task, order);
            //注：当订单处于待支付状态时，会禁止调用解密接口，所以此处会失败，后续会在 订单支付 消息中去补全收件人解密信息
            //if (decryptResponse.Code != (int)Code.CodeEnum.Success)
            //{
            //    return JobResponse.Bad(null, decryptResponse.Message);
            //}
            #endregion

            //保存抖店订单信息（重复执行校验）
            JobResponse<DouDianOrder> addDDOrderResponse = AddDouDianOrder(mallID, order);
            if (addDDOrderResponse.Code != (int)Code.CodeEnum.Success)
            {
                //查看是否已经存在抖店订单信息
                DouDianOrder ddOrder = douDianOrderRep.GetByOrderID(order.OrderId);
                if (ddOrder == null || ddOrder.McOrderID > 0)
                {
                    return JobResponse.Bad(null, addDDOrderResponse.Message);
                }
                addDDOrderResponse.Data = ddOrder;
            }

            #region 创建订单入参
            JobResponse<DouDianOrderInfoModel> orderInfoResponse = GetOrderInfoModel(task, order, decryptResponse.Data?.DecryptInfos);
            if (orderInfoResponse.Code != (int)Code.CodeEnum.Success)
            {
                return JobResponse.Bad(null, orderInfoResponse.Message);
            }
            #endregion

            //创建订单
            JobResponse<Tuple<OrderTrade, Order, List<OrderDetail>>> createTupResponse = OrderCreateService.GetInstance.CreateOrder(mallID, orderInfoResponse.Data);
            if (createTupResponse.Code != (int)Code.CodeEnum.Success)
            {
                return JobResponse.Bad(null, createTupResponse.Message);
            }
            var createTup = createTupResponse.Data;

            #region 记录猫酷订单信息
            foreach (var skuOrder in addDDOrderResponse.Data.SkuOrderList)
            {
                OrderDetail orderDetail = createTup.Item3.First(x => x.ProductSpecCode == skuOrder.Code);
                skuOrder.McOrderDetailID = orderDetail.ID;
            }
            douDianOrderRep.ComplementMcOrder(addDDOrderResponse.Data, createTup.Item2.ID, createTup.Item1.ID);
            #endregion

            return JobResponse.Ok(null, "创建订单成功");
        }

        /// <summary>
        /// 添加抖店订单
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="order">抖店订单</param>
        /// <returns></returns>
        private JobResponse<DouDianOrder> AddDouDianOrder(long mallID, ShopOrderDetail order)
        {
            DouDianOrder doudianOrder = new DouDianOrder()
            {
                MallID = mallID,
                ShopID = DouDianUtil.GetLongNull(order.ShopId),
                ShopName = order.ShopName,
                OpenID = order.OpenId,
                DoudianOpenID = order.DoudianOpenId,
                OrderID = order.OrderId,
                McOrderTradeID = 0,
                McOrderID = 0,
                OrderStatus = (int)DouDianUtil.GetLongNull(order.OrderStatus),
                MainStatus = (int)DouDianUtil.GetLongNull(order.MainStatus),
                OrderJson = Newtonsoft.Json.JsonConvert.SerializeObject(order),
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            if (order.CreateTime.HasValue)
            {
                doudianOrder.OrderCreateTime = TimeHelper.ConvertSecondToTime(order.CreateTime.Value);
                //订单过期时间是多少秒之后过期
                if (order.OrderExpireTime.HasValue)
                {
                    doudianOrder.OrderExpireTime = doudianOrder.OrderCreateTime.AddSeconds(order.OrderExpireTime.Value);
                }
            }
            if (order.PayTime.HasValue)
            {
                doudianOrder.PayTime = TimeHelper.ConvertSecondToTime(order.PayTime.Value);
            }

            if (order.FinishTime.HasValue)
            {
                doudianOrder.FinishTime = TimeHelper.ConvertSecondToTime(order.FinishTime.Value);
            }

            doudianOrder.SkuOrderList = new List<DouDianSkuOrder>(order.SkuOrderList.Count);
            foreach (SkuOrderListItem skuOrder in order.SkuOrderList)
            {
                doudianOrder.SkuOrderList.Add(new DouDianSkuOrder()
                {
                    OrderID = skuOrder.OrderId,
                    ProductId = DouDianUtil.GetLongNull(skuOrder.ProductId),
                    SkuId = DouDianUtil.GetLongNull(skuOrder.SkuId),
                    OutProductId = skuOrder.OutProductId,
                    OutSkuId = skuOrder.OutSkuId,
                    Code = skuOrder.Code,
                    ItemNum = (int)DouDianUtil.GetLongNull(skuOrder.ItemNum)
                });
            }

            Tuple<bool, string> addDDOrderTup = douDianOrderRep.Add(doudianOrder);
            if (!addDDOrderTup.Item1)
            {
                return JobResponse<DouDianOrder>.Bad(null, addDDOrderTup.Item2);
            }
            return JobResponse<DouDianOrder>.Ok(doudianOrder, "成功");
        }

        /// <summary>
        /// 获取订单创建信息Model
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="order"></param>
        /// <param name="decryptInfoList"></param>
        /// <returns></returns>
        private JobResponse<DouDianOrderInfoModel> GetOrderInfoModel(DouDianMsgPoolTask task, ShopOrderDetail order, List<DecryptInfosItem> decryptInfoList)
        {
            DouDianOrderInfoModel orderInfoModel = new DouDianOrderInfoModel();

            #region 金额相关
            if (order.PayAmount.HasValue)
            {
                orderInfoModel.TotalAmount = (decimal)order.PayAmount.Value / 100;
            }
            if (order.TotalPromotionAmount.HasValue)
            {
                orderInfoModel.TotalPromotionPrice = (decimal)order.TotalPromotionAmount.Value / 100;
            }
            if (order.PostAmount.HasValue)
            {
                orderInfoModel.PostFee = (decimal)order.PostAmount.Value / 100;
            }
            //抖音支付
            orderInfoModel.PayType = 66;
            #endregion

            #region 订单过期时间
            //先给自定义时间
            orderInfoModel.PayExpireMintues = 120;
            if (order.OrderExpireTime.HasValue)
            {
                DateTime expireTime = TimeHelper.ConvertSecondToTime(order.CreateTime.Value + order.OrderExpireTime.Value);
                if (expireTime > task.CreateTime)
                {
                    orderInfoModel.PayExpireMintues = (int)Math.Ceiling((expireTime - task.CreateTime).TotalMinutes);
                }
            }
            #endregion

            #region 订单收货人相关信息
            orderInfoModel.AddressModel = new OrderAddressModel();
            //收货省市区
            if (order.PostAddr != null)
            {
                orderInfoModel.AddressModel.Province = order.PostAddr.Province.Name;
                orderInfoModel.AddressModel.ProvinceID = Convert.ToInt32(order.PostAddr.Province.Id);
                orderInfoModel.AddressModel.City = order.PostAddr.City.Name;
                orderInfoModel.AddressModel.CityID = Convert.ToInt32(order.PostAddr.City.Id);
                orderInfoModel.AddressModel.District = order.PostAddr.Town.Name;
                orderInfoModel.AddressModel.DistrictID = Convert.ToInt32(order.PostAddr.Town.Id);
                orderInfoModel.AddressModel.Town = order.PostAddr.Street.Name;
                //TownID设计的有问题，实际值超过其int类型的最大值，所以此处没法记录
                //orderInfoModel.AddressModel.TownID = Convert.ToInt32(order.PostAddr.Street.Id);
                DecryptInfosItem decryptItem = decryptInfoList?.FirstOrDefault(x => x.CipherText == order.PostAddr.EncryptDetail);
                if (decryptItem != null)
                {
                    orderInfoModel.AddressModel.ReceiveAddress = decryptItem.DecryptText;
                }
            }
            //收件人电话
            DecryptInfosItem postTelDecryptItem = decryptInfoList?.FirstOrDefault(x => x.CipherText == order.EncryptPostTel);
            if (postTelDecryptItem != null)
            {
                orderInfoModel.AddressModel.ReceiverPhone = postTelDecryptItem.DecryptText;
            }
            //收件人姓名
            DecryptInfosItem postReceiverDecryptItem = decryptInfoList?.FirstOrDefault(x => x.CipherText == order.EncryptPostReceiver);
            if (postReceiverDecryptItem != null)
            {
                orderInfoModel.AddressModel.Receiver = postReceiverDecryptItem.DecryptText;
            }
            #endregion

            #region 订单商品信息
            orderInfoModel.OrderProductModelList = new List<OrderProductModel>(order.SkuOrderList.Count);
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (SkuOrderListItem skuOrder in order.SkuOrderList)
                {
                    //获取订单对应sku
                    ProductSpec spec = work.ProductSpec.GetByCode(skuOrder.Code, Enum.ProductSource3TP.JDCPT);
                    if (spec == null)
                    {
                        return JobResponse<DouDianOrderInfoModel>.Bad(null, $"未找到对应商品规格，外部规格ID：{skuOrder.OutSkuId}");
                    }

                    //获取sku对应product
                    Product product = work.ProductRep.GetProductDetailByID(spec.ProductID);
                    if (product == null)
                    {
                        return JobResponse<DouDianOrderInfoModel>.Bad(null, $"未找到对应商品，外部规格ID：{skuOrder.OutSkuId}，猫酷SkuID：{spec.ID}，猫酷ProductID：{spec.ProductID}");
                    }

                    //获取sku对应价格
                    ProductSpecExpenses specExpenses = work.ProductSpecExpenses.GetBySpecIDAndMall(spec.MallID, spec.ID);
                    if (specExpenses == null)
                    {
                        return JobResponse<DouDianOrderInfoModel>.Bad(null, $"未找到对应规格价格，外部规格ID：{skuOrder.OutSkuId}，猫酷SkuID：{spec.ID}，猫酷ProductID：{spec.ProductID}");
                    }

                    //使用抖店的商品售价
                    specExpenses.SumPrice = specExpenses.Price = (decimal)skuOrder.GoodsPrice.Value / 100;

                    OrderProductModel opModel = new OrderProductModel()
                    {
                        Product = product,
                        ProductSpec = spec,
                        ProductSpecExpenses = specExpenses,
                        Quantity = (int)DouDianUtil.GetLongNull(skuOrder.ItemNum.Value)
                    };
                    //子订单优惠金额（商品层级）
                    if (skuOrder.PromotionAmount.HasValue)
                    {
                        opModel.PromotionPrice = (decimal)skuOrder.PromotionAmount.Value / 100;
                    }
                    orderInfoModel.OrderProductModelList.Add(opModel);
                }
            }
            #endregion

            return JobResponse<DouDianOrderInfoModel>.Ok(orderInfoModel, "");
        }
    }
}
