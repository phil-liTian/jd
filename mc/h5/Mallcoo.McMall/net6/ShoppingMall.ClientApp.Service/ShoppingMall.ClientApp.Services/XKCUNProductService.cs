using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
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
    /// 享库存商品相关
    /// </summary>
    public class XKCUNProductService
    {

        #region GetInstance

        private static Lazy<XKCUNProductService> _instance = new Lazy<XKCUNProductService>(() => new XKCUNProductService());
        public static XKCUNProductService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        public ResponseModel<List<GetXKCUNProductsDto>> GetProductList(GetXKCUNProductsRequest request)
        {
            var result = new ResponseModel<List<GetXKCUNProductsDto>>();
            if (request.MallId <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            result.Data = new List<GetXKCUNProductsDto>();
            List<ProductSource3TP> ps3tpList = ProductSyncConfigBusiness.GetInstance.Get3TPsByMallID(request.MallId);
            if (!ps3tpList.Contains(ProductSource3TP.XKCUN))
            {
                return result;
            }
            var productIds = SuitShopBusiness.GetInstance.GetTargetIds(request.PrceId, request.CityId, request.AreaId, Enum.SuitShopType.XKCUN);
            if (productIds.Count == 0)
            {
                return result;
            }
            //获取商品列表 返回ProductSModel
            List<ProductSModel> products = GetProductSModel(productIds, request);
            
            //获取商品优惠种类
            GetProductPromotionCagetory(request.MallId, products);

            result.Data = ModelConverter.ConvertObject<List<ProductSModel>, List<GetXKCUNProductsDto>>(products);
            return result;
        }

        /// <summary>
        /// 获取商品信息数据
        /// </summary>
        /// <param name="productIds"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<ProductSModel> GetProductSModel(List<long> productIds, GetXKCUNProductsRequest request)
        {
            List<ProductSModel> products = new List<ProductSModel>();
            List<ProductSpec> specList = null;
            List<ProductSpecExpenses> specExpensesList = null;
            List<long> productIDs = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                products = XKCUNProductBusiness.GetInstance.GetProducts(work, request.MallId, productIds, request.SortType, request.PageIndex, request.PageSize);
                if (products.Count == 0)
                {
                    return products;
                }
                productIDs = products.Select(x => x.ID).ToList();

                //获取商品对应的规格
                specList = ProductBusiness.GetInstance.GetSpecListByProductIDs(work, productIDs).ToList();
                //获取商品对应的售价体系
                specExpensesList = ProductBusiness.GetInstance.GetListByProductIDs(work, request.MallId, productIDs).ToList();
            }

            //获取商品图片
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDs, PhotoType.ProductPhoto);
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(request.MallId) ?? new MallConfig();
            //商品信息拼接
            CovertData(products, specList, specExpensesList, photoList, mallConfig.HideMarkPrice);

            return products;
        }

        /// <summary>
        /// 商品信息拼接
        /// </summary>
        /// <param name="products"></param>
        /// <param name="specList"></param>
        /// <param name="specExpensesList"></param>
        /// <param name="photoList"></param>
        private void CovertData(List<ProductSModel> products, List<ProductSpec> specList, List<ProductSpecExpenses> specExpensesList, List<ShoppingMall.Entity.Photo> photoList, bool hideMarkPrice)
        {
            foreach (var product in products)
            {
                //默认图片
                var photo = photoList.FirstOrDefault(x => x.RID == product.ID && x.IsDefault);
                if (photo != null)
                {
                    product.PhotoDefault = ImageUtility.GetPhotoUrl(photo.Url);
                }

                //默认售价
                var specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID && x.IsDefault);
                if (specDefault == null) { specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID); }
                var specExpensesDefault = specExpensesList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);
                if (specExpensesDefault != null)
                {
                    product.MarketPrice = hideMarkPrice?0: specExpensesDefault.MarketPrice;
                    product.Price = specExpensesDefault.Price;
                    product.Bonus = specExpensesDefault.Points;
                }
            }
        }

        /// <summary>
        /// 获取商品的 优惠种类
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="products"></param>
        private void GetProductPromotionCagetory(long mallId, List<ProductSModel> products) {
            //优惠券
            var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(mallId);

            ProductService.GetInstance.GetProductPromotionCategory(couponListForShopIds ?? new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>(), products);

            //满减
            ProductService.GetInstance.GetProductMoneyOff(mallId, products, true);

            //拼团
            ProductService.GetInstance.GetProductGroupInfo(products);

            //分销推广
            ProductService.GetInstance.GetProducDisInfo(products);

            //勋章
            ProductService.GetInstance.GetProductMedalInfo(mallId,products);
        }
    }
}
