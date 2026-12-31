using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 获取单商品优惠
    /// </summary>
    public class ProductPormotionFactory
    {
        #region GetInstance

        private static Lazy<ProductPormotionFactory> _instance = new Lazy<ProductPormotionFactory>(() => new ProductPormotionFactory());
        public static ProductPormotionFactory GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        private static readonly Lazy<List<IProductPromotionService>> _lazyProductPromotionServices = new(() => GetServices());
        private static List<IProductPromotionService> productPromotionServices => _lazyProductPromotionServices.Value;


        /// <summary>
        /// 获取优惠信息展示
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="sModel"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public void GetProductPromotion(long mallID, List<ProductSModel> sModels, int version)
        {
            foreach (var service in productPromotionServices)
            {
                service.GetPromotion(mallID, sModels, version);
            }
        }

        /// <summary>
        /// 根据活动ID获取对应的商户
        /// </summary>
        /// <param name="refIds"></param>
        /// <param name="refType"></param>
        /// <returns></returns>
        public Tuple<bool, List<long>, List<long>> GetShopIdsByRefIds(List<long> refIds, RefType refType)
        {
            foreach (var service in productPromotionServices)
            {
                var res = service.GetShopIdsByRefIds(refIds, refType);
                if (res != null)
                {
                    return res;
                }
            }

            return null;
        }


        /// <summary>
        /// 获取优惠价格
        /// </summary>
        /// <param name="request"></param>
        /// <param name="outList"></param>
        public void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList)
        {
            foreach (var service in productPromotionServices)
            {
                service.GetExtendOutResult(request, outList);
            }
        }



        /// <summary>
        /// 获取所有服务
        /// </summary>
        /// <returns></returns>
        private static List<IProductPromotionService> GetServices()
        {
            var types = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.IsClass && t.GetInterfaces().Contains(typeof(IProductPromotionService)))
                .OrderBy(x=>x.GetCustomAttribute<PromotionOrderAttribute>()?.Order ?? int.MaxValue).ToList();
            List<IProductPromotionService> list = new List<IProductPromotionService>();
            foreach (var t in types)
            {
                var service = Activator.CreateInstance(t) as IProductPromotionService;
                list.Add(service);
            }
            return list;
        }
    }
}
