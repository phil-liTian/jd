using ShoppingMall.CMS.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class UpdateCostPriceFlushBusiness
    {
        #region GetInstance
        private static Lazy<UpdateCostPriceFlushBusiness> _lazy = new Lazy<UpdateCostPriceFlushBusiness>(() => { return new UpdateCostPriceFlushBusiness(); });
        public static UpdateCostPriceFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private UpdateCostPriceFlushBusiness() { }
        #endregion

        public void Update(Stopwatch sw)
        {
            try
            {

                using (UnitOfWork work = new UnitOfWork())
                {
                    int pageindex = 1;
                    int pageSize = 1000;
                    bool isProductHave = true;
                    bool isOrderDetailHave = true;
                    IQueryable<Entity.ProductSpecExpenses> product_SpecExp;
                    IQueryable<Entity.OrderDetail> orderDetails;
                    var pSql = string.Empty;
                    var rSql = string.Empty;
                    do
                    {
                        pSql = string.Empty;
                        rSql = string.Empty;
                        if (isProductHave)
                        {
                            Console.WriteLine($"开始第{pageindex}次查询ProductSpecExpenses表");
                            TimeSpan ts1 = sw.Elapsed;
                            product_SpecExp = work.ProductSpecExpenses.GetList(filterPredicate: o => o.ID > 0, orderby: o => o.OrderBy(x => x.ID), pageIndex: pageindex, pageSize: pageSize);
                            TimeSpan ts2 = sw.Elapsed;
                            Console.WriteLine($"结束第{pageindex}次查询ProductSpecExpenses表，本次共花费{ ts2.TotalMilliseconds - ts1.TotalMilliseconds}ms.");
                            foreach (var item in product_SpecExp)
                            {
                                if (item.CostPrice > 0)
                                {
                                    continue;
                                }
                                pSql += $"update product_spec_expenses set CostPrice={item.SumPrice} where ID={item.ID};";
                            }
                            if (!string.IsNullOrEmpty(pSql))
                            {
                                work.ExecuteSqlCommand(pSql);
                            }
                            isProductHave = product_SpecExp.Count() == pageSize;
                        }
                        else
                        {
                            Console.WriteLine("ProductSpecExpenses表已经刷新完成");
                        }
                        if (isOrderDetailHave)
                        {
                            Console.WriteLine($"开始第{pageindex}次查询orderDetail表");
                            TimeSpan ts1 = sw.Elapsed;
                            orderDetails = work.OrderDetailRep.GetList(filterPredicate: o => o.ID > 0, orderby: o => o.OrderBy(x => x.ID), pageIndex: pageindex, pageSize: pageSize);
                            TimeSpan ts2 = sw.Elapsed;
                            Console.WriteLine($"结束第{pageindex}次查询orderDetail表，本次共花费{ts2.TotalMilliseconds - ts1.TotalMilliseconds}ms.");
                            foreach (var item in orderDetails)
                            {
                                if (item.CostPrice > 0)
                                {
                                    continue;
                                }
                                rSql += $"update order_detail set CostPrice={item.Price} where ID={item.ID};";
                            }
                            if (!string.IsNullOrEmpty(rSql))
                            {
                                work.ExecuteSqlCommand(rSql);
                            }
                            isOrderDetailHave = orderDetails.Count() == pageSize;
                        }
                        else
                        {
                            Console.WriteLine("OrderDetail表已经刷新完成");
                        }
                        TimeSpan ts3 = sw.Elapsed;
                        work.Save();//提交
                        TimeSpan ts4 = sw.Elapsed;
                        Console.WriteLine($"work.Save共花费{ts4.TotalMilliseconds - ts3.TotalMilliseconds}ms.");
                        ++pageindex;

                    } while (isProductHave || isOrderDetailHave);

                    Console.WriteLine("恭喜，全部流程处理完成");

                }
            }
            catch (Exception e)
            {

                Console.WriteLine("程序保存，请联系相关开发人员。错误提示：" + e.Message);
            }

        }
    }
}
