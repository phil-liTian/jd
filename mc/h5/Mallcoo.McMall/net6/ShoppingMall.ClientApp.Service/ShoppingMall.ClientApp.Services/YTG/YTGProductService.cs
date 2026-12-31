using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.YTG.Request;
using ShoppingMall.ClientApp.ServiceModel.YTG.Response;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.YTG
{
    /// <summary>
    /// 商品
    /// </summary>
    public class YTGProductService
    {
        #region GetInstance
        private static Lazy<YTGProductService> _instance = new Lazy<YTGProductService>(() => new YTGProductService());

        public static YTGProductService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        #endregion


        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="request"></param>
        /// <param name="sortType"></param>
        /// <returns></returns>
        public ResponseModel<List<YtgGetProductListModel>> GetProducts(YtgGetProductRequest request, int sortType)
        {
            if (request.MallID <= 0)
            {
                return ResponseModel<List<YtgGetProductListModel>>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            //获取禁用商户列表
            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopIdByMallId(request.MallID).ToList();
            //获取隐藏商品ID集合
            var hideMapProductIds = ProductBusiness.GetInstance.GetHideMapProductIds(request.MallID);
            List<Product> productList = new List<Product>();
            int skip = 0, take = request.PageSize;

            List<long> defaultProductIds = request.ProductIDList ?? new List<long>();

            using (UnitOfWork work = new UnitOfWork())
            {
                List<YtgGetProductListModel> models = new List<YtgGetProductListModel>();
                if (defaultProductIds.Count > 0)
                {
                    productList = work.ProductRep.GetList(request.MallID, 0, 1, defaultProductIds, null, banShopIds: bannedShopIds, hideMapProductIds: hideMapProductIds, 0, take).ToList();
                    //重新排序
                    productList = (from a in defaultProductIds
                                   join b in productList on a equals b.ID
                                   select b).ToList();
                    models = ConvertModel(work, request.MallID, productList);
                    if (models.Count == take)
                    {
                        return ResponseModel<List<YtgGetProductListModel>>.Success(models);
                    }
                }
                skip = 0;
                take = request.PageSize - models.Count;
                var _productList = new List<Product>();
                //获取30天内的累计销量
                if (sortType == 401)
                {
                    var productListCursor = work.ProductRep.GetList(request.MallID, 0, null, defaultProductIds, banShopIds: bannedShopIds, hideMapProductIds: hideMapProductIds);
                    var datastr = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");
                    _productList = (from a in productListCursor.AsNoTracking()
                                    join b in work.ProductSaleDailyRep.GetReadOnlyDbSet().AsNoTracking().Where(x => x.DateStr == datastr)
                                    on a.ID equals b.ProductID into c
                                    from d in c.DefaultIfEmpty()
                                    select new
                                    {
                                        product = a,
                                        salecount = d == null ? 0 : d.SaleQty
                                    }).OrderByDescending(x => x.salecount)
                                    .ThenByDescending(o => o.product.RankByMall)
                                    .ThenByDescending(o => o.product.Rank)
                                    .ThenByDescending(o => o.product.CreateTime)
                                    .Skip(skip).Take(take)
                                    .Select(x => x.product)
                                    .ToList();
                }
                else
                {
                    _productList = work.ProductRep.GetList(request.MallID, 0, sortType, null, defaultProductIds, banShopIds: bannedShopIds, hideMapProductIds: hideMapProductIds, skip, take).ToList();
                }
                productList = _productList;
                List<YtgGetProductListModel> modelList = ConvertModel(work, request.MallID, productList);
                models.AddRange(modelList);
                return ResponseModel<List<YtgGetProductListModel>>.Success(models);
            }
        }

        /// <summary>
        /// 获取商户商品
        /// </summary>
        /// <param name="request"></param>
        /// <param name="productCount"></param>
        /// <returns></returns>
        public ResponseModel<List<YtgGetShopProductModel>> GetShopProduct(YtgGetShopProductRequest request, int productCount = 3)
        {
            if (request.MallID <= 0 || request.ShopIDList == null || request.ShopIDList.Count == 0)
            {
                return ResponseModel<List<YtgGetShopProductModel>>.Error(Code.CodeEnum.Error, "参数错误");
            }
            var res = YtgShoppingService.GetInstance.GetList(new YtgGetShopListRequest
            {
                MallID = request.MallID,
                ShopIDList = request.ShopIDList,
            });
            if (res.Code != Code.CodeEnum.Success)
            {
                return ResponseModel<List<YtgGetShopProductModel>>.Error(res.Code, res.Message);
            }
            var shops = res.Data;
            var list = new List<YtgGetShopProductModel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var item in shops)
                {
                    var productList = work.ProductRep.GetList(request.MallID, item.ID, 1, null, null, banShopIds: null, hideMapProductIds: null, 0, productCount).ToList();
                    List<YtgGetProductListModel> modelList = ConvertModel(work, request.MallID, productList);
                    list.Add(new YtgGetShopProductModel
                    {
                        ShopInfo = item,
                        ProductList = modelList
                    });
                }
            }
            return ResponseModel<List<YtgGetShopProductModel>>.Success(list);
        }

        /// <summary>
        ///  实体转化
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallID"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        private List<YtgGetProductListModel> ConvertModel(UnitOfWork work, long mallID, List<Product> productList)
        {
            var modelList = new List<YtgGetProductListModel>();
            List<long> productIDs = productList.Select(x => x.ID).ToList();
            //获取商品对应的规格
            var specList = ProductBusiness.GetInstance.GetSpecListByProductIDs(work, productIDs).ToList();
            var specExpensesList = ProductBusiness.GetInstance.GetListByProductIDs(work, mallID, productIDs).ToList();
            //获取商品对应的会员权限
            var authList = ProductAuthBusiness.GetInstance.GetVipRights(work, productIDs, mallID);
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDs, PhotoType.ProductPhoto);
            foreach (var product in productList)
            {
                var model = new YtgGetProductListModel();
                model.ProductID = product.ID;
                model.ShopID = product.ShopID;
                model.ProductName = product.Name;
                model.SellingPoints = product.SellingPoints;
                //获取默认价格
                var specDefault = specList.Where(x => x.ProductID == product.ID).OrderByDescending(x => x.SaleCount).ThenByDescending(x => x.ID).FirstOrDefault();
                if (specDefault == null) { specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID); }
                var specExpensesDefault = specExpensesList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);
                model.Price = specExpensesDefault?.Price ?? 0;
                model.Points = specExpensesDefault?.Points ?? 0;

                model.OnlyMember = authList.Exists(x => x.MallID == mallID && x.ProductID == product.ID);
                model.Photo = photoList.FirstOrDefault(x => x.RID == product.ID && x.IsDefault)?.Url ?? "";
                modelList.Add(model);
            }

            return modelList;
        }
    }
}
