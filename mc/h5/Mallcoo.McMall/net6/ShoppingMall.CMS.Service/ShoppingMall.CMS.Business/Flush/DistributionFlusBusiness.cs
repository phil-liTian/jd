using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 分销刷数据
    /// </summary>
    public class DistributionFlusBusiness
    {
        #region GetInstance
        private static Lazy<DistributionFlusBusiness> _lazy = new Lazy<DistributionFlusBusiness>(() => { return new DistributionFlusBusiness(); });
        public static DistributionFlusBusiness GetInstance => _lazy.Value;
        private DistributionFlusBusiness() { }
        #endregion

        #region Init

        /// <summary>
        /// 分销活动仓储
        /// </summary>
        DistributionActivityRepository dActivityRep => RepositoryContainer.Resolve<DistributionActivityRepository>();

        /// <summary>
        /// 分销内容仓储
        /// </summary>
        DistributionItemRepository dItemRep => RepositoryContainer.Resolve<DistributionItemRepository>();

        /// <summary>
        /// 分销员仓储
        /// </summary>
        DistributionCustomerRepository disCusRep = RepositoryContainer.Resolve<DistributionCustomerRepository>();

        #endregion

        public void Flush()
        {
            //获取所有分销活动类型为null的分销活动
            List<DistributionActivity> daList = dActivityRep.GetList(x => x.DisActivityType != Enum.DisActivityType.Client);
            if (daList == null || daList.Count == 0)
            {
                Console.WriteLine("未获取到 分销活动类型为null的分销活动");
                return;
            }

            foreach (var da in daList)
            {
                dActivityRep.UpdateOne(x => x.ID == da.ID, u => u.Set(x => x.DisActivityType, Enum.DisActivityType.MallOrShop));

                dItemRep.UpdateMany(x => x.DAID == da.ID, u => u.Set(x => x.DisActivityType, Enum.DisActivityType.MallOrShop));
            }

            Console.WriteLine("恭喜，全部流程处理完成");
        }

        public void FlushBindingStatus()
        {
            int limitCount = 1000;
            long id = 0;
            var customers = new List<DistributionCustomer>();

            do
            {
                customers = disCusRep.GetList(t => t.ID > id, sortExp: t => t.ID, sortType: SortType.Ascending, limit: limitCount);
                id = customers.Count() == 0 ? 0 : customers.Last().ID;

                var updatedCustomers = new List<DistributionCustomer>();
                foreach (var item in customers)
                {
                    bool updated = false;
                    if (item.BindingStartTime == null || item.BindingStartTime == DateTime.MinValue)
                    {
                        updated = true;
                        item.BindingStartTime = item.CreateTime;
                    }
                    if (item.BindingStatus == Enum.Distribution.DisBindingStatus.None)
                    {
                        updated = true;
                        item.BindingStatus = Enum.Distribution.DisBindingStatus.NotBinding;
                    }

                    if (updated)
                    {
                        disCusRep.UpdateBinding(item.ID, item.BindingStatus, item.BindingStartTime);
                        Console.WriteLine(string.Format("ID:{0} 处理完成", item.ID));
                    }
                }
            } while (customers.Count() >= limitCount);

            Console.WriteLine("恭喜，全部数据处理完成");
        }
    }
}
