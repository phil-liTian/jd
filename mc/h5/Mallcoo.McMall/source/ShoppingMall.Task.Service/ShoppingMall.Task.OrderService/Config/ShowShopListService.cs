using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Config
{
    class ShowShopListService
    {

        #region GetInstance
        private static Lazy<ShowShopListService> _lazy = new Lazy<ShowShopListService>(() => { return new ShowShopListService(); });
        public static ShowShopListService GetInstance => _lazy.Value;
        private ShowShopListService() { }
        #endregion

        #region Init
        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        private ShopShowConfigRepository ShopShowConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShopShowConfigRepository>();
        #endregion

        //最大商品ID
        private long productMaxID = 0;
        //每次获取商品数量
        private const int TAKE_COUNT = 500;

        public void ShowShopFlush()
        {
            //注：只所以不用递归是防止递归层级太多，导致内存溢出
            for (int i = 0; i < 1000; i++)
            {
                bool isLoop = InsertShowShop();
                if (!isLoop) { break; }
            }
        }

        private bool InsertShowShop()
        {
            using (EFContext context = new EFContext())
            {
                var productList = context.ProductDB.Where(x => x.ID > productMaxID).OrderBy(x => x.ID).Select(x => new { x.ID, x.MallID, x.ShopID }).Take(TAKE_COUNT).ToList();
                if (productList == null || productList.Count == 0) { return false; }
                productMaxID = productList.Max(x => x.ID);

                //剔除公共商品
                IEnumerable<long> mallIDs = productList.Where(x => x.MallID > 0).Select(x => x.MallID).Distinct();
                foreach (var mallID in mallIDs)
                {
                    IEnumerable<long> shopIDs = productList.Where(x => x.MallID == mallID).Select(x => x.ShopID).Distinct();

                    #region 在商户展示配置表中已经有的商户不需要再刷入进去
                    List<ShopShowConfig> shopShowConfigList = ShopShowConfigRep.GetListByShopIDs(mallID, shopIDs);
                    IEnumerable<long> sscShopIDs = shopShowConfigList.Select(x => x.ShopID);
                    if (sscShopIDs != null)
                    {
                        shopIDs = shopIDs.Except(sscShopIDs);
                    }
                    if (shopIDs == null || shopIDs.Count() == 0) { continue; }
                    #endregion
                    var shopListResponse = Mc.Mall.Client.APIClient.GetInstance.GetBatchShops(new Mc.Mall.Service.ContractModel.GetBatchShopsRequest()
                    {
                        GetBatchShopsReqModel = new List<Mc.Mall.Service.ContractModel.GetBatchShopsReqModel>() { new Mc.Mall.Service.ContractModel.GetBatchShopsReqModel { 
                        MallID=mallID,
                        shopIds=shopIDs.ToList()
                        } } 
                    });
                    if (shopListResponse.Data == null || shopListResponse.Data.GetBatchShopsResModelList == null|| shopListResponse.Data.GetBatchShopsResModelList.Count==0) { continue; }

                    #region 批量新增到商户展示配置表中
                    List<ShopShowConfig> ssConfigInsertList = new List<ShopShowConfig>();
                    foreach (var shop in shopListResponse.Data.GetBatchShopsResModelList[0]?.ShopList??new List<Mc.Mall.Service.ContractModel.GetBatchShopInfo>())
                    {
                        ShopShowConfig ssConfig = new ShopShowConfig()
                        {
                            MallID = mallID,
                            ShopID = shop.ShopID,
                            ShopName = shop.Name,
                            IsShowOnShopList = shop.Status==Mc.Mall.Enum.Status.Normal,
                            ShowOnShopListSortNum = 0,
                            MallName= shopListResponse.Data.GetBatchShopsResModelList[0].MallName,
                            ShopCode=shop.ShopCode,
                            ShopLogo=shop.ShopLogo
                        };
                        ssConfig.Creator = ssConfig.Updater = "自动处理";
                        ssConfig.CreatorTime = ssConfig.UpdaterTime = DateTime.Now;
                        ssConfigInsertList.Add(ssConfig);
                    }
                    ShopShowConfigRep.InsertBatch(ssConfigInsertList);
                    #endregion

                }
            }
            return true;
        }

        /// <summary>
        /// 根据商户ID获取展示配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public ShopShowConfig GetShopShowConfigByShopID(long mallID, long shopID)
        {
            return ShopShowConfigRep.Get(x => x.MallID == mallID && x.ShopID == shopID);
        }
    }
}
