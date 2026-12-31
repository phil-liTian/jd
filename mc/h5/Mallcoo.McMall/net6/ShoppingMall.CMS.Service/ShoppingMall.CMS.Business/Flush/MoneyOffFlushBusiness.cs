using MallCoo.Framework.MongoDB;
using NPOI.SS.Formula.Functions;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class MoneyOffFlushBusiness
    {
        #region GetInstance
        private static Lazy<MoneyOffFlushBusiness> _lazy = new Lazy<MoneyOffFlushBusiness>(() => { return new MoneyOffFlushBusiness(); });
        public static MoneyOffFlushBusiness GetInstance => _lazy.Value;
        private MoneyOffFlushBusiness() { }
        #endregion

        MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        public void Flush()
        {
            Console.WriteLine("开始更新数据");

            try
            {
                int ps = 100;
                int pi = 1;
                while (true)
                {
                    var updateCount = FlushData(pi,ps);
                    if (updateCount < ps)
                    {
                        break;
                    }
                    pi++;
                }
                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }


        }

        public int FlushData(int pi=1,int ps = 2000)
        {
            int index = 1;
            var list = moneyOffRep.GetList(x => x.Status == Mc.Mall.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending,skip:(pi-1)*ps, limit: ps);
            foreach (var item in list)
            {
                foreach (var it in item.MoneyOffDiscountList)
                {
                    it.JoinMode = Enum.MoneyOffJoinMode.Shop;
                    it.JoinType = it.IsAllShop ? Enum.MoneyOffJoinType.AllShop : Enum.MoneyOffJoinType.PartShop;
                    it.Items = new List<Entity.MoneyOffDiscountItem>();
                    foreach (var m in it.JoinShopList ?? new List<Entity.JoinShop>())
                    {
                        it.Items.Add(new Entity.MoneyOffDiscountItem
                        {
                            ShopId = m.ID,
                            ShopName = m.Name,
                            ProductId = 0,
                            PropertyValueIds = ""
                        });
                    }
                }
                var result = moneyOffRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.MoneyOffDiscountList, item.MoneyOffDiscountList));
                Console.WriteLine($"第{(pi-1)*ps +index}条数据执行完成！");
                index++;
            }
            return list.Count;
        }

        /// <summary>
        /// 满减
        /// </summary>
        public void FlushCrossShop() {
            var list = moneyOffRep.GetList(x => x.Status == Mc.Mall.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
            foreach (var item in list)
            {
                foreach (var discount in item.MoneyOffDiscountList)
                {
                    discount.IsCrossShop = true;
                }
                var result = moneyOffRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.MoneyOffDiscountList, item.MoneyOffDiscountList));
            }
        }
    }
}
