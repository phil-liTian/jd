using EmitMapper;
using MallCoo.Framework.MongoDB;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Util;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopService
    {
        private readonly ShopRepo shopRepo;
        private readonly MallRepo mallRepo;
        private readonly PromotionRepo promotionRepo;
        private readonly FavoriteRepo favoriteRepo;
        private readonly LaudRepo laudRepo;
        private readonly MallConfigRepo mcRepo;
        private readonly ShopPromotionRepo shopPRepo;
        private readonly ShopGrouponRepo shopGRepo;
        private readonly TuanOfferRepo tuanOfferRepo;
        private readonly ShopQueueConfigRepo shopQueueConfigRepo;
        private readonly ShopConfigRepo shopConfigRepo;
        private readonly ShopActivityRepo shopActivityRepo;

        /// <summary>
        /// 收藏列表按 CreateTime 倒序
        /// </summary>
        private const int FavouriteListOrderByCreateTimeDesc = 1;

        public ShopService(ShopRepo shopRepo, MallRepo mallRepo, PromotionRepo promotionRepo, FavoriteRepo favoriteRepo, LaudRepo laudRepo, MallConfigRepo mcRepo, ShopPromotionRepo shopPRepo, ShopGrouponRepo shopGRepo, TuanOfferRepo tuanOfferRepo, ShopQueueConfigRepo shopQueueConfigRepo, ShopConfigRepo shopConfigRepo, ShopActivityRepo shopActivityRepo)
        {
            this.shopRepo = shopRepo;
            this.mallRepo = mallRepo;
            this.promotionRepo = promotionRepo;
            this.favoriteRepo = favoriteRepo;
            this.laudRepo = laudRepo;
            this.mcRepo = mcRepo;
            this.shopPRepo = shopPRepo;
            this.shopGRepo = shopGRepo;
            this.tuanOfferRepo = tuanOfferRepo;
            this.shopQueueConfigRepo = shopQueueConfigRepo;
            this.shopConfigRepo = shopConfigRepo;
            this.shopActivityRepo = shopActivityRepo;
        }

        #region 商户列表

        public async Task<List<Mc.MallcooPay.Service.ContractModel.MPayShopModel>> GetMpayData(long MallID, List<long> shopIdList, long source = 1)
        {
            try
            {
                //获取是否支持买单
                var temp = await Mc.MallcooPay.Service.Client.ServiceClient.GetInstance.GetMPayShopList(
                    new MallcooPay.Service.ContractModel.GetMPayShopListRequest
                    {
                        MallID = MallID,
                        ShopIDList = shopIdList,
                        Source = (int)source
                    });
                if (temp.Code == 1)
                {
                    return temp.Data;
                }
            }
            catch (Exception e)
            { }
            return null;
        }
        #region 列表
        /// <summary>
        /// 商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopListResponse> GetList(GetShopListRequest request)
        {
            GetShopListResponse result = new GetShopListResponse();
            result.Data = new GetShopListModel();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //商户列表总条数
            var list = await shopRepo.GetList(mallID: request.MallID, key: request.Key, blockID: request.BlockID, floorID: request.FloorID, commercialTypeID: request.CategoryID, orderField: request.OrderField, pageIndex: request.PageIndex, pageSize: request.PageSize, tag: request.Tag);
            List<ShopModel> shopCMList = new List<ShopModel>();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    var shopModel = GetData(item);
                    shopCMList.Add(shopModel);
                }
                //获取是否支持买单
                // TODO 20210923 临时取消买单入口
                //var shopIdList = shopCMList.Select(it => it.ID).ToList();
                //var data = await GetMpayData(request.MallID, shopIdList);
                //if (data != null)
                //{
                //    shopCMList.ForEach(it => {
                //        it.HasResv = data.FirstOrDefault(p => p.ShopID == it.ID)?.IsActive == true;
                //        it.ResvDes = "";
                //    });
                //}
                result.Data.ShopList = shopCMList;
            }

            //商场配置信息（是否有地图）
            var resMC = await mcRepo.GetByMallID(request.MallID);
            if (resMC != null)
            {
                var mcList = resMC.ProductModuleList;
                if (mcList != null)
                {
                    for (int i = 0; i < mcList.Count; i++)
                    {
                        if (mcList[i].ModuleCode == "Map")
                        {
                            result.Data.HasMap = true;
                        }
                    }
                }
            }

            return result;
        }

        public async Task<GetFoodListResponse> GetFoodList(GetFoodListRequest request)
        {
            GetFoodListResponse result = new GetFoodListResponse();
            result.Data = new GetFoodListModel();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //商户列表总条数

            //默认排序 - 权重>有订座>有排号>字母顺序（从A到Z）
            List<Shop> list = null;
            List<ShopQueueConfig> shopqueueconfiglist = null;
            List<FoodOrderModel> allFoodList = null;
            if (request.OrderField == 1)
            {
                list = await shopRepo.GetList(mallID: request.MallID, key: request.Key, orderField: request.OrderField, pageIndex: 1, pageSize: 0, subCommercialTypeID: request.SubCategoryID, SubCommercialTypeIDList: request.CuisineList, isFoodDefaultOrder: true);
                var shopIDs = list.Select(m => m.ID);
                shopqueueconfiglist = await shopQueueConfigRepo.GetListAsync(x => shopIDs.Contains(x.ShopID) && x.Status == Status.Normal);//开通排号的商户
                allFoodList = ObjectMapperManager.DefaultInstance.GetMapper<List<Shop>, List<FoodOrderModel>>().Map(list);
                foreach (var item in allFoodList)
                {
                    if (shopqueueconfiglist.Select(m => m.ShopID).Contains(item.ID))
                        item.HasLineUp = true;
                }

                allFoodList = allFoodList.OrderByDescending(m => m.Rank)
                    .ThenByDescending(m => m.HasReservation)
                    .ThenByDescending(m => m.HasLineUp)
                    .ThenBy(m => m.PinYin)
                    .Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();

                list = ObjectMapperManager.DefaultInstance.GetMapper<List<FoodOrderModel>, List<Shop>>().Map(allFoodList);
            }
            else
            {
                list = await shopRepo.GetList(mallID: request.MallID, key: request.Key, orderField: request.OrderField, pageIndex: request.PageIndex, pageSize: request.PageSize, subCommercialTypeID: request.SubCategoryID, SubCommercialTypeIDList: request.CuisineList);
            }

            List<FoodListModel> shopCMList = new List<FoodListModel>();

            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    var shopModel = ModelConverter.ConvertObject<Shop, FoodListModel>(item); //GetData(item);

                    shopModel.FloorNameExt = item.ShopFloorList != null && item.ShopFloorList.Count > 0 ? string.Join(",", item.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray()) : "";

                    shopModel.DoorNoExt = item.ShopFloorList != null && item.ShopFloorList.Count > 0 ? string.Join(",", item.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray()) : "";
                    shopModel.OpStatus = item.OpStatus.GetDesc();

                    string address = (!string.IsNullOrWhiteSpace(item.BlockName) ? item.BlockName + "/" : "");
                    if (item.ShopFloorList != null && item.ShopFloorList.Count > 0)
                    {
                        if (item.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray().Length == 1 || item.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray().Length == 1)
                        {
                            address += (!string.IsNullOrWhiteSpace(shopModel.FloorNameExt) ? shopModel.FloorNameExt + " " : "") + " " + (!string.IsNullOrWhiteSpace(shopModel.DoorNoExt) ? shopModel.DoorNoExt + "/" : "");
                        }
                        else
                        {
                            foreach (var f in item.ShopFloorList)
                            {
                                address += (!string.IsNullOrWhiteSpace(f.FloorName) ? f.FloorName + " " : "") + " " + (!string.IsNullOrWhiteSpace(f.DoorNo) ? f.DoorNo + "/" : "");
                            }
                        }
                    }

                    //以/结尾时，则去掉/
                    address = address.Trim();
                    if (address.Length > 0 && address[address.Length - 1] == '/')
                    {
                        address = address.Substring(0, address.Length - 1);
                    }

                    shopModel.AddressExt = address;


                    //shopModel.PraiseSum = (int)(await laudRepo.GetLaudCount(item.ID, request.MallID, LaudType.Shop));

                    //卡优惠信息
                    //到结束时间则不展示卡优惠信息相关
                    if (!shopModel.PromotionEndTime.HasValue || shopModel.PromotionEndTime >= DateTime.Now)
                    {
                        if (!string.IsNullOrEmpty(shopModel.PromotionInfo))
                        {
                            shopModel.PromotionInfo = shopModel.PromotionInfo.Replace("\r\n", "<br />");
                        }
                    }
                    else
                    {
                        shopModel.PromotionInfo = "";
                    }

                    shopCMList.Add(shopModel);
                }

                result.Data.FoodList = shopCMList;
            }

            //商场配置信息（是否有地图、是否有餐饮）
            var resMC = await mcRepo.GetByMallID(request.MallID);
            if (resMC != null)
            {
                var mcList = resMC.ProductModuleList;
                if (mcList != null)
                {
                    for (int i = 0; i < mcList.Count; i++)
                    {
                        if (mcList[i].ModuleCode == "Map")
                        {
                            result.Data.HasMap = true;
                        }
                        if (mcList[i].ModuleCode == "Restaurant")
                        {
                            result.Data.HasFood = true;
                        }
                    }
                }
            }

            return result;
        }
        #endregion

        #region 关键字搜索
        /// <summary>
        /// 关键字搜索
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<GetShopListSearchResponse> GetListSearch(GetShopListRequest request)
        {
            GetShopListSearchResponse result = new GetShopListSearchResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var searchRes = await shopRepo.GetList(mallID: request.MallID, key: request.Key, pageIndex: request.PageIndex, pageSize: request.PageSize);
            List<ShopSearchModel> shopCMList = new List<ShopSearchModel>();
            if (searchRes != null && searchRes.Count > 0)
            {
                foreach (var item in searchRes)
                {
                    var shopModel = GetData(item);
                    shopCMList.Add(new ShopSearchModel()
                    {
                        ID = shopModel.ID,
                        Name = shopModel.Name,
                        SubCommercialTypeName = shopModel.SubCommercialTypeName,
                        BlockID = item.BlockID,
                        BlockName = item.BlockName,
                        //FloorName = shopModel.a //item.ShopFloorList != null && item.ShopFloorList.Count > 0 ? item.ShopFloorList[0].FloorName : "",
                        //DoorNo = item.DoorNo
                        AddressExt = shopModel.AddressExt
                    });
                    //searchRes.ForEach(t => shopCMList.Add(new ShopSearchModel()
                    //{
                    //    ID = t.ID,
                    //    Name = t.Name,
                    //    SubCommercialTypeName = t.SubCommercialTypeName,
                    //    BlockID = t.BlockID,
                    //    //TODO楼层 FloorID = t.ShopFloorList[0].FloorID
                    //}));
                }
                result.Data = shopCMList;
                return result;
            }
            return result;
        }



        #endregion

        #region 商户街区、楼层
        /// <summary>
        /// 商户街区、楼层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBlockAndFloorResponse> GetBlockAndFloor(GetBlockAndFloorRequest request)
        {
            GetBlockAndFloorResponse result = new GetBlockAndFloorResponse();
            result.Data = new BlockAndFloorModel();
            result.Data.BlockList = new List<BlockModel>();
            result.Data.FloorList = new List<FloorModel>();
            result.Data.AllBFloorList = new List<FloorModel>();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //获取商场数据
            var res = await mallRepo.GetAsync(request.MallID);
            List<BlockModel> blockList = new List<BlockModel>();
            List<FloorModel> floorList = new List<FloorModel>();
            if (res != null)
            {
                Func<List<Entity.Floor>, List<FloorModel>> facFloorCMList = (enlist) =>
                {
                    var list = new List<FloorModel>();
                    if (enlist != null)
                    {
                        enlist = enlist.Where(x => x.IsHaveShop == true).ToList();
                        enlist.ForEach(t => list.Add(new FloorModel()
                        {
                            ID = t.ID,
                            Name = t.Name,
                            Tag = t.Tag
                        }));
                    }

                    return list;
                };
                //判断是否有街区，如果有街区，则只需展示街区即可（街区里包含楼层）
                if (res.BlockList != null && res.BlockList.Count > 0)
                {
                    res.BlockList.FindAll(x => x.FloorList != null).ForEach(t => blockList.Add(new BlockModel()
                    {
                        ID = t.ID,
                        Name = t.Name,
                        Description = t.Description,
                        FloorList = facFloorCMList(t.FloorList),
                    }));
                }
                else//否则展示楼层
                {
                    if (res.FloorList != null && res.FloorList.Count > 0)
                    {
                        res.FloorList.Where(x => x.IsHaveShop == true).OrderByDescending(t => t.ID).ToList().ForEach(t => floorList.Add(new FloorModel()
                        {
                            ID = t.ID,
                            Name = t.Name,
                            Tag = t.Tag
                        }));
                    }
                }
            }

            //汇总全部楼层
            var allBFloorList = new List<FloorModel>();
            //不管楼层是否在街区中
            if (res.FloorList != null && res.FloorList.Count > 0)
            {
                res.FloorList.Where(x => x.IsHaveShop == true).OrderByDescending(t => t.ID).ToList().ForEach(t => allBFloorList.Add(new FloorModel()
                {
                    ID = t.ID,
                    Name = t.Name,
                    Tag = t.Tag
                }));
            }
            /*
            //生成街区全部汇总楼层
            foreach (var b in blockList)
            {
                if (b.FloorList != null && b.FloorList.Count > 0)
                {
                    foreach (var f in b.FloorList)
                    {
                        if (allBFloorList.Exists(t => t.ID == f.ID) == false)
                        {//不存在才添加进去
                            allBFloorList.Add(f);
                        }
                    }
                }
            }*/

            result.Data.BlockList = blockList;
            result.Data.FloorList = floorList;
            result.Data.AllBFloorList = allBFloorList;
            return result;
        }

        /// <summary>
        /// 商户街区
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBlockResponse> GetBlock(GetBlockAndFloorRequest request)
        {
            GetBlockResponse result = new GetBlockResponse();
            result.Data = new List<BlockModel>();
            //获取商场数据
            var res = await mallRepo.GetAsync(request.MallID);
            List<BlockModel> blockList = new List<BlockModel>();
            if (res != null)
            {
                //判断是否有街区，如果有街区，则显示
                if (res.BlockList != null && res.BlockList.Count > 0)
                {
                    res.BlockList.ForEach(t => blockList.Add(new BlockModel()
                    {
                        ID = t.ID,
                        Name = t.Name,
                        Description = t.Description
                    }));
                }
            }
            result.Data = blockList;
            return result;
        }

        #endregion

        #region 搜索列表
        /// <summary>
        /// 商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopListResponse> GetFavouriteLists(GetFavouriteListRequest request)
        {
            GetShopListResponse result = new GetShopListResponse();
            result.Data.ShopList = new List<ShopModel>();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //商户列表总条数
            var list = await shopRepo.GetList(mallID: request.MallID, pageIndex: request.PageIndex, pageSize: request.PageSize);
            List<ShopModel> shopCMList = new List<ShopModel>();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    //TODO楼层
                    item.ShopFloorList = new List<Entity.ShopFloor>()
                    {
                        new Entity.ShopFloor()
                        {
                            FloorID=1,
                            FloorName="1楼"
                        }
                    };
                    shopCMList.Add(GetData(item));
                }
                result.Data.ShopList = shopCMList;
            }
            return result;
        }
        #endregion

        #region 收藏列表
        public async Task<GetShopListResponse> GetFavouriteList(GetFavouriteListRequest request)
        {
            GetShopListResponse result = new GetShopListResponse();
            result.Data = new GetShopListModel();
            result.Data.ShopList = new List<ShopModel>();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //收藏列表。OrderField=1 时按收藏时间倒序，分页在排序之后
            var orderByCreateTimeDesc = request.OrderField == FavouriteListOrderByCreateTimeDesc;
            var favorites = orderByCreateTimeDesc
                ? await favoriteRepo.GetListAsync(x => x.UID == request.UserID && x.Type == request.Type && x.MallID == request.MallID, includeFieldExp: t => new { t.RID }, sortExp: t => t.CreateTime, sortType: SortType.Descending, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize)
                : await favoriteRepo.GetListAsync(x => x.UID == request.UserID && x.Type == request.Type && x.MallID == request.MallID, includeFieldExp: t => new { t.RID }, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var favList = favorites.Select(t => t.RID).ToList();

            //收藏的商户列表
            //var shopList = await shopRepo.GetListAsync(t => favList.Contains(t.ID), projection);
            var shopList = await shopRepo.GetListByFavorite(request.MallID, favList);
            if (orderByCreateTimeDesc && shopList != null && shopList.Count > 0)
            {
                var shopMap = shopList.ToDictionary(s => s.ID);
                shopList = new List<Shop>();
                foreach (var rid in favList)
                {
                    if (shopMap.TryGetValue(rid, out var shop))
                    {
                        shopList.Add(shop);
                    }
                }
            }
            var sList = new List<ShopModel>();
            if (shopList != null && shopList.Count > 0)
            {
                foreach (var item in shopList)
                {
                    var shopModel = GetData(item);
                    shopModel.PraiseSum = (int)(await shopRepo.GetPraiseSum(item.ID));
                    sList.Add(shopModel);
                }
            }
            result.Data.ShopList = sList;

            //商场配置信息（是否有地图）
            var resMC = await mcRepo.GetByMallID(request.MallID);
            if (resMC != null)
            {
                var mcList = resMC.ProductModuleList;
                if (mcList != null)
                {
                    for (int i = 0; i < mcList.Count; i++)
                    {
                        if (mcList[i].ModuleCode == "Map")
                        {
                            result.Data.HasMap = true;
                        }
                    }
                }
            }

            return result;
        }
        #endregion

        #endregion

        #region 商户详情

        /// <summary>
        /// 获取商户的ShopType
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<ShopType>> GetByID(long mid, long sid)
        {
            ResponseModel<ShopType> response = new ResponseModel<ShopType>();
            if (mid <= 0 || sid <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            var item = await shopRepo.GetByMallIDAndShopID(mid, sid);
            if (item == null)
            {
                response.Code = CodeEnum.ShopNotNormal.GetValue();
                response.Message = CodeEnum.ShopNotNormal.GetDesc();
                return response;
            }
            response.Data = item.ShopType;
            return response;
        }

        #region 详情
        /// <summary>
        /// 商户详情
        /// </summary>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<GetShopResponse> GetByMallIDAndShopID(GetShopRequest request)
        {
            GetShopResponse result = new GetShopResponse();
            //result.Data = new ShopModel();
            //result.Data.ProList = new List<ProData>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var item = await shopRepo.GetByMallIDAndShopID(request.MallID, request.ID);
            if (item == null)
            {
                result.Code = CodeEnum.ShopNotNormal.GetValue();
                result.Message = CodeEnum.ShopNotNormal.GetDesc();
                return result;
            }
            result.Data = GetData(item);
            var shopIdList = new List<long> { request.ID };
            //TODO20210923 临时取消买单入口
            var list = await GetMpayData(request.MallID, shopIdList, request.Source);
            if (list != null)
            {
                var data = list.FirstOrDefault();
                result.Data.HasResv = data?.IsActive == true;
                result.Data.MallcooPayHomeUrl = data?.MallcooPayHomeUrl;
                result.Data.ResvDes = "";
            }
            //if (item != null)
            //{
            //    ////TODO楼层
            //    //item.ShopFloorList = new List<Entity.ShopFloor>()
            //    //    {
            //    //        new Entity.ShopFloor()
            //    //        {
            //    //            FloorID=1,
            //    //            FloorName="1楼"
            //    //        }
            //    //    };
            //}

            //优惠
            //List<ProData> proList = new List<ProData>();
            //var resPro = await promotionRepo.GetList(mallID: request.MallID, type: Enum.PromotionUsedForType.Promotion, shopID: request.ID, categoryID: null, subCategoryID: null);
            //if (resPro != null && resPro.Count > 0)
            //{
            //    foreach (var pro in resPro)
            //    {
            //        resPro.ForEach(t => proList.Add(new ProData()
            //        {
            //            ID = t.ID,
            //            Name = t.Name,
            //            Type = ShopPromotionType.Promotion,
            //            Time = t.StartTime.ToString("yyyy-MM-dd") + "-" + t.EndTime.ToString("yyyy-MM-dd")
            //        }));
            //    }
            //}
            //result.Data.ProList = proList;

            //商场配置信息（是否有地图）
            var resMC = await mcRepo.GetByMallID(request.MallID);
            if (resMC != null)
            {
                var mcList = resMC.ProductModuleList;
                if (mcList != null)
                {
                    for (int i = 0; i < mcList.Count; i++)
                    {
                        if (mcList[i].ModuleCode == "Map")
                        {
                            result.Data.HasMap = true;
                        }
                    }
                }
            }
            //商户分享
            var mall = await mallRepo.GetAsync(x => x.ID == item.MallID);
            var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == item.ID && x.Status != Status.Deleted);
            if (shopconfig != null)
            {
                result.Data.STitle = string.IsNullOrEmpty(shopconfig.WeixinRelay.Title) ? item.Name + "（" + mall.Name + "）" : shopconfig.WeixinRelay.Title;
                result.Data.SContent = string.IsNullOrEmpty(shopconfig.WeixinRelay.Content) ? item.Desc : shopconfig.WeixinRelay.Content;
                result.Data.SPhoto = string.IsNullOrEmpty(shopconfig.WeixinRelay.Photo) ? item.Logo : shopconfig.WeixinRelay.Photo;
            }
            else
            {
                result.Data.STitle = item.Name + "（" + mall.Name + "）";
                result.Data.SContent = item.Desc;
                result.Data.SPhoto = item.Logo;
            }
            result.Data.MallName = mall.Name;

            return result;
        }
        #endregion

        /// <summary>
        /// 根据ShopID获取BlockID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long?> GetBlockIDByShopID(GetShopRequest request)
        {
            long? block = null;
            var item = await shopRepo.GetByMallIDAndShopID(request.MallID, request.ID);
            if (item != null)
            {
                block = item.BlockID;
            }
            return block;
        }
        #endregion

        private ShopModel GetData(Shop shop)
        {
            var model = new ShopModel();

            int? floorid = null;
            if ((shop.ShopFloorList != null && shop.ShopFloorList.Count > 0))
            {
                floorid = shop.ShopFloorList[0].FloorID;
            }

            //var model = new ShopModel();

            model.ID = shop.ID;
            model.Address = shop.Address;
            model.Name = shop.Name;
            model.CommercialTypeID = shop.CommercialTypeID;
            model.CommercialTypeName = shop.CommercialTypeName;
            model.SubCommercialTypeName = shop.SubCommercialTypeName;
            model.ShopType = shop.ShopType;
            model.BlockName = shop.BlockName;
            model.PinYin = shop.PinYin;
            //FloorID=null,
            model.FloorID = floorid;//((shop.ShopFloorList != null && shop.ShopFloorList.Count > 0) ? shop.ShopFloorList[0].FloorID: null),
            model.FloorName = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorName : "";
            model.FloorNameExt = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? string.Join(",", shop.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray()) : "";
            model.Corner = shop.Corner;
            model.ConerColor = shop.ConerColor;
            model.Tag = (shop.TagList != null && shop.TagList.Count > 0) ? string.Join(",", shop.TagList) : "";
            model.Photo = shop.Photo;
            model.Logo = shop.Logo;
            model.Desc = !string.IsNullOrEmpty(shop.Desc) ? shop.Desc.Replace("\r\n", "<br>") : "";

            model.DoorNo = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].DoorNo : "";
            model.DoorNoExt = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? string.Join(",", shop.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray()) : "";
            model.Telphone = shop.Telphone;
            model.TelphoneList = shop.TelphoneList;
            //兼容老版本的电话号码
            if (model.TelphoneList == null || model.TelphoneList.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(model.Telphone))
                {
                    if (model.TelphoneList == null)
                    {
                        model.TelphoneList = new List<TelPhone>();
                    }

                    var telArray = model.Telphone.Split('/');
                    foreach (var tel in telArray)
                    {
                        model.TelphoneList.Add(new TelPhone()
                        {
                            Phone = tel
                        });
                    }
                }
            }
            model.ShopMode = shop.ShopMode;
            model.PerCost = shop.PerCost;
            model.BusinessHours = shop.BusinessHours;

            model.HasGroupon = shop.HasGroupon;

            model.HasPromotion = shop.HasPromotion;
            model.HasActivity = shop.HasActivity;
            model.OpStatus = shop.OpStatus > 0 ? shop.OpStatus.GetDesc() : "";
            model.HasGift = shop.HasGift;
            //到结束时间则不展示卡优惠信息相关
            if (!shop.PromotionEndTime.HasValue || shop.PromotionEndTime >= DateTime.Now)
            {
                model.PromotionEndTime = shop.PromotionEndTime;
                if (!string.IsNullOrEmpty(shop.PromotionInfo))
                {
                    model.PromotionInfo = shop.PromotionInfo.Replace("\r\n", "<br />");
                }
            }

            string address = (!string.IsNullOrWhiteSpace(model.BlockName) ? model.BlockName + "/" : "");
            if (shop.ShopFloorList != null && shop.ShopFloorList.Count > 0)
            {
                if (shop.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray().Length == 1 || shop.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray().Length == 1)
                {
                    address += (!string.IsNullOrWhiteSpace(model.FloorNameExt) ? model.FloorNameExt + " " : "") + " " + (!string.IsNullOrWhiteSpace(model.DoorNoExt) ? model.DoorNoExt + "/" : "");
                }
                else
                {
                    foreach (var f in shop.ShopFloorList)
                    {
                        address += (!string.IsNullOrWhiteSpace(f.FloorName) ? f.FloorName + " " : "") + " " + (!string.IsNullOrWhiteSpace(f.DoorNo) ? f.DoorNo + "/" : "");
                    }
                }
            }

            //以/结尾时，则去掉/
            address = address.Trim();
            if (address.Length > 0 && address[address.Length - 1] == '/')
            {
                address = address.Substring(0, address.Length - 1);
            }

            model.AddressExt = address;
            model.Photos = shop.Photos;
            model.IsSupportCarousel = shop.IsSupportCarousel;
            model.CarouselFrequency = shop.CarouselFrequency;


            return model;
        }

        #region 商户详情展示最新的团购和优惠

        /// <summary>
        /// XGZD 定制：优惠仅展示一级分类为“会员礼遇”的数据
        /// </summary>
        private const string XgzdPromotionCategoryName = "会员礼遇";

        /// <summary>
        /// 商户详情展示最新的团购和优惠
        /// </summary>
        /// <param name="shopRequest"></param>
        /// <returns></returns>
        public Task<PGResponse> GetPG_ByShop(GetShopRequest shopRequest)
        {
            return GetPG_ByShopCore(shopRequest, null);
        }

        /// <summary>
        /// XGZD 定制：商户详情展示最新的团购和优惠（优惠仅展示一级分类为“会员礼遇”的数据）
        /// </summary>
        /// <param name="shopRequest"></param>
        /// <returns></returns>
        public Task<PGResponse> GetPG_ByShop_XGZD(GetShopRequest shopRequest)
        {
            return GetPG_ByShopCore(shopRequest, XgzdPromotionCategoryName);
        }

        /// <summary>
        /// 商户详情展示最新的团购和优惠
        /// </summary>
        /// <param name="shopRequest"></param>
        /// <param name="promotionCategoryName">优惠一级分类名称，为空时不限制分类</param>
        /// <returns></returns>
        private async Task<PGResponse> GetPG_ByShopCore(GetShopRequest shopRequest, string? promotionCategoryName)
        {
            PGResponse response = new PGResponse();
            response.Data = new PGModelIndex();
            // 20260508改为只查询进行中且启用且列表中展示的活动
            #region 获取该商户对应的所有优惠信息（即将开始和正在进行中的）
            if (shopRequest == null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            var pIDList = await shopPRepo.GetShopPIDList(shopRequest.MallID, shopRequest.ID);
            if (pIDList != null && pIDList.Count > 0)
            {
                var promoList = await promotionRepo.GetPromotionList(shopRequest.MallID, pIDList.ToList(), PromotionUsedForType.Promotion, promotionCategoryName);
                if (promoList != null && promoList.Count > 0)
                {
                    response.Data.PModelList = new List<PModel>();
                    foreach (var promo in promoList)
                    {
                        response.Data.PModelList.Add(new PModel()
                        {
                            ID = promo.ID,
                            Photo = !string.IsNullOrWhiteSpace(promo.PhotoForList) ? promo.PhotoForList : promo.Photo,
                            Name = promo.Name,
                            StartTime = promo.StartTime,
                            EndTime = promo.EndTime,
                            TimeShow = string.Format("{0}-{1}", promo.StartTime.ToString("yyyy.MM.dd"), promo.EndTime.ToString("yyyy.MM.dd")),
                            HeadImage = promo.Photo
                        });
                    }
                }
            }
            #endregion
            #region 获取该商户对应的所有活动信息（即将开始和正在进行中的）
            var aIDList = await shopActivityRepo.GetActivityIDList(shopRequest.MallID, shopRequest.ID);
            if (aIDList != null && aIDList.Count > 0)
            {
                var aList = await promotionRepo.GetPromotionList(shopRequest.MallID, aIDList.ToList(), PromotionUsedForType.Activity);
                if (aList != null && aList.Count > 0)
                {
                    response.Data.AModelList = new List<PModel>();
                    foreach (var acti in aList)
                    {
                        response.Data.AModelList.Add(new PModel()
                        {
                            ID = acti.ID,
                            Photo = !string.IsNullOrWhiteSpace(acti.PhotoForList) ? acti.PhotoForList : acti.Photo,
                            Name = acti.Name,
                            StartTime = acti.StartTime,
                            EndTime = acti.EndTime,
                            TimeShow = string.Format("{0}-{1}", acti.StartTime.ToString("yyyy.MM.dd"), acti.EndTime.ToString("yyyy.MM.dd")),
                            HeadImage = acti.Photo
                        });
                    }
                }
            }
            #endregion
            #region 获取该商户对应的所有团购信息（即将开始和正在进行中的）
            var gIDList = await shopGRepo.GetShopGIDList(shopRequest.MallID, shopRequest.ID);
            if (gIDList != null && gIDList.Count > 0)
            {
                var tuanOfferList = await tuanOfferRepo.GetTuanOfferList(shopRequest.MallID, gIDList.ToList());

                if (tuanOfferList != null && tuanOfferList.Count > 0)
                {
                    response.Data.GModelList = new List<GModel>();
                    foreach (var tuan in tuanOfferList)
                    {
                        var tuanModel = new GModel()
                        {
                            ID = tuan.ID,
                            Photo = !string.IsNullOrEmpty(tuan.SmallImage) ? tuan.SmallImage : tuan.BigImage,
                            Name = tuan.Name,
                            MarketPrice = (double)tuan.MarketPrice,
                            Price = (double)tuan.Price,
                            BeginTime = ConvertDateTimeInt(tuan.BeginTime),
                            EndTime = ConvertDateTimeInt(tuan.EndTime),
                            Stock = tuan.Stock,
                            TotalSaled = tuan.Saled,
                            IsHidePresetBuy = tuan.IsHidePresetBuy,
                            IsAllowScoreDeduct = tuan.IsAllowScoreDeduct,
                            IsAllowDynamicDeduct = tuan.IsAllowDynamicDeduct,
                            TuanPayAmount = tuan.TuanPayAmount,
                            TuanPayScore = tuan.TuanPayScore,
                            GroupPayAmount = tuan.GroupPayAmount,
                            GroupPayScore = tuan.GroupPayScore,
                            GroupMasterPayAmount = tuan.GroupMasterPayAmount,
                            GroupMasterPayScore = tuan.GroupMasterPayScore,
                            IsCompatFullScore = tuan.IsAllowDynamicDeduct.HasValue,
                            MemberCardDiscountParams = new MemberCardDiscountEntity()
                            {
                                IsOpenMemberLevelDiscount = tuan.IsOpenMemberLevelDiscount,
                                MallCardDiscount = Mc.Util.ModelConverter.ConvertObject<List<Tuan.Entity.MallCardDiscountObj>, List<MallCardDiscountEntity>>(tuan.MallCardDiscount),
                                PaidMemberCardDiscount = Mc.Util.ModelConverter.ConvertObject<List<Tuan.Entity.MallCardDiscountObj>, List<MallCardDiscountEntity>>(tuan.PaidMemberCardDiscount),
                            }
                        };
                        try
                        {

                            tuanModel.TuanType = (int)tuan.Type;
                        }
                        catch
                        {

                        }
                        //这边做一套逻辑，如果团购生效了，就加上预设人数，如果没有生效就显示实际的购买数量
                        if (DateTime.Now >= tuan.BeginTime && DateTime.Now <= tuan.EndTime)
                        {
                            tuanModel.TotalSaled = tuan.PreSaled + tuan.Saled;
                        }
                        response.Data.GModelList.Add(tuanModel);
                    }
                }
            }
            #endregion

            return response;
        }

        #endregion

        /// <summary>
        /// DateTime时间格式转换为Unix时间戳格式
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private int ConvertDateTimeInt(DateTime time)
        {
            if (time == DateTime.MinValue)
                return 0;
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            return (int)(time - startTime).TotalSeconds;
        }
    }
}
