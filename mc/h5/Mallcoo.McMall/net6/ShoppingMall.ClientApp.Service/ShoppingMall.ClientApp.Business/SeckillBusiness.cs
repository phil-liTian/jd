using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.HeYue.Request;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ShoppingMall.ClientApp.Business
{
    public class SeckillBusiness
    {
        #region GetInstance
        private static Lazy<SeckillBusiness> _instance = new Lazy<SeckillBusiness>(() => new SeckillBusiness());

        public static SeckillBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private SeckillBusiness()
        { }
        #endregion

        #region 仓储

        SeckillRepository SeckillRepository => RepositoryContainer.Resolve<SeckillRepository>();
        SeckillSettingRepository SeckillSettingRepository => RepositoryContainer.Resolve<SeckillSettingRepository>();

        #endregion

        #region 秒杀API

        /// <summary>
        /// 获取秒杀时段
        /// </summary>
        /// <param name="activityDate">活动日期</param>
        public ResponseModel<List<SeckillPeriod>> GetPeriodList(long mid, DateTime activityDate)
        {
            var res = new ResponseModel<List<SeckillPeriod>>();
            try
            {
                var list = SeckillRepository.GetPeriodList(mid, activityDate);
                res.Data = list;
            }
            catch
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "获取秒杀时段错误";
            }
            return res;
        }

        /// <summary>
        /// 商城首页秒杀(获取所有活动的秒杀商品列表)
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="beginDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="period">秒杀时段</param>
        /// <param name="skuCount">返回sku的数量</param>
        /// <returns>返回权重最高的活动的sku中权重最高的sku</returns>
        public ResponseModel<List<SeckillItemSModel>, SeckillSettingModel> Index(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period = null, int skuCount = 3)
        {
            var res = new ResponseModel<List<SeckillItemSModel>, SeckillSettingModel>();
            try
            {
                //获取秒杀活动得商品数据
                res.Data = GetSeckillItemSModel(mid, beginDate, endDate, skuCount, period);

                res.Data2 = new SeckillSettingModel();
                var seckillSetting = SeckillSettingRepository.Get(t => t.MallID == mid);
                if (seckillSetting != null)
                {
                    res.Data2.IsDisplayIndex = seckillSetting.IsDisplayIndex;
                }
                if (res.Data2.IsDisplayIndex)
                {
                    //获取秒杀活动得商品数据
                    res.Data = GetSeckillItemSModel(mid, beginDate, endDate, skuCount, period);
                }
            }
            catch
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "获取秒杀列表错误";
            }
            return res;
        }

        /// <summary>
        /// 获取秒杀活动列表
        /// </summary>
        /// <param name="actSkuCount">每活动获取的sku数量</param>
        /// <returns>返回d2是活动总数</returns>
        public ResponseModel<List<SeckillModel>, long> GetList(long mid, DateTime beginDate, DateTime endDate, SeckillPeriod? period = null, int actSkuCount = 3, int pi = 1, int ps = 10)
        {
            var res = new ResponseModel<List<SeckillModel>, long>();

            try
            {
                // 获取秒杀列表
                var list = SeckillRepository.GetList(mid, beginDate, endDate, period, pi, ps);

                // 获取秒杀总数
                var count = SeckillRepository.GetCount(mid, beginDate, endDate, period);

                // 根据秒杀sku集合组装商品图片、规格、价格等信息
                var seckillSkus = list.SelectMany(t => t.Items.Select(s => new SeckillItemSModel
                {
                    SeckillID = t.ID,
                    SpecID = s.SpecID,
                    PropertyValueIds = s.PropertyValueIds,
                    PropertyValueNames = s.PropertyValueNames,
                    SeckillPrice = s.SeckillPrice,
                    Rank = s.Rank,
                    PutInId = s.PutInId,
                    ARank = t.Rank
                }).OrderByDescending(x => x.ARank).ThenByDescending(o => o.Rank)).ToList();
                var skuModels = GetSeckillSkus(mid, seckillSkus);

                // 获取秒杀活动model
                var resultData = new List<SeckillModel>();
                foreach (var seckill in list)
                {

                    // 获取秒杀活动model头
                    var model = new SeckillModel
                    {
                        ID = seckill.ID,
                        Name = seckill.Name,
                        ActivityDate = seckill.ActivityDate,
                        Period = seckill.Period,
                        ItemCount = seckill.Items.Select(x => x.ProductID).Distinct().Count(),
                        Products = new List<SeckillItemSModel>()
                    };
                    GetSeckillProductList(model.Products, skuModels.Where(t => t.SeckillID == seckill.ID).ToList(), actSkuCount, 1, actSkuCount * 3);

                    if (model.Products.Count == 0)
                    {
                        continue;
                    }

                    resultData.Add(model);
                }

                // 修正count，去掉无商品的秒杀活动
                count = count - (list.Count - resultData.Count);

                res.Data = resultData;
                res.Data2 = count;
            }
            catch
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "获取秒杀列表错误";
            }

            return res;
        }

        /// <summary>
        /// 获取指定活动的秒杀商品列表
        /// </summary>
        /// <param name="seckillID">秒杀活动id</param>
        public ResponseModel<SeckillModel, long> GetProductListBySeckillID(long mid, long seckillID, int pi = 1, int ps = 10)
        {
            var res = new ResponseModel<SeckillModel, long>();
            try
            {
                // 获取秒杀
                var seckill = SeckillRepository.Get(mid, seckillID);
                if (seckill == null)
                {
                    res.Code = Code.CodeEnum.Error;
                    res.Message = "找不到秒杀活动";
                    return res;
                }

                // 获取秒杀明细总数
                var count = seckill.Items.Select(o => o.ProductID).Distinct().Count();
                if (count == 0)
                {
                    return res;
                }

                // 根据秒杀sku集合组装商品图片、规格、价格等信息
                var skuItems = seckill.Items.Select(s => new SeckillItemSModel
                {
                    SeckillID = seckill.ID,
                    SpecID = s.SpecID,
                    PropertyValueIds = s.PropertyValueIds,
                    PropertyValueNames = s.PropertyValueNames,
                    SeckillPrice = s.SeckillPrice,
                    Rank = s.Rank,
                    PutInId = s.PutInId,
                    ARank = seckill.Rank
                }).OrderByDescending(t => t.ARank).ThenByDescending(o => o.Rank).ToList();
                var skuModels = GetSeckillSkus(mid, skuItems);
                var productIds = skuModels.Select(x => x.ProductID).Distinct().Skip((pi - 1) * ps).Take(ps).ToList();
                // 获取秒杀活动model头
                var model = new SeckillModel
                {
                    ID = seckill.ID,
                    Name = seckill.Name,
                    ActivityDate = seckill.ActivityDate,
                    Period = seckill.Period,
                    ItemCount = count,
                    Products = new List<SeckillItemSModel>()
                };
                model.Products = MergeSeckillItem(skuModels.Where(x => productIds.Contains(x.ProductID)).ToList(), ps);
                res.Data = model;
                res.Data2 = count;
            }
            catch
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "获取秒杀列表错误";
            }
            return res;
        }

        #endregion

        #region 获取秒杀列表

        /// <summary>
        /// 获取当前有效的秒杀
        /// </summary>
        public List<Seckill> GetCurListByIDs(long mid, List<long> seckillIDs)
        {
            return SeckillRepository.GetCurListByIDs(mid, seckillIDs);
        }

        #endregion

        #region 获取秒杀价
        /// <summary>
        /// 获取当前秒杀价(注意，此处没有验证商品上加、库存、sku销售状态，需要结合其他方法来验证)
        /// </summary>
        public List<SeckillPricesSModel> GetCurSeckillPrices(long mid, List<string> propertyValueIdsList)
        {
            var seckillList = SeckillRepository.GetCurListBySkuValues(mid, propertyValueIdsList);
            var seckills = SeckillFilter(seckillList);
            var putInIds = seckills.SelectMany(o => o.Items).Where(o => o.PutInId != 0).Select(o => o.PutInId).ToList();
            var putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mid, putInIds, PutTypeEnum.Seckill);
            var query = seckills.SelectMany(t => t.Items.Select(s => new
            {
                Seckill = t,
                SeckillID = t.ID,
                SeckillBeginTime = t.BeginTime,
                SeckillEndTime = t.EndTime,
                ProductID = s.ProductID,
                SpecID = s.SpecID,
                PropertyValueIds = s.PropertyValueIds,
                SeckillPrice = s.SeckillPrice,
                SKPrice = s.Price,
                SKPoints = s.Points,
                SeckillStock = putInProducts?.FirstOrDefault(o => o.ProductID == s.ProductID && o.SkuID == s.SpecID && o.ChildItemId == s.Id + "")?.StoreOverCount ?? 0
            }));
            var seckillSkusWithPrices = new List<SeckillPricesSModel>();
            foreach (var item in query)
            {
                var tuple = GetSeckillTime(item.Seckill);
                if (tuple.Item1 == SeckillTimeType.ToEnd)
                {
                    seckillSkusWithPrices.Add(new SeckillPricesSModel
                    {
                        SeckillID = item.SeckillID,
                        SeckillBeginTime = item.SeckillBeginTime,
                        SeckillEndTime = tuple.Item2,
                        ProductID = item.ProductID,
                        SpecID = item.SpecID,
                        PropertyValueIds = item.PropertyValueIds,
                        SeckillPrice = item.SeckillPrice,
                        SKPrice = item.SKPrice,
                        SKPoints = item.SKPoints,
                        SeckillStock = item.SeckillStock,
                    });
                }
            }
            return seckillSkusWithPrices.ToList();
        }

        /// <summary>
        /// 获取指定秒杀活动的当前秒杀价(注意，此处没有验证商品上加、库存、sku销售状态，需要结合其他方法来验证)
        /// </summary>
        /// <param name="propertyValueIdsDict">key为propertyValueIds,value为seckillid</param>
        public List<SeckillPricesSModel> GetCurSeckillPrices(long mid, Dictionary<string, long> propertyValueIdsDict)
        {
            var secillIds = propertyValueIdsDict.Values.ToList();
            var propertyValueIdsList = propertyValueIdsDict.Keys.ToList();
            var seckills = SeckillRepository.GetCurListBySkuValues(mid, propertyValueIdsList, secillIds);

            var seckillSkusWithPrices = seckills.SelectMany(t => t.Items.Select(s => new SeckillPricesSModel
            {
                SeckillID = t.ID,
                SeckillBeginTime = t.BeginTime,
                SeckillEndTime = t.EndTime,
                ProductID = s.ProductID,
                PropertyValueIds = s.PropertyValueIds,
                SeckillPrice = s.SeckillPrice
            }));

            var result = new List<SeckillPricesSModel>();
            foreach (var propertyValueIds in propertyValueIdsDict.Keys)
            {
                var seckillID = propertyValueIdsDict[propertyValueIds];
                var seckillSku = seckillSkusWithPrices.FirstOrDefault(t => t.SeckillID == seckillID && t.PropertyValueIds == propertyValueIds);

                if (seckillSku != null)
                {
                    result.Add(seckillSku);
                }
            }

            return result;
        }

        public List<SeckillPricesSModel> GetCurSeckillPrices(long mid, Dictionary<string, long> propertyValueIdsDict, List<ProductSpecBModel> productSpecs)
        {
            var result = new List<SeckillPricesSModel>();
            var secillIds = propertyValueIdsDict.Values.ToList();
            var propertyValueIdsList = propertyValueIdsDict.Keys.ToList();
            var seckills = SeckillRepository.GetCurListBySkuValues(mid, propertyValueIdsList, secillIds);
            seckills = SeckillFilter(seckills);
            if (seckills.Count == 0)
            {
                return result;
            }
            //获取秒杀库存 
            IEnumerable<PutInProduct> putinproduct;
            using (var work = new UnitOfWork())
            {
                var seckillIds = seckills.Select(o => o.ID + "").Distinct().ToList();
                putinproduct = work.putInProductRep.GetList(o => seckillIds.Contains(o.ThirdID) && o.PutType == PutTypeEnum.Seckill && o.Status == Mc.Mall.Enum.Status.Normal);

                var seckillSkusWithPrices = seckills.SelectMany(t => t.Items.Select(s => new SeckillPricesSModel
                {
                    SeckillID = t.ID,
                    SeckillBeginTime = t.BeginTime,
                    SeckillEndTime = t.EndTime,
                    ProductID = s.ProductID,
                    PropertyValueIds = s.PropertyValueIds,
                    SeckillPrice = s.SeckillPrice,
                    SKPoints = s.Points,
                    SKPrice = s.Price
                }));

                foreach (var propertyValueIds in propertyValueIdsDict.Keys)
                {
                    var seckillID = propertyValueIdsDict[propertyValueIds];
                    var seckillSku = seckillSkusWithPrices.FirstOrDefault(t => t.SeckillID == seckillID && t.PropertyValueIds == propertyValueIds);

                    if (seckillSku != null)
                    {
                        result.Add(seckillSku);
                    }

                    #region 修改库存为秒杀库存
                    var specInfo = productSpecs.FirstOrDefault(o => o.PropertyValueIds == propertyValueIds);
                    var seckillinfo = seckills.FirstOrDefault(o => o.ID == propertyValueIdsDict[propertyValueIds])?.Items?.FirstOrDefault(o => o.ProductID == specInfo.ProductID && o.PropertyValueIds == specInfo.PropertyValueIds);

                    var info = putinproduct.FirstOrDefault(o => o.ThirdID == propertyValueIdsDict[propertyValueIds] + "" && o.ProductID == specInfo.ProductID && o.SkuID == specInfo.ID && o.ChildItemId == seckillinfo.Id + "");
                    specInfo.StoreCount = info?.StoreOverCount ?? 0;
                    specInfo.IsAct = true;
                    specInfo.ActId = propertyValueIdsDict[propertyValueIds];
                    specInfo.ActItemId = seckillinfo.Id;
                    specInfo.ActType = PutTypeEnum.Seckill;
                    #endregion

                }

                return result;
            }
        }
        #endregion

        #region 获取秒杀sku(含秒杀价、销售价、规格等信息)

        // 获取sku指定秒杀
        public SeckillItemSModel GetSeckillSku(long mid, long seckillID, string propertyValueIds)
        {
            var seckill = SeckillRepository.Get(mid, seckillID);
            var seckillItem = seckill?.Items?.FirstOrDefault(t => t.PropertyValueIds == propertyValueIds);
            return GetSeckillSku(mid, seckill, seckillItem);
        }

        // 获取sku当前秒杀
        public SeckillItemSModel GetCurrentSeckillSku(long mid, string propertyValueIds, long? seckillID = null)
        {
            var seckill = SeckillRepository.GetCurBySkuValue(mid, propertyValueIds, seckillID);
            var seckillItem = seckill?.Items?.OrderByDescending(o => o.Rank)?.FirstOrDefault(t => t.PropertyValueIds == propertyValueIds);

            return GetSeckillSku(mid, seckill, seckillItem);
        }

        // 获取sku秒杀预告
        public SeckillItemSModel GetFutureSeckillSku(long mid, string propertyValueIds, long? seckillID = null)
        {
            var seckill = SeckillRepository.GetFutureBySkuValue(mid, propertyValueIds, seckillID);
            var seckillItem = seckill?.Items?.OrderByDescending(o => o.Rank)?.FirstOrDefault(t => t.PropertyValueIds == propertyValueIds);
            return GetSeckillSku(mid, seckill, seckillItem);
        }

        private SeckillItemSModel GetSeckillSku(long mallID, Seckill seckill, SeckillProductSpec seckillItem)
        {
            if (seckillItem == null)
            {
                return null;
            }

            var seckillSku = new SeckillItemSModel
            {
                SeckillID = seckill.ID,
                SpecID = seckillItem.SpecID,
                PropertyValueIds = seckillItem.PropertyValueIds,
                PropertyValueNames = seckillItem.PropertyValueNames,
                SeckillPrice = seckillItem.SeckillPrice,
                Rank = seckillItem.Rank,
                SeckillBeginTime = seckill.BeginTime,
                SeckillEndTime = seckill.EndTime,
                SeckillItemId = seckillItem.Id,
                PutInId = seckillItem.PutInId
            };

            var seckillSkus = GetSeckillSkus(mallID, new List<SeckillItemSModel> { seckillSku });
            return seckillSkus.FirstOrDefault();
        }

        /// <summary>
        /// 根据秒杀sku集合组装商品规格、价格等信息（由于商品下架、sku不销售、价格变化、商户禁用等因素，因此返回条目可能少于输入条目）
        /// </summary>
        private List<SeckillItemSModel> GetSeckillSkus(long mallID, IEnumerable<SeckillItemSModel> seckillSkus)
        {
            var result = new List<SeckillItemSModel>();

            // 获取规格信息
            var specIDs = seckillSkus.Select(t => t.SpecID).ToList();
            var skuBModels = ProductBusiness.GetInstance.GetSeckillSkuList(mallID, specIDs);

            // 获取商品图片
            var productIDs = skuBModels.Select(t => t.ProductID);
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDs, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);

            var putInIds = seckillSkus.Where(o => o.PutInId != 0).Select(o => o.PutInId).ToList();
            var putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mallID, putInIds, PutTypeEnum.Seckill);
            // 组装最终model
            foreach (var item in seckillSkus)
            {
                var bModel = skuBModels.FirstOrDefault(t => t.SpecID == item.SpecID);
                if (bModel == null)
                {
                    continue;
                }
                // 秒杀价必须小于销售价
                if (!(item.SeckillPrice < bModel.MarketPrice))
                {
                    continue;
                }
                var putInProduct = putInProducts.FirstOrDefault(o => o.ThirdID == item.SeckillID + "" && o.ID == item.PutInId);

                var productID = item.ProductID;
                // 设置规格信息、价格
                var model = new SeckillItemSModel()
                {
                    SeckillBeginTime = item.SeckillBeginTime,
                    SeckillEndTime = item.SeckillEndTime,
                    SeckillID = item.SeckillID,
                    SeckillPrice = item.SeckillPrice,
                    DiscountPrice = bModel.MarketPrice - item.SeckillPrice,
                    Rank = item.Rank,
                    ARank = item.ARank,
                    ProductID = bModel.ProductID,
                    ProductName = bModel.ProductName,
                    SpecID = bModel.SpecID,
                    PropertyIds = bModel.PropertyIds,
                    PropertyNames = bModel.PropertyNames,
                    PropertyValueIds = bModel.PropertyValueIds,
                    PropertyValueNames = bModel.PropertyValueNames,
                    MarketPrice = bModel.MarketPrice,
                    IsSaleOut = !(putInProduct?.StoreOverCount > 0),
                    SeckillItemId = item.SeckillItemId,
                    SKPrice = item.SKPrice,
                    SKPoints = item.SKPoints,
                    PutInId = item.PutInId
                };

                // 设置商品图片完整地址
                if (productPhotoDict.ContainsKey(model.ProductID))
                {
                    model.PhotoDefault = ImageUtility.GetPhotoUrl(productPhotoDict[model.ProductID].Url);
                }

                // 添加到结果集
                result.Add(model);
            }

            return result;
        }

        #endregion

        #region 筛选有秒杀的sku

        /// <summary>
        /// 筛选有秒杀的propertyValueIds
        /// </summary>
        public List<string> FiterSeckillSkuValues(long mid, List<Tuple<long, string>> propertyValueIdsPairs)
        {
            var resultSkuValues = new List<string>();

            var propertyValueIdsList = propertyValueIdsPairs.Select(t => t.Item2).ToList();
            var seckills = SeckillRepository.GetCurListBySkuValues(mid, propertyValueIdsList);

            foreach (var pair in propertyValueIdsPairs)
            {
                var seckillID = pair.Item1;
                var skuValue = pair.Item2;
                var seckill = seckills.FirstOrDefault(t => t.Items.Exists(s => s.PropertyValueIds == skuValue));
                if (seckill != null)
                {
                    var tuple = GetSeckillTime(seckill);
                    if (tuple.Item1 == SeckillTimeType.ToEnd)
                    {
                        resultSkuValues.Add(skuValue);
                    }
                }
            }

            return resultSkuValues.Distinct().ToList();
        }

        #endregion

        #region 标记当前秒杀
        /// <summary>
        /// 标记当前秒杀
        /// </summary>
        /// <param name="curSeckill"></param>
        /// <param name="seckillSkus"></param>
        public void SetCurSeckillInfo(ICurSeckill curSeckill, SeckillItemBModel seckillSkus)
        {
            curSeckill.IsInSeckill = true;
            curSeckill.SeckillID = seckillSkus.SeckillID;
            curSeckill.SeckillBeginTime = seckillSkus.SeckillBeginTime;
            curSeckill.SeckillEndTime = seckillSkus.SeckillEndTime;
        }
        public void SetCurSeckillInfo(ICurSeckill curSeckill, SeckillPricesSModel seckillSkus)
        {
            curSeckill.IsInSeckill = true;
            curSeckill.SeckillID = seckillSkus.SeckillID;
            curSeckill.SeckillBeginTime = seckillSkus.SeckillBeginTime;
            curSeckill.SeckillEndTime = seckillSkus.SeckillEndTime;
        }

        /// <summary>
        /// 标记当前秒杀
        /// </summary>
        /// <param name="curSeckill"></param>
        /// <param name="seckill"></param>
        public void SetCurSeckillInfo(ICurSeckill curSeckill, Seckill seckill)
        {
            curSeckill.IsInSeckill = true;
            curSeckill.SeckillID = seckill.ID;
            curSeckill.SeckillBeginTime = seckill.BeginTime;
            curSeckill.SeckillEndTime = seckill.EndTime;
        }
        #endregion

        #region 获取秒杀活动

        /// <summary>
        /// 获取秒杀活动
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="propertyValueIdsList"></param>
        /// <returns></returns>
        public List<SeckillItemBModel> GetSeckillByMallId(long mid, List<string> propertyValueIdsList)
        {
            var SeckillItemSModel = new List<SeckillItemBModel>();
            var seckills = SeckillRepository.GetSeckillByMallId(mid, propertyValueIdsList);
            if (seckills.Count == 0) {
                return SeckillItemSModel;
            }
            // 获取规格信息
            var seckilItems = seckills.SelectMany(o => o.Items).Where(o => propertyValueIdsList.Contains(o.PropertyValueIds));
            var specIDs = seckilItems.Select(t => t.SpecID).ToList();
            var skuBModels = ProductBusiness.GetInstance.GetSeckillSkuList(mid, specIDs);
            foreach (var seckill in seckills)
            {
                if (seckill.Items == null) continue;

                foreach (var seckillItem in seckill.Items)
                {
                    var item = GetSeckillProduct(seckill, seckillItem, skuBModels);
                    if (item != null)
                    {
                        SeckillItemBModel model = ModelConverter.ConvertObject<SeckillItemSModel, SeckillItemBModel>(item);
                        model.Seckill = seckill;
                        SeckillItemSModel.Add(model);
                    }
                }
            }


            return SeckillItemSModel;
        }

        private SeckillItemSModel GetSeckillProduct(Seckill seckill, SeckillProductSpec seckillItem, List<SeckillSkuBModel> skuBModels)
        {
            if (seckillItem == null)
            {
                return null;
            }

            var seckillSku = new SeckillItemSModel
            {
                SeckillID = seckill.ID,
                SpecID = seckillItem.SpecID,
                PropertyValueIds = seckillItem.PropertyValueIds,
                PropertyValueNames = seckillItem.PropertyValueNames,
                SeckillPrice = seckillItem.SeckillPrice,
                SKPoints = seckillItem.Points,
                SKPrice = seckillItem.Price,
                Rank = seckillItem.Rank,
                SeckillBeginTime = seckill.BeginTime,
                SeckillEndTime = seckill.EndTime,
                SeckillItemId = seckillItem.Id,
                PutInId = seckillItem.PutInId,
            };

            var seckillSkus = GetSeckillSpec(new List<SeckillItemSModel> { seckillSku }, skuBModels);
            return seckillSkus.FirstOrDefault();
        }

        /// <summary>
        /// 根据秒杀sku集合组装商品规格、价格等信息（由于商品下架、sku不销售、价格变化等因素，因此返回条目可能少于输入条目）
        /// </summary>
        private List<SeckillItemSModel> GetSeckillSpec(IEnumerable<SeckillItemSModel> seckillSkus, List<SeckillSkuBModel> skuBModels)
        {
            var result = new List<SeckillItemSModel>();
            // 获取商品图片
            var productIDs = skuBModels.Select(t => t.ProductID);
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDs, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);

            // 组装最终model
            foreach (var item in seckillSkus)
            {
                var bModel = skuBModels.FirstOrDefault(t => t.SpecID == item.SpecID);
                if (bModel == null)
                {
                    continue;
                }
                // 秒杀价必须小于销售价
                if (!(item.SeckillPrice < bModel.MarketPrice))
                {
                    continue;
                }

                var productID = item.ProductID;
                // 设置规格信息、价格
                var model = new SeckillItemSModel()
                {
                    SeckillBeginTime = item.SeckillBeginTime,
                    SeckillEndTime = item.SeckillEndTime,
                    SeckillID = item.SeckillID,
                    SeckillPrice = item.SeckillPrice,
                    DiscountPrice = bModel.MarketPrice - item.SKPrice,
                    Rank = item.Rank,
                    SKPrice = item.SKPrice,
                    SKPoints = item.SKPoints,
                    ProductID = bModel.ProductID,
                    ProductName = bModel.ProductName,
                    SpecID = bModel.SpecID,
                    PropertyIds = bModel.PropertyIds,
                    PropertyNames = bModel.PropertyNames,
                    PropertyValueIds = bModel.PropertyValueIds,
                    PropertyValueNames = bModel.PropertyValueNames,
                    MarketPrice = bModel.MarketPrice,
                    IsSaleOut = (bModel.StoreCount <= 0),
                    PutInId = item.PutInId,
                    SeckillItemId = item.SeckillItemId
                };

                // 设置商品图片完整地址
                if (productPhotoDict.ContainsKey(model.ProductID))
                {
                    model.PhotoDefault = ImageUtility.GetPhotoUrl(productPhotoDict[model.ProductID].Url);
                }

                // 添加到结果集
                result.Add(model);
            }

            return result;
        }


        /// <summary>
        /// 获取指定数量得秒杀商品（sku合并） 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <param name="skuCount"></param>
        /// <param name="period"></param>
        /// <returns></returns>
        private List<SeckillItemSModel> GetSeckillItemSModel(long mid, DateTime beginDate, DateTime endDate, int skuCount, SeckillPeriod? period = null)
        {

            var resultList = new List<SeckillItemSModel>();
            // 获取秒杀列表 
            GetSeckillItemList(resultList, mid, beginDate, endDate, skuCount, period);

            return resultList;
        }

        /// <summary>
        /// 分页获取活动商品数据
        /// </summary>
        /// <param name="resultList"></param>
        /// <param name="mid"></param>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <param name="skuCount"></param>
        /// <param name="period"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private void GetSeckillItemList(List<SeckillItemSModel> resultList, long mid, DateTime beginDate, DateTime endDate, int skuCount, SeckillPeriod? period = null, int pageIndex = 1)
        {

            // 预留以便出现商品下架等情况
            int moreSkuCount = skuCount * 3;
            int pageSize = moreSkuCount;
            var list = SeckillRepository.GetList(mid, beginDate, endDate, period, pageIndex, pageSize);
            // 根据秒杀sku集合组装商品图片、规格、价格等信息
            var seckillSkus = list.SelectMany(t => t.Items.Select(s => new SeckillItemSModel
            {
                SeckillID = t.ID,
                SpecID = s.SpecID,
                PropertyValueIds = s.PropertyValueIds,
                PropertyValueNames = s.PropertyValueNames,
                SeckillPrice = s.SeckillPrice,
                SKPrice = s.Price,
                SKPoints = s.Points,
                Rank = s.Rank,
                ARank = t.Rank,
                PutInId = s.PutInId
            })).OrderByDescending(x => x.ARank).ThenByDescending(t => t.Rank).ToList();
            //获取商品得规格属性
            var skuModels = GetSeckillSkus(mid, seckillSkus);
            //获取活动商品 分页
            GetSeckillProductList(resultList, skuModels, skuCount, pageIndex, moreSkuCount);
            //没有获取到足够得数据，并且还有活动数据
            if (resultList.Count < skuCount && list.Count() == pageSize)
            {
                GetSeckillItemList(resultList, mid, beginDate, endDate, skuCount, period, pageIndex + 1);
            }
        }
        /// <summary>
        /// SeckillItem 分页活动商品数据
        /// </summary>
        /// <param name="resultList"></param>
        /// <param name="sourceList"></param>
        /// <param name="mid"></param>
        /// <param name="skuCount"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        private void GetSeckillProductList(List<SeckillItemSModel> resultList, IEnumerable<SeckillItemSModel> sourceList, int skuCount, int pageIndex = 1, int pageSize = 10)
        {
            var skuModels = sourceList.OrderByDescending(z => z.ARank).ThenBy(x => x.Rank).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            resultList.AddRange(skuModels);
            //合并规格
            var mergeSkuModels = MergeSeckillItem(resultList, skuCount);
            resultList.Clear();
            resultList.AddRange(mergeSkuModels);
            if (resultList.Count < skuCount && skuModels.Count == pageSize)
            {
                GetSeckillProductList(resultList, sourceList, skuCount, pageIndex + 1, pageSize);
            }
        }

        /// <summary>
        /// 活动商品规格合并
        /// </summary>
        /// <param name="resultList"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private List<SeckillItemSModel> MergeSeckillItem(List<SeckillItemSModel> resultList, int count)
        {
            var mergeSkuModels = (from a in resultList
                                  group a by a.ProductID into gp
                                  select new SeckillItemSModel
                                  {
                                      ProductID = gp.Key,
                                      DiscountPrice = gp.Select(x => x.DiscountPrice).FirstOrDefault(),
                                      IsSaleOut = gp.Select(x => x.IsSaleOut).FirstOrDefault(),
                                      MarketPrice = gp.Select(x => x.MarketPrice).FirstOrDefault(),
                                      PhotoDefault = gp.Select(x => x.PhotoDefault).FirstOrDefault(),
                                      ProductName = gp.Select(x => x.ProductName).FirstOrDefault(),
                                      PropertyIds = gp.Select(x => x.PropertyIds).FirstOrDefault(),
                                      PropertyNames = gp.Select(x => x.PropertyNames).FirstOrDefault(),
                                      PropertyValueIds = gp.Select(x => x.PropertyValueIds).FirstOrDefault(),
                                      PropertyValueNames = gp.Select(x => x.PropertyValueNames).FirstOrDefault(),
                                      PutInId = gp.Select(x => x.PutInId).FirstOrDefault(),
                                      Rank = gp.OrderByDescending(x => x.Rank).Select(x => x.Rank).FirstOrDefault(),
                                      SeckillBeginTime = gp.Select(x => x.SeckillBeginTime).FirstOrDefault(),
                                      SeckillEndTime = gp.Select(x => x.SeckillEndTime).FirstOrDefault(),
                                      SeckillID = gp.Select(x => x.SeckillID).FirstOrDefault(),
                                      SeckillItemId = gp.Select(x => x.SeckillItemId).FirstOrDefault(),
                                      SeckillPrice = gp.Select(x => x.SeckillPrice).FirstOrDefault(),
                                      SpecID = gp.Select(x => x.SpecID).FirstOrDefault(),
                                      ARank = gp.Select(x => x.ARank).FirstOrDefault(),
                                      SKPoints = gp.Select(x => x.SKPoints).FirstOrDefault(),
                                      SKPrice = gp.Select(x => x.SKPrice).FirstOrDefault(),
                                      SaleOutRank = gp.Select(x => x.IsSaleOut ? 0 : 1).FirstOrDefault()
                                  }).ToList();
            var query = (from a in mergeSkuModels
                         orderby a.ARank descending, a.Rank descending, a.SaleOutRank descending
                         select a)
                         .Take(count).ToList();
            return query;
        }


        #endregion

        #region 秒杀二期
        //过滤无效的秒杀活动
        public List<Seckill> SeckillFilter(List<Seckill> seckills)
        {
            var seckillList = new List<Seckill>();
            if (seckills == null || seckills.Count == 0)
            {
                return seckillList;
            }
            foreach (var item in seckills)
            {
                if (item.ActivityType == SeckillType.TimePeriod)
                {
                    seckillList.Add(item);
                }
                else if (item.ActivityType == SeckillType.ValidityPeriod)
                {
                    if (item.PartTimeList.Count > 0)
                    {
                        var nowDate = DateTime.Now;
                        int week = (int)nowDate.DayOfWeek;
                        week = (week == 0 ? 7 : week);
                        TimeSpan now = new TimeSpan(nowDate.Hour, nowDate.Minute, nowDate.Minute);
                        if (item.DPTList == null || item.DPTList.Count == 0)
                        {
                            item.DPTList = new List<DailyPartTime>();
                            foreach (var w in item.PartTimeList)
                            {
                                item.DPTList.Add(new DailyPartTime
                                {
                                    Week = w,
                                    TimeBegin = new TimeSpan(0, 0, 0),
                                    TimeEnd = new TimeSpan(23, 59, 59)
                                });
                            }
                        }
                        if (item.DPTList.FirstOrDefault(x => x.Week == week && x.TimeBegin <= now && x.TimeEnd >= now) != null)
                        {
                            seckillList.Add(item);
                        }
                    }
                    else
                    {
                        seckillList.Add(item);
                    }
                }
            }

            return seckillList;
        }


        /// <summary>
        /// 长有效期类型获取活动列表  获取所有上线的并且时间有效的活动 按照活动权重排序 
        /// 默认获取前6个
        /// </summary>
        /// <param name="mallId"></param>
        public SKActivitiesBModel GetIndex(long mallId, int ps = 6)
        {
            var result = new SKActivitiesBModel();
            var seckillSetting = SeckillSettingRepository.Get(t => t.MallID == mallId);
            if (seckillSetting != null)
            {
                result.IsDisplayIndex = seckillSetting.IsDisplayIndex;
            }
            if (!result.IsDisplayIndex)
            {
                return result;
            }
            var list = SeckillRepository.GetActivities(mallId, ps: ps * 2);
            var specIDs = list.SelectMany(x => x.Items).Select(x => x.SpecID).Distinct().ToList();
            var skuList = ProductBusiness.GetInstance.GetSeckillSkuList(mallId, specIDs);
            foreach (var item in list)
            {
                if (result.Activities.Count == ps)
                {
                    break;
                }
                var _specIds = item.Items?.Select(x => x.SpecID).ToList() ?? new List<long>();
                if (!skuList.Exists(x => _specIds.Contains(x.SpecID))) { continue; }
                result.Activities.Add(new SKActivetyMv
                {
                    Id = item.ID,
                    Name = item.Name
                });
            }
            return result;
        }

        /// <summary>
        /// 获取单个活动的
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="seckillId"></param>
        /// <returns></returns>
        public SeckillBModel GetActiviy(long mallId, long seckillId, int pi = 1, int ps = 6)
        {
            var data = new SeckillBModel();
            var seckill = SeckillRepository.Get(mallId, seckillId);
            if (seckill == null)
            {
                return data;
            }
            // 获取秒杀明细总数
            var allProductIds = seckill.Items.Select(o => o.ProductID).Distinct().ToList();
            if (allProductIds.Count == 0)
            {
                return data;
            }
            data.Name = seckill.Name;
            data.ItemCount = allProductIds.Count;
            data.Id = seckill.ID;
            // 根据秒杀sku集合组装商品图片、规格、价格等信息
            var skuItems = seckill.Items.Select(s => new SeckillItemSModel
            {
                SeckillID = seckill.ID,
                SpecID = s.SpecID,
                PropertyValueIds = s.PropertyValueIds,
                PropertyValueNames = s.PropertyValueNames,
                SeckillPrice = s.SeckillPrice,
                Rank = s.Rank,
                PutInId = s.PutInId,
                ARank = seckill.Rank,
                SKPoints = s.Points,
                SKPrice = s.Price,
            }).OrderByDescending(t => t.ARank).ThenByDescending(o => o.Rank).ToList();
            var skuModels = GetSeckillSkus(mallId, skuItems);
            allProductIds = skuModels.Select(x => x.ProductID).Distinct().ToList();
            var productIds = allProductIds.Skip((pi - 1) * ps).Take(ps).ToList();
            var products = MergeSeckillItem(skuModels.Where(x => productIds.Contains(x.ProductID)).ToList(), ps);
            data.Products = ModelConverter.ConvertObject<List<SeckillItemSModel>, List<SeckillProductInfo>>(products);
            var tuple = GetSeckillTime(seckill);
            data.TimeType = tuple.Item1;
            data.ActivityTime = tuple.Item2;
            data.Products.ForEach(x =>
            {
                x.Classify = seckill.Classify;
            });
            //活动未开始 不做是否售完校验
            //if (data.TimeType == SeckillTimeType.ToBegin || data.TimeType == SeckillTimeType.NextBegin)
            //{
            //    data.Products.ForEach(x =>
            //    {
            //        x.IsSaleOut = false;
            //    });
            //}
            return data;
        }

        /// <summary>
        /// 活动列表页
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<SeckillBModel> GetActiviyList(long mallId, int pi = 1, int ps = 6)
        {
            var result = new List<SeckillBModel>();
            var seckills = SeckillRepository.GetActivities(mallId, pi, ps);
            // 根据秒杀sku集合组装商品图片、规格、价格等信息
            var seckillSkus = seckills.SelectMany(t => t.Items.Select(s => new SeckillItemSModel
            {
                SeckillID = t.ID,
                SpecID = s.SpecID,
                PropertyValueIds = s.PropertyValueIds,
                PropertyValueNames = s.PropertyValueNames,
                SeckillPrice = s.SeckillPrice,
                Rank = s.Rank,
                PutInId = s.PutInId,
                ARank = t.Rank,
                SKPrice = s.Price,
                SKPoints = s.Points
            }).OrderByDescending(x => x.ARank).ThenByDescending(o => o.Rank)).ToList();
            var skuModels = GetSeckillSkus(mallId, seckillSkus);
            foreach (var seckill in seckills)
            {
                var data = new SeckillBModel();
                // 获取秒杀活动model头
                var products = new List<SeckillItemSModel>();
                data.Name = seckill.Name;
                data.Id = seckill.ID;
                data.ItemCount = seckill.Items.Select(x => x.ProductID).Distinct().Count();
                GetSeckillProductList(products, skuModels.Where(t => t.SeckillID == seckill.ID).ToList(), 3, 1, 9);

                if (products.Count == 0)
                {
                    continue;
                }
                data.Products = ModelConverter.ConvertObject<List<SeckillItemSModel>, List<SeckillProductInfo>>(products);
                var tuple = GetSeckillTime(seckill);
                data.TimeType = tuple.Item1;
                data.ActivityTime = tuple.Item2;

                //活动未开始 不做是否售完校验
                //if (data.TimeType == SeckillTimeType.ToBegin || data.TimeType == SeckillTimeType.NextBegin)
                //{
                //    data.Products.ForEach(x =>
                //    {
                //        x.IsSaleOut = false;
                //    });
                //}
                result.Add(data);
            }

            return result;
        }

        /// <summary>
        /// 计算当前时间距活动开始或者结束时间类型
        /// item1 活动结束或开始时间类型
        /// item2 距离下次活动开始或结束时间
        /// </summary>
        /// <param name="seckill"></param>
        /// <returns></returns>
        public Tuple<SeckillTimeType, DateTime> GetSeckillTime(Seckill seckill)
        {
            var now = DateTime.Now;
            DateTime time = now;
            SeckillTimeType timeType = 0;
            //还没有到活动开始时间
            if (seckill.BeginTime > now)
            {
                time = seckill.BeginTime;
                timeType = SeckillTimeType.ToBegin;
                return new Tuple<SeckillTimeType, DateTime>(timeType, time);
            }

            //活动已结束 (冗余状态)
            if (seckill.EndTime <= now)
            {
                time = now;
                timeType = SeckillTimeType.End;
                return new Tuple<SeckillTimeType, DateTime>(timeType, time);
            }
            //如果没有设置时段 直接为活动结束时间
            if (seckill.PartTimeList != null && seckill.PartTimeList.Count == 0)
            {
                time = seckill.EndTime;
                timeType = SeckillTimeType.ToEnd;
                return new Tuple<SeckillTimeType, DateTime>(timeType, time);
            }

            var week = (int)now.DayOfWeek;
            week = (week == 0 ? 7 : week);
            var pdt = seckill.DPTList.OrderBy(x => x.Week).ThenBy(x => x.TimeBegin).ToList();

            if (pdt.Count == 0)
            {
                pdt = new List<DailyPartTime>();
                foreach (var w in seckill.PartTimeList)
                {
                    pdt.Add(new DailyPartTime
                    {
                        Week = w,
                        TimeBegin = new TimeSpan(0, 0, 0),
                        TimeEnd = new TimeSpan(23, 59, 59)
                    });
                }
            }
            return GetSeckillTimeSpan(pdt, now, seckill.BeginTime, seckill.EndTime);
        }

        /// <summary>
        /// 当有时段时
        /// 计算当前时间距活动开始或者结束时间类型
        /// item1 活动结束或开始时间类型
        /// item2 距离下次活动开始或结束时间
        /// </summary>
        /// <param name="dpts"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private Tuple<SeckillTimeType, DateTime> GetSeckillTimeSpan(List<DailyPartTime> dpts, DateTime now, DateTime activityBeginTime, DateTime activityEndTime)
        {

            if (dpts == null || dpts.Count == 0)
            {
                return new Tuple<SeckillTimeType, DateTime>(SeckillTimeType.End, DateTime.Now);
            }

            //是否已经开始
            dpts = dpts.OrderBy(x => x.Week).ThenBy(x => x.TimeBegin).ToList();
            //当前星期几
            var currentWeek = (int)now.DayOfWeek;
            currentWeek = (currentWeek == 0 ? 7 : currentWeek);

            var newDpts = new List<DailyPartTime>();

            //直接取两个星期的数据
            for (int i = 0; i < 2; i++)
            {
                foreach (var item in dpts)
                {
                    newDpts.Add(new DailyPartTime
                    {
                        TimeBegin = item.TimeBegin,
                        TimeEnd = item.TimeEnd,
                        Week = item.Week + i * 10
                    });
                }
            }
            var nowTimeSpan = new TimeSpan(now.Hour, now.Minute, now.Second);
            SeckillTimeType timeType = SeckillTimeType.End;
            DateTime time = DateTime.Now;
            for (int i = 0; i < newDpts.Count; i++)
            {
                var item = newDpts[i];
                if (item.Week < currentWeek) continue;

                else if (item.Week == currentWeek)
                {
                    if (nowTimeSpan < item.TimeBegin)
                    {
                        timeType = i == 0 ? SeckillTimeType.ToBegin : SeckillTimeType.NextBegin;
                        //未开始
                        time = Convert.ToDateTime(now.ToString("yyyy-MM-dd") + " " + item.TimeBegin.Hours + ":" + item.TimeBegin.Minutes + ":" + item.TimeBegin.Seconds);
                        break;
                    }
                    else if (nowTimeSpan < item.TimeEnd)
                    {
                        timeType = SeckillTimeType.ToEnd;
                        //已经开始
                        time = Convert.ToDateTime(now.ToString("yyyy-MM-dd") + " " + item.TimeEnd.Hours + ":" + item.TimeEnd.Minutes + ":" + item.TimeEnd.Seconds);
                        break;
                    }
                }
                else if (item.Week > currentWeek)
                {
                    timeType = i == 0 ? SeckillTimeType.ToBegin : SeckillTimeType.NextBegin;
                    time = Convert.ToDateTime(now.AddDays(7 * (item.Week > 10 ? 1 : 0) + ((item.Week > 10 ? item.Week - 10 : item.Week) - currentWeek)).ToString("yyyy-MM-dd") + " " + item.TimeBegin.Hours + ":" + item.TimeBegin.Minutes + ":" + item.TimeBegin.Seconds);
                    break;
                }
            }

            if (timeType == SeckillTimeType.ToBegin)
            {
                var item = dpts[dpts.Count - 1];
                var lastTime = Convert.ToDateTime(now.AddDays(-7).ToString("yyyy-MM-dd") + " " + item.TimeBegin.Hours + ":" + item.TimeBegin.Minutes + ":" + item.TimeBegin.Seconds);
                if (lastTime >= activityBeginTime)
                {
                    timeType = SeckillTimeType.NextBegin;
                }
            }

            if (time > activityEndTime)
            {
                timeType = SeckillTimeType.End;
                time = DateTime.Now;
            }

            return new Tuple<SeckillTimeType, DateTime>(timeType, time);
        }

        #endregion

        /// <summary>
        /// 获取含有库存的商品Id
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<Tuple<long, long, long>> GetStoreProductTup(UnitOfWork work, long mallId, List<long> productIds)
        {
            var nowTime = DateTime.Now;
            var filter = SeckillRepository.Filter.Where(x => x.MallID == mallId && x.IsOnline && x.Status == Mc.Mall.Enum.Status.Normal && x.BeginTime <= nowTime && x.EndTime > nowTime);
            filter = SeckillRepository.Filter.And(filter, SeckillRepository.Filter.ElemMatch(x => x.Items, t => productIds.Contains(t.ProductID)));
            var project = SeckillRepository.Projection.Include(x => x.Items).Include(x => x.ID);
            var list = SeckillRepository.GetList(filter: filter, projection: project);
            if (list.Count == 0) { return new List<Tuple<long, long, long>>(); }
            var actIds = list.Select(x => x.ID + "").ToList();
            //var ids = list.SelectMany(x => x.Items).Select(x => x.ProductID).ToList();
            var putInList = work.putInProductRep.GetList(x => productIds.Contains(x.ProductID) && x.PutType == PutTypeEnum.Seckill
            && actIds.Contains(x.ThirdID) && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                .Select(t => new { t.ProductID, t.StoreOverCount, t.SkuID }).ToList();
            return putInList.Select(x => new Tuple<long, long, long>(x.ProductID, x.StoreOverCount, x.SkuID)).ToList();
        }


        /// <summary>
        /// 查看商户是否参与秒杀活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<long> GetListByShopIds(long mallId, List<long> shopIds)
        {
            var list = SeckillRepository.GetList(mallId, 20);
            using (UnitOfWork work = new UnitOfWork())
            {
                var productIds = list.SelectMany(x => x.Items).Select(x => x.ProductID).Distinct().ToList();
                return work.ProductRep.GetList(x => shopIds.Contains(x.ShopID) && productIds.Contains(x.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).Select(x => x.ShopID).Distinct().ToList();
            }

        }

        #region 和悦定制

        /// <summary>
        /// 获取所有活动列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="classify"></param>
        /// <returns></returns>
        public List<SKActivetyMv> GetIndex(long mallId, long shopId, SeckillClassify classify)
        {
            var seckillList = SeckillRepository.GetActivities(mallId, shopId, classify);
            return (from a in seckillList
                    select new SKActivetyMv
                    {
                        Id = a.ID,
                        Name = a.Name
                    }).ToList();
        }

        /// <summary>
        /// 获取秒杀列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<SeckillProductInfo>> GetHYSeckillProduct(GetHYSeckillProductRequest request)
        {
            List<Seckill> seckills = SeckillRepository.GetActivityList(request.MallID, request.ShopID, request.Type);
            var list = new List<SeckillProductInfo>();
            if (seckills.Count == 0)
            {
                return ResponseModel<List<SeckillProductInfo>>.Success(list);
            }
            var seckillIds = seckills.Select(x => x.ID).ToList();
            var seckillSkus = seckills.SelectMany(x => x.Items).Where(o => o.PutInId != 0).ToList();
            var putInIds = seckillSkus.Select(o => o.PutInId).ToList();
            var putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(request.MallID, putInIds, PutTypeEnum.Seckill);

            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from a in work.SeckillProductRep.GetReadOnlyDbSet().AsNoTracking()
                            join sp in work.ProductSpecRep.GetReadOnlyDbSet().AsNoTracking()
                            on a.SkuID equals sp.PropertyValueIds
                            join exp in work.ProductSpecExpensesRep.GetReadOnlyDbSet().AsNoTracking()
                            on sp.ID equals exp.ProductSpecID
                            join p in work.ProductRep.GetReadOnlyDbSet().AsNoTracking()
                            on sp.ProductID equals p.ID
                            where sp.ProductID == exp.ProductID && exp.MallID == request.MallID
                            && sp.Status == Status.Normal && sp.IsSale && exp.Status == Status.Normal
                            && p.Status == Status.Normal && p.OnSaleStatus == OnSaleStatus.OnSale
                            && seckillIds.Contains(a.SeckillID)
                            select new SeckillItemSModel
                            {
                                ProductID = sp.ProductID,
                                ProductName = p.Name,
                                SpecID = sp.ID,
                                PropertyIds = sp.PropertyIds,
                                PropertyNames = sp.PropertyNames,
                                PropertyValueIds = sp.PropertyValueIds,
                                PropertyValueNames = sp.PropertyValueNames,
                                MarketPrice = exp.MarketPrice <= exp.SumPrice ? exp.SumPrice : exp.MarketPrice,
                                Rank = p.RankByMall
                            };

                var _list = query.OrderByDescending(x => x.Rank).OrderByDescending(x => x.ProductID).Skip((request.Page - 1) * request.Size).Take(request.Size).ToList();//todo排序
                list = ModelConverter.ConvertObject<List<SeckillItemSModel>, List<SeckillProductInfo>>(_list);
            }
            var productIDs = list.Select(x => x.ProductID).ToList();
            var productPhotoDict = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDs, ShoppingMall.Enum.PhotoType.ProductPhoto).ToDictionary(t => t.RID);
            foreach (var item in list)
            {
                var seckill = seckills.FirstOrDefault(x => x.Items.Exists(t => t.PropertyValueIds == item.PropertyValueIds));
                var seckillSku = seckillSkus.FirstOrDefault(x => x.SpecID == item.SpecID);
                var putInProduct = putInProducts.FirstOrDefault(o => o.ThirdID == item.SeckillID + "" && o.ID == seckillSku.PutInId);
                var productID = item.ProductID;
                item.SeckillID = seckill.ID;
                item.Classify = seckill.Classify;
                item.SKPrice = seckillSku.Price;
                item.SKPoints = seckillSku.Points;
                item.IsSaleOut = !(putInProduct?.StoreOverCount > 0);
                item.DiscountPrice = item.MarketPrice - seckillSku.SeckillPrice;

                // 设置商品图片完整地址
                if (productPhotoDict.ContainsKey(item.ProductID))
                {
                    item.PhotoDefault = ImageUtility.GetPhotoUrl(productPhotoDict[item.ProductID].Url);
                }
            }
            return ResponseModel<List<SeckillProductInfo>>.Success(list);
        }

        #endregion
    }
}
