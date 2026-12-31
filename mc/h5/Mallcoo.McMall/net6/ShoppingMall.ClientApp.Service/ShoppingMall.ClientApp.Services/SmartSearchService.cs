using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 智能搜索服务
    /// </summary>
    public class SmartSearchService
    {
        #region 搜索

        /// <summary>
        /// 搜索，仅返回部分关键字段，用于快速检索
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="page"></param>
        /// <param name="categoryId"></param>
        /// <param name="typeId"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="pNameLike"></param>
        /// <param name="iCan"></param>
        /// <param name="myBonus"></param>
        /// <param name="sid"></param>
        /// <param name="miniIndex"></param>
        /// <param name="sourceType">来源 0 默认 1 餐饮</param>
        /// <returns></returns>
        public SmartSearchResponse SmartSearch(long mid, out int page, long? categoryId, int typeId,
            int pi = 1, int ps = 10, string pNameLike = null, bool iCan = false, decimal myBonus = 0, long? sid = null, bool miniIndex = false, DeliveryChannelType platform = 0,int sourceType=0)
        {
            SmartSearchResponse response = new SmartSearchResponse()
            {
                SearchList=new List<SearchSModel>()
            };
            List<SearchSModel> searchResult = new List<SearchSModel>();
            
            if ((sid.HasValue && sid.Value>0)==false && pi==1)
            {
                //当首页、分类搜索框内，且第一页搜索时，会模糊查询最多五个商户信息
                #region 模糊搜索商户信息

                var shopList= ShopBusiness.GetInstance.GetShopShowConfigList(mid, pNameLike, 1, 5);
                
                foreach (var shop in shopList)
                {
                    searchResult.Add(new SearchSModel() {
                        ID=shop.ShopID,
                        Name=shop.ShopName,
                        SearchResultType=SearchResultType.Shop
                    });
                }

                #endregion
            }
          
            using (UnitOfWork work = new UnitOfWork())
            {
                #region 搜索商品
                
                //ps = ps - searchResult.Count();//查询的商品数量需要减去商户的查询数量

                var list = ProductBusiness.GetInstance.GetList(work, mid, out page, categoryId, typeId, pi, ps, pNameLike, iCan, myBonus, sid, miniIndex,platform: platform, sourceType: sourceType);

                foreach (var product in list)
                {
                    var dto = new SearchSModel()
                    {
                        ID = product.ID,
                        Name = product.Name,
                        SearchResultType = SearchResultType.Product,
                        OnSaleStatus = OnSaleStatus.OnSale
                    };
                    if (product.PutawayEndTime.HasValue && product.PutawayEndTime.Value < DateTime.Now) {
                        dto.OnSaleStatus = OnSaleStatus.Offline;
                    }
                    searchResult.Add(dto);
                }

                #endregion
            }

            response.SearchList = searchResult;

            return response;
        }
        #endregion
    }
}
