using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository;
using ShoppingMall.Inventory;
using Newtonsoft.Json;
using MongoDB.Driver;
using ShoppingMall.Task.OrderService.PackUp;
using ShoppingMall.General;
using Mc.HF.ContractModels;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN;
using ShoppingMall.ThirdParty.Service.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using System.Collections.Specialized;
using ShoppingMall.Task.OrderService.AlarmCenter;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.OrderService.XKCUN
{
    /// <summary>
    /// 享库存
    /// </summary>
    public class XKCUNService
    {
        #region GetInstance
        private static Lazy<XKCUNService> _instance = new Lazy<XKCUNService>(() => new XKCUNService());
        public static XKCUNService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private OrderSkuMappingRepository OrderSkuMappingRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        private ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();


        private XKCUNTaskRepository XKCUNTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<XKCUNTaskRepository>();


        private Refund3TPMappingRepository Refund3TPMappingRep => MongoDB.Repository.RepositoryContainer.Resolve<Refund3TPMappingRepository>();

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep => MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();

        private SuitShopRepository SuitShopRep => MongoDB.Repository.RepositoryContainer.Resolve<SuitShopRepository>();

        private ProductExpandRepository productExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductExpandRepository>();


        private OrderPromotionDetailRepository orderPromotionDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        private ThirdSecretKeyRepository thirdSecretKeyRep => RepositoryContainer.Resolve<ThirdSecretKeyRepository>();

        #region 下单

        /// <summary>
        /// 享受库存下单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        public async System.Threading.Tasks.Task DisposeXKCUNOrder(ThirdPartyOrderBuyTask task, Order order, List<OrderDetail> orderDetailList)
        {
            ThirdPartyOrderStatus thirdPartyOrderStatus = ThirdPartyOrderStatus.UnPayed;
            var orderMap = OrderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetailList.FirstOrDefault().ID);
            string order_no = orderMap?.ThirdPartyOrderNo ?? string.Empty;
            if (task.OrderBuyTaskStatus != Enum.OrderBuyTaskStatus.PayFailed)
            {
                XKCUNResponse<CreateOrderDto> res = await CreateOrder(order, orderDetailList);
                if (res.code != 1)
                {
                    //1、修改订单第三方状态
                    //2、修改任务状态
                    FinishOrder(order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, res.msg);
                    await AlarmService.GetInstance.ThirdOrderAlarm($"【享库存】订单创建失败：{order.OrderNo}-{res.msg}");
                    return;
                }
                order_no = res.data.order_no;
            }
            XKCUNResponse<OrderPayDto> payRes = await PayOrder(order_no, order.MallID, order.OrderNo);
            if (payRes.code != 1)
            {
                //1、修改订单第三方状态
                //2、修改任务状态
                thirdPartyOrderStatus = ThirdPartyOrderStatus.UnPayed;
                Loger.GetInstance.LogError($"【享受库存下单】支付失败—{payRes.msg}");
                //1、添加OrderSkuMapping 第三方订单关联表
                AddOrderSkuMapping(order, orderDetailList.FirstOrDefault(), order_no, thirdPartyOrderStatus, orderMap);
                FinishOrder(order, ThirdPartyOrderStatus.PayFailed, task, OrderBuyTaskStatus.PayFailed, payRes.msg);
                await AlarmService.GetInstance.ThirdOrderAlarm($"【享库存】订单支付失败：{order.OrderNo}-{payRes.msg}");
                return;
            }

            thirdPartyOrderStatus = ThirdPartyOrderStatus.UnPayed;
            //1、添加OrderSkuMapping 第三方订单关联表
            AddOrderSkuMapping(order, orderDetailList.FirstOrDefault(), order_no, thirdPartyOrderStatus, orderMap);

            FinishOrder(order, thirdPartyOrderStatus, task, OrderBuyTaskStatus.Completed, "第三方下成功");

        }

        /// <summary>
        /// 订单交易完成 
        /// </summary>
        /// <param name="order"></param>
        public void OrderComplete(Order order, string msg)
        {

            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateOrderStatus(order.ID, 0, "后台自动", ThirdPartyOrderStatus.Payed, OrderStatus.Accomplished, LogisticsStatus.Received);
            }
            var history = new OrderHistoryService();
            history.AddOneOrderHistory(order.ID, 0, "后台自动", msg, OrderOperateType.Order_Create_3tp);

            //订单自动交易完成
            PickUpOverDueDealWithService.GetInstance.OrderComplete(order);
        }

        private void FinishOrder(Order order, ThirdPartyOrderStatus thirdPartyOrderStatus, ThirdPartyOrderBuyTask task, OrderBuyTaskStatus orderBuyTaskStatus, string msg)
        {

            // 修改订单状态
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "后台自动", thirdPartyOrderStatus, "");
            }
            var history = new OrderHistoryService();
            history.AddOneOrderHistory(order.ID, 0, "后台自动", msg, OrderOperateType.Order_Create_3tp);
            //设置任务状态
            ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, orderBuyTaskStatus);
        }

        /// <summary>
        /// 记录第三方订单号
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="order_no"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        /// <param name="orderMap"></param>
        private void AddOrderSkuMapping(Order order, OrderDetail orderDetail, string order_no, ThirdPartyOrderStatus thirdPartyOrderStatus, OrderSkuMapping orderMap)
        {
            if (orderMap == null)
            {
                orderMap = new OrderSkuMapping
                {
                    OrderID = order.ID,
                    OrderDetailID = orderDetail.ID,
                    ThirdPartyOrderNo = order_no,
                    ThirdPartySkuID = Convert.ToInt64(orderDetail.ProductSpecCode),
                    ThirdPartyOrderStatus = thirdPartyOrderStatus,
                    ReceivableAmount = orderDetail.CostPrice.Value,
                    ProductSource3TP = ProductSource3TP.XKCUN,
                };
                OrderSkuMappingRep.Insert(orderMap);
                return;
            }
            OrderSkuMappingRep.UpdateOne(x => x.ID == orderMap.ID, x => x.Set(t => t.ThirdPartyOrderStatus, thirdPartyOrderStatus));
        }

        /// <summary>
        /// 享受库存订单支付
        /// </summary>
        /// <param name="order_no"></param>
        /// <returns></returns>
        private async Task<XKCUNResponse<OrderPayDto>> PayOrder(string order_no, long mallId, string mallOrderNo)
        {
            try
            {
                return await OrderPayService.GetInstance.Execute(new OrderPayRequest
                {
                    order_no = order_no
                }, mallId, mallOrderNo);
            }
            catch (Exception ex)
            {
                return new XKCUNResponse<OrderPayDto>()
                {
                    code = -1,
                    msg = $"【享库存】订单支付失败:{ex.Message}"
                };
            }
        }

        /// <summary>
        /// 享受库存下单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private async Task<XKCUNResponse<CreateOrderDto>> CreateOrder(Order order, List<OrderDetail> orderDetailList)
        {
            try
            {
                var request = new CreateOrderRequest();
                var orderDetail = orderDetailList.FirstOrDefault();//目前仅只有一个商品，不支持多个商品购买
                request.goods_id = orderDetail.ProductSpecCode;
                request.goods_num = orderDetail.Quantity - orderDetail.BackQuantity;
                request.phone = order.Mobile;
                request.third_order_id = order.OrderNo;
                request.user_name = order.UserName;
                return await CreateOrderService.GetInstance.Execute(request, order.MallID, order.OrderNo);
            }
            catch (Exception ex)
            {
                return new XKCUNResponse<CreateOrderDto>()
                {
                    code = -1,
                    msg = $"【享库存】创建订单失败:{ex.Message}"
                };
            }

        }

        #endregion

        #region 回调相关

        /// <summary>
        /// 获取指定任务数据
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private XKCUNTask GetOneTask(XKCUNTaskType type)
        {
            return XKCUNTaskRep.GetOneTask(type);
        }

        #region 商品变更

        /// <summary>
        /// 查找配置的秘钥
        /// </summary>
        public void SetSecretKey()
        {
            if (string.IsNullOrWhiteSpace(XKCUNRSA.pub_key) || string.IsNullOrWhiteSpace(XKCUNRSA.pri_key))
            {
                var info = thirdSecretKeyRep.GetKey(ThirdApiType.XKCUN);
                if (info == null)
                {
                    throw new Exception($"{ThirdApiType.XKCUN.GetDescription()}没有配置秘钥");
                }
                XKCUNRSA.pub_key = info.Pub_Key;
                XKCUNRSA.pri_key = info.Pri_Key;
            }
        }

        public Dictionary<string, Tuple<int, string>> GetSignSort(object request)
        {
            Dictionary<string, Tuple<int, string>> param = new Dictionary<string, Tuple<int, string>>();
            var getParasJson = CommonUtil.ToJson(request);
            var getParasDic = CommonUtil.JsonToDictionary(getParasJson);
            var keys = getParasDic.Keys.ToArray();
            Array.Sort(keys, string.CompareOrdinal);
            foreach (var item in keys)
            {
                if (item == "sign")
                {
                    continue;
                }
                object obj = GetObj(request, item);
                var type = obj.GetType();
                if (type.Name.StartsWith("List"))// 如果是集合 分成两种一种是有对象的List<object>,另一种是List<string>
                {
                    var _lk = getParasDic[item];
                    var count = ((System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object>>)_lk).Count;
                    if (count == 0)
                    {
                        if (_lk != obj)
                        {
                            var _k = obj as List<string>;
                            var sb = new StringBuilder();
                            foreach (var s in _k)
                            {
                                int index = _k.IndexOf(s);
                                if (s == "0")
                                {
                                    continue;
                                }
                                sb.Append($"&{index}={s}");
                                index++;
                            }

                            param.Add(item, new Tuple<int, string>(0, $"[{sb.ToString().Substring(1)}]"));
                        }
                        continue;
                    }
                    param.Add(item, new Tuple<int, string>(1, JsonConvert.SerializeObject(obj)));
                }
                else
                {
                    if (string.IsNullOrEmpty(obj.ToString()))
                    {
                        continue;
                    }
                    if (obj.ToString() == "0")
                    {
                        continue;
                    }
                    param.Add(item, new Tuple<int, string>(0, obj.ToString()));
                }
            }


            return param;
        }

        private object GetObj(object obj, string name)
        {
            Type t = obj.GetType();
            if (t.GetProperties().Length > 0)
            {
                for (int x = 0; x < t.GetProperties().Length; x++)
                {
                    if (t.GetProperties()[x].Name == name)
                    {
                        return t.GetProperties()[x].GetValue(obj, null);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// 签名验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public bool VerifySign(XKCUNBase request)
        {
            //参数排序
            var str = new StringBuilder();
            SetSecretKey();

            var parameters = GetSignSort(request);
            foreach (var kv in parameters)
            {
                if (kv.Value.Item1 == 1)
                {
                    var sv = GetSignStr(kv.Value.Item2);
                    str.AppendFormat(@"&{0}={1}", kv.Key, sv);
                    continue;
                }
                str.AppendFormat(@"&{0}={1}", kv.Key, kv.Value.Item2);

            }

            string md5_str = Web.Util.Common.MD5_32(str.ToString().Substring(1));
            var signStr = XKCUNRSA.RSADecrypt(request.sign);
            return md5_str == signStr;
        }

        public string GetSignStr(string getParasJson)
        {
            var str = new StringBuilder();
            var objList = JsonConvert.DeserializeObject<List<object>>(getParasJson);
            int index = 0;
            foreach (var obj in objList)
            {
                var s = GetObjStr(obj, index);
                str.Append($"&{s}");
                index++;
            }

            return $"[{str.ToString().Substring(1)}]";

        }

        public string GetObjStr(object obj, int index)
        {
            var str = new StringBuilder();
            var getParasJson = CommonUtil.ToJson(obj);
            var getParasDic = CommonUtil.JsonToDictionary(getParasJson);
            SortedDictionary<string, Tuple<int, string>> param = new SortedDictionary<string, Tuple<int, string>>();
            foreach (var item in getParasDic)
            {
                if (item.Key == "sign")
                {
                    continue;
                }
                if (item.Value == null)
                {
                    continue;
                }
                var type = item.Value.GetType();
                if (type.Name == "List")
                {
                    param.Add(item.Key, new Tuple<int, string>(1, JsonConvert.SerializeObject(item.Value)));
                }
                else
                {
                    param.Add(item.Key, new Tuple<int, string>(0, item.Value.ToString()));
                }
            }
            int _index = 0;
            foreach (var kv in param)
            {
                if (kv.Value.Item1 == 1)
                {
                    var sv = GetSignStr(kv.Value.Item2);
                    str.AppendFormat(@"&{0}=[{1}={2}]", index, kv.Key, sv);
                    continue;
                }
                str.AppendFormat(@"&{0}=[{1}={2}]", index, kv.Key, kv.Value.Item2);
                _index++;
            }

            return str.ToString().Substring(1);
        }


        /// <summary>
        /// 商品变更回调任务 1、上下架时间 2、是否分销 3、库存 4、供货价 
        /// 回调接口参数有一部分可以直接处理（如上下架等），但是还是有一部分再回调参数中不能体现（如供货价变更），需要再获取商品详情（故商品回调还需再次优化）
        /// </summary>
        public async Task<JobResponse> ProductChangeTask()
        {
            var resp = new JobResponse();
            var task = GetOneTask(XKCUNTaskType.Product);
            if (task == null) { return resp; }
            var data = task.ProductCallBack;
            bool isVerify = VerifySign(data);
            if (!isVerify)
            {
                Loger.GetInstance.LogError($"【ProductChangeTask】验签失败:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "验签失败");
                resp.Code = -1;
                resp.Message = "验签失败";
                return resp;
            }
            Product product = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.Code == task.ProductCallBack.goods_id && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.MallID == 0);
                if (product == null)
                {
                    resp.Message = $"{task.ProductCallBack.goods_id}-商品不存在";
                    UpdateTask(task.ID, false, $"【ProductChangeTask】未找到商品数据");
                    return resp;
                }
            }
            var res = await GetProductDetailService.GetInstance.Execute(new GetProductDetailRequest { goods_id = task.ProductCallBack.goods_id }, product.MallID, task.ProductCallBack.goods_id);
            var productDetail = res.data;

            using (UnitOfWork work = new UnitOfWork())
            {
                //code 为0 就表示下架（与第三确认过 2022-01-05）
                if (res.code == 0)
                {
                    product.OnSaleTime = DateTime.Now;
                    product.OnSaleStatus = OnSaleStatus.Offline;
                    product.UpdateTime = DateTime.Now;
                    product.Updator = "系统自动下架";
                    product.UpdatorID = 0;
                    work.ProductRep.Update(product);
                    work.Save();
                    UpdateTask(task.ID, true, $"【ProductChangeTask】-系统自动下架:{res.msg}");
                    resp.Message = $"【ProductChangeTask】{res.msg}";
                    return resp;
                }

                //更新商品
                Result result = UpdateProduct(work, product, productDetail.goods, productDetail.goods_sku.FirstOrDefault(), productDetail.distribution);
                if (result.Code != CodeEnum.Success)
                {
                    UpdateTask(task.ID, false, $"【ProductChangeTask】{result.Message}");
                    resp.Message = $"【ProductChangeTask】{result.Message}";
                    resp.Code = -1;
                }
                else
                {
                    UpdateTask(task.ID, true, "");
                }
            }
            return resp;
        }

        /// <summary>
        /// 更新商品相关信息
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="goods"></param>
        /// <param name="goods_sku"></param>
        /// <param name="distribution"></param>
        /// <returns></returns>
        private Result UpdateProduct(UnitOfWork work, Product product, GoodsDto goods, SkuDto goods_sku, DistributionDto distribution)
        {
            Result result = new Result();
            var productSpec = work.ProductSpec.Get(x => x.ProductID == product.ID && x.Code == goods.goods_id && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (productSpec == null)
            {
                return new Result()
                {
                    Code = CodeEnum.Error,
                    Message = "没有找到对应productSpec数据"
                };
            }
            #region 更新库存
            long storeCount = 0;
            if (productSpec.StoreCount != goods_sku.stock_num)
            {
                storeCount = goods_sku.stock_num - productSpec.StoreCount;
                //修改库存 todo  sku库存与product库存
                if (storeCount != 0)
                {
                    work.ProductRep.UpdateStore(product.ID, productSpec.ID, storeCount, productSpec.StoreCount);
                }

            }

            var productSpecExpenses = work.ProductSpecExpenses.Get(x => x.ProductID == product.ID && x.ProductSpecID == productSpec.ID && x.MallID == 0);
            if (productSpecExpenses == null)
            {
                return new Result()
                {
                    Code = CodeEnum.Error,
                    Message = "没有找到对应productSpecExpenses数据"
                };
            }
            #endregion

            #region 上下线处理
            bool isOffline = distribution.is_distribution_under == 2;
            OnSaleStatus? onSaleStatus = null;
            if (isOffline && product.OnSaleStatus != OnSaleStatus.Offline)
            {
                onSaleStatus = OnSaleStatus.Offline;
            }
            else if (!isOffline && product.OnSaleStatus != OnSaleStatus.OnSale)
            {
                onSaleStatus = OnSaleStatus.OnSale;
            }
            var putawayStartTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(goods.uppertime / 1000));
            var putawayEndTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(goods.under_time / 1000));
            //商品上下线 以及 商品开售时间
            if (putawayStartTime != product.PutawayStartTime || product.PutawayEndTime != putawayEndTime || onSaleStatus.HasValue)
            {
                if (onSaleStatus.HasValue) { product.OnSaleStatus = onSaleStatus.Value; }
                product.OnSaleTime = DateTime.Now;
                product.UpdateTime = DateTime.Now;
                product.Updator = "系统自动处理";
                product.UpdatorID = 0;
                product.PutawayStartTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(goods.uppertime / 1000));
                product.PutawayEndTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(goods.under_time / 1000));
                work.ProductRep.Update(product);
                work.Save();
            }
           
            #endregion

            #region 更新商品描述
            //更新商品描述
            var desc = work.ProductDescRep.Get(x => x.ProductID == product.ID);
            if (desc != null)
            {
                desc.Desc = goods.setmeal + goods.content + goods.by_know;
                work.ProductDescRep.Update(desc);
            }
            #endregion

            #region 更新商品价格
            if (productSpecExpenses.CostPrice != distribution.supply_price)
            {
                //修改价格 
                //获取调价比例
                double raiseRate = ThirdPartyProductRateRep.GetByChannelID(product.ChannelID);
                //供货价需要按调价比例上浮，默认20%
                var raisedSkuPrice = distribution.supply_price * (1 + (decimal)raiseRate / 100);
                productSpecExpenses.CostPrice = distribution.supply_price;
                productSpecExpenses.SumPrice = raisedSkuPrice;
                productSpecExpenses.Price = raisedSkuPrice;
                productSpecExpenses.Points = 0;
                work.ProductSpecExpenses.Update(productSpecExpenses);
                work.Save();
                product.Price = raisedSkuPrice;
                work.ProductRep.Update(product);
                work.Save();

                //同步到各个商场
                SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
            }
            #endregion

            #region 更新商品起售数量
            var expand = productExpandRep.Get(x => x.ProductId == product.ID);
            if (expand != null && expand.StartNum != goods.start_num)
            {
                productExpandRep.UpdateOne(x => x.ID == product.ID, x => x.Set(t => t.StartNum, goods.start_num)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, "系统自动更新")
                .Set(t => t.UpdatorID, 0));
            }
            #endregion
            return result;
        }


        #endregion

        #region 支付成功回调
        /// <summary>
        /// 支付成功回调任务
        /// </summary>
        public JobResponse OrderPayCallBack()
        {
            var resp = new JobResponse();
            var task = GetOneTask(XKCUNTaskType.OrderPay);
            if (task == null)
            {
                return resp;
            }
            var data = task.OrderPayCallBack;
            bool isVerify = VerifySign(data);
            if (!isVerify)
            {
                Loger.GetInstance.LogError($"【CodeSendNotification】验签失败:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "验签失败");
                resp.Code = -1;
                resp.Message = "验签失败";
                return resp;
            }
            var orderMap = OrderSkuMappingRep.Get(x => x.ProductSource3TP == ProductSource3TP.XKCUN && x.ThirdPartyOrderNo == data.order_no);
            if (orderMap == null)
            {
                Loger.GetInstance.LogError($"【OrderPayCallBack】未找到OrderSkuMappingRep记录:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "未找到OrderSkuMappingRep记录");
                resp.Code = -1;
                resp.Message = "未找到OrderSkuMappingRep记录";
                return resp;
            }
            long orderId = orderMap.OrderID;
            string lockKey = $"xkcun_{orderId}_task";
            bool locked = RedisService.GetInstance.LockTake(lockKey, "shopping-task", 20);
            if (locked)
            {
                Loger.GetInstance.LogError($"【OrderPayCallBack】订单正在处理中:{orderId}_{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                return resp;
            }


            if (data.code == null && data.code.Count == 0)
            {
                Loger.GetInstance.LogError($"【OrderPayCallBack】未出券:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "未出券");
                RedisService.GetInstance.LockRelease(lockKey, "shopping-task");
                resp.Code = -1;
                resp.Message = "未出券";
                return resp;
            }
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == orderMap.OrderID);
                if (order == null)
                {
                    Loger.GetInstance.LogError($"【OrderPayCallBack】未找到order记录:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                    UpdateTask(task.ID, false, "未找到order记录");
                    RedisService.GetInstance.LockRelease(lockKey, "shopping-task");
                    resp.Code = -1;
                    resp.Message = "未找到order记录";
                    return resp;
                }
                if (order.OrderStatus == OrderStatus.Accomplished)
                {
                    UpdateTask(task.ID, true, "订单已处理，无需再处理");
                    RedisService.GetInstance.LockRelease(lockKey, "shopping-task");
                    resp.Message = "订单已处理，无需再处理";
                    return resp;
                }
                //work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "系统", ThirdPartyOrderStatus.Payed, "");
                //OrderSkuMappingRep.UpdateOne(x => x.ID == orderMap.ID, x => x.Set(t => t.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Payed));
            }
            UpdateTask(task.ID, true, "");
            RedisService.GetInstance.LockRelease(lockKey, "shopping-task");
            return resp;
        }
        #endregion

        #region 出券通知

        /// <summary>
        /// 出券通知
        /// </summary>
        public JobResponse CodeSendNotification()
        {
            var resp = new JobResponse();
            var task = GetOneTask(XKCUNTaskType.CouponSend);
            if (task == null)
            {
                return resp;
            }
            var data = task.CodeSendNotification;
            bool isVerify = VerifySign(data);
            if (!isVerify)
            {
                Loger.GetInstance.LogError($"【CodeSendNotification】验签失败:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "验签失败");
                resp.Code = -1;
                resp.Message = "验签失败";
                return resp;
            }
            var orderMap = OrderSkuMappingRep.Get(x => x.ProductSource3TP == ProductSource3TP.XKCUN && x.ThirdPartyOrderNo == data.order_no);
            if (orderMap == null)
            {
                Loger.GetInstance.LogError($"【CodeSendNotification】未找到OrderSkuMappingRep记录:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "未找到OrderSkuMappingRep记录");
                resp.Code = -1;
                resp.Message = "未找到OrderSkuMappingRep记录";
                return resp;
            }
            long orderId = orderMap.OrderID;
            string lockKey = $"xkcun_{orderId}_task";
            bool locked = RedisService.GetInstance.LockTake(lockKey, "shopping-task", 20);
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == orderMap.OrderID);
                if (order == null)
                {
                    Loger.GetInstance.LogError($"【CodeSendNotification】未找到order记录:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                    UpdateTask(task.ID, false, "未找到order记录");
                    RedisService.GetInstance.LockRelease(lockKey, "shopping-task");
                    resp.Code = -1;
                    resp.Message = "未找到order记录";
                    return resp;
                }
                if (order.OrderStatus == OrderStatus.Accomplished)
                {
                    UpdateTask(task.ID, true, "订单已处理，无需再处理");
                    RedisService.GetInstance.LockRelease(lockKey, "shopping-task");
                    return resp;
                }

            }
            if (data.code != null && data.code.Count > 0)
            {
                OrderComplete(order, "券出库");
            }
            UpdateTask(task.ID, true, "");
            RedisService.GetInstance.LockRelease(lockKey, "shopping-task");
            return resp;
        }

        #endregion

        #region 退款回调

        public JobResponse RefundCallBack()
        {
            var resp = new JobResponse();
            var task = GetOneTask(XKCUNTaskType.Refund);
            if (task == null)
            {
                return resp;
            }

            var data = task.RefundCallBack;
            bool isVerify = VerifySign(data);
            if (!isVerify)
            {
                Loger.GetInstance.LogError($"【CodeSendNotification】验签失败:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "验签失败");
                resp.Code = -1;
                resp.Message = "验签失败";
                return resp;
            }
            var refundMap = Refund3TPMappingRep.Get(x => x.ServiceID == data.refund_no);
            if (refundMap == null)
            {
                Loger.GetInstance.LogError($"【RefundCallBack】未找到Refund3TPMappingRep记录:{JsonConvert.SerializeObject(task)}", Loger.GetInstance.GetTraceId());
                UpdateTask(task.ID, false, "未找到Refund3TPMappingRep记录");
                resp.Code = -1;
                resp.Message = "未找到Refund3TPMappingRep记录";
                return resp;
            }
            if (data.audi_state == 10)
            {
                //退款同意
                RefundSuccess(data, refundMap, task.ID);
            }
            else if (data.audi_state == 20)
            {
                //退款失败
                RefundFail(data, refundMap, task.ID);
            }
            return resp;
        }



        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="data"></param>
        /// <param name="refundMap"></param>
        private void RefundFail(XKCUNRefundCallBack data, Refund3TPMapping refundMap, long taskId)
        {
            var result = Reject(refundMap.ReturnOrderID, data.msg);
            if (result.Code != CodeEnum.Success)
            {
                UpdateTask(taskId, false, result.Message);
                return;
            }
            Refund3TPMappingRep.UpdateOne(x => x.ID == refundMap.ID, t => t.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Returned));
            UpdateTask(taskId, true, "");
        }

        /// <summary>
        /// 驳回
        /// </summary>
        /// <param name="id"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        public Result Reject(long id, string reason)
        {
            var result = new Result();
            try
            {
                var historyBusiness = new OrderHistoryService();
                using (var context = new EFContext())
                {

                    var orderReturn = context.ReturnOrders.Where(r => r.ID == id).FirstOrDefault();
                    if (orderReturn != null && orderReturn.ReturnOrderStatus == ReturnOrderStatus.Approved)
                    {
                        orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Reject;
                        orderReturn.ReturnOrderStatus = ReturnOrderStatus.Reject;
                        orderReturn.CheckReturnTime = DateTime.Now;
                        orderReturn.UpdatorID = 0;
                        orderReturn.Updator = "后台任务";
                        orderReturn.RejectReason = reason;
                        orderReturn.UpdateTime = DateTime.Now;
                        context.Update<ReturnOrder>(orderReturn);
                        var order = context.Orders.Where(r => r.ID == orderReturn.OrderID).FirstOrDefault();
                        var orderDetail = context.OrderDetails.Where(r => r.ID == orderReturn.OrderDetailID).FirstOrDefault();
                        var returnOrderDetails = context.OrderDetails.Where(r => r.SourceOrderDetailID == orderReturn.OrderDetailID &&
                                                                           r.OrderMode == OrderMode.ReplenishOrder &&
                                                                           r.OrderDetailStatus == OrderDetailStatus.Refunding &&
                                                                           r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                        if (order == null)
                        {
                            throw new Exception("退款订单不存在");
                        }
                        if (returnOrderDetails.Count == 0)
                        {
                            throw new Exception("没有退款中的商品");
                        }


                        historyBusiness.AddOld(orderReturn.OrderID, new Mc.MPUserIdentity.ContractModel.CMSUserSModel
                        {
                            ID = 0,
                            Name = "后台任务"
                        });

                        #region 判断是否订单是否还有其它正在退款的退款单

                        var allOtherReturnOrder = context.ReturnOrders.Where(x => x.OrderID == order.ID && x.ID != id &&
                                        (x.ReturnOrderStatus == ReturnOrderStatus.Approved
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Delivering
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Request
                                        || x.ReturnOrderStatus == ReturnOrderStatus.WaitReturn)).ToList();

                        if (allOtherReturnOrder.Count > 0)
                        {
                            order.IsRefunding = true;
                        }
                        else
                        {
                            order.IsRefunding = false;
                        }

                        #endregion
                        order.UpdatorID = 0;
                        order.Updator = "后台任务";
                        order.UpdateTime = DateTime.Now;

                        order.TotalPoints2 = order.TotalPoints2 + Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPoints));
                        order.BackTotalPoints -= Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPoints));
                        order.BackTotalPrice -= Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPrice));
                        order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
                        order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus;
                        order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                        order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
                        context.Update<Order>(order);

                        orderDetail.IsRefunding = false;
                        orderDetail.BackQuantity -= returnOrderDetails.Sum(x => x.BackQuantity);
                        orderDetail.BackPrice -= Convert.ToDouble(returnOrderDetails.Sum(x => x.BackPrice));
                        orderDetail.BackPoints -= Convert.ToDouble(returnOrderDetails.Sum(x => x.BackPoints));
                        orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                        orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                        context.Update<OrderDetail>(orderDetail);

                        foreach (var item in returnOrderDetails)
                        {
                            item.Status = Mallcoo.Lib.Enum.Status.Deleted;
                            item.OrderDetailStatus = OrderDetailStatus.SystemClose;
                            item.Updator = "后台任务";
                            item.UpdatorID = 0;
                            item.UpdateTime = DateTime.Now;
                            context.Update<OrderDetail>(item);
                        }
                        if (order.BackTotalPrice < 0 || order.BackTotalPoints < 0)
                        {
                            throw new Exception("驳回金额计算异常");
                        }
                        context.SaveChanges();
                        historyBusiness.AddNew();
                        foreach (var item in returnOrderDetails)
                        {
                            CancelOrderPromotionDetail(orderDetail, item, orderReturn);
                        }

                        historyBusiness.AddOneOrderHistory(order.ID, 0, "后台任务", "驳回退款单", OrderOperateType.Refund_Reject);

                    }
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 取消退款 更新订单优惠明细
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="returnOrderDetail"></param>
        private void CancelOrderPromotionDetail(OrderDetail orderDetail, OrderDetail returnOrderDetail, ReturnOrder returnOrder)
        {
            var orderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            if (orderPromotionDetail == null || orderPromotionDetail.PromotionItems == null)
            {
                return;
            }
            var returnOrderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == returnOrderDetail.ID && o.ReturnOrderID == returnOrder.ID && o.Type == OrderPromotionDetailType.OrderBack);
            if (returnOrderPromotionDetail == null || returnOrderPromotionDetail.PromotionItems == null)
            {
                return;
            }
            orderPromotionDetail.PromotionItems.ForEach(x =>
            {
                var info = returnOrderPromotionDetail.PromotionItems.FirstOrDefault(o => o.CouponCode == x.CouponCode && o.Type == x.Type && o.VCode == x.VCode);
                if (info != null)
                {
                    x.SubPromotionPrice += info.BackPromotionPrice;
                    x.SubPromotionPoints += info.BackPromotionPoints;
                    x.BackPromotionPrice -= info.BackPromotionPrice;
                    x.BackPromotionPoints -= info.BackPromotionPoints;
                    x.SubSCAmount += info.BackSCAmount;
                    x.BackSCAmount -= info.BackSCAmount;
                }
            });
            orderPromotionDetailRep.UpdateOne(o => o.ID == orderPromotionDetail.ID, orderPromotionDetail);
        }


        /// <summary>
        /// 退款成功
        /// </summary>
        /// <param name="data"></param>
        /// <param name="refundMap"></param>
        private void RefundSuccess(XKCUNRefundCallBack data, Refund3TPMapping refundMap, long taskId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var returnOrder = work.ReturnOrderRep.Get(x => x.ID == refundMap.ReturnOrderID);
                if (returnOrder == null)
                {
                    Loger.GetInstance.LogError($"【RefundCallBack】未找到退款记录:{JsonConvert.SerializeObject(data)}", Loger.GetInstance.GetTraceId());
                    UpdateTask(taskId, false, "未找到退款记录");
                    return;
                }

                returnOrder.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Returned;
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.Updator = "系统";
                returnOrder.UpdatorID = 0;
                work.ReturnOrderRep.Update(returnOrder);
                work.Save();
            }
            Refund3TPMappingRep.UpdateOne(x => x.ID == refundMap.ID, t => t.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Returned));
            UpdateTask(taskId, true, "");
        }



        #endregion

        #region 核销通知

        /// <summary>
        /// 核销通知任务，不做处理
        /// </summary>
        public void CodeVerifyNotification()
        {
            var task = GetOneTask(XKCUNTaskType.OrderPay);
            if (task == null)
            {
                return;
            }
            UpdateTask(task.ID, true, "暂不处理");
        }

        #endregion

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isOk"></param>
        /// <param name="msg"></param>
        private void UpdateTask(long id, bool isOk, string msg)
        {
            XKCUNTaskRep.UpdateOne(x => x.ID == id, t => t.Set(x => x.Status, isOk ? Mallcoo.Lib.Enum.Status.Deleted : Mallcoo.Lib.Enum.Status.Normal)
                 .Set(x => x.Msg, msg).Inc(x => x.ExecuteCount, 1).Set(x => x.UpdateTime, DateTime.Now));
        }
        #endregion


        #region 适用商户同步

        /// <summary>
        /// 最多20条
        /// </summary>
        private static int pageSize = 20;

        private static string pageValueKey = "SyncSuitShopPageIndex";

        /// <summary>
        /// 同步商品适用商户
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SyncSuitShop()
        {
            int pageIndex = RedisService.GetInstance.GetValue(pageValueKey);
            if (pageIndex <= 0) { pageIndex = 1; }

            var res = await GetProductListService.GetInstance.Execute(new GetProductListRequest
            {
                list_rows = pageSize,
                page = pageIndex
            }, 0);
            if (res.code != 1)
            {
                Loger.GetInstance.LogError($"【SyncSuitShop】获取商品列表接口报错-{pageIndex}-{res.msg}", Loger.GetInstance.GetTraceId());
                return;
            }
            if (res.data.data.Count == 0)
            {
                RedisService.GetInstance.SetVal(pageValueKey, 1);
                Loger.GetInstance.LogInfo($"【SyncSuitShop】未获取到商品列表数据-{pageIndex}", Loger.GetInstance.GetTraceId());
                return;
            }
            var productCodes = res.data.data.Select(x => x.goods_id).ToList();
            Dictionary<long, string> dictProduct = new Dictionary<long, string>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var products = work.ProductRep.GetList(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && productCodes.Contains(x.Code)).Select(x => new { x.ID, x.Code }).ToList();
                if (products.Count > 0)
                {
                    dictProduct = products.ToDictionary(x => x.ID, t => t.Code);
                }
            }
            if (dictProduct.Count == 0)
            {
                Loger.GetInstance.LogInfo($"【SyncSuitShop】本次获取的商品未导入猫库商品", Loger.GetInstance.GetTraceId());
                RedisService.GetInstance.SetVal(pageValueKey, pageIndex + 1);
                return;
            }
            var productIds = dictProduct.Select(x => x.Key).ToList();
            var suitShops = SuitShopRep.GetList(productIds, SuitShopType.XKCUN);
            var delIds = suitShops.Select(x => x.ID).ToList();
            List<SuitShop> SuitShops = new List<SuitShop>();
            foreach (var item in dictProduct)
            {
                var info = res.data.data.FirstOrDefault(x => x.goods_id == item.Value);
                var productSuitShops = suitShops.Where(x => x.TargetId == item.Key).ToList();
                foreach (var store in info.business.store)
                {
                    //string addr = store.detailed_address.Contains(store.address) ? store.detailed_address : store.address + store.detailed_address;
                    string addr = store.detailed_address;
                    var entity = productSuitShops.FirstOrDefault(x => x.Name == store.name);
                    if (entity == null)
                    {
                        if (!store.lat.HasValue || !store.lng.HasValue)
                        {
                            continue;
                        }
                        SuitShops.Add(new SuitShop()
                        {
                            TargetType = SuitShopType.XKCUN,
                            Address = addr,
                            Province = store.distribution_prce_str,
                            ProvinceCode = store.distribution_prce,
                            Area = store.distribution_area_str,
                            AreaCode = store.distribution_area,
                            City = store.distribution_city_str,
                            CityCode = store.distribution_city,
                            Mobile = store.mobile,
                            Name = store.name,
                            TargetId = item.Key,
                            Lat = store.lat.Value,
                            Lng = store.lng.Value,
                            CreateTime = DateTime.Now,
                            Creator = "任务同步",
                            CreatorID = 0,
                            UpdateTime = DateTime.Now,
                            Updator = "任务同步",
                            UpdatorID = 0,
                        });
                    }
                    else
                    {
                        delIds.Remove(entity.ID);
                        if (entity.Province == store.distribution_prce_str && entity.ProvinceCode == store.distribution_prce
                            && entity.Area == store.distribution_area_str && entity.AreaCode == store.distribution_area
                            && entity.City == store.distribution_city_str && entity.CityCode == store.distribution_city
                            && entity.Mobile == store.mobile && entity.Address == addr) {
                            continue;
                        }
                        SuitShopRep.UpdateOne(x => x.ID == entity.ID, x => x.Set(t => t.Address, addr)
                         .Set(t => t.Province, store.distribution_prce_str).Set(t => t.ProvinceCode, store.distribution_prce)
                         .Set(t => t.Area, store.distribution_area_str).Set(t => t.AreaCode, store.distribution_area)
                         .Set(t => t.City, store.distribution_city_str).Set(t => t.CityCode, store.distribution_city)
                         .Set(t => t.Mobile, store.mobile)
                         .Set(t => t.Lat, store.lat.Value).Set(t => t.Lng, store.lng.Value)
                         .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "任务同步"));
                    }
                }

            }
            if (SuitShops.Count > 0)
            {
                SuitShopRep.InsertBatch(SuitShops);
            }
            if (delIds.Count > 0)
            {
                SuitShopRep.DeleteMany(x => delIds.Contains(x.ID));
            }

            RedisService.GetInstance.SetVal(pageValueKey, pageIndex + 1);

        }

        #endregion


    }
}
