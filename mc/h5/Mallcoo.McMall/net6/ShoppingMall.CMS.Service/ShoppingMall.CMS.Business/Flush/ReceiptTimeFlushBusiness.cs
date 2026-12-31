using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 刷新订单确认收货时间
    /// </summary>
    public class ReceiptTimeFlushBusiness
    {
        #region GetInstance
        private static Lazy<ReceiptTimeFlushBusiness> _lazy = new Lazy<ReceiptTimeFlushBusiness>(() => { return new ReceiptTimeFlushBusiness(); });
        public static ReceiptTimeFlushBusiness GetInstance => _lazy.Value;
        private ReceiptTimeFlushBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 提货券表仓储 - 实例
        /// </summary>
        private DeliveryCouponRepository DeliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();
        #endregion

        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据");
            try
            {
                //刷新自提订单中没有记录确认收货时间的（从提货券中取时间去刷）
                StorePickupOrderFlush();

                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        /// <summary>
        /// 刷新自提订单中没有记录确认收货时间的（从提货券中取时间去刷）
        /// </summary>
        private void StorePickupOrderFlush()
        {
            using (UnitOfWork context = new UnitOfWork())
            {
                //获取全部自提订单
                List<Order> orderList = context.OrderRep.GetList(x => x.OrderPayStatus == Enum.OrderPayStatus.Payed
                && x.DeliverType == Enum.DeliverType.StorePickup && x.Status == Mc.Mall.Enum.Status.Normal
                && x.ReceiptTime == null).ToList();
                if (orderList == null || orderList.Count == 0) { return; }

                #region 获取订单对应的提货券信息
                IEnumerable<long> orderIDs = orderList.Select(x => x.ID);
                List<DeliveryCoupon> dCouponList = DeliveryCouponRep.GetList(x => orderIDs.Contains(x.OrderID), p => new { p.ID, p.OrderID, p.UseStatus, p.UsedTime });
                if (dCouponList == null || dCouponList.Count == 0)
                {
                    Console.WriteLine("共有{0}条订单，但是未获取到其对应的提货券信息", orderList.Count);
                    return;
                }
                #endregion

                #region 处理订单上的确认收货时间
                int index = 0;
                foreach (var order in orderList)
                {
                    DeliveryCoupon dCoupon = dCouponList.FirstOrDefault(x => x.OrderID == order.ID);
                    if (dCoupon == null) { continue; }
                    if (dCoupon.UseStatus != Enum.DeliveryCouponUseStatus.Used || dCoupon.UsedTime == null) { continue; }

                    string orderUpdateSql = string.Format("update `order` set `ReceiptTime` = '{0}' where ID = {1}", dCoupon.UsedTime, order.ID);
                    context.ExecuteSqlCommand(orderUpdateSql);

                    index++;
                }
                Console.WriteLine("实际共处理{0}条订单数据", index);
                #endregion
            }
        }
    }
}
