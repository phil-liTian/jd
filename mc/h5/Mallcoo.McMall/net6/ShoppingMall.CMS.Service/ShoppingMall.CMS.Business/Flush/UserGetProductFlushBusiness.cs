using Mc.Mall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 重新计算用户购买商品数量 Business
    /// </summary>
    public class UserGetProductFlushBusiness
    {
        #region GetInstance
        private static Lazy<UserGetProductFlushBusiness> _lazy = new Lazy<UserGetProductFlushBusiness>(() => { return new UserGetProductFlushBusiness(); });
        public static UserGetProductFlushBusiness GetInstance => _lazy.Value;
        private UserGetProductFlushBusiness() { }
        #endregion

        #region Init

        /// <summary>
        /// 用户购买过的商品数量记录仓储
        /// </summary>
        private UserGetProductRecordRepository ugprRepo => RepositoryContainer.Resolve<UserGetProductRecordRepository>();

        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 300;

        /// <summary>
        /// 当前获取到订单数据的最大订单ID
        /// </summary>
        private long maxOrderID = 0;

        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("开始删除UserGetProductRecord表，准备重新刷入数据");
            ugprRepo.DeleteMany(x => true);
            Console.WriteLine("UserGetProductRecord表全部删除完成，开始重新计算购买商品数量");
            Console.WriteLine("----------------------------------------");

            try
            {
                for (int i = 0; i < 1000; i++)
                {
                    List<ProductGetModel> productGetList = GetOrderList();
                    if (productGetList == null || productGetList.Count == 0)
                    {
                        break;
                    }
                    //当前批次有数据时，则表示还会有下一批次来获取数据
                    maxOrderID = productGetList.Max(x => x.OrderID);

                    //记录用户购买商品数量
                    RecordProductGet(productGetList);

                    Console.WriteLine("本批次处理完成，共处理数据{0}条，开始处理下一批次", productGetList.Count);
                }

                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        #region 分批获取对应订单数据
        private readonly OrderProcessState opsSuccess = OrderProcessState.Processed | OrderProcessState.Succes;

        /// <summary>
        /// 分批获取对应订单数据
        /// </summary>
        /// <returns></returns>
        private List<ProductGetModel> GetOrderList()
        {
            using (UnitOfWork context = new UnitOfWork())
            {
                //订单表（不包括手动取消或系统自动关闭的订单）
                var orderList = context.OrderRep.GetList(x => x.ID > maxOrderID && x.Status == Status.Normal && x.OrderProcessState == opsSuccess && x.OrderStatus != OrderStatus.SystemClose)
                                .OrderBy(x => x.ID).Take(LIMIT);
                //订单详细表
                var orderDetailList = context.OrderDetailRep.GetList(x => x.Status == Status.Normal && x.OrderMode == OrderMode.Order && x.OrderProcessState == opsSuccess);

                IQueryable<ProductGetModel> query = from o in orderList
                                                    join od in orderDetailList on o.ID equals od.OrderID
                                                    select new ProductGetModel
                                                    {
                                                        MallID = o.MallID,
                                                        OrderID = o.ID,
                                                        UserID = o.UID,
                                                        ProductID = od.ProductID,
                                                        Quantity = od.Quantity
                                                    };
                List<ProductGetModel> productGetList = query.ToList();

                return productGetList;
            }
        }
        #endregion

        #region 记录用户购买商品数量
        /// <summary>
        /// 记录用户购买商品数量
        /// </summary>
        /// <param name="productGetList"></param>
        private void RecordProductGet(List<ProductGetModel> productGetList)
        {
            foreach (var productGet in productGetList)
            {
                ugprRepo.QtyLimitUpdateCount(productGet.MallID, productGet.UserID, productGet.ProductID, (int)productGet.Quantity);
            }
        }
        #endregion

    }

    #region 用户购买商品数量Model
    /// <summary>
    /// 用户购买商品数量Model
    /// </summary>
    public class ProductGetModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 购买的商品数量
        /// </summary>
        public long Quantity { get; set; }
    }
    #endregion
}
