using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 昂捷
    /// </summary>
    public class RMISBusiness
    {
        #region GetInstance
        private static Lazy<RMISBusiness> _lazy = new Lazy<RMISBusiness>(() => { return new RMISBusiness(); });
        public static RMISBusiness GetInstance => _lazy.Value;
        private RMISBusiness() { }
        #endregion

        #region Init

        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }
        #endregion

        /// <summary>
        /// 获取指定sku对应的实际库存
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="skuCodes">sku编码集合</param>
        /// <returns>Dictionary<string, int>，string：skuID，int：剩余库存</returns>
        public Dictionary<string, int> GetGdsStores(long mallID, IEnumerable<string> skuCodes)
        {
            GetProductStoreRequest request = new GetProductStoreRequest()
            {
                strStoreId = RMIS_APIUtil.GetInstance.GetStoreID(mallID, MallConfigRep.GetByMallID),
                strGcode = string.Join(",", skuCodes),

                //Tag = new Tag()
                //{
                //    StoreId = RMIS_APIUtil.GetInstance.GetStoreID(mallID, MallConfigRep.GetByMallID),
                //    GdsCode = string.Join(",", skuCodes)
                //}
            };

            RMISResponse<List<GetProductStore>> response = RMIS_ProductService.GetInstance.GetGdsStoreInfo(mallID, request);
            if (!response.IsSuccess || response.ObjectData == null) { return new Dictionary<string, int>(); }

            Dictionary<string, int> skuDic = new Dictionary<string, int>(response.ObjectData.Count);
            foreach (var skuInfo in response.ObjectData)
            {
                skuDic.Add(skuInfo.strGcode, Convert.ToInt32(skuInfo.dQtty));
            }

            return skuDic;
        }
    }
}
