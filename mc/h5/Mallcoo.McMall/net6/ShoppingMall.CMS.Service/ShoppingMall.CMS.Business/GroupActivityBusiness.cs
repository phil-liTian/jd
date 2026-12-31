using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.Repository;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class GroupActivityBusiness
    {
        #region GetInstance

        private static Lazy<GroupActivityBusiness> _instance = new Lazy<GroupActivityBusiness>(() => new GroupActivityBusiness());
        public static GroupActivityBusiness GetInstance => _instance.Value;
        private GroupActivityBusiness()
        { }
        #endregion
        #region repo

        GroupActivityRepository groupActivityRepository => RepositoryContainer.Resolve<GroupActivityRepository>();
        GroupSettingRepository groupSettingRepository => RepositoryContainer.Resolve<GroupSettingRepository>();
        GroupItemsRepository groupItemsRepository => RepositoryContainer.Resolve<GroupItemsRepository>();
        GroupLadderRepository groupLadderRepository => RepositoryContainer.Resolve<GroupLadderRepository>();
        GroupLadderItemsRepository groupLadderItemsRepository => RepositoryContainer.Resolve<GroupLadderItemsRepository>();

        /// <summary>
        /// 拼团订单仓储
        /// </summary>
        GroupOrderRepository gOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        /// <summary>
        /// 拼团参与 仓储
        /// </summary>
        GroupJoinRepository gJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();


        #endregion
        #region api

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<GroupActivityModel>, long> GetList(GroupListRequestModel request)
        {
            var result = new Result<List<GroupActivityModel>, long>();
            try
            {
                // 获取列表
                var list = groupActivityRepository.GetList(request.MallID, request.Name, request.StartTime, request.EndTime, request.LineStatus, request.GAType, request.PageIndex, request.PageSize);
                //var json = Newtonsoft.Json.JsonConvert.SerializeObject(list);
                result.Data = list.Select(x => new GroupActivityModel
                {
                    ID = x.ID,
                    MallID = x.MallID,
                    STime = x.STime,
                    ETime = x.ETime,
                    Name = x.Name,
                    Rank = x.Rank,
                    GAType = x.GAType,
                    IsOnLine = x.IsOnLine
                }).ToList();

                #region 统计成团订单数、成团总人数、销售金额、消耗积分

                var gaIDs = list.Select(x => x.ID).ToList();

                //仅获取拼团成功的拼团订单
                var gOrders = gOrderRep.GetList(x => gaIDs.Contains(x.GAID) && x.GroupOrderStatus == GroupOrderStatus.Success);
                var gOrderNos = gOrders.Select(x => x.GroupOrderNo).ToList();

                //仅获取参与成功，且非机器人参与信息
                var gJoinList = gJoinRep.GetList(x => gOrderNos.Contains(x.GroupOrderNo)
                    && (x.JoinType == JoinType.Owner || x.JoinType == JoinType.Member) //有效参与信息，机器人不获取
                    && x.JoinStatus == JoinStatus.Success);//参与成功

                var gJoinDic = gJoinList.GroupBy(x => x.GAID).ToDictionary(x => x.Key);

                //获取原始订单信息
                var orderNos = gJoinList.Select(x => x.OrderNo).ToList();
                List<Order> orderList = new List<Order>();
                using (var work = new OrderUnitOfWork())
                {
                    orderList = work.OrderRep.GetList(x => orderNos.Contains(x.OrderNo)).ToList();
                }

                foreach (var item in result.Data)
                {
                    if (gJoinDic.ContainsKey(item.ID) == false)
                    {
                        continue;
                    }
                    var gjoins = gJoinDic[item.ID];
                    var _orderNos = gjoins.Select(x => x.OrderNo).ToList();
                    var orders = orderList.Where(x => _orderNos.Contains(x.OrderNo)).ToList();

                    item.GroupOrderCount = gjoins.Count();//成团订单数
                    item.GroupPeopleCount = gjoins.Select(x => x.UID).Distinct().Count();//成团总人数
                    item.TotalPrice = orders.Sum(x => x.TotalPrice);//销售金额
                    item.TotalPoints = orders.Sum(x => x.TotalPoints);//消耗积分
                }

                #endregion

                // 获取总数
                result.Data2 = groupActivityRepository.GetCount(request.MallID, request.Name, request.StartTime, request.EndTime, request.LineStatus, request.GAType, request.PageIndex, request.PageSize);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }
        /// <summary>
        /// 获取拼团活动详情
        /// </summary>
        public Result<GroupDetailModel> GetDetail(GroupGetDetailRequest request)
        {
            var result = new Result<GroupDetailModel>();
            try
            {
                var entity = groupActivityRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }
                var ladderItems = groupLadderRepository.GetList(x => x.GAID == entity.ID).OrderBy(x => x.Size).ToList();
                var groupItems = groupItemsRepository.GetList(x => x.GAID == entity.ID && x.Status == Status.Normal).OrderByDescending(o => o.Rank);
                var groupItemIds = groupItems.Select(x => x.ID).ToList();
                var groupLadderItems = groupLadderItemsRepository.GetList(x => groupItemIds.Contains(x.GItemID) && x.Status == Status.Normal);
                var putInIds = groupItems.Select(o => o.PutInId).ToList();
                var putInProducts = GetGroupStore(request.MallID, putInIds);
                result.Data = new GroupDetailModel
                {
                    ID = entity.ID,
                    STime = entity.STime,
                    ETime = entity.ETime,
                    Name = entity.Name,
                    MallID = entity.MallID,
                    Rank = entity.Rank,
                    Period = entity.Period,
                    GAType = entity.GAType,
                    IsPublic = entity.IsPublic,
                    IsAutoFull = entity.IsAutoFull,
                    AutoGroupType = entity.AutoGroupType,
                    AutoNumber = entity.AutoNumber,
                    IsParentDisCount = entity.IsParentDisCount,
                    LimitDays = entity.LimitDays,
                    LimitType = entity.LimitType,
                    JoinTypeList = entity.JoinTypeList,
                    TimeLimitType = entity.TimeLimitType,
                    GroupItems = groupItems.Select(x => new GroupItemsDetailModel
                    {
                        ID = x.ID,
                        ItemType = x.ItemType,
                        PropertyValueIds = x.PropertyValueIds,
                        ProductID = x.ItemID,
                        ItemID = x.ItemID,
                        Rank = x.Rank,
                        GroupStock = putInProducts.ContainsKey(x.PutInItemId + "") ? putInProducts[x.PutInItemId + ""].StoreOverCount : 0,
                        GroupLadderItems = groupLadderItems.Where(g => g.GItemID == x.ID).OrderByDescending(o => o.GroupPrice).ToList()
                    }).ToList(),
                    GroupLadder = ladderItems,
                    StockReleaseType = entity.StockReleaseType
                };

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        private Dictionary<string, PutInProduct> GetGroupStore(long mallId, List<long> putInIds)
        {
            var putInProducts = new Dictionary<string, PutInProduct>();
            if (putInIds.Count != 0)
            {
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                {
                    MallId = mallId,
                    PutType = (int)PutTypeEnum.Group,
                    PutInIds = putInIds
                });
                if (response.Code != 1)
                {
                    throw new Exception(response.Message);
                }
                if (response.Data?.PutInProducts?.Count() > 0)
                {
                    var putProductList = Web.Util.ModelConverter.ConvertObject<List<PutInProductItem>, List<PutInProduct>>(response.Data.PutInProducts.ToList());
                    putInProducts = putProductList.ToDictionary(o => o.ChildItemId, t => t);
                }
            }

            return putInProducts;
        }

        public Result Online(GroupOnlineRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                groupActivityRepository.FindOneAndUpdate(x => x.ID == request.ID,
                      u => u.Set(x => x.IsOnLine, request.IsOnline)
                      .Set(x => x.UpdateTime, now)
                      .Set(x => x.UpdatorID, userID)
                      .Set(x => x.Updator, userName));
                var groupItems = groupItemsRepository.GetList(x => x.GAID == request.ID && x.Status == Status.Normal);
                if (groupItems.Any())
                {
                    foreach (var item in groupItems)
                    {
                        groupItemsRepository.FindOneAndUpdate(x => x.ID == item.ID,
                        u => u.Set(x => x.IsOnLine, request.IsOnline)
                        .Set(x => x.UpdateTime, now)
                        .Set(x => x.UpdatorID, userID)
                        .Set(x => x.Updator, userName));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }
        public Result Delete(GroupDeleteRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var groupActivity = groupActivityRepository.Get(x => x.ID == request.ID);
                var groupItem = groupItemsRepository.GetList(x => x.GAID == request.ID);
                groupActivity.UpdateTime = now;
                groupActivity.UpdatorID = userID;
                groupActivity.Updator = userName;
                ReturnGroupStock(groupActivity, groupItem);
                groupActivityRepository.FindOneAndUpdate(x => x.ID == request.ID,
                      u => u.Set(x => x.Status, Status.Deleted)
                      .Set(x => x.UpdateTime, now)
                      .Set(x => x.UpdatorID, userID)
                      .Set(x => x.Updator, userName));
                //删除商品
                var groupItems = groupItemsRepository.GetList(x => x.GAID == request.ID && x.Status == Status.Normal);
                if (groupItems.Any())
                {
                    foreach (var item in groupItems)
                    {
                        groupItemsRepository.FindOneAndUpdate(x => x.ID == item.ID,
                        u => u.Set(x => x.Status, Status.Deleted)
                        .Set(x => x.UpdateTime, now)
                        .Set(x => x.UpdatorID, userID)
                        .Set(x => x.Updator, userName));
                    }
                    //删除价格
                    var groupItemsIds = groupItems.Select(x => x.ID).ToList();
                    var groupItemsLadders = groupLadderItemsRepository.GetList(x => groupItemsIds.Contains(x.GItemID) && x.Status == Status.Normal);
                    if (groupItemsLadders.Any())
                    {
                        foreach (var item in groupItemsLadders)
                        {
                            groupLadderItemsRepository.FindOneAndUpdate(x => x.ID == item.ID,
                            u => u.Set(x => x.Status, Status.Deleted)
                            .Set(x => x.UpdateTime, now)
                            .Set(x => x.UpdatorID, userID)
                            .Set(x => x.Updator, userName));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 删除退还拼团库存
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="groupActivity"></param>
        /// <param name="groupItem"></param>
        private void ReturnGroupStock(GroupActivity groupActivity, List<GroupItems> groupItem)
        {
            var items = groupItem?.Where(t => t.PutInId != 0).Select(o => o.PutInId).ToList();
            if (items.Count > 0)
            {
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                {
                    MallId = groupActivity.MallID,
                    PutType = (int)PutTypeEnum.Group,
                    PutInIds = items
                });
                if (response.Code != 1)
                {
                    throw new Exception(response.Message);
                }
                var delItems = new List<DeleteItem>();

                foreach (var item in response.Data.PutInProducts)
                {
                    if (item.StoreOverCount == 0)
                    {
                        continue;
                    }
                    delItems.Add(new DeleteItem
                    {
                        ProductID = item.ProductID,
                        ShopID = item.ShopID,
                        Stock = item.StoreOverCount,
                        SkuID = item.SkuID,
                        ChildItemId = item.ChildItemId
                    });
                }
                var res = PutInProducts(new PutInProductRequest
                {
                    MallID = groupActivity.MallID,
                    PutType = (int)PutTypeEnum.Group,
                    ThirdID = groupActivity.ID + "",
                    ThirdName = groupActivity.Name,
                    OperateTime = groupActivity.UpdateTime,
                    Operater = groupActivity.Updator,
                    OperaterID = groupActivity.CreatorID,
                    AddCollection = null,
                    UpdCollection = null,
                    DelCollection = delItems
                });
                // 库存投放失败
                if (res.Code != CodeEnum.Success)
                {
                    using (var work = new UnitOfWork())
                    {
                        PutInProductError(work, res.Data?.ErrorList);
                    }
                }
            }
        }

        public Result ChangeRank(GroupChangeRankRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                groupActivityRepository.FindOneAndUpdate(x => x.ID == request.ID,
                      u => u.Set(x => x.Rank, request.Rank)
                      .Set(x => x.UpdateTime, now)
                      .Set(x => x.UpdatorID, userID)
                      .Set(x => x.Updator, userName));
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }
        /// <summary>
        /// 保存
        /// </summary>
        public Result<GroupActivityRequest> Save(GroupActivityRequest entity)
        {
            var result = new Result<GroupActivityRequest>();
            try
            {

                #region 验证

                // 验证拼团价是否小于销售价
                ValidateLessThanSumprice(entity);

                // 验让sku同一时段是否已存在拼团
                var groupActivityIds = groupActivityRepository.GetList(x => x.MallID == entity.MallID && x.ID != entity.ID && x.Status == Status.Normal &&
                                                                    ((x.STime >= entity.STime && x.STime <= entity.ETime) ||
                                                                    (x.ETime >= entity.STime && x.ETime <= entity.ETime) ||
                                                                    (entity.STime >= x.STime && entity.STime <= x.ETime) ||
                                                                    (entity.ETime >= x.STime && entity.ETime <= x.ETime))).Select(x => x.ID).ToList();
                if (groupActivityIds.Any())
                {
                    //获取重叠活动下的商品
                    var groupItemIds = groupItemsRepository.GetList(x => groupActivityIds.Contains(x.GAID) && x.Status == Status.Normal).Select(x => x.PropertyValueIds).ToList();
                    var entityPropertyValueIds = entity.GroupItems.Select(x => new { x.PropertyValueIds, x.PropertyValueNames }).ToList();
                    foreach (var item in entityPropertyValueIds)
                    {
                        if (groupItemIds.Contains(item.PropertyValueIds))
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = $"以下商品规格在同一时段已存在拼团活动：{item.PropertyValueNames}";
                            return result;
                        }
                    }
                }
                if (entity.LimitType == GroupLimitType.NewMember && entity.TimeLimitType == GroupTimeLimit.Day && (entity.LimitDays < 1 || entity.LimitDays > 365))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"新会员专享开卡时间限制仅支持365天之间的正整数";
                    return result;
                }

                if (entity.LimitType == GroupLimitType.NewMember && (entity.JoinTypeList == null || entity.JoinTypeList.Count == 0) && !entity.JoinTypeList.Contains(JoinType.Member) && !entity.JoinTypeList.Contains(JoinType.Owner))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"请选择参与用户身份限制";
                    return result;
                }
                #endregion
                using (UnitOfWork work = new UnitOfWork())
                {

                    // 修改
                    if (entity.ID > 0)
                    {
                        //修改活动
                        UpdateGroup(work, entity);

                    }
                    else //新增
                    {
                        InsertGroup(work, entity);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 添加拼团活动
        /// </summary>
        /// <param name="work"></param>
        /// <param name="entity"></param>
        private void InsertGroup(UnitOfWork work, GroupActivityRequest entity)
        {
            var result = new Result();

            var groupActivity = new GroupActivity
            {
                MallID = entity.MallID,
                Name = entity.Name,
                STime = entity.STime,
                ETime = entity.ETime,
                GAType = entity.GAType,
                Period = entity.Period,
                Rank = entity.Rank,
                AutoGroupType = entity.AutoGroupType,
                AutoNumber = entity.AutoNumber,
                IsOnLine = false,
                IsAutoFull = entity.IsAutoFull,
                IsParentDisCount = entity.IsParentDisCount,
                IsPublic = entity.IsPublic,
                LimitType = entity.LimitType,
                JoinTypeList = entity.JoinTypeList,
                LimitDays = entity.LimitType == GroupLimitType.NewMember ? entity.LimitDays : 0,
                TimeLimitType = entity.TimeLimitType,
                StockReleaseType = entity.StockReleaseType,
                CreateTime = entity.CreateTime,
                Creator = entity.Creator,
                CreatorID = entity.CreatorID,
                UpdateTime = entity.UpdateTime,
                Updator = entity.Updator,
                UpdatorID = entity.UpdatorID,
            };

            // 新增拼团活动
            groupActivityRepository.InsertOne(groupActivity);

            //添加库存

            //投放库存
            entity.ID = groupActivity.ID;
            Result<PutInProductResponse> res = PutInStore(work, entity, PutTypeEnum.Group, new List<GroupItems>());
            // 库存投放失败
            if (res.Code != CodeEnum.Success)
            {
                PutInProductError(work, res.Data?.ErrorList);
                return;
            }

            //新增阶梯
            foreach (var ladderItem in entity.GroupLadder)
            {
                var groupLadder = new GroupLadder
                {
                    MallID = entity.MallID,
                    Size = ladderItem.Size,
                    GAID = groupActivity.ID
                };
                groupLadderRepository.InsertOne(groupLadder);
                ladderItem.ID = groupLadder.ID;
            }
            var groupLadderList = entity.GroupLadder.OrderBy(x => x.Size).ToList();
            //新增拼团商品
            foreach (var item in entity.GroupItems)
            {
                var putInId = res.Data?.putInItems?.FirstOrDefault(o => o.ChildItemId == item.PutInItemId + "")?.ID ?? 0;
                var groupItem = new GroupItems
                {
                    GAID = groupActivity.ID,
                    MallID = entity.MallID,
                    ItemID = item.ItemID,
                    ItemType = GroupItemType.Goods,
                    PropertyValueIds = item.PropertyValueIds,
                    Rank = item.Rank,
                    IsOnLine = groupActivity.IsOnLine,
                    CreateTime = entity.CreateTime,
                    Creator = entity.Creator,
                    CreatorID = entity.CreatorID,
                    UpdateTime = entity.UpdateTime,
                    Updator = entity.Updator,
                    UpdatorID = entity.UpdatorID,
                    PutInId = putInId,
                    PutInItemId = item.PutInItemId
                };
                groupItemsRepository.InsertOne(groupItem);

                //新增拼团价格
                var groupPriceLadderItems = item.GroupLadderItems.Where(x => x.GLItemType == GLItemType.GroupPrice).OrderByDescending(x => x.GroupPrice).ToList();
                var ladderPriceLadderItems = item.GroupLadderItems.Where(x => x.GLItemType == GLItemType.LearderPrice).OrderByDescending(x => x.GroupPrice).ToList();
                foreach (var ladderItem in item.GroupLadderItems)
                {
                    var groupLadderItem = new GroupLadderItems
                    {
                        GItemID = groupItem.ID,
                        MallID = entity.MallID,
                        GLadderID = ladderItem.GLItemType == GLItemType.GroupPrice ? GetGLadderID(ladderItem, groupPriceLadderItems, groupLadderList) : GetGLadderID(ladderItem, ladderPriceLadderItems, groupLadderList),
                        GLItemType = ladderItem.GLItemType,
                        GroupPrice = ladderItem.GroupPrice,
                        Price = ladderItem.Price,
                        Points = ladderItem.Points,
                        CreateTime = entity.CreateTime,
                        Creator = entity.Creator,
                        CreatorID = entity.CreatorID,
                        UpdateTime = entity.UpdateTime,
                        Updator = entity.Updator,
                        UpdatorID = entity.UpdatorID
                    };
                    groupLadderItemsRepository.InsertOne(groupLadderItem);
                }
            }
        }

        ///
        private void UpdateGroup(UnitOfWork work, GroupActivityRequest entity)
        {

            groupActivityRepository.FindOneAndUpdate(x => x.ID == entity.ID,
                      u => u.Set(x => x.STime, entity.STime)
                      .Set(x => x.ETime, entity.ETime)
                      .Set(x => x.Name, entity.Name)
                      .Set(x => x.Rank, entity.Rank)
                      .Set(x => x.IsPublic, entity.IsPublic)
                      .Set(x => x.IsAutoFull, entity.IsAutoFull)
                      .Set(x => x.AutoGroupType, entity.AutoGroupType)
                      .Set(x => x.AutoNumber, entity.AutoNumber)
                      .Set(x => x.LimitType, entity.LimitType)
                      .Set(x => x.JoinTypeList, entity.JoinTypeList)
                      .Set(x => x.LimitDays, entity.LimitType == GroupLimitType.NewMember ? entity.LimitDays : 0)
                      .Set(x => x.TimeLimitType, entity.TimeLimitType)
                      .Set(x => x.StockReleaseType, entity.StockReleaseType)
                      .Set(x => x.IsRelease, false)
                      .Set(x => x.UpdateTime, entity.UpdateTime)
                      .Set(x => x.UpdatorID, entity.UpdatorID)
                      .Set(x => x.Updator, entity.Updator));
            var groupItemList = groupItemsRepository.GetList(x => x.GAID == entity.ID);
            Result<PutInProductResponse> res = PutInStore(work, entity, PutTypeEnum.Group, groupItemList);
            if (res.Code != CodeEnum.Success)
            {
                PutInProductError(work, res.Data?.ErrorList);
                return;
            }
            //删除商品
            var groupItems = groupItemsRepository.GetList(x => x.GAID == entity.ID).Select(x => x.ID);
            var newItemIds = entity.GroupItems.Select(x => x.ID);
            var delItemIds = groupItems.Where(x => !newItemIds.Contains(x)).ToList();
            if (delItemIds.Any())
            {
                foreach (var itemId in delItemIds)
                {
                    groupItemsRepository.FindOneAndUpdate(x => x.ID == itemId,
                           u => u.Set(x => x.Status, Status.Deleted)
                           .Set(x => x.MallID, entity.MallID)
                           .Set(x => x.UpdateTime, entity.UpdateTime)
                           .Set(x => x.UpdatorID, entity.UpdatorID)
                           .Set(x => x.Updator, entity.Updator));
                }
                //删除商品价格
                var delgroupladderitemIds = groupLadderItemsRepository.GetList(x => delItemIds.Contains(x.GItemID)).Select(x => x.ID).ToList();
                foreach (var itemId in delgroupladderitemIds)
                {
                    groupLadderItemsRepository.FindOneAndUpdate(x => x.ID == itemId,
                           u => u.Set(x => x.Status, Status.Deleted)
                           .Set(x => x.MallID, entity.MallID)
                           .Set(x => x.UpdateTime, entity.UpdateTime)
                           .Set(x => x.UpdatorID, entity.UpdatorID)
                           .Set(x => x.Updator, entity.Updator));
                }
            }
            //更新商品
            foreach (var newItem in entity.GroupItems)
            {
                var putIn = res?.Data?.putInItems?.FirstOrDefault(x => x.SkuID == newItem.SpecID && newItem.PutInItemId + "" == x.ChildItemId) ?? null;
                //更新的商品
                if (newItem.ID > 0)
                {
                    var update = GroupItemsRepository.Update.Set(x => x.Rank, newItem.Rank)
                            .Set(x => x.MallID, entity.MallID)
                            .Set(x => x.PutInItemId, newItem.PutInItemId)
                            .Set(x => x.UpdateTime, entity.UpdateTime)
                            .Set(x => x.UpdatorID, entity.UpdatorID)
                            .Set(x => x.Updator, entity.Updator);
                    if (putIn != null)
                    {
                        update = update.Set(x => x.PutInId, putIn.ID);
                    }
                    groupItemsRepository.FindOneAndUpdate(x => x.ID == newItem.ID, update);
                    foreach (var newPrice in newItem.GroupLadderItems)
                    {
                        //更新拼团价格
                        groupLadderItemsRepository.FindOneAndUpdate(x => x.ID == newPrice.ID,
                        u => u.Set(x => x.GroupPrice, newPrice.GroupPrice)
                        .Set(x => x.MallID, entity.MallID)
                        .Set(x => x.Price, newPrice.Price)
                        .Set(x => x.Points, newPrice.Points)
                        .Set(x => x.UpdateTime, entity.UpdateTime)
                        .Set(x => x.UpdatorID, entity.UpdatorID)
                        .Set(x => x.Updator, entity.Updator));
                    }
                }
                //新增的商品
                else
                {
                    //阶梯列表
                    var groupLadderList = groupLadderRepository.GetList(x => x.GAID == entity.ID).OrderBy(x => x.Size).ToList();
                    //新增拼团商品
                    //foreach (var item in entity.GroupItems)
                    //{
                    var groupItem = new GroupItems
                    {
                        MallID = entity.MallID,
                        GAID = entity.ID,
                        ItemID = newItem.ItemID,
                        ItemType = GroupItemType.Goods,
                        PropertyValueIds = newItem.PropertyValueIds,
                        Rank = newItem.Rank,
                        IsOnLine = entity.IsOnLine,
                        CreateTime = entity.CreateTime,
                        Creator = entity.Creator,
                        CreatorID = entity.CreatorID,
                        UpdateTime = entity.UpdateTime,
                        Updator = entity.Updator,
                        UpdatorID = entity.UpdatorID,
                        PutInItemId = newItem.PutInItemId,
                        PutInId = putIn?.ID ?? 0
                    };
                    groupItemsRepository.InsertOne(groupItem);
                    //新增拼团价格
                    var groupPriceLadderItems = newItem.GroupLadderItems.Where(x => x.GLItemType == GLItemType.GroupPrice).OrderByDescending(x => x.GroupPrice).ToList();
                    var ladderPriceLadderItems = newItem.GroupLadderItems.Where(x => x.GLItemType == GLItemType.LearderPrice).OrderByDescending(x => x.GroupPrice).ToList();
                    foreach (var ladderItem in newItem.GroupLadderItems)
                    {
                        var groupLadderItem = new GroupLadderItems
                        {
                            MallID = entity.MallID,
                            GItemID = groupItem.ID,
                            GLadderID = ladderItem.GLItemType == GLItemType.GroupPrice ? GetGLadderID(ladderItem, groupPriceLadderItems, groupLadderList) : GetGLadderID(ladderItem, ladderPriceLadderItems, groupLadderList),
                            GLItemType = ladderItem.GLItemType,
                            GroupPrice = ladderItem.GroupPrice,
                            Price = ladderItem.Price,
                            Points = ladderItem.Points,
                            CreateTime = entity.CreateTime,
                            Creator = entity.Creator,
                            CreatorID = entity.CreatorID,
                            UpdateTime = entity.UpdateTime,
                            Updator = entity.Updator,
                            UpdatorID = entity.UpdatorID
                        };
                        groupLadderItemsRepository.InsertOne(groupLadderItem);
                    }
                    //}
                }
            }
        }

        /// <summary>
        /// 库存投放
        /// </summary>
        /// <param name="work"></param>
        /// <param name="entity"></param>
        /// <param name="gtoupItems"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        private Result<PutInProductResponse> PutInStore(UnitOfWork work, GroupActivityRequest entity, PutTypeEnum putType, List<GroupItems> groupItems)
        {
            Tuple<List<AddItem>, List<UpdateItem>, List<DeleteItem>> putInProductRequest = GetRequest(work, entity, groupItems);
            if (putInProductRequest.Item1.Count == 0 && putInProductRequest.Item2.Count == 0 && putInProductRequest.Item3.Count == 0)
            {
                return new Result<PutInProductResponse>();
            }
            return PutInProducts(new PutInProductRequest
            {
                MallID = entity.MallID,
                PutType = (int)putType,
                ThirdID = entity.ID + "",
                ThirdName = entity.Name,
                OperateTime = entity.UpdateTime,
                Operater = entity.Creator,
                OperaterID = entity.CreatorID,
                AddCollection = putInProductRequest.Item1,
                UpdCollection = putInProductRequest.Item2,
                DelCollection = putInProductRequest.Item3
            });
        }

        private void PutInProductError(UnitOfWork work, IEnumerable<ErrorInfo> errors)
        {
            if (errors == null)
            {
                return;
            }
            //输出没有库存的商品
            var productids = errors.Select(o => o.ProductId).ToList();
            var specIds = errors.Select(o => o.SpecId).ToList();
            var products = work.ProductRep.GetList(o => productids.Contains(o.ID)).ToDictionary(o => o.ID, t => t.Name);
            var productSpecs = work.ProductSpec.GetList(o => specIds.Contains(o.ID) && productids.Contains(o.ProductID)).ToDictionary(o => o.ID + "_" + o.ProductID, t => t.PropertyValueNames);
            StringBuilder str = new StringBuilder();
            str.Append("商品库存不够：");
            foreach (var item in errors)
            {
                str.Append($"{products[item.ProductId]}({productSpecs[item.SpecId + "_" + item.ProductId]})");
            }
            throw new Exception(str.ToString());
        }

        private Result<PutInProductResponse> PutInProducts(PutInProductRequest request)
        {
            var result = new Result<PutInProductResponse>();
            try
            {
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.PutInProduct(request);
                result.Code = response.Code == 1 ? CodeEnum.Success : CodeEnum.Error;
                result.Data = response.Data;
            }
            catch (Exception e)
            {

                throw new Exception(e.Message);
            }
            return result;
        }

        /// <summary>
        /// 获取添加库存 请求request
        /// </summary>
        /// <param name="work"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        private Tuple<List<AddItem>, List<UpdateItem>, List<DeleteItem>> GetRequest(UnitOfWork work, GroupActivityRequest entity, List<GroupItems> groupItems)
        {
            var addItems = new List<AddItem>();
            var updItems = new List<UpdateItem>();
            var delItems = new List<DeleteItem>();
            var products = new Dictionary<long, Product>();
            var putInProducts = new Dictionary<string, PutInProduct>();

            var productIds = entity.GroupItems.Select(o => o.ProductID).ToList();
            products = work.ProductRep.GetList(o => productIds.Contains(o.ID)).ToDictionary(o => o.ID, t => t);
            if (entity != null)
            {
                if (entity.ID > 0)
                {
                    var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                    {
                        MallId = entity.MallID,
                        ThirdID = entity.ID + "",
                        PutType = (int)PutTypeEnum.Group,
                    });
                    if (response.Code != 1)
                    {
                        throw new Exception(response.Message);
                    }
                    if (response.Data?.PutInProducts?.Count() > 0)
                    {
                        var putProductList = Web.Util.ModelConverter.ConvertObject<List<PutInProductItem>, List<PutInProduct>>(response.Data.PutInProducts.ToList());
                        putInProducts = putProductList.ToDictionary(o => o.ChildItemId, t => t);
                    }
                }
            }

            //没有ID的表示新增
            List<GroupItemsDetailModel> addList = new List<GroupItemsDetailModel>();
            //更新
            List<GroupItemsDetailModel> upList = new List<GroupItemsDetailModel>();
            if (putInProducts.Count == 0)
            {
                addList = entity.GroupItems;
            }
            else
            {
                foreach (var item in entity.GroupItems)
                {
                    long.TryParse(putInProducts?.Values?.FirstOrDefault(x => x.SkuID == item.SpecID)?.ChildItemId ?? "", out long putInItemId);
                    item.PutInItemId = putInItemId;
                    if (!putInProducts.ContainsKey(item.PutInItemId + ""))
                    {
                        addList.Add(item);
                    }
                    else
                    {
                        upList.Add(item);
                    }
                }
            }

            var maxId = entity?.GroupItems?.Select(o => o.PutInItemId)?.Max() ?? 0;
            foreach (var item in addList)
            {
                item.PutInItemId = ++maxId;
                addItems.Add(new AddItem
                {
                    ProductID = item.ProductID,
                    ShopID = products[item.ProductID].ShopID,
                    ProductSource = products[item.ProductID].ProductSource,
                    Stock = item.GroupStock,
                    SkuID = item.SpecID,
                    ChildItemId = item.PutInItemId + ""
                });
            }
            if (entity != null)
            {
                foreach (var item in upList)
                {
                    if (!putInProducts.ContainsKey("" + item.PutInItemId))
                    {
                        throw new Exception("数据错误");
                    }
                    var info = putInProducts["" + item.PutInItemId];
                    if (item.GroupStock - info.StoreOverCount != 0)
                    {
                        updItems.Add(new UpdateItem
                        {
                            ProductID = item.ProductID,
                            ShopID = products[item.ProductID].ShopID,
                            Stock = item.GroupStock - info.StoreOverCount,
                            SkuID = item.SpecID,
                            ChildItemId = item.PutInItemId + ""
                        });
                    }
                }
                //删除
                var childids = upList.Select(o => o.PutInItemId);
                var _childids = groupItems?.Where(o => o.PutInItemId != 0).Select(o => o.PutInItemId) ?? new List<long>();

                var delListChildids = _childids.Except(childids);

                foreach (var item in delListChildids)
                {
                    if (!putInProducts.ContainsKey(item + ""))
                    {
                        continue;
                    }
                    delItems.Add(new DeleteItem
                    {
                        ProductID = putInProducts[item + ""].ProductID,
                        ShopID = putInProducts[item + ""].ShopID,
                        Stock = putInProducts[item + ""].StoreOverCount,
                        SkuID = putInProducts[item + ""].SkuID,
                        ChildItemId = putInProducts[item + ""].ChildItemId
                    });
                }


            }

            return new Tuple<List<AddItem>, List<UpdateItem>, List<DeleteItem>>(addItems, updItems, delItems);
        }

        private long GetGLadderID(GroupLadderItems item, List<GroupLadderItems> groupLadderItems, List<GroupLadder> groupLadders)
        {
            var index = groupLadderItems.IndexOf(item);
            return groupLadders.Count <= index ? 0 : groupLadders[index].ID;
        }
        #endregion
        #region 商品
        public GroupProductAndSpecDomain GetGroupProductAndSpecList(ProductAndSpecDomain productList, long mallId, DateTime sTime, DateTime eTime)
        {
            var GroupProductList = new GroupProductAndSpecDomain
            {
                ProductCount = productList.ProductCount,
                ProductSaleDescs = productList.ProductSaleDescs,
                PhotoUrls = productList.PhotoUrls,
                Shops = productList.Shops,
                ProductSpecExpenses = productList.ProductSpecExpenses,
                Products = productList.Products
            };
            //首先获取活动时间重叠的活动
            var groupActivityIds = groupActivityRepository.GetList(x => x.MallID == mallId && x.Status == Status.Normal &&
                                                                    ((x.STime >= sTime && x.STime <= eTime) ||
                                                                    (x.ETime >= sTime && x.ETime <= eTime) ||
                                                                    (sTime >= x.STime && sTime <= x.ETime) ||
                                                                    (eTime >= x.STime && eTime <= x.ETime))).Select(x => x.ID).ToList();
            if (!groupActivityIds.Any())
            {
                GroupProductList.ProductSpecs = productList.ProductSpecs.Select(x => new GroupProSpec
                {
                    ID = x.ID,
                    ProductID = x.ProductID,
                    StoreCount = x.StoreCount,
                    PropertyValueIds = x.PropertyValueIds,
                    PropertyValueNames = x.PropertyValueNames,
                    IsJoin = false
                }).ToList();
                return GroupProductList;
            }
            //获取重叠活动下的商品
            var groupItemIds = groupItemsRepository.GetList(x => groupActivityIds.Contains(x.GAID) && x.Status == Status.Normal).Select(x => x.PropertyValueIds).ToList();
            GroupProductList.ProductSpecs = productList.ProductSpecs.Select(x => new GroupProSpec
            {
                ID = x.ID,
                ProductID = x.ProductID,
                StoreCount = x.StoreCount,
                PropertyValueIds = x.PropertyValueIds,
                PropertyValueNames = x.PropertyValueNames,
                IsJoin = groupItemIds.Contains(x.PropertyValueIds)
            }).ToList();
            return GroupProductList;
        }

        /// <summary>
        /// 验证拼团价是否小于销售价、商品已上架、sku可售、sku有库存
        /// </summary>
        /// <param name="entity"></param>
        private void ValidateLessThanSumprice(GroupActivityRequest entity)
        {
            var productIds = entity.GroupItems.Select(t => t.ItemID).ToList();
            var skuModelsResult = ProductBusiness.GetInstance.GetProductAndSpecList(entity.MallID, 0, productIds, "", pageSize: productIds.Count, includeGroup: false);
            if (skuModelsResult.Code != CodeEnum.Success)
            {
                throw new Exception($"获取商品价格等信息异常：{skuModelsResult.Message}");
            }
            foreach (var item in entity.GroupItems)
            {
                var skuMsg = $"{item.PropertyValueNames}";

                var spec = skuModelsResult.Data.ProductSpecs.FirstOrDefault(t => t.PropertyValueIds == item.PropertyValueIds);
                if (spec == null)
                {
                    throw new Exception($"找不到商品规格：{skuMsg}");
                }
                if (spec.StoreCount < 0)
                {
                    throw new Exception($"商品没有库存：{skuMsg}");
                }

                var specExp = skuModelsResult.Data.ProductSpecExpenses.FirstOrDefault(t => t.ProductSpecID == spec.ID);
                if (specExp == null)
                {
                    throw new Exception($"找不到商品规格价格信息：{skuMsg}");
                }
                //if (item.GroupStock > spec.StoreCount)
                //{
                //    throw new Exception($"拼团库存不能大于商品总库存：{skuMsg}");
                //}
                foreach (var priceItem in item.GroupLadderItems)
                {
                    // 拼团价必须小于销售价
                    if (priceItem.GroupPrice >= specExp.SumPrice)
                    {
                        throw new Exception($"拼团价必须小于销售价：{skuMsg}");
                    }
                }
            }
        }
        #endregion
        #region setting

        /// <summary>
        /// 保存配置
        /// </summary>
        public Result<GroupSetting> SaveSetting(GroupSetting entity)
        {
            var result = new Result<GroupSetting>();

            try
            {
                if (entity.ID > 0)
                {
                    if (!groupSettingRepository.Exists(t => t.MallID == entity.MallID && t.ID == entity.ID))
                    {
                        throw new Exception("找不到配置数据");
                    }

                    // 修改
                    groupSettingRepository.FindOneAndUpdate(x => x.ID == entity.ID, entity);
                }
                else
                {
                    // 新增
                    groupSettingRepository.InsertOne(entity);
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 获取配置
        /// </summary>
        public Result<GroupSetting> GetSetting(GroupSettingRequest request)
        {
            var result = new Result<GroupSetting>();
            try
            {
                var entity = groupSettingRepository.Get(t => t.MallID == request.MallID);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }
                result.Data = entity;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        #endregion

        /// <summary>
        /// 导出excel 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> Export(GroupListRequestModel request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.GroupList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/seckill/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetList(request).Data2;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;
            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;

        }

        /// <summary>
        /// excel 数据导出
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<GroupActivityModel> data, string tempFilePath, string fileName)
        {
            List<GroupExcelModel> table = new List<GroupExcelModel>();
            foreach (var item in data)
            {
                GroupExcelModel m = new GroupExcelModel();

                m.ActivityDate = item.STime.ToString("yyyy-MM-dd HH:mm") + "至" + item.ETime.ToString("yyyy-MM-dd HH:mm");
                m.Name = item.Name;
                m.Rank = item.Rank;
                m.GroupOrderCount = item.GroupOrderCount;
                m.GroupPeopleCount = item.GroupPeopleCount;
                m.TotalPoints = item.TotalPoints.ToString("N2");
                m.GAType = item.GAType.GetDescription();
                m.TotalPrice = item.TotalPrice.ToString("N2");
                m.Status = item.IsOnLine ? "已上线" : "已下线";
                table.Add(m);
            }
            new ExcelUtils<GroupExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }
    }
}
