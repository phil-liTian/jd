using Mc.Mall.Enum;
using Mc.UniqueCode.Client;
using MongoDB.Driver;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Mongo.Task;
using ShoppingMall.ClientApp.ServiceModel.Distribution;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Distribution;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 分销
    /// </summary>
    public class DistributionBusiness
    {
        #region GetInstance
        private static Lazy<DistributionBusiness> _instance = new Lazy<DistributionBusiness>(() => new DistributionBusiness());

        public static DistributionBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private DistributionBusiness()
        { }

        #region 仓储

        /// <summary>
        /// 分销交易解冻任务 仓储
        /// </summary>
        DistributionReleaseTaskRepository disReleaseTaskRepo => RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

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
        /// 分销活动
        /// </summary>
        DistributionActivityRepository disActivityRepo => RepositoryContainer.Resolve<DistributionActivityRepository>();

        /// <summary>
        /// 分销活动内容
        /// </summary>
        DistributionItemRepository disItemRepo => RepositoryContainer.Resolve<DistributionItemRepository>();

        /// <summary>
        /// 分销员
        /// </summary>
        DistributerRepository distributerRepo => RepositoryContainer.Resolve<DistributerRepository>();


        /// <summary>
        /// 分销配置表仓储
        /// </summary>
        private DistributionConfigRepository distributionConfigRep => RepositoryContainer.Resolve<DistributionConfigRepository>();

        #endregion

        #region 分销相关任务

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

        #region 分销活动页面

        /// <summary>
        /// 分销活动列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="perSize"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<DisActivitySModel> GetList(long mid, int perSize = 6, int pi = 1, int ps = 10)
        {
            List<DisActivitySModel> res = new List<DisActivitySModel>();

            DateTime now = DateTime.Now;

            #region 基础数据获取和校验

            //分销活动数据
            var daList = disActivityRepo.GetList(mid, now, pi, ps);
            var daIds = daList.Select(x => x.ID).ToList();

            //分销内容数据,默认佣金大小倒序
            var dItemList = disItemRepo.GetList(x => daIds.Contains(x.DAID) && x.IsOnLine && x.Status == Status.Normal);
            var dItemIds = dItemList.Select(x => x.ID).ToList();

            //分销商品规格、属性信息
            var propertyValueIdsList = dItemList.Select(x => x.PropertyValueIds).ToList();
            var skuList = ProductBusiness.GetInstance.GetDisSkuList(mid, propertyValueIdsList);//此处会剔除掉下架，删除，非销售状态的规格
            propertyValueIdsList = skuList.Select(x => x.PropertyValueIds).Distinct().ToList();
            dItemList = dItemList.Where(x => propertyValueIdsList.Contains(x.PropertyValueIds)).OrderByDescending(x => x.DItemAmount).ToList();//仅获取有效的分销商品信息
            var dItemDic = dItemList.GroupBy(x => x.DAID).ToDictionary(x => x.Key);

            //商品图片
            var productIds = dItemList.Select(x => x.ProductID).ToList();
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);

            #endregion

            foreach (var _currentDActivity in daList)
            {
                if (dItemDic.ContainsKey(_currentDActivity.ID) == false)
                {
                    continue;//分销活动下无分销商品
                }
                var _dItems = dItemDic[_currentDActivity.ID];

                DisActivitySModel daSModel = new DisActivitySModel()
                {
                    DAID = _currentDActivity.ID,
                    Name = _currentDActivity.Name,
                    ItemsCount = _dItems.Count(),
                    STime = _currentDActivity.STime,
                    ETime = _currentDActivity.ETime,
                };

                List<DisItemSModel> disItemSModelList = new List<DisItemSModel>();

                int index = 0;
                foreach (var _dItem in _dItems)
                {
                    if (index >= perSize) break;//每个活动下默认展示的商品数量

                    //规格信息
                    var sku = skuList.FirstOrDefault(x => x.PropertyValueIds == _dItem.PropertyValueIds);
                    if (sku == null) continue;

                    #region 佣金重新计算

                    var dItemAmount = _dItem.DItemAmount;
                    if (_currentDActivity.CommissionType == CommissionType.ByRate)
                    {
                        //按比例计算后向下取整，保留两位小数;
                        dItemAmount = Math.Floor(Convert.ToDecimal(sku.SumPrice * Convert.ToDecimal(_dItem.DItemRate))) / 100;
                    }

                    #endregion

                    DisItemSModel disItemSModel = new DisItemSModel()
                    {
                        ID = _dItem.ID,
                        DItemRate = _dItem.DItemRate,
                        DItemAmount = dItemAmount,

                        ProductID = _dItem.ProductID,
                        ProductName = _dItem.ProductName,

                        PropertyValueIds = _dItem.PropertyValueIds,
                        PropertyValueNames = sku.PropertyValueNames,
                        PhotoUrl = sku.PhotoUrl,
                        SaleCount = sku.SaleCount,
                        StoreCount = sku.StoreCount,
                        IsSaleOut = sku.IsSaleOut,
                        MarketPrice = sku.MarketPrice,
                        SumPrice = sku.SumPrice,
                        Price = sku.Price,
                        Point = sku.Point,

                        DAID = _dItem.DAID,
                        STime = _currentDActivity.STime,
                        ETime = _currentDActivity.ETime,
                        CommissionType = _currentDActivity.CommissionType
                    };

                    // 设置商品图片完整地址
                    if (productPhotoDict.ContainsKey(_dItem.ProductID) && string.IsNullOrEmpty(disItemSModel.PhotoUrl))
                    {
                        disItemSModel.PhotoUrl = ImageUtility.GetPhotoUrl(productPhotoDict[_dItem.ProductID].Url);
                    }

                    disItemSModelList.Add(disItemSModel);
                    index++;
                }

                daSModel.DisItems = disItemSModelList.ToList();//是否需要按照佣金来进行排序

                res.Add(daSModel);
            }

            return res;
        }

        /// <summary>
        /// 分销活动商品列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public DisActivitySModel GetDAByID(long mid, long id, int pi = 1, int ps = 10)
        {
            DisActivitySModel res = new DisActivitySModel();

            DateTime now = DateTime.Now;

            #region 基础数据获取和校验

            //分销活动数据
            var dA = disActivityRepo.Get(x => x.ID == id && x.MallID == mid && x.DisActivityType == DisActivityType.Client);
            if (dA == null)
            {
                return res;
            }
            res = ModelConverter.ConvertObject<DistributionActivity, DisActivitySModel>(dA);

            //分销内容数据
            var disItemList = disItemRepo.GetList(x => x.DAID == dA.ID && x.IsOnLine && x.Status == Status.Normal);
            if (disItemList == null || disItemList.Count <= 0)
            {
                return res;
            }
            var gItemIds = disItemList.Select(x => x.ID).ToList();

            //商品规格信息,此处会剔除掉下架，删除，非销售状态的规格
            var propertyValueIdsList = disItemList.Select(x => x.PropertyValueIds).ToList();
            var skuList = ProductBusiness.GetInstance.GetDisSkuList(mid, propertyValueIdsList);
            propertyValueIdsList = skuList.Select(x => x.PropertyValueIds).ToList();
            disItemList = disItemList.Where(x => propertyValueIdsList.Contains(x.PropertyValueIds)).OrderByDescending(x => x.DItemAmount).ToList();//仅获取有效的分销商品信息

            #region 分页，此处分页是内存分页，因为一个分销活动有商品数量限制300，所以此处不会导致内存过大
            var itemTotalCount = disItemList.Count();
            // 起止索引号
            var beginIndex = (pi - 1) * ps;
            var endIndex = pi * ps - 1;
            if (endIndex > (itemTotalCount - 1))
            {
                endIndex = itemTotalCount - 1;
            }
            var takeCount = endIndex - beginIndex + 1;
            disItemList = disItemList.GetRange(beginIndex, takeCount);
            propertyValueIdsList = disItemList.Select(x => x.PropertyValueIds).ToList();
            #endregion

            //商品图片
            var itemIds = disItemList.Select(x => x.ProductID).ToList();//分销商品ID集合
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(itemIds, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);

            #endregion

            res.ItemsCount = itemTotalCount;

            List<DisItemSModel> disItemSModelList = new List<DisItemSModel>();

            foreach (var _dItem in disItemList)
            {
                //规格信息
                var sku = skuList.FirstOrDefault(x => x.PropertyValueIds == _dItem.PropertyValueIds);
                if (sku == null) continue;

                #region 佣金重新计算

                var dItemAmount = _dItem.DItemAmount;
                if (dA.CommissionType == CommissionType.ByRate)
                {
                    //按比例计算后向下取整，保留两位小数;
                    dItemAmount = Math.Floor(Convert.ToDecimal(sku.SumPrice * Convert.ToDecimal(_dItem.DItemRate))) / 100;
                }

                #endregion

                DisItemSModel disItemSModel = new DisItemSModel()
                {
                    ID = _dItem.ID,
                    DItemRate = _dItem.DItemRate,
                    DItemAmount = dItemAmount,

                    ProductID = _dItem.ProductID,
                    ProductName = _dItem.ProductName,

                    PropertyValueIds = _dItem.PropertyValueIds,
                    PropertyValueNames = sku.PropertyValueNames,
                    PhotoUrl = sku.PhotoUrl,
                    SaleCount = sku.SaleCount,
                    StoreCount = sku.StoreCount,
                    IsSaleOut = sku.IsSaleOut,
                    MarketPrice = sku.MarketPrice,
                    SumPrice = sku.SumPrice,
                    Price = sku.Price,
                    Point = sku.Point,

                    DAID = _dItem.DAID,
                    STime = dA.STime,
                    ETime = dA.ETime,
                    CommissionType = dA.CommissionType
                };

                // 设置商品图片完整地址
                if (productPhotoDict.ContainsKey(_dItem.ProductID) && string.IsNullOrEmpty(disItemSModel.PhotoUrl))
                {
                    disItemSModel.PhotoUrl = ImageUtility.GetPhotoUrl(productPhotoDict[_dItem.ProductID].Url);
                }

                disItemSModelList.Add(disItemSModel);
            }

            res.DisItems = disItemSModelList;

            return res;
        }

        #endregion

        #region 分销内容

        /// <summary>
        /// 根据商品IDs 判断商品是否有分销 并获取分销内容数据
        /// </summary>
        /// <param name="pids"></param>
        /// <returns></returns>
        public List<DistributionItem> GetValidDisItemsByPIDs(List<long> pids)
        {
            var dItems = disItemRepo.GetList(x => pids.Contains(x.ProductID)
            && x.DisActivityType == DisActivityType.Client && x.IsOnLine && x.Status == Status.Normal
            && x.STime < DateTime.Now && x.ETime > DateTime.Now).ToList();//仅获取有效期内的分销内容

            return dItems;
        }

        #endregion

        #region 分销员

        /// <summary>
        /// 获取或新增分销员信息数据 -用户端分销员专用
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Distributer GetOrSetDistributer(long uid, string userName, string mobile, long mallId)
        {
            var distributer = distributerRepo.Get(x => x.DistributerID == uid && x.MallID == mallId && x.DistributerType == DistributerType.User);

            if (distributer == null)
            {
                distributer = new Distributer()
                {
                    DistributerID = uid,
                    Distributor = userName,
                    DistributerType = DistributerType.User,
                    MallID = mallId,
                    ShopID = 0,
                    Mobile = mobile
                };
                distributerRepo.CreateIncID(distributer);

                distributer.DistributerNo = UniqueCodeAPIClient.GetInstance.GetWord8ByID(UCodeType.ShoppingMall_DistributerNo, distributer.ID).Data;
                distributerRepo.Insert(distributer);
            }

            return distributer;
        }

        #region 分销生成海报前校验和分销号获取

        /// <summary>
        /// 开始分享商品的分享
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public StartDisShareResponse StartDisShare(long mid, long uid)
        {
            StartDisShareResponse res = new StartDisShareResponse();
            var user = UserBusiness.GetInstance.GetByUID(uid, mid);

            var distributer = GetOrSetDistributer(uid, user.NickName, user.Mobile, mid);

            res.DistributerNo = distributer.DistributerNo;
            return res;
        }

        #endregion

        /// <summary>
        /// 获取分销员信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Distributer GetOneByUID(long mid, long uid)
        {
            return distributerRepo.Get(x => x.DistributerID == uid && x.MallID == mid && x.DistributerType == DistributerType.User);
        }

        #endregion

        #region 分销交易信息

        /// <summary>
        /// 获取分销交易信息
        /// </summary>
        /// <param name="distributerNo"></param>
        /// <param name="sTime"></param>
        /// <param name="eTime"></param>
        /// <returns></returns>
        public List<DistributionTrade> GetDisTradeForSummary(string distributerNo, DateTime sTime, DateTime eTime)
        {
            return disTradeRepo.GetList(x => x.DistributerNo == distributerNo && x.CreateTime >= sTime && x.CreateTime <= eTime);
        }
        #endregion

        #region 分销订单明细信息

        /// <summary>
        /// 获取周期内的分销订单明细数据
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="day"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public Result<DisOrderDetailListResponse> GetPeriodDisOrderDetail(long mid, long uid, int year, int month = 0, int day = 0, int pi = 1, int ps = 10)
        {
            var res = new Result<DisOrderDetailListResponse>() { Data = new DisOrderDetailListResponse() };

            var SEDateTime = GetStartEndDay(year, month, day);
            var STime = SEDateTime.Item1;//查询开始时间
            var ETime = SEDateTime.Item2;//查询结束时间

            var distributer = GetOneByUID(mid, uid);
            if (distributer == null || string.IsNullOrEmpty(distributer.DistributerNo))
            {
                //res.Code = Code.CodeEnum.Error;
                //res.Message = "该用户未成为该商场的分销员";
                return res;
            }

            #region 获取分销订单明细
            var filterList = new List<FilterDefinition<DistributionOrderDetail>>();
            filterList.Add(DistributionOrderDetailRepository.Filter.Where(r => r.IsValid && r.DistributerNo == distributer.DistributerNo
            && r.Status == Status.Normal && r.CreateTime <= ETime && r.CreateTime > STime));

            var filter = DistributionOrderDetailRepository.Filter.And(filterList);
            var sortBy = DistributionOrderDetailRepository.Sort.Descending(r => r.CreateTime);
            int limit = ps;
            int skip = (pi - 1) * ps;

            res.Data.TotalCount = disOrderDetailRepo.Count(filter);

            #region 计算当前周期内总收入、待结算收入

            var allDisOrderDetailList = disOrderDetailRepo.GetList(filter, null, sort: sortBy);
            var totalDisAmount = allDisOrderDetailList.Where(x => x.DOrderDetailType == DOrderDetailType.Order).Sum(x => x.TotalDisAmount);
            var totalRefundAmount = allDisOrderDetailList.Where(x => x.DOrderDetailType == DOrderDetailType.Refund).Sum(x => x.BackDisAmount);
            res.Data.PeriodTotalIncome = totalDisAmount - totalRefundAmount;

            var unSettledIncome = allDisOrderDetailList.Where(x => x.DOrderDetailType == DOrderDetailType.Order && x.DOrderDetailStatus == DOrderDetailStatus.UnRelease).Sum(x => x.TotalDisAmount);

            #endregion

            res.Data.TotalIncome = distributer.RealIncome + distributer.UnSettledIncome;


            var disOrderDetailList = allDisOrderDetailList.Skip(skip).Take(limit);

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

            res.Data.DisOrderDetails = mgModels;
            return res;
        }

        /// <summary>
        /// 获取查询起始时间
        /// </summary>
        /// <returns></returns>
        private Tuple<DateTime, DateTime> GetStartEndDay(int year, int month = 0, int day = 0)
        {
            //默认查询当天数据
            DateTime SDateTime = DateTime.Today;
            DateTime EDateTime = DateTime.Today.AddDays(1).AddSeconds(-1);

            try
            {
                if (month > 0)
                {
                    if (day > 0)
                    {
                        SDateTime = new DateTime(year, month, day);//2020-08-03 00:00:00

                        EDateTime = SDateTime.AddDays(1).AddSeconds(-1); ;//2020-08-03 23:59:59
                    }
                    else
                    {
                        SDateTime = new DateTime(year, month, 1);//2020-08-01 00:00:00

                        EDateTime = SDateTime.AddMonths(1).AddSeconds(-1); ;//2020-08-30 23:59:59
                    }
                }
                else
                {
                    SDateTime = new DateTime(year, 1, 1);//2020-01-01 00:00:00

                    EDateTime = SDateTime.AddYears(1).AddSeconds(-1);//2020-12-31 23:59:59
                }

            }
            catch (Exception)
            {
            }

            return new Tuple<DateTime, DateTime>(SDateTime, EDateTime);
        }

        /// <summary>
        /// 获取订单明细对应的分销明细
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public DistributionOrderDetail GetDisOrderDetailByOrderDetailId(long orderDetailId)
        {
            return disOrderDetailRepo.Get(x => x.OrderDetailID == orderDetailId);
        }

        /// <summary>
        /// 获取订单明细对应的分销明细集合
        /// </summary>
        /// <param name="orderDetailIds"></param>
        /// <returns></returns>
        public List<DistributionOrderDetail> GetDisOrderDetailByIds(List<long> orderDetailIds)
        {
            return disOrderDetailRepo.GetList(x => orderDetailIds.Contains(x.OrderDetailID));
        }

        #endregion


        #region 获取指定商品对应可用的DaID
        /// <summary>
        /// 获取指定商品集合对应可用的DaID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="disActivityType"></param>
        /// <returns></returns>
        public long GetDaID(long mallID, IEnumerable<string> propertyValueIds, DisActivityType disActivityType)
        {
            List<DistributionItem> disItemList = disItemRepo.GetListBySkus(mallID, propertyValueIds, disActivityType);
            if (disItemList.Count == 0)
            {
                return 0;
            }

            return disItemList.First().DAID;
        }

        /// <summary>
        /// 获取指定商品对应可用的DaID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="propertyValueId"></param>
        /// <param name="disActivityType"></param>
        /// <returns></returns>
        public long GetDaID(long mallID, string propertyValueId, DisActivityType disActivityType)
        {
            return GetDaID(mallID, new List<string>() { propertyValueId }, disActivityType);
        }


        #endregion
        /// <summary>
        /// 获取指定商户参与活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<long> GetByShopIds(long mallID, List<long> shopIds)
        {
            return disItemRepo.GetList(x => shopIds.Contains(x.ShopID) &&x.MallID== mallID
              && x.DisActivityType == DisActivityType.Client && x.IsOnLine && x.Status == Status.Normal
              && x.STime < DateTime.Now && x.ETime > DateTime.Now).Select(x => x.ShopID).ToList();
        }


    }
}
