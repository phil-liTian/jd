using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.YTG.Request;
using ShoppingMall.ClientApp.ServiceModel.YTG.Response;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.YTG
{
    /// <summary>
    /// 颐堤港 商户相关
    /// </summary>
    public class YtgShoppingService
    {
        #region GetInstance
        private static Lazy<YtgShoppingService> _instance = new Lazy<YtgShoppingService>(() => new YtgShoppingService());

        public static YtgShoppingService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        #endregion


        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<YtgGetShopListModel>> GetList(YtgGetShopListRequest request)
        {
            if (request.MallID <= 0 || request.ShopIDList == null || request.ShopIDList.Count == 0)
            {
                return ResponseModel<List<YtgGetShopListModel>>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            var shopList = ShopShowConfigBusiness.GetInstance.Search(request.MallID, request.ShopIDList);
            var shopIds = shopList.Select(x => x.ShopID).ToList();
            if (shopIds.Count == 0)
            {
                return ResponseModel<List<YtgGetShopListModel>>.Success(new List<YtgGetShopListModel>());
            }
            var list = new List<YtgGetShopListModel>();
            //优惠券
            var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(request.MallID);
            var shops = shopList.Select(x => new ServiceModel.Response.ShopSearchM { ID = x.ShopID }).ToList();
            ProductService.GetInstance.SetShopDiscount(shops, request.MallID, couponListForShopIds);
            ProductService.GetInstance.GetSearchCondition(new ServiceModel.Request.ProductSearchRequest { MallID = request.MallID, PageIndex = 1, PageSize = 1, SortType = 1 }, out bool isPcl, out List<long> hideMapProductIds, out List<long> bannedShopIds, out List<ProductSource3TP> source3TPs);
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var item in shopList)
                {
                    var dto = new YtgGetShopListModel();
                    var shop = shops?.FirstOrDefault(x => x.ID == item.ShopID) ?? new ServiceModel.Response.ShopSearchM();
                    var tup = work.ProductRep.Search(work,request.MallID, isPcl, source3TPs, null, 1, 1, 3, null, null, new List<long> { item.ShopID });
                    dto.OnSaleCount = tup.Item2;
                    dto.ID = item.ShopID;
                    var shopShowConfig = shopList.FirstOrDefault(x => x.ShopID == item.ShopID) ?? new Entity.Other.ShopShowConfig();
                    dto.BusinessDesc = shopShowConfig.SubCommercialTypeName;
                    dto.FloorList = shopShowConfig.FloorList?.Select(x => new FloorModel
                    {
                        FloorName = x.FloorName,
                        DoorNo = x.DoorNo,
                    }).ToList() ?? new List<FloorModel>();
                    dto.Logo = shopShowConfig.ShopLogo;
                    dto.Name = shopShowConfig.ShopName;
                    dto.HavePromotion = dto.OnSaleCount>0?shop.HaveDiscount:false;
                    list.Add(dto);
                }
            }
            //排序
            list = (from a in request.ShopIDList
                    join b in list on a equals b.ID
                    select b).ToList();
            return ResponseModel<List<YtgGetShopListModel>>.Success(list);
        }
    }
}
