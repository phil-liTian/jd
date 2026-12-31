using ShoppingMall.CMS.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商场公共商品成本价格修改为公共层商品的销售价
    /// </summary>
    public class ProductCostPriceUpdateBusiness
    {

        #region GetInstance
        private static Lazy<ProductCostPriceUpdateBusiness> _lazy = new Lazy<ProductCostPriceUpdateBusiness>(() => { return new ProductCostPriceUpdateBusiness(); });
        public static ProductCostPriceUpdateBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private ProductCostPriceUpdateBusiness() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");
            int pageIndex = 0;
            int pageSize = 500;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            using (UnitOfWork work = new UnitOfWork())
            {

                DealData(work, pageIndex, pageSize);
            }
            sw.Stop();
            TimeSpan ts2 = sw.Elapsed;
            Console.WriteLine("恭喜，刷数据程序结束");
            Console.WriteLine("总共花费{0}s.", ts2.TotalMilliseconds / 1000);

        }

        public void DealData(UnitOfWork work, int pageIndex = 0, int pageSize = 100)
        {
            var productIds = work.ProductRep.GetList(x => x.MallID == 0 && x.Status == Mallcoo.Lib.Enum.Status.Normal).OrderBy(x => x.ID).Skip(pageIndex * pageSize).Take(pageSize)
                .Select(x => x.ID).ToList();
            //查找公共商品库商品价格体系
            var pclSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == 0 && productIds.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal).OrderBy(x => x.ID).Select(x => new
            {
                x.ProductSpecID,
                x.ProductID,
                x.SumPrice
            }).ToList();
            var ProductSpecIDs = pclSpecExpenses.Select(x => x.ProductSpecID).Distinct().ToList();
            //同步到商场 公共商品价格体系
            var specExpenses = work.ProductSpecExpenses.GetList(x => x.MallID != 0 && ProductSpecIDs.Contains(x.ProductSpecID) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            foreach (var item in pclSpecExpenses)
            {
                var _specExpenses = specExpenses.Where(x => x.ProductSpecID == item.ProductSpecID).ToList();
                if (_specExpenses.Count == 0) continue;

                foreach (var x in _specExpenses)
                {
                    x.CostPrice = item.SumPrice;
                    x.UpdateTime = DateTime.Now;
                    x.UpdatorID = 0;
                    x.Updator = "系统刷新商场公共商品库商品成本价";
                    work.ProductSpecExpenses.Update(x);
                    Console.WriteLine($"当前商场:{x.MallID},数据Id:{x.ID}，商品Id:{x.ProductID},修改的规格ProductSpecID:{x.ProductSpecID}");
                }
                work.Save();
            }
            if (productIds.Count == pageSize)
            {
                DealData(work, pageIndex + 1, pageSize);
            }
        }


    }
}
