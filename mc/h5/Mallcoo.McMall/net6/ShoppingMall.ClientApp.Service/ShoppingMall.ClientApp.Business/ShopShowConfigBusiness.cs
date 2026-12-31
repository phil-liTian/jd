using MongoDB.Driver;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.Other;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 商铺列表
    /// </summary>
    public class ShopShowConfigBusiness
    {
        #region GetInstance
        private static Lazy<ShopShowConfigBusiness> _instance = new Lazy<ShopShowConfigBusiness>(() => new ShopShowConfigBusiness());

        public static ShopShowConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ShopShowConfigBusiness()
        { }


        ShopShowConfigRepository showConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();



        /// <summary>
        /// 商户搜索
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<ShopShowConfig> Search(long mallID, string keyword, int count)
        {
            return showConfigRep.Search(mallID, keyword, count);
        }

        /// <summary>
        /// 商户搜索
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<ShopShowConfig> Search(long mallID, List<long> shopIds)
        {
            return showConfigRep.Search(mallID, shopIds);
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public ShopShowConfig GetInfo(long mallID, long shopID)
        {
            return showConfigRep.Get(x => x.MallID == mallID && x.ShopID == shopID);
        }

        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="shopIds"></param>
        /// <param name="commercialTypeId"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetList(long mallID, int commercialTypeId, string shopName, long blockID, int? floor, int type, int serviceId, int pageIndex, int pageSize)
        {
            var filter = ShopShowConfigRepository.Filter.Where(x => x.IsShowOnShopList && x.ShowTakeOutProduct && x.MallID == mallID);
            if (commercialTypeId > 0)
            {
                filter &= ShopShowConfigRepository.Filter.Where(x => x.CommercialTypeId == commercialTypeId);
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                filter &= ShopShowConfigRepository.Filter.Where(x => x.ShopName.Contains(shopName));
            }
            if (blockID > 0)
            {
                filter &= ShopShowConfigRepository.Filter.Where(x => x.BlockID == blockID);
            }
            if (floor.HasValue)
            {
                filter &= ShopShowConfigRepository.Filter.Where(x => x.FloorList != null && x.FloorList.Any(t => t.FloorID == floor.Value));
            }
            if (serviceId > 0)
            {
                filter &= ShopShowConfigRepository.Filter.Where(x => x.ServiceId == serviceId);
            }
            var sort = ShopShowConfigRepository.Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
                ShopShowConfigRepository.Sort.Descending(x=>x.ShowOnShopListSortNum),
                ShopShowConfigRepository.Sort.Descending(x=>x.ShopID)
            });
            if (type != 0)
            {
                sort = ShopShowConfigRepository.Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
                  ShopShowConfigRepository.Sort.Descending(x=>x.SaleCount),
                  ShopShowConfigRepository.Sort.Descending(x=>x.ShopID)
            });
            }
            var project = ShopShowConfigRepository.Projection.Include(x => x.ShopID).Include(x => x.ShopName).Include(x => x.ShopLogo).Include(x => x.ShowOnShopListSortNum)
                .Include(x => x.SaleCount).Include(x => x.ShopAddr);
            return showConfigRep.GetList(filter, project, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
    }
}
