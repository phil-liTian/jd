using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using Mc.UniqueCode.Client;
using MongoDB.Driver;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.Business.Utils;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Distribution;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Distribution;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 分销
    /// </summary>
    public class DistributionBusiness
    {
        #region GetInstance

        private static Lazy<DistributionBusiness> _instance = new Lazy<DistributionBusiness>(() => new DistributionBusiness());
        public static DistributionBusiness GetInstance => _instance.Value;
        private DistributionBusiness()
        { }
        #endregion

        #region repo

        /// <summary>
        /// 分销活动仓储
        /// </summary>
        DistributionActivityRepository dActivityRep => RepositoryContainer.Resolve<DistributionActivityRepository>();

        /// <summary>
        /// 分销内容仓储
        /// </summary>
        DistributionItemRepository dItemRep => RepositoryContainer.Resolve<DistributionItemRepository>();

        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 分销员表
        /// </summary>
        DistributerRepository distributerRep => RepositoryContainer.Resolve<DistributerRepository>();

        /// <summary>
        /// 分销交易单
        /// </summary>
        DistributionTradeRepository disTradeRepo => RepositoryContainer.Resolve<DistributionTradeRepository>();

        /// <summary>
        /// 分销订单
        /// </summary>
        DistributionOrderRepository disOrderRepo => RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 分销订单明细
        /// </summary>
        DistributionOrderDetailRepository disOrderDetailRepo => RepositoryContainer.Resolve<DistributionOrderDetailRepository>();

        /// <summary>
        /// 分销交易解冻任务 仓储
        /// </summary>
        DistributionReleaseTaskRepository disReleaseTaskRepo => RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

        /// <summary>
        ///  积分商城下载中心 导出任务表
        /// </summary>
        DownLoadTaskRepositoryAsync downLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        /// <summary>
        /// 分销参与用户统计 仓储
        /// </summary>
        DistributionCustomerRepository disCustomerRep => RepositoryContainer.Resolve<DistributionCustomerRepository>();

        /// <summary>
        /// 分销配置 仓储
        /// </summary>
        DistributionConfigRepository disConfigRep => RepositoryContainer.Resolve<DistributionConfigRepository>();


        #endregion

        #region 后台 - 分销活动 api

        /// <summary>
        /// 获取分销活动列表
        /// </summary>
        public Result<List<DActivityModel>, long> GetList(DActivityListRequest request)
        {
            var result = new Result<List<DActivityModel>, long>();
            try
            {
                // 获取列表
                var list = dActivityRep.GetList(request.MallID, request.Name, request.StartTime, request.EndTime, request.LineStatus, request.PageIndex, request.PageSize);
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(list);
                result.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DActivityModel>>(json);

                #region 统计字段获取
                var daIds = list.Select(x => x.ID).ToList();
                var filterList = new List<FilterDefinition<DistributionOrderDetail>>();
                filterList.Add(DistributionOrderDetailRepository.Filter.Where(x => daIds.Contains(x.DAID) && x.DOrderDetailType == DOrderDetailType.Order));
                var filter = DistributionOrderDetailRepository.Filter.And(filterList);
                var projection = DistributionOrderDetailRepository.Projection
                   .Include(x => x.ID)
                   .Include(x => x.DAID)
                   .Include(x => x.UID)
                   .Include(x => x.DOrderNo)
                   .Include(x => x.DistributerNo);

                var disOrderDetailList = disOrderDetailRepo.GetList(filter: filter, projection: projection);

                foreach (var item in result.Data)
                {
                    var disOrderDetails = disOrderDetailList.Where(x => x.DAID == item.ID);

                    item.DistributersCount = disOrderDetails.Select(x => x.DistributerNo).Distinct().Count();
                    item.CustomerCount = disOrderDetails.Select(x => x.UID).Distinct().Count();
                    item.DisOrderCount = disOrderDetails.Select(x => x.DOrderNo).Distinct().Count();

                }

                #endregion

                // 获取总数
                result.Data2 = dActivityRep.GetCount(request.MallID, request.Name, request.StartTime, request.EndTime, request.LineStatus);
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
        /// 获取分销活动基础信息
        /// </summary>
        public Result<DistributionActivity> GetDetail(DisBaseRequest request)
        {
            var result = new Result<DistributionActivity>();
            try
            {
                var entity = dActivityRep.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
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

        /// <summary> 
        /// 获取分销活动内容列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<DItemModel>> GetDItemList(DItemListRequest request)
        {
            var result = new Result<List<DItemModel>>();
            try
            {
                var entity = dItemRep.GetList(t => t.DAID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (entity == null)
                {
                    return result;
                }

                using (UnitOfWork work = new UnitOfWork())
                {
                    #region 补全信息获取

                    var productIds = entity.Select(x => x.ProductID).Distinct().ToList();
                    var PropertyValueIds = entity.Select(x => x.PropertyValueIds).Distinct().ToList();

                    //商品
                    var products = work.ProductRep.GetList(r => productIds.Contains(r.ID) && r.Status == Status.Normal);

                    // 商品规格
                    var productSpecs = work.ProductSpec.GetList(x => productIds.Contains(x.ProductID) && PropertyValueIds.Contains(x.PropertyValueIds) && x.Status == Status.Normal).ToList();

                    // 商品规格计费
                    var productSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == request.MallID && productIds.Contains(x.ProductID) && x.Status == Status.Normal).ToList();

                    // 商户信息
                    Dictionary<long, List<long>> groupByMalls = new Dictionary<long, List<long>>();
                    entity.GroupBy(A => A.MallID).ForEach(x =>
                    {
                        var shopids = x.Select(s => s.ShopID).Distinct().ToList();
                        groupByMalls.Add(x.Key, shopids);
                    });
                    List<Mc.Mall.Service.ContractModel.ShopInfoModel> shopInfos = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(groupByMalls);

                    //渠道信息
                    var channelIDs = entity.Select(x => x.ChannelID).Distinct().ToList();
                    var predicate_cha = PredicateBuilder.True<ProductChannel>();
                    predicate_cha = predicate_cha.And(r => channelIDs.Contains(r.ID));
                    var productChannels = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate_cha).ToList();

                    #endregion

                    #region 拼接结果集

                    List<DItemModel> DItemModelList = new List<DItemModel>();
                    foreach (var dItem in entity)
                    {
                        DItemModel dItemModel = ModelConverter.ConvertObject<DistributionItem, DItemModel>(dItem);

                        //商品和规格信息
                        var product = products.FirstOrDefault(x => x.ID == dItem.ProductID);
                        if (product == null) { continue; }
                        var spec = productSpecs.FirstOrDefault(x => x.PropertyValueIds == dItem.PropertyValueIds);
                        if (spec == null) { continue; }
                        var specExp = productSpecExpenses.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == spec.ID);
                        if (specExp == null) { continue; }
                        //渠道名称
                        var channel = productChannels.FirstOrDefault(x => x.ID == product.ChannelID);
                        string channelName = channel != null ? channel.Name : "自建";
                        //商户名称
                        var shop = shopInfos.FirstOrDefault(x => x.ShopID == product.ShopID);
                        string shopName = shop != null ? shop.ShopName : " -- ";

                        dItemModel.ProductName = product.Name;
                        dItemModel.ProductCode = product.Code;
                        dItemModel.PropertyValueNames = spec.PropertyValueNames;
                        dItemModel.ShopName = shopName;
                        dItemModel.ShopStatus = shop.Status == ShopStatus.Deleted ? Status.Deleted : Status.Normal;
                        dItemModel.ChannelName = channelName;
                        dItemModel.SumPrice = specExp.SumPrice;
                        dItemModel.StoreCount = spec.StoreCount;

                        DItemModelList.Add(dItemModel);
                    }
                    #endregion

                    result.Data = DItemModelList;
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
        /// 获取商品规格信息
        /// </summary>
        /// <param name="productList"></param>
        /// <param name="mallId"></param>
        /// <param name="sTime"></param>
        /// <param name="eTime"></param>
        /// <returns></returns>
        public Result<GetDisProductSpecDomain> GetProductAndSpecList(GetDisProductSpecRequest request)
        {
            Result<GetDisProductSpecDomain> result = new Result<GetDisProductSpecDomain>()
            {
                Data = new GetDisProductSpecDomain()
            };

            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    // 获取商品列表
                    var predicate = PredicateBuilder.True<Product>();
                    predicate = predicate.And(r => r.Status == Status.Normal && r.OnSaleStatus == OnSaleStatus.OnSale);


                    if (mallConfigRep.IsUsePCLByMallID(request.MallID))
                    {
                        predicate = predicate.And(r => r.MallID == request.MallID || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct));
                    }
                    else
                    {
                        predicate = predicate.And(r => r.MallID == request.MallID);
                    }


                    //获取商场下被禁用的商户Id,过滤被禁用商户的商品
                    var bannedShopIds = ShopShowConfigBusiness.GetInstance.GetBannedShopIdsByMallId(request.MallID, null);
                    if (bannedShopIds.Count > 0)
                    {
                        predicate = predicate.And(r => !bannedShopIds.Contains(r.ShopID));
                    }

                    if (request.ShopID > 0)
                    {
                        predicate = predicate.And(r => r.ShopID == request.ShopID);
                    }

                    IQueryable<Product> query = work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);

                    if (!string.IsNullOrEmpty(request.Keyword))
                    {
                        query = from a in work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate)
                                join b in work.ProductSpec.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                                 on a.ID equals b.ProductID
                                where a.Name.Contains(request.Keyword) || a.Code == request.Keyword || b.Code == request.Keyword
                                select a;
                    }
                    var skip = (request.PageIndex - 1) * request.PageSize;
                    var products = query.OrderByDescending(x => x.Rank).ThenByDescending(x => x.CreateTime).Skip(skip).Take(request.PageSize).ToList();
                    var idlist = products.Select(o => o.ID).ToList();//商品ID集合
                    if (products.Count <= 0)
                    {
                        return result;
                    }
                    //商品属性
                    var productPropertyValues = work.PropertyValueRep.GetList(x => idlist.Contains(x.ProductID) && x.Status == Status.Normal);

                    // 商品规格
                    var productSpecs = work.ProductSpec.GetList(x => idlist.Contains(x.ProductID) && x.Status == Status.Normal && x.StoreCount > 0 && x.IsSale).ToList();

                    // 商品规格计费
                    var productSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == request.MallID && idlist.Contains(x.ProductID) && x.Status == Status.Normal).ToList();

                    // 商户信息
                    Dictionary<long, List<long>> groupByMalls = new Dictionary<long, List<long>>();
                    products.GroupBy(A => A.MallID).ForEach(x =>
                    {
                        var shopids = x.Select(s => s.ShopID).Distinct().ToList();
                        groupByMalls.Add(x.Key, shopids);
                    });
                    List<Mc.Mall.Service.ContractModel.ShopInfoModel> shopInfos = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(groupByMalls);

                    //渠道信息
                    var channelIDs = products.Select(x => x.ChannelID).Distinct().ToList();
                    var predicate_cha = PredicateBuilder.True<ProductChannel>();
                    predicate_cha = predicate_cha.And(r => channelIDs.Contains(r.ID));
                    var productChannels = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate_cha).ToList();


                    Dictionary<long, ProductChannel> productChannelDic = new Dictionary<long, ProductChannel>();
                    Dictionary<long, string> shopDic = new Dictionary<long, string>();
                    foreach (var product in products)
                    {
                        var channel = productChannels.FirstOrDefault(x => x.ID == product.ChannelID);
                        var shop = shopInfos.FirstOrDefault(x => x.ShopID == product.ShopID);
                        if (!productChannelDic.ContainsKey(product.ID))
                        {
                            productChannelDic.Add(product.ID, channel == null ? new ProductChannel() { Name = "自建" } : channel);
                        }
                        if (!shopDic.ContainsKey(product.ID))
                        {
                            shopDic.Add(product.ID, shop == null ? "--" : shop.ShopName);
                        }
                    }

                    // 获取商品片
                    var photoUrls = ProductBusiness.GetInstance.GetPhotoByPIDList(idlist, true, ShoppingMall.Enum.PhotoType.ProductPhoto);

                    //获取起始时间重叠的活动内容
                    //var DActivities = DActivityRep.GetList(x => x.MallID == request.MallID && x.Status == Status.Normal &&
                    //                                                        ((x.STime >= request.STime && x.STime <= request.ETime) ||
                    //                                                        (x.ETime >= request.STime && x.ETime <= request.ETime) ||
                    //                                                        (request.STime >= x.STime && request.STime <= x.ETime) ||
                    //                                                        (request.ETime >= x.STime && request.ETime <= x.ETime)))
                    //                                                        .Select(x => x.ID).ToList();
                    var dActivityList = dActivityRep.GetList(x => x.MallID == request.MallID && x.Status == Status.Normal && x.DisActivityType == request.DisActivityType).ToList();

                    var DActivities = dActivityList.Where(x => (x.STime >= request.STime && x.STime <= request.ETime) ||
                                                            (x.ETime >= request.STime && x.ETime <= request.ETime) ||
                                                            (request.STime >= x.STime && request.STime <= x.ETime) ||
                                                            (request.ETime >= x.STime && request.ETime <= x.ETime)).Select(x => x.ID).ToList();

                    var propertyValueIds = productSpecs.Select(x => x.PropertyValueIds).ToList();
                    var joinedList = dItemRep.GetList(x => DActivities.Contains(x.DAID) && propertyValueIds.Contains(x.PropertyValueIds) && x.Status == Status.Normal).ToList();

                    #region 拼接结果集

                    List<DItemModel> DItemModelList = new List<DItemModel>();
                    foreach (var spec in productSpecs)
                    {
                        var product = products.FirstOrDefault(x => x.ID == spec.ProductID);
                        var specExp = productSpecExpenses.FirstOrDefault(x => x.ProductID == spec.ProductID && x.ProductSpecID == spec.ID);
                        if (specExp == null)
                        {
                            continue;
                        }

                        //已参与记录
                        var joinDItem = joinedList.FirstOrDefault(x => x.PropertyValueIds == spec.PropertyValueIds);
                        //图片
                        string photoUrl = "";
                        var firstPropertyId = Convert.ToInt64(spec.PropertyValueIds.Split(',').FirstOrDefault());
                        var mappedPropertyValue = productPropertyValues.FirstOrDefault(x => x.ID == firstPropertyId);
                        if (mappedPropertyValue != null && string.IsNullOrEmpty(mappedPropertyValue.ImgUrl) == false)
                        {
                            photoUrl = mappedPropertyValue.ImgUrl;
                        }
                        else
                        {
                            var photo = photoUrls.FirstOrDefault(t => t.RID == spec.ProductID);
                            photoUrl = photo?.Url;
                        }
                        string photoFullUrl = string.IsNullOrEmpty(photoUrl) ? "" : ImageUtility.GetPhotoByUrl(photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling);

                        DItemModel dItem = new DItemModel();
                        dItem.MallID = spec.MallID;
                        dItem.ShopID = spec.ShopID;
                        dItem.ProductID = spec.ProductID;
                        dItem.ProductName = product.Name;
                        dItem.ProductCode = product.Code;
                        dItem.PropertyValueIds = spec.PropertyValueIds;
                        dItem.PropertyValueNames = spec.PropertyValueNames;
                        dItem.ProductSpecID = spec.ID;
                        dItem.ShopName = shopDic[spec.ProductID];
                        dItem.ChannelID = productChannelDic[spec.ProductID].ID;
                        dItem.ChannelName = productChannelDic[spec.ProductID].Name;
                        dItem.SumPrice = specExp.SumPrice;
                        dItem.StoreCount = spec.StoreCount;
                        dItem.IsJoined = joinDItem == null ? false : true;

                        dItem.PhotoUrl = photoUrl;
                        dItem.PhotoFullUrl = photoFullUrl;

                        DItemModelList.Add(dItem);
                    }

                    #endregion

                    result.Data.ProductCount = query.Count(); // 获取商品总数
                    result.Data.DItemModelList = DItemModelList;
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 保存
        /// </summary>
        public Result Save(DActivitySaveRequest request, OperatorUser user)
        {
            var result = new Result();
            try
            {
                if (request.Activity.CommissionType == CommissionType.ByRate)
                {
                    foreach (var item in request.Items)
                    {
                        item.DItemAmount = Math.Floor(Convert.ToDecimal(item.SumPrice * Convert.ToDecimal(item.DItemRate))) / 100;

                    }
                }

                List<DistributionItem> items = ModelConverter.ConvertObject<List<DItemModel>, List<DistributionItem>>(request.Items);

                var checkDup = CheckDupItem(request.Activity.MallID, request.Activity.ID, request.Activity.STime, request.Activity.ETime, items, request.Activity.DisActivityType);
                if (checkDup.Code != CodeEnum.Success)
                {
                    result.Code = checkDup.Code;
                    result.Message = checkDup.Message;
                    return result;
                }

                if (request.Activity.ID > 0)
                {
                    #region 编辑

                    //更新分销活动基础信息
                    dActivityRep.UpdateOne(x => x.ID == request.Activity.ID, u => u
                    .Set(x => x.Name, request.Activity.Name)
                    .Set(x => x.STime, request.Activity.STime)
                    .Set(x => x.ETime, request.Activity.ETime)
                    .Set(x => x.TotalCap, request.Activity.TotalCap)
                    .Set(x => x.UserCap, request.Activity.UserCap)
                    .Set(x => x.CommissionType, request.Activity.CommissionType)
                    .Set(x => x.ItemsCount, items.Count)
                    .Set(x => x.UpdateTime, DateTime.Now)
                    .Set(x => x.Updator, user.Name)
                    .Set(x => x.UpdatorID, user.UID)
                    );

                    //批量删除分销内容
                    var oldItems = dItemRep.GetList(x => x.DAID == request.Activity.ID && x.Status == Status.Normal).ToList();
                    var newItemIds = items.Select(x => x.ID);
                    var delItemIds = oldItems.Where(x => !newItemIds.Contains(x.ID)).Select(x => x.ID).ToList();
                    if (delItemIds.Any())
                    {
                        dItemRep.UpdateMany(x => delItemIds.Contains(x.ID), u => u
                                  .Set(x => x.Status, Status.Deleted)
                                  .Set(x => x.IsOnLine, false)
                                  .Set(x => x.UpdateTime, DateTime.Now)
                                  .Set(x => x.UpdatorID, user.UID)
                                  .Set(x => x.Updator, user.Name));
                    }

                    //批量新增分销内容
                    var toInsertItems = items.Where(x => x.ID <= 0).ToList();
                    foreach (var item in toInsertItems)
                    {
                        item.MallID = request.Activity.MallID;
                        item.DAID = request.Activity.ID;
                        item.STime = request.Activity.STime;
                        item.ETime = request.Activity.ETime;
                        item.DisActivityType = request.Activity.DisActivityType;
                        item.UpdateTime = DateTime.Now;
                        item.Updator = user.Name;
                        item.UpdatorID = user.UID;
                    }
                    if (toInsertItems.Count > 0)
                    {
                        dItemRep.InsertBatch(toInsertItems);
                    }

                    //增量更新分销内容
                    var toUpdateItems = items.Where(x => x.ID > 0).ToList();
                    foreach (var item in toUpdateItems)
                    {
                        #region 更新分销内容

                        var oldItem = oldItems.FirstOrDefault(x => x.ID == item.ID);
                        if (oldItem == null)
                        {
                            continue;
                        }
                        bool isNeedUpdate = false;
                        if (oldItem.ProductName != item.ProductName)
                        {
                            oldItem.ProductName = item.ProductName;
                            isNeedUpdate = true;
                        }
                        if (oldItem.PropertyValueNames != item.PropertyValueNames)
                        {
                            oldItem.PropertyValueNames = item.PropertyValueNames;
                            isNeedUpdate = true;
                        }
                        if (oldItem.DItemRate != item.DItemRate)
                        {
                            oldItem.DItemRate = item.DItemRate;
                            isNeedUpdate = true;
                        }
                        if (oldItem.DItemAmount != item.DItemAmount)
                        {
                            oldItem.DItemAmount = item.DItemAmount;
                            isNeedUpdate = true;
                        }
                        if (request.Activity.STime != oldItem.STime)
                        {
                            oldItem.STime = request.Activity.STime;
                            isNeedUpdate = true;
                        }
                        if (request.Activity.ETime != oldItem.ETime)
                        {
                            oldItem.ETime = request.Activity.ETime;
                            isNeedUpdate = true;
                        }
                        if (request.Activity.DisActivityType != oldItem.DisActivityType)
                        {
                            oldItem.DisActivityType = request.Activity.DisActivityType;
                            isNeedUpdate = true;
                        }

                        if (isNeedUpdate)
                        {
                            oldItem.UpdateTime = DateTime.Now;
                            oldItem.Updator = user.Name;
                            oldItem.UpdatorID = user.UID;

                            dItemRep.FindOneAndUpdate(x => x.ID == oldItem.ID, oldItem);
                        }

                        #endregion
                    }

                    #endregion
                }
                else
                {
                    #region 新增

                    //新增分销活动基础信息
                    request.Activity.Creator = user.Name;
                    request.Activity.CreatorID = user.UID;
                    request.Activity.UpdateTime = DateTime.Now;
                    request.Activity.Updator = user.Name;
                    request.Activity.UpdatorID = user.UID;
                    request.Activity.ItemsCount = items.Count;
                    dActivityRep.InsertOne(request.Activity);

                    //新增分销内容
                    foreach (var item in items)
                    {
                        item.MallID = request.Activity.MallID;
                        item.DAID = request.Activity.ID;
                        item.STime = request.Activity.STime;
                        item.ETime = request.Activity.ETime;
                        item.DisActivityType = request.Activity.DisActivityType;
                        item.CreateTime = DateTime.Now;
                        item.Creator = user.Name;
                        item.CreatorID = user.UID;
                        item.UpdateTime = DateTime.Now;
                        item.Updator = user.Name;
                        item.UpdatorID = user.UID;
                    }

                    dItemRep.InsertBatch(items);

                    #endregion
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
        /// 验证是否存在相同时间段内重复的分销商品内容
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="DAID"></param>
        /// <param name="STime"></param>
        /// <param name="ETime"></param>
        /// <param name="Items"></param>
        /// <returns></returns>
        private Result CheckDupItem(long MallID, long DAID, DateTime STime, DateTime ETime, List<DistributionItem> Items, DisActivityType disActivityType)
        {
            var result = new Result();

            // 验让sku同一时段是否已存在相同分销活动类型的分销活动
            var activityIds = dActivityRep.GetList(x => x.MallID == MallID && x.DisActivityType == disActivityType && x.ID != DAID && x.Status == Status.Normal &&
                                                                ((x.STime >= STime && x.STime <= ETime) ||
                                                                (x.ETime >= STime && x.ETime <= ETime) ||
                                                                (STime >= x.STime && STime <= x.ETime) ||
                                                                (ETime >= x.STime && ETime <= x.ETime)))
                                                                .Select(x => x.ID).ToList();
            if (activityIds.Any())
            {
                //当前加入的商品内容
                var currentProperties = Items.Where(x => x.Status == Status.Normal).Select(x => x.PropertyValueIds).ToList();

                //获取重叠活动下的重叠商品
                var dupDItems = dItemRep.GetList(x => activityIds.Contains(x.DAID) && currentProperties.Contains(x.PropertyValueIds) && x.Status == Status.Normal).ToList();

                if (dupDItems.Any())
                {
                    string msg = "以下商品规格在同一时段已存在分销活动：";
                    foreach (var item in dupDItems)
                    {
                        msg += item.ProductName + "--" + item.PropertyValueNames;
                    }

                    result.Code = CodeEnum.Error;
                    result.Message = msg;
                    return result;
                }
            }

            return result;
        }

        #region 上线、下线、删除操作

        /// <summary>
        /// 上线
        /// </summary>
        public Result Online(DisBaseRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = dActivityRep.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 已上线直接返回
                if (entity.IsOnLine)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                // 上线活动
                dActivityRep.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnLine == false,
                     u => u.Set(x => x.IsOnLine, true)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );

                //上线活动下的内容
                dItemRep.UpdateMany(x => x.DAID == entity.ID && x.Status == Status.Normal && x.IsOnLine == false, u => u
                              .Set(x => x.IsOnLine, true)
                              .Set(x => x.UpdateTime, now)
                              .Set(x => x.Updator, userName)
                              .Set(x => x.UpdatorID, userID)
                    );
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
        /// 下线
        /// </summary>
        public Result Offline(DisBaseRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = dActivityRep.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 已下线直接返回
                if (!entity.IsOnLine)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                // 下线活动
                dActivityRep.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnLine == true,
                     u => u.Set(x => x.IsOnLine, false)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );

                //下线活动下的内容
                dItemRep.UpdateMany(x => x.DAID == entity.ID && x.Status == Status.Normal && x.IsOnLine, u => u
                            .Set(x => x.IsOnLine, false)
                            .Set(x => x.UpdateTime, now)
                            .Set(x => x.Updator, userName)
                            .Set(x => x.UpdatorID, userID)
                    );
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
        /// 删除
        /// </summary>
        public Result Delete(DisBaseRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var isExist = dActivityRep.Exists(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal && t.IsOnLine == false);
                if (!isExist)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 删除活动，注意只有已下线才能删除
                dActivityRep.FindOneAndUpdate(x => x.ID == request.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnLine == false,
                     u => u.Set(x => x.Status, Status.Deleted)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );


                //删除活动下的内容，注意只有已下线才能删除
                dItemRep.UpdateMany(x => x.DAID == request.ID && x.Status == Status.Normal && x.IsOnLine == false, u => u
                              .Set(x => x.IsOnLine, false)
                              .Set(x => x.Status, Status.Deleted)
                              .Set(x => x.UpdateTime, now)
                              .Set(x => x.Updator, userName)
                              .Set(x => x.UpdatorID, userID)
                    );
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

        #endregion

        #region 后台 - 分销订单明细 api

        /// <summary>
        /// 获取分销订单列表
        /// </summary>
        public Result<DOrderListResponse> GetDOrderList(DOrderListRequest request, CMSUserSModel user, bool isExport = false)
        {
            var result = new Result<DOrderListResponse>() { Data = new DOrderListResponse() { } };
            try
            {
                #region  获取分销订单列表

                var filterList = GetSearchWhere(request);

                var sortBy = DistributionOrderRepository.Sort.Descending(r => r.CreateTime);
                int limit = request.PageSize;
                int skip = (request.PageIndex - 1) * request.PageSize;

                var filter = DistributionOrderRepository.Filter.And(filterList);
                var disOrders = disOrderRepo.GetList(filter, null, sortBy, limit, skip);
                var totalCount = disOrderRepo.Count(filter); //.GetList(filter).Count;

                var disOrderNo = disOrders.Select(x => x.DOrderNo).ToList();
                if (disOrders.Count <= 0)
                {
                    return result;
                }
                #endregion

                #region 获取分销交易和分销人信息

                var disTradeList = disTradeRepo.GetList(x => disOrderNo.Contains(x.DOrderNo)).ToList();
                var disTradeDic = disTradeList.GroupBy(x => x.DOrderNo).ToDictionary(x => x.Key);

                var distributerNos = disTradeList.Select(x => x.DistributerNo).Distinct().ToList();
                var distributerList = distributerRep.GetList(x => distributerNos.Contains(x.DistributerNo));

                #endregion

                #region 获取分销员来源名称需要的数据

                var mall = MallShopBusiness.GetInstance.GetMallCompact(request.MallID);

                var shopIds = distributerList.Select(A => new GetBatchShopsReqModel
                {
                    MallID = request.MallID,
                    shopIds = distributerList.Select(x => x.ShopID).Distinct().ToList()
                }).Distinct().ToList();

                var shops = MallShopBusiness.GetInstance.GetShopByDb(shopIds);

                #endregion

                #region 获取分销明细数据
                Dictionary<string, IGrouping<string, DistributionOrderDetail>> disOrderDetailDic = new Dictionary<string, IGrouping<string, DistributionOrderDetail>>();
                List<DistributionActivity> disActivityList = new List<DistributionActivity>();
                List<OrderDetail> orderDetailList = new List<OrderDetail>();
                List<Order> orderList = new List<Order>();
                List<ShopShowConfig> shopConfigs = new List<ShopShowConfig>();
                if (isExport)
                {
                    //获取所有下单类型的分销订单明细用于导出
                    var disOrderDetailList = disOrderDetailRepo.GetList(x => disOrderNo.Contains(x.DOrderNo) && x.DOrderDetailType == DOrderDetailType.Order);
                    disOrderDetailDic = disOrderDetailList.GroupBy(x => x.DTradeNo).ToDictionary(x => x.Key);

                    #region 获取分销活动信息

                    var daids = disOrderDetailList.Select(x => x.DAID).Distinct().ToList();
                    disActivityList = dActivityRep.GetList(x => daids.Contains(x.ID)).ToList();

                    #endregion

                    #region 获取原订单明细信息
                    var orderDetailIds = disOrderDetailList.Select(x => x.OrderDetailID).Distinct().ToList();
                    var orderIDs = disOrderDetailList.Select(x => x.OrderID).Distinct().ToList();

                    using (UnitOfWork work = new UnitOfWork())
                    {
                        orderList = work.OrderRep.GetList(x => orderIDs.Contains(x.ID)).ToList();

                        orderDetailList = work.OrderDetailRep.GetList(x => orderDetailIds.Contains(x.ID) && x.OrderMode == OrderMode.Order).ToList();
                    }

                    #endregion

                    shopConfigs = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallID, orderList.Select(x => x.ShopID).ToList());
                }

                #endregion

                #region 拼接结果集

                List<DisOrderModel> disOrderModels = new List<DisOrderModel>();
                foreach (var disOrder in disOrders)
                {
                    DisOrderModel disOrderModel = new DisOrderModel()
                    {
                        ID = disOrder.ID,
                        DOrderNo = disOrder.DOrderNo
                    };
                    var order = orderList.FirstOrDefault(x => x.ID == disOrder.OrderID);
                    if (disTradeDic.ContainsKey(disOrder.DOrderNo) == false)
                    {
                        disOrderModels.Add(disOrderModel);
                        continue;
                    }
                    var disTrades = disTradeDic[disOrder.DOrderNo].ToList();

                    var disTradeModels = ModelConverter.ConvertObject<List<DistributionTrade>, List<DisTradeModel>>(disTrades);
                    foreach (var disTradeModel in disTradeModels)
                    {
                        var distributer = distributerList.FirstOrDefault(x => x.DistributerNo == disTradeModel.DistributerNo);
                        if (distributer != null)
                        {
                            distributer.DesensitizeFilter(user, isExport);
                            disTradeModel.DistributerMobile = distributer.Mobile;
                            disTradeModel.DistributerType = distributer.DistributerType;
                            disTradeModel.Distributor = distributer.Distributor;
                            if (distributer.DistributerType == DistributerType.Mall)
                            {
                                disTradeModel.DistributerSourceName = mall != null && mall.Data != null ? mall.Data.Name : "";
                            }
                            else if (distributer.DistributerType == DistributerType.Shop)
                            {
                                var shop = shops.FirstOrDefault(x => x.ShopID == distributer.ShopID);
                                disTradeModel.DistributerSourceName = shop != null ? shop.ShopName : "";
                            }
                            else
                            {
                                disTradeModel.DistributerSourceName = "用户";
                            }
                        }

                        if (isExport && disOrderDetailDic.ContainsKey(disTradeModel.DTradeNo))
                        {
                            #region 导出数据

                            var disOrderDetails = disOrderDetailDic[disTradeModel.DTradeNo];
                            List<DisOrderDetailModel> disOrderDetailModels = new List<DisOrderDetailModel>();
                            foreach (var disOrderDetail in disOrderDetails)
                            {
                                DisOrderDetailModel disOrderDetailModel = new DisOrderDetailModel()
                                {
                                    ID = disOrderDetail.ID,
                                    DTradeNo = disTradeModel.DTradeNo,
                                    CommissionType = disOrderDetail.CommissionType,
                                    DItemRate = disOrderDetail.DItemRate,
                                    DItemAmount = disOrderDetail.DItemAmount,
                                    TotalDisAmount = disOrderDetail.TotalDisAmount,
                                    SubDisAmount = disOrderDetail.SubDisAmount,
                                    DOrderDetailStatus = disOrderDetail.DOrderDetailStatus,
                                    Comment = disOrderDetail.Comment
                                };

                                #region 原订单相关信息

                                if (order != null && order.ID > 0)
                                {
                                    disOrderDetailModel.UserMobile = order.Mobile;
                                    disOrderDetailModel.OrderNo = order.OrderNo;
                                    disOrderDetailModel.ShopName = shopConfigs.FirstOrDefault(x => x.ShopID == order.ShopID)?.ShopName ?? "";
                                }

                                #endregion

                                #region 原订单明细相关信息

                                var orderDetail = orderDetailList.FirstOrDefault(x => x.ID == disOrderDetail.OrderDetailID);
                                if (orderDetail != null)
                                {
                                    disOrderDetailModel.ProductName = orderDetail.ProductName;
                                    disOrderDetailModel.Quantity = orderDetail.Quantity;
                                    disOrderDetailModel.BackQuantity = orderDetail.BackQuantity;
                                    disOrderDetailModel.SumPrice = orderDetail.Price;
                                }

                                #endregion

                                #region 分销活动相关信息

                                var dActivity = disActivityList.FirstOrDefault(x => x.ID == disOrderDetail.DAID);
                                if (dActivity != null)
                                {
                                    disOrderDetailModel.DAName = dActivity.Name;
                                    disOrderDetailModel.DisActivityType = dActivity.DisActivityType;
                                }

                                #endregion

                                disOrderDetailModel.DesensitizeFilter(user);
                                disOrderDetailModels.Add(disOrderDetailModel);
                            }
                            disTradeModel.DisOrderDetails = disOrderDetailModels;

                            #endregion

                        }
                    }

                    disOrderModel.DisTrades = disTradeModels;
                    disOrderModels.Add(disOrderModel);
                }

                result.Data.DisOrders = disOrderModels;
                result.Data.TotalCount = totalCount;

                #endregion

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
        /// 发放佣金失败- 重试
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result ReleaseRetry(long dTradeID, long mallId, OperatorUser user)
        {
            Result result = new Result();

            try
            {
                var disTrade = disTradeRepo.Get(x => x.ID == dTradeID && x.MallID == mallId);

                if (disTrade == null || disTrade.DTradeStatus != DTradeStatus.ReleaseFail)
                {
                    return result;
                }

                var disReleaseTask = disReleaseTaskRepo.Get(x => x.DTradeID == dTradeID);
                if (disReleaseTask == null)
                {
                    disReleaseTask = new DistributionReleaseTask()
                    {
                        DTradeID = dTradeID,
                        FreeTime = DateTime.Now.AddDays(15)//取收货时间+15天（维权时间）
                    };
                    disReleaseTaskRepo.Insert(disReleaseTask);
                }
                else
                {
                    disReleaseTask.IsSuccess = false;
                    disReleaseTask.ExcuteCount = 0;
                    disReleaseTask.UpdateTime = DateTime.Now;
                    disReleaseTaskRepo.UpdateOne(x => x.ID == disReleaseTask.ID, disReleaseTask);
                }
                //重试任务后，重置分销交易单为待发放
                disTradeRepo.UpdateOne(x => x.ID == dTradeID, u => u.Set(x => x.DTradeStatus, DTradeStatus.UnRelease));
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 获取分销订单明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<DOrderDetailListResponse> GetDOrderDetail(DOrderDetailListRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result<DOrderDetailListResponse>() { Data = new DOrderDetailListResponse() { } };
            try
            {
                #region  获取分销订单明细列表
                var disOrder = disOrderRepo.Get(x => x.ID == request.DOrderID && x.MallID == request.MallID);
                if (disOrder == null)
                {
                    return result;
                }

                var disOrderDetails = disOrderDetailRepo.GetList(x => x.DOrderNo == disOrder.DOrderNo && x.DOrderDetailType == DOrderDetailType.Order);

                if (disOrderDetails.Count <= 0)
                {
                    return result;
                }
                #endregion

                #region 获取分销人信息

                var distributerNos = disOrderDetails.Select(x => x.DistributerNo).Distinct().ToList();
                var distributerList = distributerRep.GetList(x => distributerNos.Contains(x.DistributerNo));

                #endregion

                #region 获取分销活动信息

                var daids = disOrderDetails.Select(x => x.DAID).Distinct().ToList();
                var disActivityList = dActivityRep.GetList(x => daids.Contains(x.ID)).ToList();

                #endregion

                #region 获取原订单明细信息
                var orderDetailIds = disOrderDetails.Select(x => x.OrderDetailID).Distinct().ToList();
                List<OrderDetail> orderDetailList = new List<OrderDetail>();
                var orderID = disOrderDetails.FirstOrDefault().OrderID;
                Order order = new Order();
                using (UnitOfWork work = new UnitOfWork())
                {
                    order = work.OrderRep.Get(x => x.ID == orderID);

                    orderDetailList = work.OrderDetailRep.GetList(x => orderDetailIds.Contains(x.ID) && x.OrderMode == OrderMode.Order).ToList();
                }

                #endregion

                #region 拼接结果集

                List<DisOrderDetailModel> disOrderDetailModels = new List<DisOrderDetailModel>();
                foreach (var disOrderDetail in disOrderDetails)
                {
                    DisOrderDetailModel disOrderDetailModel = new DisOrderDetailModel()
                    {
                        ID = disOrderDetail.ID,
                        CommissionType = disOrderDetail.CommissionType,
                        DItemRate = disOrderDetail.DItemRate,
                        DItemAmount = disOrderDetail.DItemAmount,
                        PerDisAmount = disOrderDetail.PerDisAmount,
                        TotalDisAmount = disOrderDetail.TotalDisAmount,
                        SubDisAmount = disOrderDetail.SubDisAmount,
                        DOrderDetailStatus = disOrderDetail.DOrderDetailStatus,
                        Comment = disOrderDetail.Comment
                    };

                    #region 分销员相关信息

                    var distributer = distributerList.FirstOrDefault(x => x.DistributerNo == disOrderDetail.DistributerNo);
                    if (distributer != null)
                    {
                        disOrderDetailModel.DistributerMobile = distributer.Mobile;
                        disOrderDetailModel.Distributor = distributer.Distributor;
                    }
                    #endregion

                    #region 原订单相关信息

                    if (order != null && order.ID > 0)
                    {
                        disOrderDetailModel.UserMobile = order.Mobile;
                        disOrderDetailModel.OrderNo = order.OrderNo;
                        var shopConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(order.MallID, order.ShopID);
                        disOrderDetailModel.ShopName = shopConfig.Data?.ShopName ?? "";
                    }

                    #endregion

                    #region 原订单明细相关信息

                    var orderDetail = orderDetailList.FirstOrDefault(x => x.ID == disOrderDetail.OrderDetailID);
                    if (orderDetail != null)
                    {
                        disOrderDetailModel.ProductName = orderDetail.ProductName;
                        disOrderDetailModel.Quantity = orderDetail.Quantity;
                        disOrderDetailModel.BackQuantity = orderDetail.BackQuantity;
                        disOrderDetailModel.SumPrice = orderDetail.Price;
                    }

                    #endregion

                    #region 分销活动相关信息

                    var dActivity = disActivityList.FirstOrDefault(x => x.ID == disOrderDetail.DAID);
                    if (dActivity != null)
                    {
                        disOrderDetailModel.DAName = dActivity.Name;
                        disOrderDetailModel.DisActivityType = dActivity.DisActivityType;
                    }

                    #endregion

                    disOrderDetailModel.DesensitizeFilter(currentCMSUser);
                    disOrderDetailModels.Add(disOrderDetailModel);
                }

                result.Data.DisOrderDetails = disOrderDetailModels;

                #endregion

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
        /// 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private List<FilterDefinition<DistributionOrder>> GetSearchWhere(DOrderListRequest request)
        {
            var filterList = new List<FilterDefinition<DistributionOrder>>();
            var filterListDTrade = new List<FilterDefinition<DistributionTrade>>();
            var filterListDistributer = new List<FilterDefinition<Distributer>>();
            var filterListDisOrderDetail = new List<FilterDefinition<DistributionOrderDetail>>();
            filterList.Add(DistributionOrderRepository.Filter.Where(x => x.MallID == request.MallID && x.Status == Status.Normal));

            #region 分销订单业务订单号、商户过滤

            if (request.ShopID > 0)
            {
                filterList.Add(DistributionOrderRepository.Filter.Where(x => x.ShopID == request.ShopID));
            }
            if (string.IsNullOrEmpty(request.DOrderNo) == false)
            {
                filterList.Add(DistributionOrderRepository.Filter.Where(x => x.DOrderNo.Contains(request.DOrderNo)));
            }

            #endregion

            #region 分销活动过滤

            if (request.DAID > 0)
            {
                filterListDisOrderDetail.Add(DistributionOrderDetailRepository.Filter.Where(x => x.DAID == request.DAID));
            }

            if (filterListDisOrderDetail.Count > 0)
            {
                var filterDOrderDetail = DistributionOrderDetailRepository.Filter.And(filterListDisOrderDetail);
                var disOrderDetails = disOrderDetailRepo.GetList(filterDOrderDetail);

                var disOrderNos = disOrderDetails.Select(x => x.DOrderNo).Distinct().ToList();

                if (disOrderNos.Count > 0)
                {
                    filterListDTrade.Add(DistributionTradeRepository.Filter.Where(x => disOrderNos.Contains(x.DOrderNo)));
                }
                else
                {
                    filterList.Add(DistributionOrderRepository.Filter.Where(x => x.DOrderNo == ""));
                    return filterList;//如果为空，则直接返回空数据
                }

            }
            #endregion

            #region 分销员名称、手机号、类型过滤

            if (string.IsNullOrEmpty(request.Distributor) == false)
            {
                filterListDistributer.Add(DistributerRepository.Filter.Where(x => x.Distributor.Contains(request.Distributor)));
            }

            if (string.IsNullOrEmpty(request.DistributerMobile) == false)
            {
                filterListDistributer.Add(DistributerRepository.Filter.Where(x => x.Mobile.Contains(request.DistributerMobile)));
            }

            if (request.DistributerType > 0)
            {
                filterListDistributer.Add(DistributerRepository.Filter.Where(x => x.DistributerType == (DistributerType)request.DistributerType));
            }

            if (filterListDistributer.Count > 0)
            {
                var filterDistributer = DistributerRepository.Filter.And(filterListDistributer);
                var distributors = distributerRep.GetList(filterDistributer);

                var distributerNos = distributors.Select(x => x.DistributerNo).Distinct().ToList();

                if (distributerNos.Count > 0)
                {
                    filterListDTrade.Add(DistributionTradeRepository.Filter.Where(x => distributerNos.Contains(x.DistributerNo)));
                }
                else
                {
                    filterList.Add(DistributionOrderRepository.Filter.Where(x => x.DOrderNo == ""));
                    return filterList;//如果为空，则直接返回空数据
                }
            }

            #endregion

            #region 分销交易单单号、付款单号、佣金发放状态过滤

            if (string.IsNullOrEmpty(request.DTradeNo) == false)
            {
                filterListDTrade.Add(DistributionTradeRepository.Filter.Where(x => x.DTradeNo.Contains(request.DTradeNo)));
            }

            if (string.IsNullOrEmpty(request.TransferOrderId) == false)
            {
                filterListDTrade.Add(DistributionTradeRepository.Filter.Where(x => x.TransferOrderId.Contains(request.TransferOrderId)));
            }
            if (request.DTradeStatus > 0)
            {
                filterListDTrade.Add(DistributionTradeRepository.Filter.Where(x => x.DTradeStatus == (DTradeStatus)request.DTradeStatus));
            }

            if (filterListDTrade.Count > 0)
            {
                var filterDTrade = DistributionTradeRepository.Filter.And(filterListDTrade);
                var disTrades = disTradeRepo.GetList(filterDTrade);

                var disOrderNos = disTrades.Select(x => x.DOrderNo).Distinct().ToList();

                if (disOrderNos.Count > 0)
                {
                    filterList.Add(DistributionOrderRepository.Filter.Where(x => disOrderNos.Contains(x.DOrderNo)));
                }
                else
                {
                    filterList.Add(DistributionOrderRepository.Filter.Where(x => x.DOrderNo == ""));
                    return filterList;//如果为空，则直接返回空数据
                }

            }

            #endregion

            return filterList;
        }

        /// <summary>
        /// 导出分销订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> DisOrderExport(DOrderListRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            var downloadType = DownLoadType.DisOrderList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, request.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/disorder/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";

            try
            {
                #region 获取需要导出的数据总数量

                var filterList = GetSearchWhere(request);
                var filter = DistributionOrderRepository.Filter.And(filterList);
                long totalCount = disOrderRepo.Count(filter);

                if (totalCount <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "暂无数据，无法导出Excel";
                    await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                    return result;
                }

                #endregion


                //临时目录，导出完成后会删除
                string fileName = string.Empty;

                #region 按批次循环导出
                int batchCount = (int)totalCount / exportMaxCount + 1;

                for (int i = 0; i < batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    request.PageIndex = i + 1;
                    request.PageSize = exportMaxCount;

                    var searchResult = this.GetDOrderList(request, user, true);

                    if (searchResult.Code != CodeEnum.Success)
                    {
                        throw new Exception("获取分销订单数据异常");
                    }

                    if (searchResult == null || searchResult.Data.TotalCount == 0)
                    {
                        continue;
                    }

                    DisOrderToExcel(searchResult, tempFilePath, fileName);
                }
                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, uploadUrl, uploadBaseKey, nowTime, "disorder");

                //将导出任务置为成功
                await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                #endregion
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await downLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), downloadType);
                result.SetException(ex);
                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                return result;
            }

            #endregion

            return result;
        }

        /// <summary>
        /// 分销订单数据输出到Excel表格
        /// </summary>
        /// <param name="result"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void DisOrderToExcel(Result<DOrderListResponse> result, string path, string fileName, string tableName = "Sheet1")
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            int headrow = 0;
            IRow headerRow = worksheet.CreateRow(0);
            ///修改表头时，注意考虑合并情况
            headerRow.CreateCell(headrow).SetCellValue("序号");
            headerRow.CreateCell(++headrow).SetCellValue("分销业务订单号");
            headerRow.CreateCell(++headrow).SetCellValue("分销交易单号");
            headerRow.CreateCell(++headrow).SetCellValue("分销付款单号");
            headerRow.CreateCell(++headrow).SetCellValue("订单编号");
            headerRow.CreateCell(++headrow).SetCellValue("分销员账号");
            headerRow.CreateCell(++headrow).SetCellValue("分销员手机号");
            headerRow.CreateCell(++headrow).SetCellValue("分销员来源");
            headerRow.CreateCell(++headrow).SetCellValue("来源名称");
            headerRow.CreateCell(++headrow).SetCellValue("用户手机号");
            headerRow.CreateCell(++headrow).SetCellValue("商品名称");
            headerRow.CreateCell(++headrow).SetCellValue("商品所属商户");
            headerRow.CreateCell(++headrow).SetCellValue("下单数量");
            headerRow.CreateCell(++headrow).SetCellValue("退款数量");
            headerRow.CreateCell(++headrow).SetCellValue("销售价");
            headerRow.CreateCell(++headrow).SetCellValue("总价");
            headerRow.CreateCell(++headrow).SetCellValue("分销活动名称");
            headerRow.CreateCell(++headrow).SetCellValue("分销活动类型");
            headerRow.CreateCell(++headrow).SetCellValue("分佣类型");
            headerRow.CreateCell(++headrow).SetCellValue("佣金比例(活动设置)");
            headerRow.CreateCell(++headrow).SetCellValue("佣金金额(活动设置)");
            headerRow.CreateCell(++headrow).SetCellValue("佣金总计");
            headerRow.CreateCell(++headrow).SetCellValue("实付佣金");
            headerRow.CreateCell(++headrow).SetCellValue("发放状态");
            headerRow.CreateCell(++headrow).SetCellValue("发放时间");
            headerRow.CreateCell(++headrow).SetCellValue("提现时间");
            headerRow.CreateCell(++headrow).SetCellValue("说明");
            #endregion

            #region 生成Excel表格数据

            var index = 1;

            for (int i = 0; i < result.Data.DisOrders.Count; i++)
            {
                var disOrder = result.Data.DisOrders[i];
                var dataRow = worksheet.CreateRow(index);
                int mergeStart = index;

                try
                {
                    dataRow.CreateCell(0).SetCellValue(i + 1);//序号从1开始

                    var disOrderDetails = disOrder.DisTrades.SelectMany(x => x.DisOrderDetails).ToList();

                    int cellColumn = 0;
                    for (int j = 0; j < disOrderDetails.Count; j++)
                    {
                        var disOrderDetail = disOrderDetails[j];
                        if (j >= 1)
                        {
                            index = index + 1;
                            dataRow = worksheet.CreateRow(index);
                        }

                        #region 分销订单明细数据

                        var disTrade = disOrder.DisTrades.FirstOrDefault(x => x.DTradeNo == disOrderDetail.DTradeNo);

                        cellColumn = 0;
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrder.DOrderNo);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disTrade.DTradeNo);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disTrade.TransferOrderId);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.OrderNo);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disTrade.Distributor);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disTrade.DistributerMobile);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disTrade.DistributerType.GetDescription());
                        dataRow.CreateCell(++cellColumn).SetCellValue(disTrade.DistributerSourceName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.UserMobile);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.ProductName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.ShopName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.Quantity);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.BackQuantity);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.SumPrice.ToString());
                        dataRow.CreateCell(++cellColumn).SetCellValue((disOrderDetail.SumPrice * disOrderDetail.Quantity).ToString());
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.DAName);
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.DisActivityType.GetDescription());
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.CommissionType.GetDescription());
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.DItemRate.ToString() + "%");
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.DItemAmount.ToString());
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.TotalDisAmount.ToString());
                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.SubDisAmount.ToString());
                        dataRow.CreateCell(++cellColumn).SetCellValue(disTrade.DTradeStatus.GetDescription());

                        var releaseTime = "--";
                        if (disTrade.ReleaseTime.HasValue && (disTrade.DTradeStatus == ShoppingMall.Enum.DTradeStatus.Released || disTrade.DTradeStatus == ShoppingMall.Enum.DTradeStatus.ReleaseFail || disTrade.DTradeStatus == ShoppingMall.Enum.DTradeStatus.WithDrawed))
                        {
                            releaseTime = disTrade.ReleaseTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        dataRow.CreateCell(++cellColumn).SetCellValue(releaseTime);

                        var withdrawTime = "--";
                        if (disTrade.ReleaseTime.HasValue && (disTrade.DTradeStatus == ShoppingMall.Enum.DTradeStatus.WithDrawed))
                        {
                            withdrawTime = disTrade.WithdrawTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        dataRow.CreateCell(++cellColumn).SetCellValue(withdrawTime);

                        dataRow.CreateCell(++cellColumn).SetCellValue(disOrderDetail.Comment);

                        #endregion

                    }

                    #region 合并单元格

                    if (disOrderDetails.Count > 1)
                    {
                        HSSFCellStyle cellStyle = (HSSFCellStyle)workbook.CreateCellStyle();
                        cellStyle.VerticalAlignment = VerticalAlignment.Center; //垂直居中
                        worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, index, i, i));
                        worksheet.GetRow(mergeStart).Cells[i].CellStyle = cellStyle;
                    }

                    index += 1;

                    #endregion

                }
                catch (Exception ex)
                {

                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }

            }

            #endregion

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }

        #endregion

        #region 后台 - 分销员列表 api

        /// <summary>
        /// 获取分销订单列表
        /// </summary>
        public Result<DistributerListResponse> GetDistributerList(DistributerListRequest request, CMSUserSModel currentCMSUser, bool isExport = false)
        {
            var result = new Result<DistributerListResponse>()
            {
                Data = new DistributerListResponse()
                {
                    sf = request.sf,
                    sd = request.sd
                }
            };
            try
            {
                #region  获取分销订单列表

                var filterList = GetDistributerSearchWhere(request);

                var sortBy = DistributerRepository.Sort.Descending("CreateTime");
                if (string.IsNullOrEmpty(request.sf) == false && string.IsNullOrEmpty(request.sd) == false)
                {
                    if (request.sd == "asc")
                    {
                        sortBy = DistributerRepository.Sort.Ascending(request.sf);
                    }
                    else
                    {
                        sortBy = DistributerRepository.Sort.Descending(request.sf);
                    }
                }

                int limit = request.PageSize;
                int skip = (request.PageIndex - 1) * request.PageSize;

                var filter = DistributerRepository.Filter.And(filterList);
                var distributerList = distributerRep.GetList(filter, null, sortBy, limit, skip);
                var totalCount = distributerRep.Count(filter); //.GetList(filter).Count;

                if (distributerList.Count <= 0)
                {
                    return result;
                }
                #endregion

                #region 获取分销员来源名称需要的数据

                var mall = MallShopBusiness.GetInstance.GetMallCompact(request.MallID);

                var shopIds = distributerList.Select(A => new GetBatchShopsReqModel
                {
                    MallID = request.MallID,
                    shopIds = distributerList.Select(x => x.ShopID).Distinct().ToList()
                }).Distinct().ToList();

                var shops = MallShopBusiness.GetInstance.GetShopByDb(shopIds);

                #endregion

                var distributerModelList = ModelConverter.ConvertObject<List<Distributer>, List<DistributerModel>>(distributerList);

                foreach (var disTradeModel in distributerModelList)
                {
                    disTradeModel.DesensitizeFilter(currentCMSUser, isExport: isExport);
                    if (disTradeModel.DistributerType == DistributerType.Mall)
                    {
                        disTradeModel.DistributerSourceName = mall != null && mall.Data != null ? mall.Data.Name : "";
                    }
                    else if (disTradeModel.DistributerType == DistributerType.Shop)
                    {
                        var shop = shops.FirstOrDefault(x => x.ShopID == disTradeModel.ShopID);
                        disTradeModel.DistributerSourceName = shop != null ? shop.ShopName : "";
                    }
                    else
                    {
                        disTradeModel.DistributerSourceName = "用户";
                    }
                }

                result.Data.Distributers = distributerModelList;
                result.Data.TotalCount = totalCount;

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
        /// 分销员列表 查询条件
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private List<FilterDefinition<Distributer>> GetDistributerSearchWhere(DistributerListRequest request)
        {
            var filterList = new List<FilterDefinition<Distributer>>();

            filterList.Add(DistributerRepository.Filter.Where(x => x.MallID == request.MallID && x.Status == Status.Normal));

            if (request.ShopID > 0)
            {
                filterList.Add(DistributerRepository.Filter.Where(x => x.ShopID == request.ShopID));
            }
            if (string.IsNullOrEmpty(request.Distributor) == false)
            {
                filterList.Add(DistributerRepository.Filter.Where(x => x.Distributor==request.Distributor));
            }
            if (string.IsNullOrEmpty(request.Mobile) == false)
            {
                filterList.Add(DistributerRepository.Filter.Where(x => x.Mobile == request.Mobile));
            }

            return filterList;
        }

        /// <summary>
        /// 导出分销员
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> DistributerExport(DistributerListRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            var downloadType = DownLoadType.DistributerList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, request.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/distributer/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";

            try
            {
                #region 获取需要导出的数据总数量

                var filterList = GetDistributerSearchWhere(request);
                var filter = DistributerRepository.Filter.And(filterList);
                long totalCount = distributerRep.Count(filter);

                if (totalCount <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "暂无数据，无法导出Excel";
                    await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                    return result;
                }

                #endregion

                //临时目录，导出完成后会删除
                string fileName = string.Empty;

                #region 按批次循环导出
                int batchCount = (int)totalCount / exportMaxCount + 1;

                for (int i = 0; i < batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    request.PageIndex = i + 1;
                    request.PageSize = exportMaxCount;

                    var searchResult = this.GetDistributerList(request, user, isExport: true);

                    if (searchResult.Code != CodeEnum.Success)
                    {
                        throw new Exception("获取分销员数据异常");
                    }

                    if (searchResult == null || searchResult.Data.TotalCount == 0)
                    {
                        continue;
                    }

                    DistributerToExcel(searchResult, tempFilePath, fileName);
                }
                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, uploadUrl, uploadBaseKey, nowTime, "distributer");

                //将导出任务置为成功
                await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                #endregion
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await downLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), downloadType);
                result.SetException(ex);
                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                return result;
            }

            #endregion

            return result;
        }

        /// <summary>
        /// 分销员数据输出到Excel表格
        /// </summary>
        /// <param name="result"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void DistributerToExcel(Result<DistributerListResponse> result, string path, string fileName, string tableName = "Sheet1")
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            int headrow = 0;
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(headrow).SetCellValue("序号");
            headerRow.CreateCell(++headrow).SetCellValue("分销员账号名称");//Distributor
            headerRow.CreateCell(++headrow).SetCellValue("分销员关联ID");//DistributerID
            headerRow.CreateCell(++headrow).SetCellValue("分销员唯一码");//DistributerNo
            headerRow.CreateCell(++headrow).SetCellValue("分销员来源");
            headerRow.CreateCell(++headrow).SetCellValue("来源名称");
            headerRow.CreateCell(++headrow).SetCellValue("分销员手机号");
            headerRow.CreateCell(++headrow).SetCellValue("累计客户数");
            headerRow.CreateCell(++headrow).SetCellValue("分销商品数");
            headerRow.CreateCell(++headrow).SetCellValue("累计订单数");
            headerRow.CreateCell(++headrow).SetCellValue("佣金总计");
            #endregion

            #region 生成Excel表格数据

            var index = 1;

            for (int i = 0; i < result.Data.Distributers.Count; i++)
            {
                var distributer = result.Data.Distributers[i];
                var dataRow = worksheet.CreateRow(index);
                int mergeStart = index;

                try
                {
                    dataRow.CreateCell(0).SetCellValue(i + 1);//序号从1开始
                    dataRow.CreateCell(1).SetCellValue(distributer.Distributor);
                    dataRow.CreateCell(2).SetCellValue(distributer.DistributerID);
                    dataRow.CreateCell(3).SetCellValue(distributer.DistributerNo);
                    dataRow.CreateCell(4).SetCellValue(distributer.DistributerType.GetDescription());
                    dataRow.CreateCell(5).SetCellValue(distributer.DistributerSourceName);
                    dataRow.CreateCell(6).SetCellValue(distributer.Mobile);
                    dataRow.CreateCell(7).SetCellValue(distributer.TotalCustomer);
                    dataRow.CreateCell(8).SetCellValue(distributer.TotalDisProducts);
                    dataRow.CreateCell(9).SetCellValue(distributer.TotalDisOrders);
                    dataRow.CreateCell(10).SetCellValue(distributer.TotalIncome.ToString());
                    index = index + 1;
                }
                catch (Exception ex)
                {

                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }

            }

            #endregion

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }

        #endregion

        #region 后台 - 参与用户列表 api

        /// <summary>
        /// 获取参与用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<DisCustomerResponse> GetDisCustomerList(DisCustomerRequest request, CMSUserSModel currentCMSUser, bool isExport = false)
        {
            var result = new Result<DisCustomerResponse>() { Data = new DisCustomerResponse() { } };
            try
            {
                #region  获取参与用户列表

                var filterList = GetDisCustomerFilterList(request);

                var sortBy = DistributionCustomerRepository.Sort.Descending(r => r.CreateTime);
                int limit = request.PageSize;
                int skip = (request.PageIndex - 1) * request.PageSize;

                var filter = DistributionCustomerRepository.Filter.And(filterList);
                var distributerList = disCustomerRep.GetList(filter, null, sortBy, limit, skip);
                var totalCount = disCustomerRep.Count(filter);

                #endregion
                foreach (var distributer in distributerList)
                {
                    distributer.DesensitizeFilter(currentCMSUser, isExport: isExport);
                }

                result.Data.DisCustomers = distributerList;
                result.Data.TotalCount = totalCount;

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
        /// 分销客户列表 查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<FilterDefinition<DistributionCustomer>> GetDisCustomerFilterList(DisCustomerRequest request)
        {
            var filterList = new List<FilterDefinition<DistributionCustomer>>();

            filterList.Add(DistributionCustomerRepository.Filter.Where(x => x.Status == Status.Normal));

            if (request.UID > 0)
            {
                filterList.Add(DistributionCustomerRepository.Filter.Where(x => x.UID == request.UID));
            }

            if (string.IsNullOrEmpty(request.DistributerNo) == false)
            {
                filterList.Add(DistributionCustomerRepository.Filter.Where(x => x.DistributerNo.Contains(request.DistributerNo)));
            }
            if (string.IsNullOrEmpty(request.Mobile) == false)
            {
                filterList.Add(DistributionCustomerRepository.Filter.Where(x => x.Mobile.Contains(request.Mobile)));
            }

            if (request.SPayTime.HasValue)
            {
                filterList.Add(DistributionCustomerRepository.Filter.Where(t => t.PayTime >= request.SPayTime.Value));
            }
            if (request.EPayTime.HasValue)
            {
                filterList.Add(DistributionCustomerRepository.Filter.Where(t => t.PayTime <= request.EPayTime.Value));
            }

            return filterList;
        }

        /// <summary>
        /// 导出分销参与客户
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> DisCustomerExport(DisCustomerRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            var downloadType = DownLoadType.DisCustomerList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/discustomer/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";

            try
            {
                #region 获取需要导出的数据总数量

                var filterList = GetDisCustomerFilterList(request);
                var filter = DistributionCustomerRepository.Filter.And(filterList);
                long totalCount = disCustomerRep.Count(filter);

                if (totalCount <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "暂无数据，无法导出Excel";
                    await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                    return result;
                }

                #endregion

                //临时目录，导出完成后会删除
                string fileName = string.Empty;

                #region 按批次循环导出
                int batchCount = (int)totalCount / exportMaxCount + 1;

                for (int i = 0; i < batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    request.PageIndex = i + 1;
                    request.PageSize = exportMaxCount;

                    var searchResult = this.GetDisCustomerList(request, user, isExport: true);

                    if (searchResult.Code != CodeEnum.Success)
                    {
                        throw new Exception("获取分销参与客户数据异常");
                    }

                    if (searchResult == null || searchResult.Data.TotalCount == 0)
                    {
                        continue;
                    }

                    DisCustomerExport(searchResult, tempFilePath, fileName);
                }
                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, uploadUrl, uploadBaseKey, nowTime, "discustomer");

                //将导出任务置为成功
                await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                #endregion
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await downLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), downloadType);
                result.SetException(ex);
                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                return result;
            }

            #endregion

            return result;
        }

        /// <summary>
        /// 分销参与客户数据输出到Excel表格
        /// </summary>
        /// <param name="result"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void DisCustomerExport(Result<DisCustomerResponse> result, string path, string fileName, string tableName = "Sheet1")
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            int headrow = 0;
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(headrow).SetCellValue("序号");
            headerRow.CreateCell(++headrow).SetCellValue("用户id");
            headerRow.CreateCell(++headrow).SetCellValue("用户昵称");
            headerRow.CreateCell(++headrow).SetCellValue("手机号");
            headerRow.CreateCell(++headrow).SetCellValue("参与渠道");
            headerRow.CreateCell(++headrow).SetCellValue("业务类型");
            headerRow.CreateCell(++headrow).SetCellValue("成功交易时间");
            #endregion

            #region 生成Excel表格数据

            var index = 1;

            for (int i = 0; i < result.Data.DisCustomers.Count; i++)
            {
                var disCustomer = result.Data.DisCustomers[i];
                var dataRow = worksheet.CreateRow(index);
                int mergeStart = index;

                try
                {
                    dataRow.CreateCell(0).SetCellValue(i + 1);//序号从1开始
                    dataRow.CreateCell(1).SetCellValue(disCustomer.UID);
                    dataRow.CreateCell(2).SetCellValue(disCustomer.UserName);
                    dataRow.CreateCell(3).SetCellValue(disCustomer.Mobile);
                    dataRow.CreateCell(4).SetCellValue(disCustomer.DataSource.GetDescription());
                    dataRow.CreateCell(5).SetCellValue("到家电商");
                    dataRow.CreateCell(6).SetCellValue(disCustomer.PayTime?.ToString("yyyy-MM-dd HH:mm:ss"));
                    index = index + 1;
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }

            }

            #endregion

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }

        #endregion

        #region 猫管家 api

        /// <summary>
        /// 分销信息总览
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<DisSummaryResponse> Summary(DisSummaryRequest request, CMSUserSModel user)
        {
            var result = new Result<DisSummaryResponse>() { Data = new DisSummaryResponse() };

            //获取或新增分销员信息
            var getDistributerRes = GetOrSetDistributer(request, user);
            if (getDistributerRes.Code != CodeEnum.Success)
            {
                result.Code = getDistributerRes.Code;
                result.Message = getDistributerRes.Message;
                return result;
            }
            var distributer = getDistributerRes.Data;//当前登陆用户的分销员表

            #region 统计数据

            //当月
            DateTime now = DateTime.Now;
            var sMTime = new DateTime(now.Year, now.Month, 1);//2020-08-01 00:00:00
            var eMTime = sMTime.AddMonths(1).AddSeconds(-1); //2020-08-30 23:59:59
            //当日
            var sDTime = new DateTime(now.Year, now.Month, now.Day);//2020-08-01 00:00:00
            var eDTime = sDTime.AddDays(1).AddSeconds(-1); //2020-08-30 23:59:59

            var disMonthTradeList = disTradeRepo.GetList(x => x.DistributerNo == distributer.DistributerNo && x.CreateTime >= sMTime && x.CreateTime <= eMTime);
            var disDayTradeList = disMonthTradeList.Where(x => x.CreateTime >= sDTime && x.CreateTime <= eDTime);
            //实际收入：维权期后解冻后的佣金总和，而不是实际用户提现的佣金总和
            result.Data.RealIncome = distributer.RealIncome;
            //待结算收入：维权期内有效的佣金总和 （剔除掉退款部分佣金）
            result.Data.UnSettledIncome = distributer.UnSettledIncome;
            //本月分销订单数：本月参与分销的订单，而不是订单明细(触发佣金总额(单人和活动)限制的数据需要保留统计) 
            result.Data.MonthDisOrders = disMonthTradeList.Select(x => x.DOrderNo).Distinct().Count();
            //今日分销收益：今日支付成功的分销订单明细的总佣金收益 1. 剔除掉退款部分佣金 2. 剔除掉触发佣金总额(单人和活动)限制的
            result.Data.TodayIncome = disDayTradeList.Sum(x => x.SubDisAmount);
            //今日分销订单数：今日参与分销的订单，而不是订单明细
            result.Data.TodayDisOrders = disDayTradeList.Select(x => x.DOrderNo).Distinct().Count();
            //今日分销客户：今日参与分销的订单明细对应的下单用户，当日内去重，与历史数据不去重
            result.Data.TodayCusmter = disDayTradeList.Select(x => x.UID).Distinct().Count();

            #endregion

            result.Data.DistributerNo = distributer.DistributerNo;//返回分销码，用于猫管家生成海报

            return result;
        }

        /// <summary>
        /// 猫管家 - 分销商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<DisItemListResponse> MgItemList(DisItemListRequest request)
        {
            var result = new Result<DisItemListResponse>()
            {
                Data = new DisItemListResponse() { }
            };
            try
            {

                #region 获取分销商品,同一时间段内分销的规格肯定只有一个有效的
                var filterList = new List<FilterDefinition<DistributionItem>>();
                filterList.Add(DistributionItemRepository.Filter.Where(r => r.IsOnLine
                && r.Status == Status.Normal && r.STime < DateTime.Now && r.ETime > DateTime.Now && r.DisActivityType == DisActivityType.MallOrShop));
                if (request.MallID > 0)
                {
                    filterList.Add(DistributionItemRepository.Filter.Where(r => r.MallID == request.MallID));
                }
                if (request.ShopID > 0)
                {
                    filterList.Add(DistributionItemRepository.Filter.Where(r => r.ShopID == request.ShopID));
                }

                if (!string.IsNullOrWhiteSpace(request.SearchKey))
                {
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        #region 根据搜索关键字搜索商品列表

                        var predicate = PredicateBuilder.True<Product>();
                        predicate = predicate.And(r => r.Status == Status.Normal && r.OnSaleStatus == OnSaleStatus.OnSale);

                        predicate = predicate.And(r => r.Name.Contains(request.SearchKey) || r.Code.Contains(request.SearchKey));

                        if (mallConfigRep.IsUsePCLByMallID(request.MallID))
                        {
                            predicate = predicate.And(r => r.MallID == request.MallID || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct));
                        }
                        else
                        {
                            predicate = predicate.And(r => r.MallID == request.MallID);
                        }
                        var query = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate);
                        var products = query.ToList();
                        var idlist = products.Select(o => o.ID).ToList();//商品ID集合

                        #endregion

                        filterList.Add(DistributionItemRepository.Filter.Where(r => idlist.Contains(r.ProductID)));

                    }

                }

                var filter = DistributionItemRepository.Filter.And(filterList);

                var dItems = dItemRep.GetList(filter, null, limit: 10000);//取出所有的商品id,用户后续的排序,最多获取1w条

                if (dItems.Count <= 0)
                {
                    return result;
                }

                #endregion

                #region 根据排序方式获取规格和规格价格数据

                var specAndSpecExpList = SortForDItemList(dItems, request.MallID, request.RankType, request.PageIndex, request.PageSize);

                var specList = specAndSpecExpList.Item1;
                var specExpList = specAndSpecExpList.Item2;
                var totalCount = specAndSpecExpList.Item3;

                if (specList == null || specList.Count <= 0 || specExpList == null || specExpList.Count <= 0)
                {
                    result.Data.TotalCount = totalCount;
                    return result;
                }

                #endregion

                #region 获取分销活动
                var dAIDs = dItems.Select(x => x.DAID).Distinct().ToList();
                var dActivities = dActivityRep.GetList(x => dAIDs.Contains(x.ID)).ToList();

                #endregion

                #region 商品图片获取，默认取属性上的图片，如果没有，则取商品的图片

                var pidList = specList.Select(x => x.ProductID).Distinct().ToList();
                List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
                using (UnitOfWork work = new UnitOfWork())
                {
                    //商品属性
                    productPropertyValues = work.PropertyValueRep.GetList(x => pidList.Contains(x.ProductID) && x.Status == Status.Normal).ToList();
                }

                // 获取商品片
                var photoUrls = ProductBusiness.GetInstance.GetPhotoByPIDList(pidList, true, ShoppingMall.Enum.PhotoType.ProductPhoto);

                #endregion

                #region 拼接结果集
                List<DisItemModel> DisItemList = new List<DisItemModel>();
                foreach (var spec in specList)
                {
                    #region 基础数据匹配

                    var ditem = dItems.FirstOrDefault(x => x.ProductSpecID == spec.ID);
                    if (ditem == null)
                    {
                        continue;
                    }
                    var specExp = specExpList.FirstOrDefault(x => x.ProductSpecID == spec.ID);
                    if (specExp == null)
                    {
                        continue;
                    }
                    var dActivity = dActivities.FirstOrDefault(x => x.ID == ditem.DAID);

                    #region 规格图片

                    string photoUrl = "";
                    var firstPropertyId = Convert.ToInt64(spec.PropertyValueIds.Split(',').FirstOrDefault());
                    var mappedPropertyValue = productPropertyValues.FirstOrDefault(x => x.ID == firstPropertyId);
                    if (mappedPropertyValue != null && string.IsNullOrEmpty(mappedPropertyValue.ImgUrl) == false)
                    {
                        photoUrl = mappedPropertyValue.ImgUrl;
                    }
                    else
                    {
                        var photo = photoUrls.FirstOrDefault(t => t.RID == spec.ProductID);
                        photoUrl = photo?.Url;
                    }

                    #endregion

                    #endregion

                    #region 佣金重新计算

                    var dItemAmount = ditem.DItemAmount;
                    if (dActivity.CommissionType == CommissionType.ByRate)
                    {
                        //按比例计算后向下取整，保留两位小数;
                        dItemAmount = Math.Floor(Convert.ToDecimal(specExp.SumPrice * Convert.ToDecimal(ditem.DItemRate))) / 100;
                    }

                    #endregion

                    DisItemModel itemModel = new DisItemModel()
                    {
                        ID = ditem.ID,
                        DItemRate = ditem.DItemRate,
                        DItemAmount = dItemAmount,

                        ProductID = ditem.ProductID,
                        ProductName = ditem.ProductName,

                        PropertyValueIds = ditem.PropertyValueIds,
                        PropertyValueNames = spec.PropertyValueNames,
                        PhotoUrl = photoUrl,
                        SaleCount = spec.SaleCount,
                        StoreCount = spec.StoreCount,
                        MarketPrice = specExp.MarketPrice,
                        SumPrice = specExp.SumPrice,
                        Price = specExp.Price,
                        Points = specExp.Points,
                        CreateTime = spec.CreateTime,

                        DAID = ditem.DAID,
                        STime = dActivity.STime,
                        ETime = dActivity.ETime,
                        CommissionType = dActivity.CommissionType

                    };

                    DisItemList.Add(itemModel);
                }

                #endregion

                #region 排序

                switch (request.RankType)
                {
                    case 101://佣金正序
                        DisItemList = DisItemList.OrderBy(r => r.DItemAmount).ToList();
                        break;
                    case 102://佣金倒序
                        DisItemList = DisItemList.OrderByDescending(r => r.DItemAmount).ToList();
                        break;
                    case 201://销量正序
                        DisItemList = DisItemList.OrderBy(r => r.SaleCount).ToList();
                        break;
                    case 202://销量倒序
                        DisItemList = DisItemList.OrderByDescending(r => r.SaleCount).ToList();
                        break;
                    case 301://价格正序
                        DisItemList = DisItemList.OrderBy(r => r.SumPrice).ToList();
                        break;
                    case 302://价格倒序
                        DisItemList = DisItemList.OrderByDescending(r => r.SumPrice).ToList();
                        break;
                    case 401://全新正序
                        DisItemList = DisItemList.OrderBy(r => r.CreateTime).ToList();
                        break;
                    case 402://全新倒序
                        DisItemList = DisItemList.OrderByDescending(r => r.CreateTime).ToList();
                        break;
                    default://默认按分佣金额倒序
                        DisItemList = DisItemList.OrderBy(r => r.DItemAmount).ToList();
                        break;
                }

                #endregion

                result.Data.DisItemList = DisItemList;
                result.Data.TotalCount = totalCount;
            }
            catch (Exception)
            {
                result.Code = CodeEnum.Error;
                result.Message = "未获取到数据";
            }
            return result;
        }

        /// <summary>
        /// 猫管家 - 分销收益明细
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<DisOrderDetailListResponse> DOrderDetailList(DisOrderDetailListRequest request, CMSUserSModel user)
        {
            var result = new Result<DisOrderDetailListResponse>() { Data = new DisOrderDetailListResponse() };

            var SEDateTime = request.GetStartEndDay();
            var STime = SEDateTime.Item1;//查询开始时间
            var ETime = SEDateTime.Item2;//查询结束时间

            //用户类型的分销员数据有C端api提供接口
            var distributer = distributerRep.Get(x => x.DistributerID == user.ID && x.DistributerType != DistributerType.User);
            if (distributer == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "未找到匹配的分销员";
                return result;
            }

            #region 获取分销订单明细
            var filterList = new List<FilterDefinition<DistributionOrderDetail>>();

            filterList.Add(DistributionOrderDetailRepository.Filter.Where(r => r.IsValid && r.DistributerNo == distributer.DistributerNo
            && r.Status == Status.Normal && r.CreateTime <= ETime && r.CreateTime > STime));

            var filter = DistributionOrderDetailRepository.Filter.And(filterList);

            var sortBy = DistributionOrderDetailRepository.Sort.Descending(r => r.CreateTime);
            int limit = request.PageSize;
            int skip = (request.PageIndex - 1) * request.PageSize;

            result.Data.TotalCount = disOrderDetailRepo.Count(filter);

            #region 计算当前周期内总收入

            var allDisOrderDetailList = disOrderDetailRepo.GetList(filter, null, sort: sortBy);
            var totalDisAmount = allDisOrderDetailList.Where(x => x.DOrderDetailType == DOrderDetailType.Order).Sum(x => x.TotalDisAmount);
            var totalRefundAmount = allDisOrderDetailList.Where(x => x.DOrderDetailType == DOrderDetailType.Refund).Sum(x => x.BackDisAmount);
            result.Data.TotalIncome = totalDisAmount - totalRefundAmount;

            #endregion

            var disOrderDetailList = allDisOrderDetailList.Skip(skip).Take(limit);
            //var disOrderDetailList = disOrderDetailRepo.GetList(filter, null, sortBy, limit);

            List<DisOrderDetailMGModel> mgModels = new List<DisOrderDetailMGModel>();
            foreach (var disOrderDetail in disOrderDetailList)
            {
                DisOrderDetailMGModel mgModel = new DisOrderDetailMGModel()
                {
                    CreateTime = disOrderDetail.CreateTime,
                    DOrderDetailType = disOrderDetail.DOrderDetailType,
                    Amount = disOrderDetail.DOrderDetailType != DOrderDetailType.Order ? disOrderDetail.BackDisAmount : disOrderDetail.TotalDisAmount
                };

                mgModels.Add(mgModel);
            }
            #endregion  

            result.Data.DisOrderDetails = mgModels;
            return result;
        }

        /// <summary>
        /// 为分销商品活动内容排序
        /// </summary>
        /// <param name="dItems"></param>
        /// <param name="mallID"></param>
        /// <param name="RankType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private Tuple<List<ProductSpec>, List<ProductSpecExpenses>, long> SortForDItemList(List<DistributionItem> dItems, long mallID, int RankType, int pageIndex = 1, int pageSize = 10)
        {
            List<ProductSpec> specList = null;
            List<ProductSpecExpenses> specExpensesList = null;
            IQueryable<ProductSpec> _specList = null;
            IQueryable<ProductSpecExpenses> _specExpensesList = null;
            long totalCount = 0;

            var specIds = dItems.Select(x => x.ProductSpecID).Distinct().ToList();

            using (UnitOfWork work = new UnitOfWork())
            {
                switch (RankType)
                {
                    case 101:
                        //佣金正序
                        totalCount = dItems.Count();
                        dItems = dItems.OrderBy(x => x.DItemAmount).Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();//分页

                        specIds = dItems.Select(x => x.ProductSpecID).ToList();
                        specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID)).ToList();
                        specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).ToList();
                        break;
                    case 102:
                        //佣金倒序
                        totalCount = dItems.Count();
                        dItems = dItems.OrderByDescending(x => x.DItemAmount).Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();//分页

                        specIds = dItems.Select(x => x.ProductSpecID).ToList();
                        specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID)).ToList();
                        specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).ToList();
                        break;

                    case 201:
                        //销售正序
                        _specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID) && x.Status == Status.Normal && x.IsSale && x.StoreCount > 0).OrderBy(x => x.SaleCount);

                        totalCount = _specList.Count();
                        specList = _specList.Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                        specIds = specList.Select(x => x.ID).ToList();
                        specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).ToList();

                        break;
                    case 202:
                        //销量倒序
                        _specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID) && x.Status == Status.Normal && x.IsSale && x.StoreCount > 0).OrderByDescending(x => x.SaleCount);

                        totalCount = _specList.Count();
                        specList = _specList.Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                        specIds = specList.Select(x => x.ID).ToList();
                        specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).ToList();

                        break;
                    case 301:
                        //价格正排
                        _specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).OrderBy(x => x.SumPrice);

                        totalCount = _specExpensesList.Count();
                        specExpensesList = _specExpensesList.Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                        specIds = specExpensesList.Select(x => x.ProductSpecID).ToList();
                        specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID)).ToList();

                        break;
                    case 302:
                        //价格倒排
                        _specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).OrderByDescending(x => x.SumPrice);

                        totalCount = _specExpensesList.Count();
                        specExpensesList = _specExpensesList.Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                        specIds = specExpensesList.Select(x => x.ProductSpecID).ToList();
                        specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID)).ToList();

                        break;
                    case 401:
                        //创建时间正序
                        _specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID) && x.Status == Status.Normal && x.IsSale && x.StoreCount > 0).OrderBy(x => x.CreateTime);

                        totalCount = _specList.Count();
                        specList = _specList.Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                        specIds = specList.Select(x => x.ID).ToList();
                        specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).ToList();
                        break;

                    case 402:
                        //创建时间倒序
                        _specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID) && x.Status == Status.Normal && x.IsSale && x.StoreCount > 0).OrderByDescending(x => x.CreateTime);

                        totalCount = _specList.Count();
                        specList = _specList.Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                        specIds = specList.Select(x => x.ID).ToList();
                        specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).ToList();
                        break;
                    default:
                        //默认按佣金倒序
                        totalCount = dItems.Count();
                        dItems = dItems.OrderByDescending(x => x.DItemAmount).Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();//分页

                        specIds = dItems.Select(x => x.ProductSpecID).ToList();
                        specList = work.ProductSpec.GetList(x => specIds.Contains(x.ID)).ToList();
                        specExpensesList = work.ProductSpecExpenses.GetListBySpecIDs(mallID, specIds).ToList();

                        break;
                }
            }

            return new Tuple<List<ProductSpec>, List<ProductSpecExpenses>, long>(specList, specExpensesList, totalCount);
        }

        /// <summary>
        /// 获取或新增分销员信息数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result<Distributer> GetOrSetDistributer(DisSummaryRequest request, CMSUserSModel user)
        {
            Result<Distributer> result = new Result<Distributer>();

            var distributer = distributerRep.Get(x => x.DistributerID == user.ID && (x.DistributerType == DistributerType.Mall || x.DistributerType == DistributerType.Shop));

            if (distributer != null)
            {
                if (distributer.DistributerType != request.DistributerType)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "分销员类型发生异常，请联系管理员";
                    return result;
                }

                bool isNeedUpdate = false;
                if (user.Name != distributer.Distributor)
                {
                    isNeedUpdate = true;
                    distributer.Distributor = user.Name;

                }
                if (user.Mobile != distributer.Mobile)
                {
                    isNeedUpdate = true;
                    distributer.Mobile = user.Mobile;
                }

                if (isNeedUpdate)
                {
                    distributerRep.FindOneAndUpdate(x => x.ID == distributer.ID, distributer);
                }
            }
            else
            {
                distributer = new Distributer()
                {
                    DistributerID = user.ID,
                    Distributor = user.Name,
                    DistributerType = request.DistributerType,
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    Mobile = user.Mobile
                };
                distributerRep.CreateIncID(distributer);

                distributer.DistributerNo = UniqueCodeAPIClient.GetInstance.GetWord8ByID(UCodeType.ShoppingMall_DistributerNo, distributer.ID).Data;
                distributerRep.InsertOne(distributer);
            }

            result.Data = distributer;
            return result;
        }

        #endregion

        #region 后台任务

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="receiptTime"></param>
        public void AddDisReleaseTasks(long orderID, DateTime receiptTime)
        {
            //获取该订单下，待发放的分销订单
            var dOrder = disOrderRepo.Get(x => x.OrderID == orderID);
            if (dOrder == null)
            {
                return;//不存在，则说明无须解冻
            }

            var dTradeList = disTradeRepo.GetList(x => x.DOrderNo == dOrder.DOrderNo && x.DTradeStatus == Enum.DTradeStatus.UnRelease);
            if (dTradeList.Count == 0)
            {
                return;//不存在，则说明无须解冻
            }

            foreach (var dTrade in dTradeList)
            {
                disReleaseTaskRepo.AddTask(dTrade.ID, receiptTime);
            }
        }

        #endregion

        /// <summary>
        /// 活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> Export(DActivityListRequest request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.DistributionList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/distribution/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetList(request)?.Data2 ?? 0;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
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
                    throw new Exception("获取数据异常");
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
            await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;
        }

        /// <summary>
        /// 导入 excel
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<DActivityModel> data, string tempFilePath, string fileName)
        {

            List<DActivityExcelModel> table = new List<DActivityExcelModel>();
            foreach (var item in data)
            {
                DActivityExcelModel m = new DActivityExcelModel();
                m.ID = item.ID;
                m.Name = item.Name;
                m.DisActivityType = item.DisActivityType.GetDescription();
                m.ActivityDate = item.STime.ToString("yyyy-MM-dd HH:mm") + "至" + item.ETime.ToString("yyyy-MM-dd HH:mm");
                m.ItemsCount = item.ItemsCount;
                m.DistributersCount = item.DistributersCount;
                m.DisOrderCount = item.DisOrderCount;
                m.DisUserCount = item.DisOrderCount;
                m.Status = item.IsOnLine ? "已上线" : "已下线";
                table.Add(m);
            }

            new ExcelUtils<DActivityExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);

        }

        public Result<DistributionConfig> GetDistributionConfig(GetDistributionConfigRequest request)
        {
            var result = new Result<DistributionConfig>();
            var config = disConfigRep.Get(t => t.MallID == request.MallID);
            result.Data = config;
            return result;
        }

        public Result EditDistributionConfig(DisConfigEditRequest request, OperatorUser user)
        {
            var result = new Result();
            try
            {
                if (request.ID > 0)
                {
                    //编辑
                    disConfigRep.UpdateOne(t => t.ID == request.ID, p => p
                    .Set(t => t.BindingType, request.BindingType)
                    .Set(t => t.SelfBuyingBrokerage, request.SelfBuyingBrokerage)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name)
                    .Set(t => t.UpdatorID, user.UID)
                    );
                }
                else
                {
                    //新增
                    var entity = new DistributionConfig();
                    entity.MallID = request.MallID;
                    entity.BindingType = request.BindingType;
                    entity.SelfBuyingBrokerage = request.SelfBuyingBrokerage;
                    entity.Status = Status.Normal;
                    entity.CreateTime = DateTime.Now;
                    entity.Creator = user.Name;
                    entity.CreatorID = user.UID;
                    entity.UpdateTime = DateTime.Now;
                    entity.Updator = user.Name;
                    entity.UpdatorID = user.UID;
                    disConfigRep.Insert(entity);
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

        public Result Unbind(DistributerUnbindRequest request, OperatorUser user)
        {
            var result = new Result();

            try
            {
                if (request.ID <= 0)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "参数错误";
                    return result;
                }

                disCustomerRep.UpdateOne(t => t.ID == request.ID, p => p
                    .Set(t => t.BindingStatus, Enum.Distribution.DisBindingStatus.UnBinding)
                    .Set(t => t.BindingEndTime, DateTime.Now)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name)
                    .Set(t => t.UpdatorID, user.UID)
                );
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }
    }
}
