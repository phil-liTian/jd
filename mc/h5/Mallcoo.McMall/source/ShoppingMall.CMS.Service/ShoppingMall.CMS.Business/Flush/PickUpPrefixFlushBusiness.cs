using MongoDB.Driver;
using NPOI.SS.Formula.Functions;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class PickUpPrefixFlushBusiness
    {
        #region GetInstance
        private static Lazy<PickUpPrefixFlushBusiness> _lazy = new Lazy<PickUpPrefixFlushBusiness>(() => { return new PickUpPrefixFlushBusiness(); });
        public static PickUpPrefixFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private PickUpPrefixFlushBusiness() { }
        #endregion
        #region Repository Init
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        DeliveryCouponRepository DeliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();
        #endregion
        private string prefix = "952";

        public void Flush()
        {
            var info = mallConfigRep.Get(o => o.MallID == 10024);
            if (info != null && !info.IsPointMall)
            {
                info.IsPointMall = true;
                mallConfigRep.UpdateOne(o=>o.ID==info.ID,info);
            }
            //等待500毫秒 防止数据没有更新上
            Thread.Sleep(500);
            var allMallIds = mallConfigRep.GetList(o => o.IsPointMall).Select(o=>o.MallID).ToList();
            bool isOver = false;
            var pageSize = 10000;
            var pageIndex = 0;
            var sort1 = DeliveryCouponRepository.Sort.Ascending(r => r.ID);
            
            do
            {
                var list = DeliveryCouponRep.GetListByMallIDs(allMallIds,pageIndex, pageSize);
                foreach (var item in list)
                {
                    if (!string.IsNullOrEmpty(item.VCode)&&item.VCode.Length<13&&!item.VCode.StartsWith(prefix)) {
                        item.VCode = prefix + item.VCode;
                        DeliveryCouponRep.UpdateOne(o => o.ID == item.ID, item);
                    }
                }

                if (list.Count < pageSize)
                {
                    isOver = true;
                }

            } while (!isOver);

        }

        public void ResetCouponStatus(long mallID, long shopID = 0)
        {
            //1. 找到所有已经全额退款的自提订单
            var predicate = PredicateBuilder.True<Order>().
                And(r =>r.MallID==mallID && r.Status == Mallcoo.Lib.Enum.Status.Normal 
                && r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes)//处理完成
                && r.DeliverType==DeliverType.StorePickup//自提
                && r.IsAllRefund && r.IsRefunding==false //已全额退款， 且当前没有退款中
                );

            if (shopID > 0)
            {
                predicate = predicate.And(r => r.ShopID ==shopID);
            }

            List<Order> orders = new List<Order>();
            using (var work=new OrderUnitOfWork())
            {
                var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);

                orders = query.ToList();
            }

            if (orders.Count <= 0)
            {
                Console.WriteLine("无需要更新的提货券数据");
                return;
            }
            
            var orderIds = orders.Select(x => x.ID).ToList();
            var deliveryCoupons = DeliveryCouponRep.GetList(x => orderIds.Contains(x.OrderID) && x.UseStatus==DeliveryCouponUseStatus.UnUse);
            
            foreach (var item in deliveryCoupons)
            {
                Console.WriteLine("自提码：" + item.VCode + "，当前状态："+ item.UseStatus.GetDescription());
            }

            Console.WriteLine("成功找到" + deliveryCoupons.Count() + "条自提码数据，请确认后按回车键开始");
            Console.ReadLine();
            
            foreach (var item in deliveryCoupons)
            {
                // 如果核销码状态为UnUse未使用，则更新该状态未NotUser不可用
                DeliveryCouponRep.UpdateOne(x => x.ID == item.ID, u => u.Set(o => o.UseStatus, DeliveryCouponUseStatus.NotUse));
                Console.WriteLine("成功更新自提码："+item.VCode+"为不可用");
            }
            
        }

    }
}
