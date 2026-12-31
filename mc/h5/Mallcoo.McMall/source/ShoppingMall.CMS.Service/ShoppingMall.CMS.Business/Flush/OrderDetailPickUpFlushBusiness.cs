using MongoDB.Driver;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Diagnostics;
using System.Linq;

namespace ShoppingMall.CMS.Business.Flush
{
    public class OrderDetailPickUpFlushBusiness
    {
        #region GetInstance
        private static Lazy<OrderDetailPickUpFlushBusiness> _lazy = new Lazy<OrderDetailPickUpFlushBusiness>(() => { return new OrderDetailPickUpFlushBusiness(); });
        public static OrderDetailPickUpFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private OrderDetailPickUpFlushBusiness() { }
        #endregion

        #region 仓储

        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();
        DrpVaultCreateTaskRepository drpVaultCreateTaskRep => RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();
        DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();
        DrpReturnStockTaskRepository drpReturnStockTaskRep => RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();
        /// <summary>
        /// 商品自提点配置
        /// </summary>
        static ProductPickUpConfigRepository productPickUpConfigRep => RepositoryContainer.Resolve<ProductPickUpConfigRepository>();


        /// <summary>
        /// 提货券
        /// </summary>
        static DeliveryCouponRepository deliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();

        #endregion

        public long totalCount { get; set; }

        public long currentCount { get; set; }
        public void Flush()
        {
            Stopwatch time = new Stopwatch();

            long id = 0;
            time.Start();
            totalCount = orderDetailPickUpRep.Count(x => x.ID > 0);
            do
            {
                id = Execute(id, 1000);
            } while (id > 0);
            time.Stop();
            Console.WriteLine($"总耗时{time.Elapsed.TotalMilliseconds}ms");
        }

        public long Execute(long id = 0, int pageSize = 100)
        {
            var list = orderDetailPickUpRep.GetList(x => x.ID > id, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Ascending, limit: pageSize);
            Console.WriteLine($"-------------当前获取{list.Count}条数据----------------");
            var count = list.Count;
            for (int i = 0; i < list.Count; i++)
            {
                currentCount++;
                var item = list[i];
                if (i == count - 1)
                {
                    id = item.ID;
                }
                if (item.PickUpCompleteDate.HasValue)
                {
                    Console.WriteLine($"执行第{currentCount}/{totalCount}条");
                    continue;
                }
                if (item.Quantity > item.PickUpQuantity)
                {
                    Console.WriteLine($"执行第{currentCount}/{totalCount}条");
                    continue;
                }
                orderDetailPickUpRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.PickUpCompleteDate, item.PickUpEndDate));
                Console.WriteLine($"执行第{currentCount}/{totalCount}条");
            }
            if (count < pageSize) { id = 0; }

            return id;
        }

        public int FlushPickUpExpire(long mallID)
        {
            var list = orderDetailPickUpRep.GetList(x => x.MallID == mallID && x.TimeType == Enum.PickUpTimeType.FixedInterval
              && !x.PickUpExpire.HasValue && !x.PickUpEndDate.HasValue);
            var productId = list.Select(t => t.ProductID).FirstOrDefault();
            var config = ProductPickUpConfigBussiness.GetInstance.Get(productId);
            var count = 0;
            foreach (var item in list)
            {
                orderDetailPickUpRep.UpdateOne(x => x.ID == item.ID, t => t.Set(o => o.PickUpExpire, config.EndTime).Set(o => o.PickUpStartDate, config.BeginTime.Value));
                count++;
            }
            return count;
        }

        public void DeletDrpTask()
        {
            drpOrderStatusTaskRep.DeleteMany(x => x.ID > 0);
            drpOrderCreateTaskRep.DeleteMany(x => x.ID > 0);
            drpVaultCreateTaskRep.DeleteMany(x => x.ID > 0);
        }

        public void UpdateOrderCreateTask()
        {
            drpOrderCreateTaskRep.UpdateMany(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing, x => x.Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute));

        }

        public void DeletDrpTask(long mallid)
        {
            drpOrderStatusTaskRep.DeleteMany(x => x.MallID == mallid);
            drpOrderCreateTaskRep.DeleteMany(x => x.MallID == mallid);
            drpReturnStockTaskRep.DeleteMany(x => x.MallID == mallid);
        }


        public void FlushOrderPickUp(long orderId)
        {


            using (UnitOfWork work = new UnitOfWork())
            {
                var orderDetail = work.OrderDetailRep.Get(x => x.OrderID == orderId);
                var orderPickUp = orderDetailPickUpRep.Get(x => x.OrderID == orderId && x.OrderDetailID == orderDetail.ID);
                if (orderPickUp != null) { return; }
                DateTime PickUpStartDate = DateTime.Now;
                var config = productPickUpConfigRep.Get(o => o.ProductID == orderDetail.ProductID && o.Status == Mallcoo.Lib.Enum.Status.Normal);
                DateTime? TimeExp = null;
                if (config.Time != 0 && config.StorePickUpConfigID != 0)
                {
                    TimeExp = config.TimeType == PickUpTimeType.Day ? DateTime.Now.AddDays(config.Time) : DateTime.Now.AddHours(config.Time);
                }
                if (config.TimeType == PickUpTimeType.FixedInterval)
                {
                    PickUpStartDate = config.BeginTime.HasValue ? config.BeginTime.Value : DateTime.Now;
                    TimeExp = config.EndTime.HasValue ? config.EndTime.Value : DateTime.Now;
                }
                var coupon = deliveryCouponRep.Get(o => o.OrderID == orderId);
                var info = new OrderDetailPickUp
                {
                    ProductID = orderDetail.ProductID,
                    CreateTime = DateTime.Now,
                    Creator = orderDetail.Updator,
                    CreatorID = orderDetail.UpdatorID,
                    MallID = orderDetail.MallID,
                    OrderDetailID = orderDetail.ID,
                    OrderID = orderDetail.OrderID,
                    OverDueType = config.OverDueType,
                    PickUpStartDate = PickUpStartDate,
                    PickUpStatus = PickUpStatusEnum.UnUse,
                    PropertyValueIds = orderDetail.PropertyValueIds,
                    Quantity = orderDetail.Quantity - orderDetail.BackQuantity,
                    ShopID = orderDetail.ShopID,
                    StorePickUpConfigID = config.StorePickUpConfigID,
                    Time = config.Time,
                    TimeType = config.TimeType,
                    UpdateTime = DateTime.Now,
                    Updator = orderDetail.Updator,
                    UpdatorID = orderDetail.UpdatorID,
                    DeliveryCouponID = coupon.ID,
                    PickUpExpire = TimeExp
                };
                orderDetailPickUpRep.Insert(info);
            }


        }


        /// <summary>
        /// 更新订单自提明细数据
        /// </summary>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public string UpdateOrderDetailPickUp(int page = 1, int size = 1000)
        {
            var orderDetailPickUps = orderDetailPickUpRep.GetList(x => x.StorePickUpConfigID > 0, skip: (page - 1) * size, limit: size, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Descending);
            var pickUpIds = orderDetailPickUps.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            var pickUpConfigs = StorePickUpConfigBusiness.GetInstance.GetListByIds(pickUpIds);
            foreach (var item in orderDetailPickUps)
            {
                var config = pickUpConfigs.FirstOrDefault(x => x.ID == item.StorePickUpConfigID);
                if (config == null|| item.ProvinceID>0) { continue; }
                orderDetailPickUpRep.UpdateOne(x => x.ID == item.ID, x =>x
                .Set(t => t.ProvinceID, config.PID).Set(t => t.ProvinceName, config.PText)
                .Set(t => t.CityID, config.CID).Set(t => t.CityName, config.CText)
                .Set(t => t.DistrictID, config.AID).Set(t => t.DistrictName, config.AText)
                .Set(t=>t.Address,config.Address));
            }

            return $"一共处理{orderDetailPickUps.Count}条数据";
        }
    }
}
