using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush.Custom
{
    /// <summary>
    /// 酉无忌 酒局活动 刷数据处理
    /// </summary>
    public class WineActivityFlushBusiness
    {
        #region GetInstance
        private static Lazy<WineActivityFlushBusiness> lazy = new Lazy<WineActivityFlushBusiness>(() => { return new WineActivityFlushBusiness(); });
        private WineActivityFlushBusiness() { }
        public static WineActivityFlushBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 酒局记录仓储实例
        /// </summary>
        private WineActivityRepository wineActivityRep => RepositoryContainer.Resolve<WineActivityRepository>();

        /// <summary>
        /// 用户创建酒局次数限制 仓储实例
        /// </summary>
        private WineActivityUserLimitRepository wineActivityUserLimitRep => RepositoryContainer.Resolve<WineActivityUserLimitRepository>();
        #endregion


        /// <summary>
        /// 用户数量处理-每批次获取的数据量
        /// </summary>
        private const int LIMIT = 2000;

        private long maxID = 0;

        /// <summary>
        /// 第一次活动的默认批次号
        /// </summary>
        public const string FLUSH_ACTNO_DEFAULT = "001";

        #region 刷新之前没有活动批次号的酒局
        /// <summary>
        /// 刷新之前没有活动批次号的酒局
        /// </summary>
        public void FlushActNo()
        {
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine($"开始处理第 {i + 1} 批数据");
                List<WineActivity> wineActList = GetActNoFlushList();
                if (wineActList.Count == 0)
                {
                    break;
                }

                //将没有活动批次号的都赋值一个默认的值
                List<WineActivity> noActNoList = wineActList.Where(x => string.IsNullOrWhiteSpace(x.ActNo)).ToList();
                if (noActNoList.Count == 0)
                {
                    Console.WriteLine($"本次实际获取到 {wineActList.Count} 条数据，全部都不需要处理");
                    continue;
                }

                wineActivityRep.UpdateBatchActNo(noActNoList.Select(x => x.ID), FLUSH_ACTNO_DEFAULT);
                Console.WriteLine($"本次共获取到 {wineActList.Count} 条数据，实际共修改 {noActNoList.Count} 条数据");
            }

            Console.WriteLine("恭喜，全部处理完成");
        }
        #endregion


        #region 刷新用户参与次数记录
        /// <summary>
        /// 刷新用户参与次数记录
        /// </summary>
        public void FlushLimit()
        {
            //先清理掉所有用户参与次数记录，重新全量聚合
            Console.WriteLine("开始删除全量的用户参与数量数据");
            wineActivityUserLimitRep.DeleteAll();
            Console.WriteLine("所有用户参与数量数据已删除，开始全量重新聚合参与数量数据");


            //获取所有用户参与次数记录
            List<WineActivityUserLimit> userLimitList = new List<WineActivityUserLimit>();
            GetUserLimit(userLimitList);

            if (userLimitList.Count > 0)
            {
                Console.WriteLine($"一共聚合到 {userLimitList.Count} 条数据，开始新增数据库");
                wineActivityUserLimitRep.AddBatch(userLimitList);
            }

            Console.WriteLine("恭喜，全部处理完成");
        }

        /// <summary>
        /// 递归处理所有用户参与次数记录
        /// </summary>
        /// <param name="userLimitList"></param>
        private void GetUserLimit(List<WineActivityUserLimit> userLimitList)
        {
            List<WineActivity> wineActList = GetLimitCountFlushList();
            if (wineActList.Count == 0)
            {
                return;
            }

            //将酒局转换为领取限制
            ActivityToLimit(userLimitList, wineActList);
            //开始下一次
            GetUserLimit(userLimitList);
        }

        /// <summary>
        /// 酒局记录转用户参与次数限制数据
        /// </summary>
        /// <param name="userLimitList"></param>
        /// <param name="wineActList"></param>
        private void ActivityToLimit(List<WineActivityUserLimit> userLimitList, List<WineActivity> wineActList)
        {
            foreach (WineActivity wineAct in wineActList)
            {
                WineActivityUserLimit userLimit = userLimitList.FirstOrDefault(x => x.MallID == wineAct.MallID && x.UID == wineAct.UID);
                if (userLimit == null)
                {
                    userLimit = userLimitList.FirstOrDefault(x => x.MallID == wineAct.MallID && x.Mobile == wineAct.Mobile);
                }

                if (userLimit == null)
                {
                    userLimit = new WineActivityUserLimit()
                    {
                        MallID = wineAct.MallID,
                        UID = wineAct.UID,
                        Mobile = wineAct.Mobile,
                        Count = 1
                    };

                    userLimitList.Add(userLimit);
                }
                else
                {
                    userLimit.Count++;
                }
            }
        }


        /// <summary>
        /// 获取一批待处理数据
        /// </summary>
        /// <returns></returns>
        private List<WineActivity> GetActNoFlushList()
        {
            List<WineActivity> wineActList = wineActivityRep.GetActNoFlushList(maxID, LIMIT);
            if (wineActList.Count == 0)
            {
                Console.WriteLine("未获取到任何数据");
                return wineActList;
            }

            maxID = wineActList.Max(x => x.ID);
            return wineActList;
        }

        /// <summary>
        /// 获取一批待处理数据
        /// </summary>
        /// <returns></returns>
        private List<WineActivity> GetLimitCountFlushList()
        {
            List<WineActivity> wineActList = wineActivityRep.GetLimitCountFlushList(maxID, LIMIT);
            if (wineActList.Count == 0)
            {
                Console.WriteLine("未获取到任何数据");
                return wineActList;
            }

            maxID = wineActList.Max(x => x.ID);
            return wineActList;
        }
        #endregion

        public void FlushProductSaleTotal() {

            using (UnitOfWork work=new UnitOfWork())
            {
                //work.ProductSpec.FlushProductSale(18, 289);
                //work.ProductSpec.FlushProductSale(54, 0);
                //work.ProductSpec.FlushProductSale(21, 363);
                //work.ProductSpec.FlushProductSale(53, 0);
                //work.ProductSpec.FlushProductSaleDaily(410,"001", 1);
                //work.ProductSpec.FlushProductBatch(30);
                //work.ProductSpec.FlushProductBatch(34);
                //work.ProductSpec.FlushSkuPriceDaily(2428247);
                work.ProductSpec.FlushSkuPriceDailyQty(2130, 363, 125);
                work.ProductSpec.FlushSkuPriceDailyQty(2136, 0, 0);
                work.ProductSpec.FlushSkuPriceDailyQty(2143, 0, 0);
                work.ProductSpec.FlushSkuPriceDailyQty(2135, 289, 91);
            }
        }
    }
}
