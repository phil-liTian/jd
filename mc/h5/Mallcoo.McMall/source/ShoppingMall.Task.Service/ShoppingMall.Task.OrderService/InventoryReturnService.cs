using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Inventory;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using MongoDB.Driver;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using MySql.Data.MySqlClient;
using SmsHelper;
using System.Transactions;
using ShoppingMall.Entity.ProductV2;
using Mc.HF.ContractModels;

namespace ShoppingMall.Task.OrderService
{
    public class InventoryReturnService
    {

        #region GetInstance
        private static Lazy<InventoryReturnService> _instance = new Lazy<InventoryReturnService>(() => new InventoryReturnService());
        public static InventoryReturnService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        private InventoryReturnNewRepository InventoryReturnNewRep => RepositoryContainer.Resolve<InventoryReturnNewRepository>();

        private ItemInventory Inventory => RepositoryContainer.Resolve<ItemInventory>();

        private OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        private SeckillRepository seckillRepository => RepositoryContainer.Resolve<SeckillRepository>();

        private GroupActivityRepository gActivityRep => RepositoryContainer.Resolve<GroupActivityRepository>();

        private GroupItemsRepository gItemsRep => RepositoryContainer.Resolve<GroupItemsRepository>();

        public InventoryReturnService()
        {

        }

        /// <summary>
        /// 获取需要退还的库存（本地和第三方）
        /// </summary>
        /// <returns></returns>
        public List<InventoryReturnNew> GetInventory()
        {
            return InventoryReturnNewRep.GetList(x => x.Status == Status.Normal && x.ExecuteCount < 3, readPreference: ReadPreference.PrimaryPreferred).OrderBy(x => x.ExecuteCount).Take(10).ToList();
        }

        /// <summary>
        /// 退还库存（本地和第三方接口）
        /// </summary>
        /// <param name="inventoryReturn"></param>
        public void Return(InventoryReturnNew inventoryReturn)
        {
            //本地商品
            if (inventoryReturn.ThirdType == Enum.InventoryThirdType.Mall)
            {
                MallReturn(inventoryReturn);
                return;
            }
            InventoryReturnFreezed(inventoryReturn.ID, "开始执行", "开始执行");
            //第三方商品
            //调用第三方提供的接口取消锁定库存
            var result = Inventory.CancelReservation(inventoryReturn.MallID, inventoryReturn.ShopCode, inventoryReturn.CreateTime, inventoryReturn.OrderNo);
            if (result.Code != CodeEnum.Success)
            {
                //取消锁定库存失败，将当前退还库存任务执行次数加1
                InventoryReturnFail(inventoryReturn.ID, result.Data.Item1, result.Data.Item2);
            }
            else
            {
                InventoryReturnDelete(inventoryReturn.ID, result.Data.Item1, result.Data.Item2);
            }
        }

        public void MallReturn(InventoryReturnNew inventoryReturn)
        {
            InventoryReturnFreezed(inventoryReturn.ID, "开始执行", "开始执行");
            //是否失败
            bool isFail = false;
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (var context = new EFContext())
                {
                    //修改商品项对应库存数
                    var orderReturn = context.ReturnOrders.FirstOrDefault(r => r.OrderNo == inventoryReturn.OrderNo && r.Status == Status.Normal && r.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned);
                    List<OrderDetail> orderDetails = new List<OrderDetail>();
                    if (orderReturn != null)
                    {
                        orderDetails = context.OrderDetails.Where(r => r.OrderID == orderReturn.OrderID && r.OrderMode == Enum.OrderMode.Order).ToList();
                    }

                    var productIds = inventoryReturn.ReturnItemList.Select(r => r.ProductID).ToList();
                    var products = context.ProductDB.Where(r => productIds.Contains(r.ID)).ToList();
                    var productSpecs = context.ProductSpecDB.Where(r => productIds.Contains(r.ProductID)).ToList();
                    IEnumerable<PutInProduct> putInProducts = null;
                    #region 获取商品活动投放记录（秒杀与拼团）
                    //两种情况 1、取消订单 2、退款
                    putInProducts = GetActivityStork(context, inventoryReturn);
                    #endregion

                    bool backSaleCount = false;
                    foreach (var salesItem in inventoryReturn.ReturnItemList)
                    {
                        var product = products.Where(r => r.ID == salesItem.ProductID).FirstOrDefault();
                        var productSpec = productSpecs.Where(r => r.ProductID == salesItem.ProductID && r.PropertyValueIds == salesItem.PropertyValueIds).FirstOrDefault();
                        if (product == null || productSpec == null)
                        {
                            Loger.GetInstance.LogError($"退库存任务ID:{inventoryReturn.ID},未查询到指定商品信息");
                            InventoryReturnFail(inventoryReturn.ID, "未查询到指定商品信息", "未查询到指定商品信息");
                            continue;
                        }
                        //电子券商品不支持退还库存。 但是拼团失败的电子券商品的库存应该退还的
                        PutInProduct putInProduct = null;
                        putInProduct = putInProducts?.FirstOrDefault(o => o.ProductID == product.ID && o.SkuID == productSpec.ID);

                        //if (putInProduct == null)
                        //{
                        //    product.StoreCount += salesItem.Quantity;
                        //    product.UpdateTime = DateTime.Now;
                        //    productSpec.StoreCount += salesItem.Quantity;
                        //    productSpec.UpdateTime = DateTime.Now;
                        //}
                        //else
                        //{
                        //    //如果是秒杀或拼团的商品 还到指定库存上
                        //    putInProduct.StoreOverCount += salesItem.Quantity;
                        //}

                        var orderDetail = orderDetails.FirstOrDefault(r => r.PropertyValueIds == productSpec.PropertyValueIds);
                        if (orderDetail != null)
                        {
                            backSaleCount = true;
                        }

                        int count = 0;
                        if (putInProduct == null)
                        {
                            count = ReturnSpecStock(context, productSpec.ID, salesItem.Quantity, backSaleCount);
                            if (count != 1)
                            {
                                //取消锁定库存失败，将当前退还库存任务执行次数加1
                                InventoryReturnFail(inventoryReturn.ID, "猫酷还库存失败1", "猫酷还库存失败");
                                Loger.GetInstance.LogError($"退还商品库存失败:{inventoryReturn.ID},猫酷还库存失败1");
                                isFail = true;
                                return;
                            }
                        }
                        else
                        {
                            count = ReturnPutInStock(context, putInProduct.ID, salesItem.Quantity);
                            if (count != 1)
                            {
                                //取消锁定库存失败，将当前退还库存任务执行次数加1
                                InventoryReturnFail(inventoryReturn.ID, "猫酷还库存失败2", "猫酷还库存失败");
                                Loger.GetInstance.LogError($"退还商品独立库存失败:{inventoryReturn.ID},猫酷还库存失败2");
                                isFail = true;
                                return;
                            }
                        }
                        count = ReturnProductStock(context, product.ID, salesItem.Quantity, backSaleCount);
                        if (count != 1)
                        {
                            //取消锁定库存失败，将当前退还库存任务执行次数加1
                            InventoryReturnFail(inventoryReturn.ID, "猫酷还库存失败3", "猫酷还库存失败");
                            Loger.GetInstance.LogError($"退还商品库存失败:{inventoryReturn.ID},猫酷还库存失败3");
                            isFail = true;
                            return;
                        }
                    }
                    if (!isFail)
                    {
                        context.SaveChanges();
                        scope.Complete();
                    }
                }
            }
            if (!isFail)
            {
                InventoryReturnDelete(inventoryReturn.ID, "本地库存（无第三方请求数据）", "本地库存（无第三方返回数据）");
            }
        }


        /// <summary>
        ///   扣库存的逻辑必须先 product_spec 后 product,严格保持统一
        /// </summary>
        /// <param name="context"></param>
        /// <param name="sepcID"></param>
        /// <param name="backQuantity"></param>
        /// <param name="returnSaleCount"></param>
        /// <returns></returns>
        public int ReturnSpecStock(EFContext context, long sepcID, int backQuantity, bool returnSaleCount)
        {

            StringBuilder sqlBuilder = new StringBuilder();
            //扣库存的逻辑必须先 product_spec 后 product,严格保持统一
            //更新对应规格库存
            sqlBuilder.Append("update product_spec set StoreCount = StoreCount + @backQuantity ");
            if (returnSaleCount)
            {
                sqlBuilder.Append(",salecount=salecount-@backQuantity ");
            }
            sqlBuilder.Append(" where ID = @sepcID ; ");

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@backQuantity",backQuantity),
                new MySqlParameter("@sepcID",sepcID),
           };
            return context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), parms);
        }

        /// <summary>
        ///   扣库存的逻辑必须先 product_spec 后 product,严格保持统一
        /// </summary>
        /// <param name="context"></param>
        /// <param name="productId"></param>
        /// <param name="backQuantity"></param>
        /// <param name="returnSaleCount"></param>
        /// <returns></returns>
        public int ReturnProductStock(EFContext context, long productId, int backQuantity, bool returnSaleCount)
        {
            StringBuilder sqlBuilder = new StringBuilder();
            //扣库存的逻辑必须先 product_spec 后 product,严格保持统一

            //更新该规格对应的商品的总库存
            sqlBuilder.Append(" update product set StoreCount = StoreCount + @backQuantity ");
            if (returnSaleCount)
            {
                sqlBuilder.Append(",salecount=salecount-@backQuantity ");
            }
            sqlBuilder.Append(" where ID = @productId; ");
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@backQuantity",backQuantity),
                new MySqlParameter("@productId",productId)
           };
            return context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), parms);
        }

        public int ReturnPutInStock(EFContext context, long putId, int backQuantity)
        {
            StringBuilder sqlBuilder = new StringBuilder();
            //扣库存的逻辑必须先 product_spec 后 product,严格保持统一

            //更新该规格对应的商品的总库存
            sqlBuilder.Append(" update putinproduct set storeovercount = storeovercount + @backQuantity ");

            sqlBuilder.Append(" where ID = @putId; ");
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@backQuantity",backQuantity),
                new MySqlParameter("@putId",putId)
           };
            return context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), parms);
        }

        /// <summary>
        /// 将当前的退还库存任务标示为已处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request">第三方接口请求参数</param>
        /// <param name="response">第三方接口返回信息</param>
        private void InventoryReturnDelete(long id, string request, string response)
        {
            InventoryReturnNewRep.UpdateOne(r => r.ID == id, r => r.Set(t => t.Status, Status.Deleted).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Request, request).Set(x => x.Response, response));
        }

        /// <summary>
        /// 将当前的退还库存任务标示为冻结
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request">第三方接口请求参数</param>
        /// <param name="response">第三方接口返回信息</param>
        private void InventoryReturnFreezed(long id, string request, string response)
        {
            InventoryReturnNewRep.UpdateOne(r => r.ID == id, r => r.Set(t => t.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Request, request).Set(x => x.Response, response).Inc(x => x.ExecuteCount, 1));
        }

        /// <summary>
        /// 将当前的退还库存任务标记为未成功（本次未成功，留待下次处理）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request">第三方接口请求参数</param>
        /// <param name="response">第三方接口返回信息</param>
        private void InventoryReturnFail(long id, string request, string response)
        {
            InventoryReturnNewRep.UpdateOne(r => r.ID == id, r => r.Set(x => x.UpdateTime, DateTime.Now).Set(t => t.Status, Status.Normal).Set(x => x.Request, request).Set(x => x.Response, response));
        }

        private IEnumerable<PutInProduct> GetActivityStork(EFContext context, InventoryReturnNew inventoryReturn)
        {
            IEnumerable<PutInProduct> putInProducts = null;
            var list = new List<PromotionType>() {
            PromotionType.Seckill,
            PromotionType.Group
            };
            var order = context.Orders.FirstOrDefault(o => o.OrderNo == inventoryReturn.OrderNo);
            var promotionDetails = orderPromotionDetailRep.GetList(o => o.OrderID == order.ID && o.Type == Enum.OrderPromotionDetailType.Order);
            foreach (var item in list)
            {
                putInProducts = GetActivityStorkItem(context, order, promotionDetails, inventoryReturn, item);
                if (putInProducts != null) break;
            }

            return putInProducts;
        }

        private IEnumerable<PutInProduct> GetActivityStorkItem(EFContext context, Order order, List<OrderPromotionDetail> promotionDetails, InventoryReturnNew inventoryReturn, PromotionType type)
        {
            IEnumerable<PutInProduct> putInProducts = null;

            var propertyValueIds = promotionDetails.Where(o => o.PromotionItems.Exists(t => t.Type == type)).Select(o => o.PropertyValueIds).ToList();
            if (propertyValueIds.Count == 0)
            {
                return putInProducts;
            }
            var actIds = promotionDetails.Where(o => o.PromotionItems.Exists(t => t.Type == type)).SelectMany(t => t.PromotionItems).Select(o => o.RefId).ToList();
            if (actIds.Count == 0) return putInProducts;
            //判断是否有秒杀优惠
            //根据下单的时间与活动Id 查找秒杀活动 并且活动不能过期
            var time = order.CreateTime;
            List<long> putInIds = new List<long>();
            if (type == PromotionType.Seckill)
            {
                putInIds = GetSeckillPutInIds(order.MallID, propertyValueIds, actIds, time);
            }
            else if (type == PromotionType.Group)
            {
                putInIds = GetGroupPutInIds(order.MallID, propertyValueIds, actIds, time);
            }
            if (putInIds == null || putInIds.Count == 0)
            {
                return new List<PutInProduct>();
            }
            var putType = type == PromotionType.Seckill ? PutTypeEnum.Seckill : type == PromotionType.Group ? PutTypeEnum.Group : PutTypeEnum.None;
            putInProducts = context.PutInProducts.Where(o => o.MallID == order.MallID && putInIds.Contains(o.ID) && o.PutType == putType && o.Status == Status.Normal);

            return putInProducts;
        }

        private List<long> GetGroupPutInIds(long mallID, List<string> propertyValueIds, List<long> actIds, DateTime time)
        {
            var groups = gActivityRep.GetList(x => x.MallID == mallID && actIds.Contains(x.ID) && x.IsOnLine && x.Status == Status.Normal && x.ETime > DateTime.Now && x.STime <= time && x.ETime >= time);
            actIds = groups.Select(x => x.ID).ToList();
            if (actIds.Count == 0) return null;
            var gItems = gItemsRep.GetList(x => propertyValueIds.Contains(x.PropertyValueIds) && actIds.Contains(x.GAID) && x.IsOnLine && x.Status == Status.Normal);
            return gItems.Where(x => x.PutInId != 0).Select(x => x.PutInId).ToList();
        }

        private List<long> GetSeckillPutInIds(long mallID, List<string> propertyValueIds, List<long> actIds, DateTime time)
        {
            var seckill = seckillRepository.GetCurByMallID(mallID, propertyValueIds, actIds, time);

            if (seckill != null && seckill.Count > 0)
            {
                return seckill.SelectMany(o => o.Items).Where(o => propertyValueIds.Contains(o.PropertyValueIds)).Select(o => o.PutInId).ToList();
            }

            return null;
        }


        public JobResponse<string> Job()
        {
            try
            {
                Loger.GetInstance.LogInfo("Start---ReturnInventory");
                var returnInventorys = GetInventory();
                string orderNo = "";
                foreach (var returnInventory in returnInventorys)
                {
                    try
                    {
                        orderNo = returnInventory.OrderNo;
                        Return(returnInventory);
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError("进行库存退回失败,OrderNo:" + orderNo + "---" + ex.Message, ex);
                    }
                }
                Loger.GetInstance.LogInfo("Stop---ReturnInventory");
                return JobResponse<string>.Ok("执行成功");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
                return JobResponse<string>.Bad(ex.Message);
            }
        }
    }
}
