using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console
{
    //同步商场服务
    public class AsyncShopService
    {
        //数据源商户所在商场  -- 朝阳大悦城
        private const long Origin_MallID = 10025;
        //导入目标商场 -- 猫酷体验商场
        private const long Import_MallID = 10223;

        #region 仓储

        /// <summary>
        /// 商场仓储
        /// </summary>
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        /// <summary>
        /// 商户仓储
        /// </summary>
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        #endregion

        #region 实例
        private static readonly Lazy<AsyncShopService> _lazy = new Lazy<AsyncShopService>(() => { return new AsyncShopService(); });
        public static AsyncShopService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private AsyncShopService() { }
        #endregion
        /// <summary>
        /// 将一个商场的商户导入另一个商场下面
        /// </summary>
        public async Task ImportShop()
        {
            System.Console.WriteLine("导入程序启动，开始查询{0}商场的商户……", Origin_MallID);
            var shops = await shopRepo.GetListAsync(ShopRepo.Filter.Where(s => s.MallID == Origin_MallID && s.Status == Mc.Mall.Enum.Status.Normal));
            if (shops == null && shops.Count == 0)
            {
                System.Console.WriteLine("查无数据，程序结束……");
                return;
            }
            System.Console.WriteLine("共需处理{0}条数据，正在依次替换商场ID为{1}……", shops.Count, Import_MallID);
            foreach (var shop in shops)
            {
                shop.MallID = Import_MallID;
            }
            System.Console.WriteLine("商场ID替换完毕，准备入库……");
            await shopRepo.InsertBatchAsync(shops);
            System.Console.WriteLine("入库完毕，恭喜程序执行成功……");
        }
    }
}