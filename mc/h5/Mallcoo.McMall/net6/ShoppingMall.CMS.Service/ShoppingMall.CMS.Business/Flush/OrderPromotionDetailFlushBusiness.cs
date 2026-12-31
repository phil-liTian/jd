using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class OrderPromotionDetailFlushBusiness
    {
        #region GetInstance
        private static Lazy<OrderPromotionDetailFlushBusiness> _lazy = new Lazy<OrderPromotionDetailFlushBusiness>(() => { return new OrderPromotionDetailFlushBusiness(); });
        public static OrderPromotionDetailFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private OrderPromotionDetailFlushBusiness() { }
        #endregion
        #region Repository Init
        OrderPromotionDetailRepository orderPromotionDetailRepository => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();
        #endregion
        public void Flush()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");
            try
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                UpdateOrderPromotionDetail();
                sw.Stop();
                TimeSpan ts2 = sw.Elapsed;
                Console.WriteLine("本次共花费{0}ms.", ts2.TotalMilliseconds);
                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {

                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }


        }

        /// <summary>
        /// 优惠价格补差价
        /// </summary>
        private void UpdateOrderPromotionDetail()
        {
            var orderPromotions = orderPromotionDetailRepository.GetList(o => o.PromotionItems != null && o.PromotionItems.Count > 0);
            var orderIds = orderPromotions.Select(o => o.OrderID);
            List<Entity.OrderDetail> orderDetails = new List<Entity.OrderDetail>();
            using (UnitOfWork context = new UnitOfWork())
            {
                orderDetails = context.OrderDetailRep.GetList(o => orderIds.Contains(o.OrderID)).ToList();
            }
            var num = 0;
            foreach (var item in orderPromotions)
            {
                var orderDetail = orderDetails.FirstOrDefault(o => o.ID == item.OrderDetailId && o.OrderMode == Enum.OrderMode.Order);
                if (orderDetail != null)
                {
                    if (orderDetail.BackQuantity == 0 && orderDetail.OrlSalePrice.HasValue)//没有退单的情况
                    {
                        var price = orderDetail.OrlSalePrice.Value * orderDetail.Quantity - (orderDetail.SubTotalPrice + item.PromotionItems.Sum(o => o.PromotionPrice));
                        if (price != 0)
                        {///补差额
                            item.PromotionItems.LastOrDefault().PromotionPrice += price;
                            item.PromotionItems.LastOrDefault().SubPromotionPrice += price;
                            orderPromotionDetailRepository.UpdateOne(o => o.ID == item.ID, item);
                            Console.WriteLine("已执行：{0}", ++num);
                        }
                    }
                }
            }


        }


        public void Flush1()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");
            try
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
               int count= UpdatePromotionBackPrice();
                sw.Stop();
                TimeSpan ts2 = sw.Elapsed;
                Console.WriteLine("本次总共影响{0}条数据", count);
                Console.WriteLine("本次共花费{0}ms.", ts2.TotalMilliseconds);
                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {

                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        private int UpdatePromotionBackPrice()
        {
            var orderPromotions = orderPromotionDetailRepository.GetList(o => o.PromotionItems != null && o.PromotionItems.Count > 0 && o.Type == Enum.OrderPromotionDetailType.Order);
            bool isUpdate = false;
            int count = 0;
            foreach (var item in orderPromotions)
            {
                isUpdate = false;
                foreach (var it in item.PromotionItems)
                {
                    if (it.PromotionPrice - it.SubPromotionPrice != it.BackPromotionPrice)
                    {
                        isUpdate = true;
                        it.BackPromotionPrice = it.PromotionPrice - it.SubPromotionPrice;
                    }
                }
                if (isUpdate)
                {
                    count++;
                    orderPromotionDetailRepository.UpdateOne(o => o.ID == item.ID, item);
                }
            }
            return count;

        }
    }
}
