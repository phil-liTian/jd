using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum.PutInProduct;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 拼团
    /// </summary>
    public class GroupBusiness
    {
        #region GetInstance
        private static Lazy<GroupBusiness> _instance = new Lazy<GroupBusiness>(() => new GroupBusiness());

        public static GroupBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private GroupBusiness() { }

        #region 仓储初始化
        /// <summary>
        /// 拼团活动仓储
        /// </summary>
        GroupSettingRepository gSettingRep => RepositoryContainer.Resolve<GroupSettingRepository>();

        /// <summary>
        /// 拼团活动仓储
        /// </summary>
        GroupActivityRepository gActivityRep => RepositoryContainer.Resolve<GroupActivityRepository>();

        /// <summary>
        /// 拼团阶梯
        /// </summary>
        GroupLadderRepository gLadderRep => RepositoryContainer.Resolve<GroupLadderRepository>();

        /// <summary>
        /// 拼团内容仓储
        /// </summary>
        GroupItemsRepository gItemsRep => RepositoryContainer.Resolve<GroupItemsRepository>();

        /// <summary>
        /// 拼团阶梯内容仓储
        /// </summary>
        GroupLadderItemsRepository gLadderItemsRep => RepositoryContainer.Resolve<GroupLadderItemsRepository>();

        /// <summary>
        /// 拼团订单仓储
        /// </summary>
        GroupOrderRepository gOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        /// <summary>
        /// 拼团参与仓储
        /// </summary>
        GroupJoinRepository gJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();


        #endregion

        #region 首页、拼团活动页面

        /// <summary>
        /// 拼团设置
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public GroupSetting GroupSetting(long mid)
        {
            return gSettingRep.Get(x => x.MallID == mid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="maxSize"></param>
        /// <returns></returns>
        public List<GroupItemSModel> Index(long mid, int maxSize = 6)
        {
            var result = new List<GroupItemSModel>();

            // 预留以便出现商品下架等情况
            var maxSizeMul = maxSize * 3;
            DateTime now = DateTime.Now;

            #region 基础数据获取和校验

            List<long> gaIds = new List<long>();
            List<GroupItems> gItemList = new List<GroupItems>();
            List<GroupItemSModel> skuList = new List<GroupItemSModel>();
            List<GroupActivity> gaList = new List<GroupActivity>();
            GetGroupItemList(skuList, gItemList, gaList, gaIds, mid, maxSize, now, 1, 5);
            var gItemIds = gItemList.Select(x => x.ID).ToList();
            //获取对应拼团阶梯
            var gLadderList = gLadderRep.GetList(x => gaIds.Contains(x.GAID));

            //获取对应拼团阶梯内容（价格信息）
            var gLadderIds = gLadderList.Select(x => x.ID).ToList();
            var gLadderItemList = GetGLadderItemsByGIDPID(gLadderIds, gItemIds, false, false);

            //商品规格信息
            var propertyValueIdsList = gItemList.Select(x => x.PropertyValueIds).ToList();

            //拼团参与信息，用于计算总拼件数
            var gJoinList = gJoinRep.GetList(x => propertyValueIdsList.Contains(x.PropertyValueIds) && (x.JoinStatus != JoinStatus.Failed));

            //商品图片
            var itemIds = gItemList.Select(x => x.ItemID).ToList();//拼团商品ID集合
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(itemIds, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);

            #endregion

           

            foreach (var gItem in gItemList)
            {
                //规格信息
                var sku = skuList.FirstOrDefault(x => x.PropertyValueIds == gItem.PropertyValueIds);
                if (sku == null) continue;

                //获取当前活动
                var _currentGActivity = gaList.FirstOrDefault(x => x.ID == gItem.GAID);
                if (_currentGActivity == null) continue;

                //默认取人数最少的阶梯信息
                var _currentGLadder = gLadderList.OrderBy(x => x.Size).FirstOrDefault(x => x.GAID == _currentGActivity.ID);
                if (_currentGLadder == null) continue;

                // 不能默认取第一个 需要排序 默认显示拼团价
                GroupLadderItems _currentGLadderItem = GetGroupPriceInfo(gLadderItemList, gItem.ID, _currentGLadder.ID);

                if (_currentGLadderItem == null) continue;

                #region 统计数据

                var gJoins = gJoinList.Where(x => gItem.PropertyValueIds == x.PropertyValueIds);

                long joinCount = gJoins.Sum(x => x.Quantity);//已拼多少件

                #endregion

                GroupItemSModel giSModel = new GroupItemSModel()
                {
                    GAID = _currentGActivity.ID,
                    GARank = _currentGActivity.Rank,
                    GAType = _currentGActivity.GAType,
                    Size = _currentGLadder.Size,
                    JoinCount = joinCount,
                    ProductID = gItem.ItemID,
                    ProductName = sku.ProductName,
                    PhotoDefault = sku.PhotoDefault,
                    PropertyValueIds = gItem.PropertyValueIds,
                    PropertyValueNames = sku.PropertyValueNames,
                    IsSaleOut = sku.IsSaleOut,
                    StoreCount = sku.StoreCount,
                    QtyLimit = sku.QtyLimit,
                    MarketPrice = sku.MarketPrice,
                    Price = _currentGLadderItem.Price,
                    Point = _currentGLadderItem.Points
                };
                if (giSModel.MarketPrice <= 0)
                {
                    giSModel.MarketPrice = sku.SumPrice;
                }

                // 设置商品图片完整地址 商品默认图片是必填 防止程序出错加了了判断
                if (productPhotoDict.ContainsKey(gItem.ItemID))
                {
                    giSModel.PhotoDefault = ImageUtility.GetPhotoUrl(productPhotoDict[gItem.ItemID].Url);
                }

                result.Add(giSModel);
            }

            result = result.Take(maxSize).ToList();//最大返回数量

            return result;
        }

        /// <summary>
        /// 获取拼团库存
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="gItemList"></param>
        /// <param name="skuList"></param>
        public void GetGroupStore(long mallId, List<GroupItems> gItemList, List<GroupItemSModel> skuList)
        {
            var productIDs = gItemList.Where(x => x.ItemType == GroupItemType.Goods).Select(t => t.ItemID);
            var putInIds = gItemList.Where(o => o.PutInId != 0).Select(o => o.PutInId).ToList();
            var putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mallId, putInIds, PutTypeEnum.Group);
            foreach (var item in gItemList)
            {
                var sku = skuList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
                if (sku == null) continue;
                var putInProduct = putInProducts.FirstOrDefault(o => o.ThirdID == item.GAID + "" && o.ID == item.PutInId);
                sku.StoreCount = putInProduct?.StoreOverCount ?? 0;
                sku.IsSaleOut = !(putInProduct?.StoreOverCount > 0);
            }
        }

        /// <summary>
        /// 拼团活动列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="perSize"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<GroupActivitySModel> GetList(long mid, int perSize = 6, int pi = 1, int ps = 10)
        {
            List<GroupActivitySModel> res = new List<GroupActivitySModel>();

            DateTime now = DateTime.Now;

            #region 基础数据获取和校验

            //拼团活动数据
            var gaList = gActivityRep.GetList(mid, now, true, pi, ps);
            var gaIds = gaList.Select(x => x.ID).ToList();

            //拼团内容数据
            var gItemList = gItemsRep.GetList(x => gaIds.Contains(x.GAID) && x.IsOnLine && x.Status == Status.Normal);
            var gItemIds = gItemList.Select(x => x.ID).ToList();

            //拼团阶梯数据
            var gLadderList = gLadderRep.GetList(x => gaIds.Contains(x.GAID));
            var gLadderIds = gLadderList.Select(x => x.ID).ToList();

            //拼团阶梯内容数据
            var gLadderItemList = GetGLadderItemsByGIDPID(gLadderIds, gItemIds, false, false);

            //拼团商品规格、属性信息
            var propertyValueIdsList = gItemList.Select(x => x.PropertyValueIds).ToList();
            var skuList = ProductBusiness.GetInstance.GetGroupSkuList(mid, propertyValueIdsList);//此处会剔除掉下架，删除，非销售状态的规格
            propertyValueIdsList = skuList.Select(x => x.PropertyValueIds).Distinct().ToList();
            gItemList = gItemList.Where(x => propertyValueIdsList.Contains(x.PropertyValueIds)).ToList();//仅获取有效的拼团商品信息
            var gItemDic = gItemList.GroupBy(x => x.GAID).ToDictionary(x => x.Key);

            //拼团参与信息，用于计算总拼件数
            var gJoinList = gJoinRep.GetList(x => propertyValueIdsList.Contains(x.PropertyValueIds) && x.JoinStatus != JoinStatus.Failed);

            //商品图片
            var itemIds = gItemList.Select(x => x.ItemID).ToList();
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(itemIds, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);

            #endregion

            #region 获取拼团库存
            GetGroupStore(mid, gItemList, skuList);
            #endregion


            foreach (var _currentGActivity in gaList)
            {
                if (gItemDic.ContainsKey(_currentGActivity.ID) == false)
                {
                    continue;//拼团活动下无拼团商品
                }
                var _gItems = gItemDic[_currentGActivity.ID].OrderByDescending(x => x.Rank);
                GroupActivitySModel gaSModel = new GroupActivitySModel()
                {
                    GAID = _currentGActivity.ID,
                    Name = _currentGActivity.Name,
                    GAType = _currentGActivity.GAType,
                    ItemTotalCounts = _gItems.Select(x => x.ItemID).Distinct().Count(),
                    STime = _currentGActivity.STime,
                    ETime = _currentGActivity.ETime,
                };

                List<GroupItemSModel> gItemSModelList = new List<GroupItemSModel>();


                foreach (var _gItem in _gItems)
                {
                    //if (index >= perSize) break;//每个活动下默认展示的商品数量

                    //规格信息
                    var sku = skuList.FirstOrDefault(x => x.PropertyValueIds == _gItem.PropertyValueIds);
                    if (sku == null) continue;

                    //默认取人数最少的阶梯信息
                    var _currentGLadder = gLadderList.OrderBy(x => x.Size).FirstOrDefault(x => x.GAID == _currentGActivity.ID);
                    if (_currentGLadder == null) continue;

                    // 不能默认取第一个 需要排序 默认显示拼团价
                    GroupLadderItems _currentGLadderItem = GetGroupPriceInfo(gLadderItemList, _gItem.ID, _currentGLadder.ID);
                    if (_currentGLadderItem == null) continue;

                    #region 统计数据计算

                    var gJoins = gJoinList.Where(x => _gItem.PropertyValueIds == x.PropertyValueIds).ToList();

                    long joinCount = gJoins.Sum(x => x.Quantity); //已拼多少件

                    #endregion

                    GroupItemSModel giSModel = new GroupItemSModel()
                    {
                        GAID = _currentGActivity.ID,
                        GAType = _currentGActivity.GAType,
                        Size = _currentGLadder.Size,
                        JoinCount = joinCount,
                        ProductID = _gItem.ItemID,
                        ProductName = sku.ProductName,
                        PropertyValueIds = _gItem.PropertyValueIds,
                        PropertyValueNames = sku.PropertyValueNames,
                        IsSaleOut = sku.IsSaleOut,
                        StoreCount = sku.StoreCount,
                        QtyLimit = sku.QtyLimit,
                        MarketPrice = sku.MarketPrice,
                        Price = _currentGLadderItem.Price,
                        Point = _currentGLadderItem.Points,
                        PhotoDefault = sku.PhotoDefault
                    };
                    if (giSModel.MarketPrice <= 0)
                    {
                        giSModel.MarketPrice = sku.SumPrice;
                    }
                    // 设置商品图片完整地址 商品默认图片是必填 防止程序出错加了了判断
                    if (productPhotoDict.ContainsKey(_gItem.ItemID))
                    {
                        giSModel.PhotoDefault = ImageUtility.GetPhotoUrl(productPhotoDict[_gItem.ItemID].Url);
                    }

                    gItemSModelList.Add(giSModel);

                }

                gaSModel.GroupItems = MergeGroupItemSModel(gItemSModelList, 1, perSize);

                res.Add(gaSModel);
            }

            return res;
        }

        /// <summary>
        /// 拼团活动商品列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public GroupActivitySModel GetGAByID(long mid, long id, int pi = 1, int ps = 10)
        {
            GroupActivitySModel res = new GroupActivitySModel();

            DateTime now = DateTime.Now;

            #region 基础数据获取和校验

            //拼团活动数据
            var gA = gActivityRep.Get(id);
            if (gA == null) {
                 return res;
            }
            res = ModelConverter.ConvertObject<GroupActivity, GroupActivitySModel>(gA);

            //拼团内容数据
            var gItemList = gItemsRep.GetList(x => x.GAID == gA.ID && x.IsOnLine && x.Status == Status.Normal);
            if (gItemList == null || gItemList.Count <= 0)
            {
                return res;
            }
            var gItemIds = gItemList.Select(x => x.ID).ToList();

            //拼团阶梯数据
            var gLadderList = gLadderRep.GetList(x => x.GAID == gA.ID);
            var gLadderIds = gLadderList.Select(x => x.ID).ToList();

            //拼团阶梯内容数据
            var gLadderItemList = GetGLadderItemsByGIDPID(gLadderIds, gItemIds, false, false);

            //商品规格信息,此处会剔除掉下架，删除，非销售状态的规格
            var propertyValueIdsList = gItemList.Select(x => x.PropertyValueIds).ToList();
            var skuList = ProductBusiness.GetInstance.GetGroupSkuList(mid, propertyValueIdsList);
            propertyValueIdsList = skuList.Select(x => x.PropertyValueIds).ToList();
            gItemList = gItemList.Where(x => propertyValueIdsList.Contains(x.PropertyValueIds)).OrderByDescending(x => x.Rank).ToList();//仅获取有效的拼团商品信息



            //拼团参与信息，用于拼装用户头像和计算总拼件数
            var gJoinList = gJoinRep.GetList(x => propertyValueIdsList.Contains(x.PropertyValueIds) && x.JoinStatus != JoinStatus.Failed);

            //商品图片
            var itemIds = gItemList.Select(x => x.ItemID).ToList();//拼团商品ID集合
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(itemIds, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);

            #endregion



            List<GroupItemSModel> gItemSModelList = new List<GroupItemSModel>();
            #region 获取拼团库存
            GetGroupStore(mid, gItemList, skuList);
            #endregion
            foreach (var _gItem in gItemList)
            {
                //规格信息
                var sku = skuList.FirstOrDefault(x => x.PropertyValueIds == _gItem.PropertyValueIds);
                if (sku == null) continue;

                //默认取人数最少的阶梯信息
                var _currentGLadder = gLadderList.OrderBy(x => x.Size).FirstOrDefault(x => x.GAID == gA.ID);

                if (_currentGLadder == null) continue;

                // 不能默认取第一个 需要排序 默认显示拼团价
                GroupLadderItems _currentGLadderItem = GetGroupPriceInfo(gLadderItemList, _gItem.ID, _currentGLadder.ID);

                if (_currentGLadderItem == null) continue;

                #region 统计数据

                long joinCount = 0;//已拼多少件
                List<string> joinAvatars = null; //生成拼团成员用户头像,最多返回2个用户头像
                var gJoins = gJoinList.Where(x => _gItem.PropertyValueIds == x.PropertyValueIds).ToList();
                if (gJoins != null && gJoins.Count > 0)
                {
                    var gJoinsGbyUID = gJoins.GroupBy(x => x.UID);
                    var towJoins = gJoinsGbyUID.Take(2).Select(x => x.FirstOrDefault());

                    joinCount = gJoins.Sum(x => x.Quantity);
                    joinAvatars = towJoins.Select(x => x.Avator).ToList<string>();
                }

                #endregion

                GroupItemSModel giSModel = new GroupItemSModel()
                {
                    GAID = gA.ID,
                    GAType = gA.GAType,
                    Size = _currentGLadder.Size,
                    JoinCount = joinCount,
                    JoinAvatars = joinAvatars,
                    ProductID = _gItem.ItemID,
                    ProductName = sku.ProductName,
                    PropertyValueIds = _gItem.PropertyValueIds,
                    PropertyValueNames = sku.PropertyValueNames,
                    IsSaleOut = sku.IsSaleOut,
                    StoreCount = sku.StoreCount,
                    QtyLimit = sku.QtyLimit,
                    MarketPrice = sku.MarketPrice,
                    Price = _currentGLadderItem.Price,
                    Point = _currentGLadderItem.Points,
                    PhotoDefault = sku.PhotoDefault,
                    GARank = gA.Rank,
                    Rank = _gItem.Rank
                };
                if (giSModel.MarketPrice <= 0)
                {
                    giSModel.MarketPrice = sku.SumPrice;
                }
                // 设置商品图片完整地址 商品默认图片是必填 防止程序出错加了了判断
                if (productPhotoDict.ContainsKey(_gItem.ItemID))
                {
                    giSModel.PhotoDefault = ImageUtility.GetPhotoUrl(productPhotoDict[_gItem.ItemID].Url);
                }

                gItemSModelList.Add(giSModel);
            }

            //res.GroupItems = gItemSModelList;
            res.GroupItems = MergeGroupItemSModel(gItemSModelList, pi, ps);
            #region 分页，此处分页是内存分页，因为一个拼团活动有商品数量限制300，所以此处不会导致内存过大
            var itemTotalCount = gItemList.Count();

            res.ItemTotalCounts = itemTotalCount;
            #endregion
            return res;
        }

        /// <summary>
        /// 获取商品拼团价格
        /// </summary>
        /// <param name="gLadderItemList"></param>
        /// <param name="gItemID"></param>
        /// <param name="gLadderID"></param>
        /// <returns></returns>
        private GroupLadderItems GetGroupPriceInfo(List<GroupLadderItems> gLadderItemList, long gItemID, long gLadderID)
        {
            var sortTypeList = new List<GLItemType>() { GLItemType.GroupPrice, GLItemType.LearderPrice };
            var _currentGLadderItem = (from a in sortTypeList
                                       join b in gLadderItemList
                                       on a equals b.GLItemType
                                       where b.GItemID == gItemID && b.GLadderID == gLadderID
                                       select b).FirstOrDefault();
            return _currentGLadderItem;
        }

        #endregion

        /// <summary>
        /// 商品详情页 - 获取当前拼团及预告信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<GroupInProductBModel> GetGroupItemsBySkus(long mid, long pid)
        {
            List<GroupInProductBModel> res = new List<GroupInProductBModel>();
            //获取该商品所有上线中的拼团内容
            var gItemList = gItemsRep.GetList(x => x.ItemID == pid && x.ItemType == GroupItemType.Goods && x.Status == Status.Normal && x.IsOnLine);
            if (gItemList == null || gItemList.Count==0)
            {
                return res;
            }

            //获取所有未过期、上线中的拼团活动
            var gaIDs = gItemList.Select(x => x.GAID).Distinct().ToList();
            var gActivityList = gActivityRep.GetList(x => gaIDs.Contains(x.ID) && x.ETime > DateTime.Now && x.IsOnLine && x.Status == Status.Normal);

            //获取所有拼团阶梯
            var activeGAIDs = gActivityList.Select(x => x.ID).ToList();
            var gLadderList = gLadderRep.GetList(x => activeGAIDs.Contains(x.GAID));

            //获取拼团阶梯内容表
            var gItemIds = gItemList.Select(x => x.ID).ToList();
            var gLadderIds = gLadderList.Select(x => x.ID).ToList();
            var gLadderItemList = gLadderItemsRep.GetList(x => gItemIds.Contains(x.GItemID) && gLadderIds.Contains(x.GLadderID));

            //根据规格group
            var gItemsGroupBySkuDic = gItemList.GroupBy(x => x.PropertyValueIds).ToDictionary(x => x.Key);

            //获取拼团库存信息,key值为活动ID，value为剩余总库存
            var storeCountDic = GetRemainStoreCount(mid, pid, gActivityList);
            foreach (var _gItems in gItemsGroupBySkuDic)
            {
                //根据生效时间排序活动，默认取时间最近的一个拼团活动
                var _gaIds = _gItems.Value.Select(x => x.GAID).ToList();
                var _currentGActivity = gActivityList.Where(x => _gaIds.Contains(x.ID)).OrderBy(x => x.STime).FirstOrDefault();

                if (_currentGActivity == null)
                {
                    continue;
                }

                //默认取人数最少的阶梯信息
                var _currentLadder = gLadderList.Where(x => x.GAID == _currentGActivity.ID).OrderBy(x => x.Size).FirstOrDefault();

                var _currentGItem = _gItems.Value.FirstOrDefault(x => x.GAID == _currentGActivity.ID);

                // 不能默认取第一个 需要排序 默认显示拼团价
                GroupLadderItems _currentGLadderItem = GetGroupPriceInfo(gLadderItemList, _currentGItem.ID, _currentLadder.ID);

                long remainStoreCount = 0;
                if (storeCountDic.ContainsKey(_currentGActivity.ID))
                {
                    remainStoreCount = storeCountDic[_currentGActivity.ID];
                }

                GroupInProductBModel detail = new GroupInProductBModel()
                {
                    GAID = _currentGActivity.ID,
                    STime = _currentGActivity.STime,
                    ETime = _currentGActivity.ETime,
                    ProductID = pid,
                    PropertyValueIds = _gItems.Key,
                    GroupPrice = _currentGLadderItem.GroupPrice,
                    Price = _currentGLadderItem.Price,
                    Points = _currentGLadderItem.Points,
                    CanCreateGroup = (remainStoreCount >= _currentLadder.Size),
                    StoreCount= remainStoreCount

                };
                res.Add(detail);
            }
            return res;
        }

        /// <summary>
        /// 获取拼团订单明细返回SModel
        /// </summary>
        /// <param name="groupOrderNo"></param>
        /// <param name="isOnlySuccessJoin">是否只返回成功的参与</param>
        /// <param name="exculdeLeader">是否剔除掉团长信息</param>
        /// <param name="uid">当前登陆用户ID，如果传入，则会返回当前用户参团状态</param>
        /// <returns></returns>
        public GroupOrderSModel GetGroupOrderSModel(string groupOrderNo = "", long gOrderID = 0, bool isOnlySuccessJoin = true, bool exculdeLeader = false, long? uid = 0)
        {
            var gOrder = gOrderRep.Get(x => x.GroupOrderNo == groupOrderNo);
            if (gOrder == null)
            {
                gOrder = gOrderRep.Get(gOrderID);

                if (gOrder == null)
                {
                    return null;
                }
            }

            //获取未支付 | 参与成功的参与信息
            //SortDefinition<GroupJoin> sort = GroupJoinRepository.Sort.Descending(o => o.ID);
            var gJoins = gJoinRep.GetList(x => x.GroupOrderNo == groupOrderNo && (x.JoinStatus == JoinStatus.UnPay
                || x.JoinStatus == JoinStatus.Success)).OrderByDescending(x => x.ID).ToList();

            if (gJoins == null && gJoins.Count <= 0)
            {
                return null;
            }

            //已登陆用户，校验参团状态
            var currentJoinType = JoinType.None;
            if (uid.HasValue && uid.Value > 0)
            {
                var _currentgJoin = gJoins.FirstOrDefault(x => x.UID == uid.Value);

                if (_currentgJoin != null)
                {
                    currentJoinType = _currentgJoin.JoinType;
                }
            }

            if (isOnlySuccessJoin)
            {
                gJoins = gJoins.Where(x => x.JoinStatus == JoinStatus.Success).ToList();
            }
            if (exculdeLeader)
            {
                gJoins = gJoins.Where(x => x.JoinType != JoinType.Owner).ToList();
            }

            GroupOrderSModel groupOrderSModel = ModelConverter.ConvertObject<GroupOrder, GroupOrderSModel>(gOrder);
            groupOrderSModel.CurrentJoinType = currentJoinType;

            if (gJoins != null && gJoins.Count > 0)
            {
                var gJoinSModelList = ModelConverter.ConvertObject<List<GroupJoin>, List<GroupJoinSModel>>(gJoins);

                groupOrderSModel.JoinList = gJoinSModelList;
            }

            return groupOrderSModel;
        }

        /// <summary>
        /// 根据订单编号集合获取拼团订单数据
        /// </summary>
        /// <param name="orderNos"></param>
        /// <param name="isOnlySuccessJoin">是否仅获取参与成功的数据</param>
        /// <param name="isShortReturn">是否简化返回数据</param>
        /// <param name="perJoinSize">简化返回时的数量</param>
        /// <returns></returns>
        public List<GroupOrderSModel> GetGroupOrderSModelBatch(List<string> orderNos, bool isOnlySuccessJoin = true, bool isShortReturn = false, int perJoinSize = 5)
        {
            List<GroupJoin> gJoinList = null;
            if (isOnlySuccessJoin)
            {
                gJoinList = gJoinRep.GetList(x => orderNos.Contains(x.OrderNo) && x.JoinStatus != JoinStatus.Failed);
            }
            else
            {
                gJoinList = gJoinRep.GetList(x => orderNos.Contains(x.OrderNo));
            }

            if (gJoinList == null || gJoinList.Count <= 0)
            {
                return null;
            }

            var groupOrderNos = gJoinList.Select(x => x.GroupOrderNo);
            var gOrderList = gOrderRep.GetList(x => groupOrderNos.Contains(x.GroupOrderNo));
            if (gOrderList == null || gOrderList.Count <= 0)
            {
                return null;
            }
            #region 重新获取所有参与信息，包含其它用户的参与信息

            if (isOnlySuccessJoin)
            {
                gJoinList = gJoinRep.GetList(x => groupOrderNos.Contains(x.GroupOrderNo) && x.JoinStatus != JoinStatus.Failed);
            }
            else
            {
                gJoinList = gJoinRep.GetList(x => groupOrderNos.Contains(x.GroupOrderNo));
            }

            gJoinList = gJoinList.OrderByDescending(x => x.ID).ToList();//按ID倒数，最后参与的放前排

            #endregion

            List<GroupOrderSModel> gOSModelList = new List<GroupOrderSModel>();
            foreach (var gOrder in gOrderList)
            {
                var gJoins = gJoinList.Where(x => x.UID != gOrder.LeaderID && x.GroupOrderNo == gOrder.GroupOrderNo);
                if (isShortReturn == true)
                {
                    gJoins = gJoins.Take(perJoinSize - 1);
                }

                var groupOrderSModel = ModelConverter.ConvertObject<GroupOrder, GroupOrderSModel>(gOrder);
                var gJoinSModelList = ModelConverter.ConvertObject<List<GroupJoin>, List<GroupJoinSModel>>(gJoins.ToList());

                groupOrderSModel.JoinList = gJoinSModelList;
                gOSModelList.Add(groupOrderSModel);
            }

            return gOSModelList;
        }


        /// <summary>
        /// 根据ID获取拼团活动
        /// </summary>
        /// <param name="gaid"></param>
        /// <returns></returns>
        public GroupActivity GetGAByID(long gaID)
        {
            return gActivityRep.Get(x => x.ID == gaID && x.IsOnLine && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取拼团数据
        /// </summary>
        /// <param name="gaID"></param>
        /// <returns></returns>
        public GroupActivity GetGAData(long gaID)
        {
            return gActivityRep.Get(x => x.ID == gaID);
        }

        /// <summary>
        /// 根据IDs获取拼团活动列表
        /// </summary>
        /// <param name="gaIds"></param>
        /// <returns></returns>
        public List<GroupActivity> GetGAByIds(List<long> gaIds)
        {
            return gActivityRep.GetList(x => gaIds.Contains(x.ID));
        }

        /// <summary>
        /// 根据IDs获取有效拼团活动列表
        /// 1.上线中
        /// 2.凑团开启
        /// 3.正在有效期内
        /// </summary>
        /// <param name="gaIds"></param>
        /// <returns></returns>
        public List<GroupActivity> GetActiveGAByIds(List<long> gaIds)
        {
            return gActivityRep.GetList(x => gaIds.Contains(x.ID) && x.Status == Status.Normal && x.IsOnLine == true
                && x.IsPublic && x.STime < DateTime.Now && x.ETime > DateTime.Now);
        }

        /// <summary>
        /// 根据拼团活动ID,获取拼团阶梯
        /// </summary>
        /// <param name="gaID"></param>
        /// <param name="gLadderID">如果传入阶梯ID，则仅获取此阶梯信息</param>
        /// <returns></returns>
        public List<GroupLadder> GetGLadderByGAID(long gaID, long gLadderID = 0)
        {
            if (gLadderID <= 0)
            {
                return gLadderRep.GetList(x => x.GAID == gaID);
            }
            else
            {
                return gLadderRep.GetList(x => x.ID == gLadderID);
            }
        }

        /// <summary>
        /// 根据拼团活动ID列表,获取拼团阶梯
        /// </summary>
        /// <param name="gaIDs"></param>
        /// <returns></returns>
        public List<GroupLadder> GetGLadderByGAID(List<long> gaIDs)
        {
            return gLadderRep.GetList(x => gaIDs.Contains(x.GAID));
        }

        /// <summary>
        ///  根据拼团活动ID列表,获取拼团阶梯
        /// </summary>
        /// <param name="gaIDs"></param>
        /// <param name="gLadderIDs"></param>
        /// <returns></returns>
        public List<GroupLadder> GetGLadderByGAID(List<long> gaIDs, List<long> gLadderIDs)
        {
            return gLadderRep.GetList(x => gaIDs.Contains(x.GAID) && gLadderIDs.Contains(x.ID));
        }

        /// <summary>
        /// 通过商品ID和拼团活动ID， 获取拼团内容
        /// </summary>
        /// <param name="pID"></param>
        /// <param name="gaID"></param>
        /// <returns></returns>
        public List<GroupItems> GetGItemsByGIDPID(long pID, long gaID)
        {
            return gItemsRep.GetList(x => x.ItemID == pID && x.GAID == gaID && x.IsOnLine && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据规格属性ID + 拼团活动ID 获取唯一拼团内容数据
        /// </summary>
        /// <param name="gaID"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public GroupItems GetSignleGItems(long gaID, string propertyValueIds)
        {
            return gItemsRep.Get(x => x.PropertyValueIds == propertyValueIds && x.GAID == gaID && x.IsOnLine && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据商品ID+规格属性值ID 获取拼团内容数据
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public List<GroupItems> GetGItemsByPIDAndPVIDs(long pid, string propertyValueIds)
        {
            return gItemsRep.GetList(x => x.ItemID == pid && x.PropertyValueIds == propertyValueIds && x.ItemType == GroupItemType.Goods && x.IsOnLine && x.Status == Status.Normal).ToList();
        }

        /// <summary>
        /// 根据商品IDs 判断商品是否有拼团 并获取拼团内容数据
        /// </summary>
        /// <param name="pids"></param>
        /// <returns></returns>
        public List<GroupItems> GetValidGItemsByPIDs(List<long> pids)
        {
            var gItems = gItemsRep.GetList(x => pids.Contains(x.ItemID) && x.ItemType == GroupItemType.Goods && x.IsOnLine && x.Status == Status.Normal).ToList();

            var gaIDs = gItems.Select(x => x.GAID).Distinct().ToList();
            var gActivities = gActivityRep.GetList(x => gaIDs.Contains(x.ID) && x.Status == Status.Normal && x.IsOnLine == true
                 && x.ETime > DateTime.Now);//仅获取拼团有效期内或即将开始的拼团活动

            gaIDs = gActivities.Select(x => x.ID).ToList();
            gItems = gItems.Where(x => gaIDs.Contains(x.GAID)).ToList();

            return gItems;
        }



        /// <summary>
        /// 根据商品IDs 获取拼团内容数据
        /// </summary>
        /// <param name="pids"></param>
        /// <returns></returns>
        public List<GroupItems> GetGItemsByPID(long pid, long gaID = 0)
        {
            if (gaID > 0)
            {
                return gItemsRep.GetList(x => x.ItemID == pid && x.GAID == gaID && x.ItemType == GroupItemType.Goods && x.IsOnLine && x.Status == Status.Normal).ToList();
            }
            else
            {
                return gItemsRep.GetList(x => x.ItemID == pid && x.ItemType == GroupItemType.Goods && x.IsOnLine && x.Status == Status.Normal).ToList();
            }

        }

        /// <summary>
        /// 根据拼团阶梯ID集合 + 拼团内容ID集合 获取拼团内容价格信息
        /// </summary>
        /// <param name="gLadderIds"></param>
        /// <param name="gItemIds"></param>
        /// <param name="isLeader">是否为团长</param>
        /// <returns></returns>
        public List<GroupLadderItems> GetGLadderItemsByGIDPID(List<long> gLadderIds, List<long> gItemIds, bool isParentDiscount = false, bool isLeader = false)
        {
            var glItemType = isParentDiscount && isLeader ? GLItemType.LearderPrice : GLItemType.GroupPrice;

            return gLadderItemsRep.GetList(x => x.GLItemType == glItemType && gLadderIds.Contains(x.GLadderID) && gItemIds.Contains(x.GItemID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据拼团阶梯ID集合 + 拼团内容ID集合 获取拼团内容价格信息
        /// </summary>
        /// <param name="gLadderIds"></param>
        /// <param name="gItemIds"></param>
        /// <param name="isLeader">是否为团长</param>
        /// <returns></returns>
        public List<GroupLadderItems> GetGLadderItemsByGIDPID(List<long> gLadderIds, List<long> gItemIds)
        {
            return gLadderItemsRep.GetList(x => gLadderIds.Contains(x.GLadderID) && gItemIds.Contains(x.GItemID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取邀请价
        /// </summary>
        /// <param name="gaID"></param>
        /// <param name="gLadderID"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="glItemType"></param>
        /// <returns></returns>
        public GroupLadderItems GetInvitePrice(long gaID, long gLadderID, string propertyValueIds, GLItemType glItemType = GLItemType.GroupPrice)
        {
            var gItems = gItemsRep.Get(x => x.GAID == gaID && x.PropertyValueIds == propertyValueIds && x.Status == Status.Normal);

            if (gItems == null)
            {
                return new GroupLadderItems();
            }

            var gLadderItems = gLadderItemsRep.Get(x => x.GItemID == gItems.ID && x.GLadderID == gLadderID && x.GLItemType == glItemType);

            return gLadderItems;

        }

        /// <summary>
        /// 根据ID获取拼团订单
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public GroupOrder GetGOrderByID(long id)
        {
            return gOrderRep.Get(id);
        }

        /// <summary>
        /// 根据No获取拼团订单
        /// </summary>
        /// <param name="groupOrderNo"></param>
        /// <returns></returns>
        public GroupOrder GetGOrderByGNo(string groupOrderNo)
        {
            return gOrderRep.Get(x => x.GroupOrderNo == groupOrderNo);
        }

        /// <summary>
        /// 根据拼团编码列表获取拼团订单列表
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public List<GroupOrder> GetGOrderListByGOrderNo(List<string> gOrderNoList)
        {
            return gOrderRep.GetList(x => gOrderNoList.Contains(x.GroupOrderNo));
        }

        /// <summary>
        /// 按阶梯+商品ID获取拼团列表，支持分页
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="gLadderIds"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public Tuple<long, List<GroupOrder>> GetGOrderMore(long pid, List<long> gLadderIds, int pi = 1, int ps = 10)
        {
            return gOrderRep.GetList(pid, gLadderIds, pi, ps);
        }

        /// <summary>
        /// 根据订单No获取拼团参与表
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public GroupJoin GetGJoinByOrderNo(string orderNo)
        {
            return gJoinRep.Get(x => x.OrderNo == orderNo);
        }
        /// <summary>
        ///  根据订单编码列表获取拼团参与表
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public List<GroupJoin> GetGJoinByOrderNos(List<string> orderNos)
        {
            return gJoinRep.GetList(x => orderNos.Contains(x.OrderNo));
        }

        /// <summary>
        /// 根据拼团订单编号列表 获取拼团参与表集合
        /// 获取未支付和参与成功的数据
        /// </summary>
        /// <param name="gOrderNos"></param>
        /// <returns></returns>
        public List<GroupJoin> GetGJoinByGOrderNos(List<string> gOrderNos)
        {
            return gJoinRep.GetList(x => gOrderNos.Contains(x.GroupOrderNo)
                && (x.JoinStatus == JoinStatus.Success || x.JoinStatus == JoinStatus.UnPay)).OrderByDescending(x => x.ID).ToList();
        }

        /// <summary>
        /// 补充最新拼团价信息
        /// </summary>
        /// <param name="orderConfirmResponse"></param>
        /// <param name="gaID"></param>
        /// <param name="gLadderID"></param>
        /// <param name="gOrderID"></param>
        /// <param name="isCheckAct">是否校验拼团活动 限制</param>
        /// <returns></returns>
        public Result<GroupPriceSModel> GetGroupPriceInfo(long pid, string propertyValueIds, long gaID, long gLadderID, long gOrderID, ProductSpecBModel productSpecBModel, long uid, bool isCheckGroup = true)
        {
            Result<GroupPriceSModel> res = new Result<GroupPriceSModel>();

            if (string.IsNullOrEmpty(propertyValueIds) || gaID <= 0 || gLadderID <= 0 || pid <= 0)
            {
                return res;
            }

            #region 基础数据获取和校验

            #region 拼团活动

            var gActivity = gActivityRep.Get(x => x.ID == gaID && x.IsOnLine && x.Status == Status.Normal);
            if (gActivity == null)
            {
                res.Code = Code.CodeEnum.GANoExsit;
                res.Message = "拼团活动不存在";
                return res;
            }

            if (gActivity.ETime < DateTime.Now || gActivity.IsOnLine == false || gActivity.Status != Status.Normal)
            {
                res.Code = Code.CodeEnum.GAExpired;
                res.Message = "拼团活动已结束";
                return res;
            }
            if (isCheckGroup)
            {
                //新会员专享限制校验
                Result result = CheckActivityLimit(gActivity.MallID, uid, new List<GroupActivity> { gActivity }, gOrderID);
                if (result.Code != CodeEnum.Success)
                {
                    res.Code = result.Code;
                    res.Message = result.Message;
                    return res;
                }
            }

            #endregion

            #region 拼团阶梯
            var gLadder = gLadderRep.Get(x => x.ID == gLadderID);
            if (gLadder == null)
            {
                res.Code = Code.CodeEnum.GLadderNotExsit;
                res.Message = "拼团阶梯不存在";
                return res;
            }

            #endregion

            #region 拼团内容

            var gItem = gItemsRep.Get(x => x.PropertyValueIds == propertyValueIds && x.GAID == gaID && x.IsOnLine && x.Status == Status.Normal);
            if (gItem == null)
            {
                res.Code = Code.CodeEnum.GLadderNotExsit;
                res.Message = "拼团商品不存在";
                return res;
            }

            #endregion

            #region 拼团订单

            if (gOrderID > 0)
            {
                var gOrder = gOrderRep.Get(gOrderID);
                if (gOrder == null || gOrder.GAID != gaID || gOrder.GLadderID != gLadderID)
                {
                    res.Code = Code.CodeEnum.GOrderInfoUnMapped;
                    res.Message = "拼团订单信息无法匹配";
                    return res;
                }
            }
            #endregion

            #region 拼团阶梯内容

            bool isLeader = gOrderID > 0 ? false : true;//是否为团长，是则获取团长价
            List<long> gItemIds = new List<long>() { gItem.ID };
            var glItemType = isLeader && gActivity.IsParentDisCount ? GLItemType.LearderPrice : GLItemType.GroupPrice;
            var gLadderItem = gLadderItemsRep.Get(x => x.GLItemType == glItemType
                && x.GLadderID == gLadderID
                && x.GItemID == gItem.ID && x.Status == Status.Normal);

            if (gLadderItem == null)
            {
                res.Code = Code.CodeEnum.GLadderItemNotExsit;
                res.Message = "拼团阶梯价格信息不存在";
                return res;
            }
            #endregion

            #endregion

            #region 拼接数据返回
            GroupPriceSModel data = new GroupPriceSModel()
            {
                GAID = gaID,
                GLadderID = gLadderID,
                GOrderID = gLadderID,
                GroupSTime = gActivity.STime,
                GroupETime = gActivity.ETime,
                ProductID = pid,
                PropertyValueIds = propertyValueIds,
                GroupPrice = gLadderItem.GroupPrice,
                Price = gLadderItem.Price,
                Points = gLadderItem.Points
            };
            #endregion
            if (productSpecBModel != null)
            {
                //获取拼团库存
                GetGroupStore(data, gItem, productSpecBModel);
            }

            res.Data = data;

            return res;
        }

        /// <summary>
        /// 获取拼团独立库存
        /// </summary>
        /// <param name="data"></param>
        /// <param name="gItem"></param>
        private void GetGroupStore(GroupPriceSModel data, GroupItems gItem, ProductSpecBModel productSpecBModel)
        {
            IEnumerable<PutInProduct> putinproduct;
            using (var work = new UnitOfWork())
            {
                putinproduct = work.putInProductRep.GetList(o => o.ThirdID == data.GAID + "" && o.PutType == PutTypeEnum.Group && o.Status == Mc.Mall.Enum.Status.Normal);
                var info = putinproduct.FirstOrDefault(o => o.ID == gItem.PutInId);
                productSpecBModel.StoreCount = info?.StoreOverCount ?? 0;
                productSpecBModel.IsAct = true;
                productSpecBModel.ActId = data.GAID;
                productSpecBModel.ActItemId = Convert.ToInt64(info?.ChildItemId ?? "0");
                productSpecBModel.ActType = PutTypeEnum.Group;
            }
        }

        /// <summary>
        /// 参团或开团
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="quantity"></param>
        /// <param name="gaID"></param>
        /// <param name="gLadderID"></param>
        /// <param name="gOrderID">gOrderID>0时表示参团，否则表示开团</param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <returns></returns>
        public Result<Tuple<GroupOrder, GroupActivity>> JoinGroup(long mid, long pid, string pName, long quantity, long gaID, long gLadderID, long gOrderID, long uid, string uName, string mobile, string avatar)
        {
            //开团：
            //1. 新建一条拼团GroupOrder数据，
            //1.1 设置Size等于拼团活动设置的阶梯人数限制，设置RemainCount等于Size
            //1.2 设置GroupOrderStatus=Request， 表示正在申请开团，还未开团成功
            //参团：
            //1. 找到参团的GroupOrder数据
            //1.1 扣除剩余库存RemainCount，按用户数量来扣减，而不是按商品购买数量,需要考虑高并发情况的扣穿

            Result<Tuple<GroupOrder, GroupActivity>> res = new Result<Tuple<GroupOrder, GroupActivity>>();

            #region 基础数据校验

            if (mid <= 0 || pid <= 0 || gaID <= 0 || gLadderID <= 0)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "数据异常";
                return res;
            }
            var ga = gActivityRep.Get(gaID);
            if (ga == null)
            {
                res.Code = Code.CodeEnum.GANoExsit;
                res.Message = "拼团活动不存在";
                return res;
            }

            if (ga.ETime < DateTime.Now || ga.IsOnLine == false || ga.Status != Status.Normal)
            {
                res.Code = Code.CodeEnum.GAExpired;
                res.Message = "拼团活动已结束";
                return res;
            }

            var gladder = gLadderRep.Get(gLadderID);

            if (gladder == null)
            {
                res.Code = Code.CodeEnum.GLadderNotExsit;
                res.Message = "拼团阶梯不存在";
                return res;
            }

            //剩余可参团、拼团库存数量
            var remainStoreCount = GetRemainStoreCount(mid, pid, new List<GroupActivity>() { ga });
            if (remainStoreCount.ContainsKey(ga.ID) == false)
            {
                res.Code = Code.CodeEnum.StoreCountEmpty;
                res.Message = "库存紧张，无法" + (gOrderID > 0 ? "参团" : "开团");
                return res;
            }

            //新会员专享限制校验
            Result result = CheckActivityLimit(ga.MallID, uid, new List<GroupActivity> { ga }, gOrderID);
            if (result.Code != CodeEnum.Success)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }

            #endregion

            if (gOrderID > 0)
            {
                if (remainStoreCount[ga.ID] + 1 < quantity)
                {
                    res.Code = Code.CodeEnum.StoreCountEmpty;
                    res.Message = "库存紧张，无法参团";
                    return res;
                }

                #region 参团

                var gOrder = gOrderRep.Get(x => x.ID == gOrderID && x.GAID == gaID && x.GLadderID == gLadderID && x.RemainCount > 0);

                if (gOrder == null)
                {
                    res.Code = Code.CodeEnum.GroupOrderIsEnd;
                    res.Message = "该拼团已经结束";
                    return res;
                }

                if (gOrder.GLadderID != gLadderID)
                {
                    res.Code = Code.CodeEnum.GroupOrderIsEnd;
                    res.Message = "参团所选阶梯与订单阶梯不一致";
                    return res;
                }

                if (gOrder.GAID != gaID)
                {
                    res.Code = Code.CodeEnum.GroupOrderIsEnd;
                    res.Message = "参团所选活动与订单活动部一致";
                    return res;
                }

                var currentJoin = gJoinRep.Get(x => x.GroupOrderNo == gOrder.GroupOrderNo && x.UID == uid && (x.JoinStatus == JoinStatus.UnPay || x.JoinStatus == JoinStatus.Success));

                if (currentJoin != null)
                {
                    res.Code = Code.CodeEnum.AlreadyJoined;
                    res.Message = "已参团";
                    return res;
                }

                //修改拼团剩余可参与人数数量
                var updateRemainCount = gOrderRep.OperatingRemainCount(gOrder.ID, -1, gOrder.Size);
                //扣除剩余可参与失败，可能是因为高并发下触发
                if (updateRemainCount == null || updateRemainCount.RemainCount < 0)
                {
                    res.Code = Code.CodeEnum.GroupOrderIsEnd;
                    res.Message = "该拼团已经结束";
                    return res;
                }
                res.Data = new Tuple<GroupOrder, GroupActivity>(updateRemainCount, ga);

                #endregion
            }
            else
            {

                if (remainStoreCount[ga.ID] < (gladder.Size - 1) + quantity)
                {
                    res.Code = Code.CodeEnum.StoreCountEmpty;
                    res.Message = "库存紧张，无法开团";
                    return res;
                }

                #region 开团

                GroupOrder gOrder = new GroupOrder()
                {
                    MallID = mid,
                    GroupOrderNo = AutoIncrementedBusiness.GetInstance.GetGroupOrderNo(mid),
                    GAID = gaID,
                    GAName = ga.Name,
                    GLadderID = gLadderID,
                    EndTime = DateTime.Now.AddMinutes(ga.Period),
                    GAType = ga.GAType,
                    GroupOrderStatus = GroupOrderStatus.Request,//申请拼团中，未支付
                    Size = gladder.Size,
                    RemainCount = gladder.Size - 1,
                    ProductID = pid,
                    ProductName = pName,
                    LeaderID = uid,
                    LeaderName = uName,
                    LeaderMobile = mobile,
                    LeaderAvatar = avatar,
                    IsParentDiscount = ga.IsParentDisCount,
                    UpdatorID = uid,
                    CreatorID = uid,
                    Updator = uName,
                    Creator = uName,
                    LimitType = ga.LimitType
                };
                gOrderRep.Insert(gOrder);

                res.Data = new Tuple<GroupOrder, GroupActivity>(gOrder, ga);
                #endregion
            }

            return res;
        }



        /// <summary>
        /// 获取当前活动下，当前选择的商品的剩余可参团/拼团总库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="gas"></param>
        /// <returns></returns>
        public Dictionary<long, long> GetRemainStoreCount(long mid, long pid, List<GroupActivity> gas)
        {
            Dictionary<long, long> res = new Dictionary<long, long>();

            //获取当前拼团活动下正在拼团中的拼团订单
            var gaIds = gas.Select(x => x.ID).ToList();
            var gOrderDic = gOrderRep.GetList(x => x.MallID == mid && x.ProductID == pid && gaIds.Contains(x.GAID)
                && (x.GroupOrderStatus == GroupOrderStatus.OnGrouping || x.GroupOrderStatus == GroupOrderStatus.Request)).GroupBy(x => x.GAID).ToDictionary(x => x.Key);

            var gItemList = gItemsRep.GetList(x => gaIds.Contains(x.GAID) && x.ItemID == pid && x.Status == Status.Normal);
            var gItemDic = gItemList.GroupBy(x => x.GAID).ToDictionary(x => x.Key);

            var pValueIds_total = gItemList.Select(x => x.PropertyValueIds).ToList();
            var skuList = ProductBusiness.GetInstance.GetListByPropertyValueIds(pValueIds_total, new List<long>() { pid });
            //获取拼团商品库存
            IEnumerable<PutInProduct> putInProducts = null;
            var putInIds = gItemList.Where(o => o.PutInId != 0).Select(o => o.PutInId).ToList();
            if (putInIds.Count != 0)
                putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mid, putInIds, PutTypeEnum.Group);
            foreach (var ga in gas)
            {
                if (gItemDic.ContainsKey(ga.ID) == false)
                {
                    res.Add(ga.ID, 0);
                    continue;
                }

                var gItems = gItemDic[ga.ID];
                //var pValueIds = gItems.Select(x => x.PropertyValueIds).ToList();
                //var skus = skuList.Where(x => pValueIds.Contains(x.PropertyValueIds)).ToList();
                var _putInIds = gItems.Select(x => x.PutInId).ToList();

                var totalStoreCount = putInProducts?.Where(x => _putInIds.Contains(x.ID)).Sum(x => x.StoreOverCount) ?? 0; //获取拼团活动下，某商品参与活动中所有规格的总库存

                //计算拼团中的拼团订单，最低所需库存数量,假设一人最低购买一件

                long minNeedStoreCount = 0;
                if (gOrderDic.ContainsKey(ga.ID))
                {
                    var gOrders = gOrderDic[ga.ID];
                    minNeedStoreCount = gOrders.Sum(x => x.RemainCount) * 1;
                    if (ga.IsAutoFull == true && ga.AutoNumber > 0)
                    {
                        //TODO: 后台有配置人数阙值的自动成团，这块是不是需要剔除掉
                    }
                }

                var validStoreCount = totalStoreCount - minNeedStoreCount;
                validStoreCount = validStoreCount <= 0 ? 0 : validStoreCount;//最小返回0，负数会导致计算出错

                res.Add(ga.ID, validStoreCount);
            }

            return res;
        }


        /// <summary>
        /// 获取当前活动下，当前选择的商品的剩余可参团/拼团总库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="gas"></param>
        /// <returns></returns>
        public Tuple<Dictionary<long, long>, IEnumerable<PutInProduct>> GetRemainStoreCountExt(long mid, long pid, List<GroupActivity> gas)
        {
            Dictionary<long, long> res = new Dictionary<long, long>();

            //获取当前拼团活动下正在拼团中的拼团订单
            var gaIds = gas.Select(x => x.ID).ToList();
            var gOrderDic = gOrderRep.GetList(x => x.MallID == mid && x.ProductID == pid && gaIds.Contains(x.GAID)
                && (x.GroupOrderStatus == GroupOrderStatus.OnGrouping || x.GroupOrderStatus == GroupOrderStatus.Request)).GroupBy(x => x.GAID).ToDictionary(x => x.Key);

            var gItemList = gItemsRep.GetList(x => gaIds.Contains(x.GAID) && x.ItemID == pid && x.Status == Status.Normal);
            var gItemDic = gItemList.GroupBy(x => x.GAID).ToDictionary(x => x.Key);

            var pValueIds_total = gItemList.Select(x => x.PropertyValueIds).ToList();
            var skuList = ProductBusiness.GetInstance.GetListByPropertyValueIds(pValueIds_total, new List<long>() { pid });
            //获取拼团商品库存
            IEnumerable<PutInProduct> putInProducts = null;
            var putInIds = gItemList.Where(o => o.PutInId != 0).Select(o => o.PutInId).ToList();
            if (putInIds.Count != 0)
                putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mid, putInIds, PutTypeEnum.Group);
            foreach (var ga in gas)
            {
                if (gItemDic.ContainsKey(ga.ID) == false)
                {
                    res.Add(ga.ID, 0);
                    continue;
                }

                var gItems = gItemDic[ga.ID];
                //var pValueIds = gItems.Select(x => x.PropertyValueIds).ToList();
                //var skus = skuList.Where(x => pValueIds.Contains(x.PropertyValueIds)).ToList();
                var _putInIds = gItems.Select(x => x.PutInId).ToList();

                var totalStoreCount = putInProducts?.Where(x => _putInIds.Contains(x.ID)).Sum(x => x.StoreOverCount) ?? 0; //获取拼团活动下，某商品参与活动中所有规格的总库存

                //计算拼团中的拼团订单，最低所需库存数量,假设一人最低购买一件

                long minNeedStoreCount = 0;
                if (gOrderDic.ContainsKey(ga.ID))
                {
                    var gOrders = gOrderDic[ga.ID];
                    minNeedStoreCount = gOrders.Sum(x => x.RemainCount) * 1;
                    if (ga.IsAutoFull == true && ga.AutoNumber > 0)
                    {
                        //TODO: 后台有配置人数阙值的自动成团，这块是不是需要剔除掉
                    }
                }

                var validStoreCount = totalStoreCount - minNeedStoreCount;
                validStoreCount = validStoreCount <= 0 ? 0 : validStoreCount;//最小返回0，负数会导致计算出错

                res.Add(ga.ID, validStoreCount);
            }

            return new Tuple<Dictionary<long, long>, IEnumerable<PutInProduct>>(res, putInProducts);
        }

        /// <summary>
        /// 还原订单剩余可参与人数
        /// </summary>
        /// <param name="gOrderID"></param>
        public void ResetGroupOrder(string gOrderNo, GroupOrderStatus groupOrderStatus)
        {
            //库存加一
            var updateRemainCount = gOrderRep.OperatingRemainCount(gOrderNo, 1);

            //新团处理
            if (groupOrderStatus == GroupOrderStatus.SystemClose)
            {
                CloseGroupOrder(gOrderNo);//关闭拼团订单
            }
        }

        /// <summary>
        /// 还原订单剩余可参与人数
        /// </summary>
        /// <param name="orderNo"></param>
        public void ResetGroupOrder(string orderNo)
        {
            var gJoin = gJoinRep.Get(x => x.OrderNo == orderNo);

            if (gJoin == null)
            {
                return;
            }

            var gOrder = gOrderRep.Get(x => x.GroupOrderNo == gJoin.GroupOrderNo);
            if (gOrder == null)
            {
                return;
            }

            //新团，如果取消时，需要关闭拼团订单
            if (gOrder.GroupOrderStatus == GroupOrderStatus.Request)
            {
                CloseGroupOrder(gOrder.GroupOrderNo);
            }
            else
            {
                gOrderRep.OperatingRemainCount(gOrder.ID, 1, gOrder.Size);
            }
        }

        /// <summary>
        /// 关闭拼团订单
        /// </summary>
        /// <param name="gOrderID"></param>
        public void CloseGroupOrder(string gOrderNo)
        {
            gOrderRep.UpdateOne(x => x.GroupOrderNo == gOrderNo, u =>
                u.Set(x => x.GroupOrderStatus, GroupOrderStatus.SystemClose)
                .Set(x => x.RemainCount, 0));
        }

        /// <summary>
        /// 关闭拼团参与
        /// </summary>
        /// <param name="orderNo"></param>
        public void CloseGroupJoin(string orderNo)
        {
            gJoinRep.FindOneAndUpdate(x => x.OrderNo == orderNo, u =>
                     u.Set(x => x.JoinStatus, JoinStatus.Failed));
        }

        /// <summary>
        /// 添加一条拼团参与表数据
        /// </summary>
        /// <param name="groupJoin"></param>
        public void AddOneGroupJoin(GroupJoin groupJoin)
        {
            gJoinRep.Insert(groupJoin);
        }

        /// <summary>
        /// 根据拼团订单ID修改拼团订单状态
        /// </summary>
        /// <param name="gOrderID"></param>
        /// <param name="goStatus"></param>
        public void UpdateGroupOrderStatus(long gOrderID, GroupOrderStatus goStatus)
        {
            gOrderRep.FindOneAndUpdate(x => x.ID == gOrderID, u => u.Set(x => x.GroupOrderStatus, goStatus));
        }

        /// <summary>
        /// 开团时，根据拼团订单No修改拼团
        /// </summary>
        /// <param name="gOrderNo"></param>
        /// <param name="goStatus"></param>
        public void UpdateGroupOrder(string gOrderNo, long shopID, bool isOnlyBonusCreate)
        {
            DateTime now = DateTime.Now;//设置更新时间，用户拼单列表排序
            if (isOnlyBonusCreate)
            {
                gOrderRep.FindOneAndUpdate(x => x.GroupOrderNo == gOrderNo, u => u.Set(x => x.ShopID, shopID)
                    .Set(x => x.GroupOrderStatus, GroupOrderStatus.OnGrouping).Set(x => x.UpdateTime, now));
            }
            else
            {
                gOrderRep.FindOneAndUpdate(x => x.GroupOrderNo == gOrderNo, u => u.Set(x => x.ShopID, shopID).Set(x => x.UpdateTime, now));
            }
        }


        /// <summary>
        /// 拼团订单只有在拼团成功的时候才可以申请退款或核销受理备货等
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public Result CheckGroupOrder(Order order)
        {
            var result = new Result();
            if (order.OrderType != OrderType.Group)
            {
                return result;
            }
            var groupJoinItem = gJoinRep.Get(o => o.OrderNo == order.OrderNo);
            if (groupJoinItem == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单信息有误";
                return result;
            }
            if (groupJoinItem.JoinStatus != JoinStatus.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单入团失败";
                return result;
            }
            var gOrder = gOrderRep.Get(o => o.GroupOrderNo == groupJoinItem.GroupOrderNo);
            if (gOrder == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单信息有误";
                return result;
            }
            string str = string.Empty;
            switch (gOrder.GroupOrderStatus)
            {
                case GroupOrderStatus.None:
                    str = "该订单是拼团订单，该单信息有误";
                    break;
                case GroupOrderStatus.Success:
                    str = string.Empty;
                    break;
                case GroupOrderStatus.Request:
                    str = "该订单是拼团订单，该单未开团";
                    break;
                case GroupOrderStatus.OnGrouping:
                    str = "该订单是拼团订单，该单正在拼团中";
                    break;
                case GroupOrderStatus.Failed:
                    str = "该订单是拼团订单，该单拼团失败";
                    break;
                case GroupOrderStatus.SystemClose:
                    str = "该订单是拼团订单，该单系统已关闭";
                    break;
                default:
                    str = string.Empty;
                    break;
            }
            if (!string.IsNullOrEmpty(str))
            {
                result.Code = CodeEnum.Error;
                result.Message = str;
                return result;
            }

            return result;
        }

        #region 活动商品SKU合并相关
        /// <summary>
        /// 获取活动指定数量得商品（sku合并）
        /// </summary>
        /// <param name="outSkuList"></param>
        /// <param name="outGItemList"></param>
        /// <param name="mid"></param>
        /// <param name="maxSizeMul"></param>
        /// <param name="now"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        private void GetGroupItemList(List<GroupItemSModel> outSkuList, List<GroupItems> outGItemList, List<GroupActivity> outGaList, List<long> outGaIds, long mid, int maxSize, DateTime now, int pageIndex = 1, int pageSize = 5)
        {
            var gaList = gActivityRep.GetList(mid, now, false, pageIndex, pageSize);
            if (gaList.Count == 0)
            {
                return;
            }
            outGaList.AddRange(gaList);
            outGaIds.AddRange(gaList.Select(x => x.ID).ToList());
            var gItemList = gItemsRep.GetList(x => outGaIds.Contains(x.GAID) && x.IsOnLine && x.Status == Status.Normal);
            var skuList = ProductBusiness.GetInstance.GetGroupSkuList(mid, gaList, gItemList);

            outSkuList.AddRange(skuList);
            #region 获取拼团库存
            GetGroupStore(mid, gItemList, outSkuList);
            #endregion
            var mergeList = MergeGroupItemSModel(outSkuList, 1, maxSize);
            outSkuList.Clear();
            outSkuList.AddRange(mergeList);
            #region 过滤不必要得gItem
            var propertyValueIds = mergeList.Select(x => x.PropertyValueIds).ToList();
            outGItemList.AddRange(gItemList);
            var tempItemList = (from a in mergeList
                                join b in outGItemList on a.PropertyValueIds equals b.PropertyValueIds
                                where a.GAID == b.GAID
                                select b).ToList();
            outGItemList.Clear();
            outGItemList.AddRange(tempItemList);
            #endregion
            outGItemList = outGItemList.Distinct().ToList();

            if (mergeList.Count < maxSize && gaList.Count == pageSize)
            {
                GetGroupItemList(mergeList, outGItemList, outGaList, outGaIds, mid, maxSize, now, pageIndex + 1, pageSize);
            }
        }



        /// <summary>
        /// 合并活动商品规格数据
        /// </summary>
        /// <param name="skuList"></param>
        /// <returns></returns>
        private List<GroupItemSModel> MergeGroupItemSModel(List<GroupItemSModel> skuList, int pageIndex = 1, int count = 10)
        {
            skuList = skuList.OrderByDescending(x => x.GARank).ThenBy(x => x.IsSaleOut).ThenByDescending(x => x.Rank).ThenByDescending(x=>x.ProductID).ToList();
            var data = from a in skuList
                       group a by new { a.ProductID, a.GAID } into gp
                       select new GroupItemSModel
                       {
                           ProductID = gp.Key.ProductID,
                           PhotoDefault = gp.Select(x => x.PhotoDefault).FirstOrDefault(),
                           GARank = gp.Select(x => x.GARank).FirstOrDefault(),
                           GAID = gp.Select(x => x.GAID).FirstOrDefault(),
                           GAType = gp.Select(x => x.GAType).FirstOrDefault(),
                           IsDefault = gp.Select(x => x.IsDefault).FirstOrDefault(),
                           IsSaleOut = gp.Select(x => x.IsSaleOut).FirstOrDefault(),
                           JoinAvatars = gp.Select(x => x.JoinAvatars).FirstOrDefault(),
                           JoinCount = gp.Select(x => x.JoinCount).FirstOrDefault(),
                           MarketPrice = gp.Select(x => x.MarketPrice).FirstOrDefault(),
                           Point = gp.Select(x => x.Point).FirstOrDefault(),
                           Price = gp.Select(x => x.Price).FirstOrDefault(),
                           ProductName = gp.Select(x => x.ProductName).FirstOrDefault(),
                           PropertyValueIds = gp.Select(x => x.PropertyValueIds).FirstOrDefault(),
                           PropertyValueNames = gp.Select(x => x.PropertyValueNames).FirstOrDefault(),
                           QtyLimit = gp.Select(x => x.QtyLimit).FirstOrDefault(),
                           Size = gp.Select(x => x.Size).FirstOrDefault(),
                           StoreCount = gp.Select(x => x.StoreCount).FirstOrDefault(),
                           SumPrice = gp.Select(x => x.SumPrice).FirstOrDefault(),
                       };
            return data.Skip((pageIndex - 1) * count).Take(count).ToList();
        }

        #endregion


        /// <summary>
        /// 新会员专享限制校验
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="gaList"></param>
        /// <param name="gorderID"></param>
        /// <returns></returns>
        public Result CheckActivityLimit(long mid, long uid, List<GroupActivity> gaList, long gorderID)
        {
            Result result = new Result();
            bool isLimit = gaList.FirstOrDefault(x => x.LimitType == GroupLimitType.NewMember) != null;
            if (!isLimit)
            {
                return result;
            }
            var res = UserInfoBusiness.GetInstance.GetCardApplyTime(mid, uid);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取会员信息失败";
                return result;
            }
            JoinType currentJoinType = gorderID > 0 ? JoinType.Member : JoinType.Owner;
            DateTime? applyTime = res.Data;
            foreach (var item in gaList)
            {
                if (item.LimitType != GroupLimitType.NewMember) { continue; }
                if (!item.JoinTypeList.Contains(currentJoinType))
                {
                    continue;
                }
                if (item.JoinTypeList != null && item.JoinTypeList.Count > 0)
                {
                    if (item.JoinTypeList.Contains(JoinType.Owner) && !item.JoinTypeList.Contains(JoinType.Member) && gorderID > 0)
                    {
                        continue;
                    }

                    if (item.JoinTypeList.Contains(JoinType.Member) && !item.JoinTypeList.Contains(JoinType.Owner) && gorderID == 0)
                    {
                        continue;
                    }

                    if (!applyTime.HasValue)
                    {
                        result.Code = CodeEnum.UserMemberNull;
                        result.Message = "仅限新会员专享";
                        return result;
                    }

                    if (item.TimeLimitType == GroupTimeLimit.Activity)
                    {

                        if (item.STime > applyTime.Value || item.ETime < applyTime.Value)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = "仅限活动有效期内开卡会员参与";
                            return result;
                        }
                    }
                    else if (item.TimeLimitType == GroupTimeLimit.Day)
                    {
                        var now = DateTime.Now;
                        if (applyTime.Value.AddDays(item.LimitDays) < now)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = $"仅限{item.LimitDays}天内开卡会员参与";
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "拼团活动数据有误";
                        return result;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 获取含有库存的商品Id
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<long> GetHaveStoreProductId(UnitOfWork work, long mallId, List<long> productIds) {
            var nowTime = DateTime.Now;
            var filter = GroupActivityRepository.Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal && x.IsOnLine && x.STime <= nowTime && x.ETime > nowTime);
            var project = GroupActivityRepository.Projection.Include(x => x.ID);
            var actIds = gActivityRep.GetList(filter: filter,projection: project).Select(x=>x.ID).ToList();
            if (actIds.Count == 0) { return new List<long>(); }
            //var ids = gItemsRep.GetList(x => actIds.Contains(x.GAID) && x.Status == Status.Normal).Select(x => x.ItemID).ToList();
            var actIdStr = actIds.Select(x => x + "").ToList();
            return work.putInProductRep.GetList(x => productIds.Contains(x.ProductID) && x.PutType == PutTypeEnum.Group && actIdStr.Contains(x.ThirdID) && x.Status == Mc.Mall.Enum.Status.Normal && x.StoreOverCount > 0, readPreference: EntityFramework.Repository.ReadPreference.Secondary).Select(x => x.ProductID).ToList();
        }

        /// <summary>
        /// 获取商场所有的拼团活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<GroupActivity> GetActivities(long mallId) {
            return gActivityRep.GetList(mallId, DateTime.Now, false, 1, 100);
        }

        public List<GroupItems> GetItemsByActIds(List<long> actIds) {
            return gItemsRep.GetListByActIds(actIds);
        }

        public void FilterGroupSkuValues(long mallId, List<string> skuIds) {
            var now = DateTime.Now;
            var gActs= gActivityRep.GetList(x => x.MallID == mallId && x.IsOnLine && x.STime < now && x.ETime > now);
            if (gActs.Count == 0) { 
            
            }
            var actIds = gActs.Select(x => x.ID).ToList();
            var gItems= gItemsRep.GetList(x=>actIds.Contains(x.GAID)&&x.IsOnLine&& skuIds.Contains(x.PropertyValueIds));

        }
    }
}
