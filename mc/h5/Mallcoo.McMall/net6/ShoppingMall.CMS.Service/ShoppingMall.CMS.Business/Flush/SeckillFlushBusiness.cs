using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class SeckillFlushBusiness
    {
        #region GetInstance
        private static Lazy<SeckillFlushBusiness> _lazy = new Lazy<SeckillFlushBusiness>(() => { return new SeckillFlushBusiness(); });
        public static SeckillFlushBusiness GetInstance => _lazy.Value;
        private SeckillFlushBusiness() { }
        #endregion

        SeckillRepository seckillRep=> RepositoryContainer.Resolve<SeckillRepository>();

        public void Flush() {
            Console.WriteLine("开始更新数据");

            try
            {
                int ps=2000;

                while (true)
                {
                    var updateCount = FlushData(ps);
                    if (updateCount < ps) {
                        break;
                    }
                }
                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex) 
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }

          
        }


        public int FlushData(int ps=2000) {
            var list = seckillRep.GetList(x => x.Status == Mc.Mall.Enum.Status.Normal && x.ActivityType != Enum.SeckillType.ValidityPeriod && x.ActivityType != Enum.SeckillType.TimePeriod, sortExp: x => x.ID, sortType: SortType.Ascending, limit: ps);
            foreach (var item in list)
            {
                foreach (var it in item.Items)
                {
                    it.Points = 0;
                    it.Price = it.SeckillPrice;
                }
                seckillRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.ActivityType, Enum.SeckillType.TimePeriod)
                .Set(t=>t.Items,item.Items));
            }
            return list.Count;
        }
    }
}
