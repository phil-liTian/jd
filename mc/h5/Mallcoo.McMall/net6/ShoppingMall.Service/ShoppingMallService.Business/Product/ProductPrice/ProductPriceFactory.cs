using Mc.PayCenter.Enum.Std;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.Enum;
using ShoppingMall.Service.Repository.Model;
using ShoppingMall.ThirdParty.Service.Impl.TXGIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class ProductPriceFactory
    {
        #region GetInstance

        private static Lazy<ProductPriceFactory> _instance = new Lazy<ProductPriceFactory>(() => new ProductPriceFactory());
        public static ProductPriceFactory GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private static readonly Lazy<List<IProductPriceService>> _lazyProductPriceServices = new(() => GetServices());
        private static List<IProductPriceService> productPriceServices => _lazyProductPriceServices.Value;

        public List<Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>> GetProductPrice(List<ProductRepModel> products, long mallId, List<long> productIds)
        {
            var list = new List<Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>>();
            foreach (var service in productPriceServices)
            {
                list.Add(service.GetProductPrice(products, mallId, productIds));
            }
            return list;
        }

        public Tuple<List<ProductPriceDTO>, List<PromotionDTO>> GetProductPriceDto(long productId, List<Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>> priceTupleList)
        {

            var list = new List<ProductPriceDTO>();
            var promotinList = new List<PromotionDTO>();
            foreach (var service in productPriceServices)
            {
                foreach (var tuple in priceTupleList)
                {
                    var priceDtoList = service.GetPriceList(productId, tuple.Item1, tuple.Item2);
                    if (priceDtoList?.Count > 0)
                    {
                        list.AddRange(priceDtoList);
                    }
                    PromotionDTO promotionDTO = service.GetPrmotionCategory(productId, tuple.Item1, tuple.Item2);
                    if (promotionDTO != null)
                    {
                        promotinList.Add(promotionDTO);
                    }
                }
            }
            return new Tuple<List<ProductPriceDTO>, List<PromotionDTO>>(list, promotinList);

        }

        /// <summary>
        /// 获取所有服务
        /// </summary>
        /// <returns></returns>
        public static List<IProductPriceService> GetServices()
        {
            var types = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.IsClass && t.GetInterfaces().Contains(typeof(IProductPriceService)));
            List<IProductPriceService> list = new List<IProductPriceService>();
            foreach (var t in types)
            {
                var service = Activator.CreateInstance(t) as IProductPriceService;
                list.Add(service);
            }
            return list;
        }
    }
}
