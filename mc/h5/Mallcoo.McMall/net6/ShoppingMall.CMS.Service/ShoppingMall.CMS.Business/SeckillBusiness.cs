using ICSharpCode.SharpZipLib.Zip;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.Repository;
using Newtonsoft.Json;
using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using RabbitMQ.Client.Framing.Impl;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.Seckill;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 秒杀
    /// </summary>
    public class SeckillBusiness
    {
        #region GetInstance

        private static Lazy<SeckillBusiness> _instance = new Lazy<SeckillBusiness>(() => new SeckillBusiness());
        public static SeckillBusiness GetInstance => _instance.Value;
        private SeckillBusiness()
        { }
        #endregion

        #region repo

        SeckillRepository SeckillRepository => RepositoryContainer.Resolve<SeckillRepository>();
        SeckillSettingRepository SeckillSettingRepository => RepositoryContainer.Resolve<SeckillSettingRepository>();
        PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        /// <summary>
        /// 公共商品库同步配置
        /// </summary>
        ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository>();


        private static ShopSeckillMessageTaskRepository shopSeckillMessageTaskRep => RepositoryContainer.Resolve<ShopSeckillMessageTaskRepository>();

        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        #endregion


        #region api

        /// <summary>
        /// 获取列表
        /// </summary>
        public Result<List<SeckillModel>, long> GetList(SeckillsRequestModel request)
        {
            var result = new Result<List<SeckillModel>, long>();
            try
            {
                // 获取列表
                var list = SeckillRepository.GetList(request.MallID, request.ShopID, request.Classify, request.Name, request.ActivityDate, request.ActivityType, request.ActStatus, request.PageIndex, request.PageSize);
                result.Data = ModelConverter.ConvertObject<List<Seckill>, List<SeckillModel>>(list);

                // 获取订单实付秒杀金额、付款订单数统计
                var ids = list.Select(t => t.ID).ToList();
                var totalPriceDict = OrderBusiness.GetInstance.GetTotalSeckillPrices(request.MallID, ids);
                var totalCountDict = OrderBusiness.GetInstance.GetTotalSeckillOrderCount(request.MallID, ids);
                var shopIds = list.Where(x => x.ShopID > 0).Select(x => x.ShopID).Distinct().ToList();
                var shopList = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallID, shopIds);
                foreach (var item in result.Data)
                {
                    var shop = shopList.FirstOrDefault(x => x.ShopID == item.ShopID);
                    item.ShopName = shop?.ShopName ?? "";
                    if (totalPriceDict.ContainsKey(item.ID))
                    {
                        item.TotalSeckillPrice = totalPriceDict[item.ID].Item2;
                    }
                    if (totalCountDict.ContainsKey(item.ID))
                    {
                        item.PayedOrderCount = totalCountDict[item.ID].Item2;
                    }
                }

                // 获取总数
                result.Data2 = SeckillRepository.GetCount(request.MallID, request.ShopID, request.Classify, request.Name, request.ActivityDate, type: request.ActivityType, actStatus: request.ActStatus);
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
        /// 获取秒杀活动详情
        /// </summary>
        public Result<GetSeckillReponse> GetDetail(SeckillGetDetailRequest request)
        {
            var result = new Result<GetSeckillReponse>();
            result.Data = new GetSeckillReponse();
            result.Data.seckillItems = new List<SeckillItemModel>();
            try
            {
                var entity = SeckillRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);

                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }
                if (request.ShopID > 0 && request.ShopID != entity.ShopID)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }
                result.Data.seckill = Web.Util.ModelConverter.ConvertObject<Seckill, SeckillBModel>(entity);
                var productSpecList = ProductBusiness.GetInstance.GetProductAndSpecListByProductIds(request.MallID, entity.Items.Select(o => o.ProductID).ToList()).Data;
                var putInProducts = new Dictionary<string, PutInProduct>();
                //获取秒杀库存
                var putInIds = entity.Items.Select(o => o.PutInId).ToList();
                if (putInIds.Count != 0)
                {
                    var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                    {
                        MallId = entity.MallID,
                        PutType = (int)PutTypeEnum.Seckill,
                        PutInIds = entity.Items.Select(o => o.PutInId).ToList()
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

                var shopIds = productSpecList.ProductSpecs.Select(x => x.ShopID).Distinct().ToList();
                var bannedShopIds = ShopShowConfigBusiness.GetInstance.GetBannedShopIdsByMallId(entity.MallID, shopIds);
                entity.Items = entity.Items.OrderByDescending(x => x.Rank).ToList();
                foreach (var item in entity.Items)
                {
                    var product = productSpecList.Products.FirstOrDefault(t => t.ID == item.ProductID);
                    //可能删除
                    if (product == null) { continue; }
                    var spec = productSpecList.ProductSpecs.FirstOrDefault(t => t.ProductID == product.ID && t.PropertyValueIds == item.PropertyValueIds);
                    if (spec == null) { continue; }
                    var specExpense = productSpecList.ProductSpecExpenses.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == spec.ID);
                    if (specExpense == null) { continue; }
                    var photoFullUrl = "";
                    var photo = productSpecList.PhotoUrls.FirstOrDefault(t => t.RID == item.ProductID);
                    var photoUrl = photo?.Url;
                    if (photo != null)
                    {
                        photoFullUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                    }
                    result.Data.seckillItems.Add(new SeckillItemModel
                    {
                        ProductID = item.ProductID,
                        Id = item.Id,
                        PropertyValueIds = item.PropertyValueIds,
                        PropertyValueNames = item.PropertyValueNames,
                        Rank = item.Rank,
                        SeckillPrice = item.SeckillPrice,
                        SpecID = item.SpecID,
                        MarketPrice = specExpense.SumPrice,
                        PhotoUrl = photoUrl,
                        PhotoFullUrl = photoFullUrl,
                        ProductCode = product.Code,
                        ProductName = product.Name,
                        ShopName = productSpecList.Shops.FirstOrDefault(t => t.ShopID == product.ShopID)?.ShopName,
                        SeckillStock = putInProducts.ContainsKey(item.Id + "") ? putInProducts[item.Id + ""].StoreOverCount : 0,
                        StoreCount = spec.StoreCount,
                        ShopStatus = bannedShopIds.Contains(product.ShopID) ? Mc.Mall.Enum.Status.Deleted : Mc.Mall.Enum.Status.Normal,
                        Price = item.Price,
                        Points = item.Points

                    });
                }

                if (result.Data.seckill?.DPTList?.Count > 0)
                {
                    result.Data.seckill.DPTList = result.Data.seckill.DPTList.Distinct(x => new { x.TimeBegin, x.TimeEnd }).ToList();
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
        /// 保存
        /// </summary>
        public Result<Seckill> Save(SeckillSaveRequest request)
        {
            var result = new Result<Seckill>();
            try
            {
                var checkResult = CheckData(request);
                if (checkResult.Code != CodeEnum.Success)
                {
                    result.Code = checkResult.Code;
                    result.Message = checkResult.Message;
                    return result;
                }


                using (var work = new UnitOfWork())
                {
                    if (request.ID > 0)
                    {
                        UpdateSeckill(work, request);
                    }
                    else
                    {
                        InsertSeckill(work, request);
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
        /// 验证秒杀价是否小于销售价、商品已上架、sku可售、sku有库存
        /// </summary>
        /// <param name="entity"></param>
        private void ValidateLessThanSumprice(Seckill entity)
        {
            var productIds = entity.Items.Select(t => t.ProductID).ToList();
            var skuModelsResult = ProductBusiness.GetInstance.GetProductAndSpecList(entity.MallID, 0, productIds, "", pageSize: productIds.Count, includePcl: true, ignoreOnStatus: true, includeGroup: false);
            if (skuModelsResult.Code != CodeEnum.Success)
            {
                throw new Exception($"获取商品价格等信息异常：{skuModelsResult.Message}");
            }
            foreach (var item in entity.Items)
            {
                var skuMsg = $"{item.ProductName} {item.PropertyValueNames}";

                var spec = skuModelsResult.Data.ProductSpecs.FirstOrDefault(t => t.ID == item.SpecID);
                if (spec == null)
                {
                    throw new Exception($"找不到商品规格：{skuMsg}");
                }
                //if (spec.StoreCount <= 0)
                //{
                //    throw new Exception($"商品没有库存：{skuMsg}");
                //}

                var specExp = skuModelsResult.Data.ProductSpecExpenses.FirstOrDefault(t => t.ProductSpecID == item.SpecID);
                if (specExp == null)
                {
                    throw new Exception($"找不到商品规格价格信息：{skuMsg}");
                }
                // 秒杀价必须小于销售价
                if (!(item.SeckillPrice < specExp.SumPrice))
                {
                    throw new Exception($"秒杀价必须小于销售价：{skuMsg}");
                }

                if (item.Price > item.SeckillPrice)
                {
                    throw new Exception($"需支付价不能高于秒杀价：{skuMsg}");
                }

                if (item.Points == 0 && item.Price == 0)
                {
                    throw new Exception($"商品价格不能为0：{skuMsg}");
                }
            }
        }

        /// <summary>
        /// 是否已存在同时段sku（排除指定秒杀）
        /// </summary>
        /// <param name="ID">排除指定秒杀id</param>
        public Result<List<long>> ExistSamePeriod(ExistSamePeriodRequest request)
        {
            var result = new Result<List<long>>();
            try
            {
                DateTime beginTime = default(DateTime);
                DateTime endTime = default(DateTime);
                if (request.ActivityType == SeckillType.TimePeriod)
                {
                    beginTime = request.ActivityDate.AddHours((int)request.Period);
                    endTime = beginTime.AddHours(2);
                }
                else
                {
                    beginTime = request.BeginTime;
                    endTime = request.EndTime;
                }
                result.Data = SeckillRepository.GetDuplicateSpecIDsByPeriod(request.ID, request.MallID, beginTime, endTime, request.SpecIDs);
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 秒杀上线
        /// </summary>
        public Result Online(SeckillOnlineRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = SeckillRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);

                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }
                if (request.ShopID > 0 && entity.ShopID != request.ShopID)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }
                bool isOnline = true;
                AuditStatusEnum auditStatus = AuditStatusEnum.Pass;
                if (request.ShopID > 0)
                {
                    var setting = SeckillSettingRepository.Get(t => t.MallID == request.MallID) ?? new SeckillSetting();
                    if (!setting.OpenShopSetting)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "当前不支持商户秒杀";
                        return result;
                    }
                    if (!setting.OpenAudit)
                    {
                        isOnline = true;
                    }
                    else
                    {
                        auditStatus = AuditStatusEnum.UnAudit;
                        isOnline = false;
                    }
                }
                // 已上线直接返回
                if (entity.IsOnline)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                // 验证秒杀价是否小于销售价
                ValidateLessThanSumprice(entity);

                // 上线
                SeckillRepository.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnline == false,
                     u => u.Set(x => x.IsOnline, isOnline)
                    .Set(x => x.AuditStatus, auditStatus)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );
                if (isOnline)
                {
                    //添加上线消息通知任务
                    shopSeckillMessageTaskRep.Insert(new ShopSeckillMessageTask(entity.MallID, entity.ShopID, entity.ID, userID, userName));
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
        /// 秒杀下线
        /// </summary>
        public Result Offline(SeckillOfflineRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = SeckillRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }
                if (request.ShopID > 0 && entity.ShopID != request.ShopID)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }

                // 已下线直接返回
                if (!entity.IsOnline && entity.AuditStatus != AuditStatusEnum.UnAudit)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                // 下线
                SeckillRepository.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mc.Mall.Enum.Status.Normal && (x.IsOnline == true || x.AuditStatus == AuditStatusEnum.UnAudit),
                     u => u.Set(x => x.IsOnline, false)
                    .Set(x => x.AuditStatus, AuditStatusEnum.None)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID));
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
        public Result Delete(SeckillDeleteRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var model = SeckillRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);

                if (model == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                if (request.ShopID > 0 && model.ShopID != request.ShopID)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }

                if (model.IsOnline)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前活动处于上线状态，请先下线";
                }

                //活动活动删除 还库存
                model.UpdateTime = now;
                model.Updator = userName;
                model.UpdatorID = userID;
                ReturnSeckillStock(model);
                // 删除，注意只有已下线才能删除
                SeckillRepository.FindOneAndUpdate(x => x.ID == request.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnline == false,
                     u => u.Set(x => x.Status, Mc.Mall.Enum.Status.Deleted)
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
        /// 修改权重
        /// </summary>
        public Result ChangeRank(SeckillChangeRankRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                Expression<Func<Seckill, bool>> filterExp = (t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                var entity = SeckillRepository.Get(filterExp);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }

                if (request.ShopID > 0 && entity.ShopID != request.ShopID)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }

                if (request.Rank < 0 || request.Rank > 9999)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "权重必须大于等于0且小于等于9999";
                    return result;
                }

                // 保存权重
                SeckillRepository.FindOneAndUpdate(filterExp,
                     u => u.Set(x => x.Rank, request.Rank)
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

        #region setting

        /// <summary>
        /// 保存配置
        /// </summary>
        public Result<SeckillSetting> SaveSetting(SeckillSetting entity)
        {
            var result = new Result<SeckillSetting>();

            try
            {
                if (entity.ID > 0)
                {
                    if (!SeckillSettingRepository.Exists(t => t.MallID == entity.MallID && t.ID == entity.ID))
                    {
                        return Result<SeckillSetting>.Error(CodeEnum.ParamError, "找不到配置数据");
                    }

                    // 修改
                    SeckillSettingRepository.FindOneAndUpdate(x => x.ID == entity.ID,
                         u => u.Set(x => x.IsDisplayIndex, entity.IsDisplayIndex)
                        .Set(x => x.OpenShopSetting, entity.OpenShopSetting)
                        .Set(x => x.OpenAudit, entity.OpenAudit)
                        .Set(x => x.UpdateTime, entity.UpdateTime)
                        .Set(x => x.Updator, entity.Updator)
                        .Set(x => x.UpdatorID, entity.UpdatorID)
                   );
                }
                else
                {
                    // 新增
                    SeckillSettingRepository.InsertOne(entity);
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
        public Result<SeckillSetting> GetSetting(GetSettingRequest request)
        {
            var result = new Result<SeckillSetting>();
            try
            {
                var entity = SeckillSettingRepository.Get(t => t.MallID == request.MallID);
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
        /// 获取扣库存请求参数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        private Tuple<List<AddItem>, List<UpdateItem>, List<DeleteItem>> GetRequest(UnitOfWork work, SeckillSaveRequest request, Seckill entity = null)
        {
            var addItems = new List<AddItem>();
            var updItems = new List<UpdateItem>();
            var delItems = new List<DeleteItem>();
            var products = new Dictionary<long, Product>();
            var putInProducts = new Dictionary<string, PutInProduct>();

            var productIds = request.Items.Select(o => o.ProductID).ToList();
            products = work.ProductRep.GetList(o => productIds.Contains(o.ID)).ToDictionary(o => o.ID, t => t);
            if (entity != null)
            {
                var putInIds = entity.Items.Select(o => o.PutInId).ToList();
                if (putInIds.Count != 0)
                {
                    var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                    {
                        MallId = entity.MallID,
                        PutType = (int)PutTypeEnum.Seckill,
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
            }

            //没有ID的表示新增
            List<SeckillItem> addList = new List<SeckillItem>();
            //更新
            List<SeckillItem> upList = new List<SeckillItem>();
            if (putInProducts.Count == 0)
            {
                addList = request.Items;
            }
            else
            {
                foreach (var item in request.Items)
                {
                    if (!putInProducts.ContainsKey(item.Id + ""))
                    {
                        addList.Add(item);
                    }
                    else
                    {
                        upList.Add(item);
                    }
                }
            }

            var maxId = (entity == null || entity.Items == null || entity.Items.Count == 0) ? 0 : entity.Items.Select(o => o.Id).Max();
            foreach (var item in addList)
            {
                item.Id = ++maxId;
                addItems.Add(new AddItem
                {
                    ProductID = item.ProductID,
                    ShopID = products[item.ProductID].ShopID,
                    ProductSource = products[item.ProductID].ProductSource,
                    Stock = item.SeckillStock,
                    SkuID = item.SpecID,
                    ChildItemId = item.Id + ""
                });
            }
            if (entity != null)
            {
                foreach (var item in upList)
                {
                    if (!putInProducts.ContainsKey("" + item.Id))
                    {
                        throw new Exception("数据错误");
                    }
                    var info = putInProducts["" + item.Id];
                    updItems.Add(new UpdateItem
                    {
                        ProductID = item.ProductID,
                        ShopID = products[item.ProductID].ShopID,
                        Stock = item.SeckillStock - info.StoreOverCount,
                        SkuID = item.SpecID,
                        ChildItemId = item.Id + ""
                    });
                }
                //删除
                var childids = upList.Select(o => o.Id);
                var _childids = entity.Items.Where(o => o.Id != 0).Select(o => o.Id);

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

        /// <summary>
        /// 库存投放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 获取秒杀的库存
        /// </summary>
        public GetSeckillroductStockResponse GetSeckillStock(GetSeckillProductStockRequest request)
        {
            var result = new GetSeckillroductStockResponse();
            var res = Web.Util.ModelConverter.ConvertObject<GetSeckillProductStockRequest, GetPutInProductRequest>(request);
            var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(res);
            if (response.Code != 1)
            {
                throw new Exception(response.Message);
            }
            if (response.Data?.PutInProducts?.Count() > 0)
                result.list = Web.Util.ModelConverter.ConvertObject<List<PutInProductItem>, List<SeckillProductStock>>(response.Data.PutInProducts.ToList());

            return result;
        }

        /// <summary>
        /// 活动删除还库存
        /// </summary>
        /// <param name="seckill"></param>
        private void ReturnSeckillStock(Seckill seckill)
        {
            var items = seckill?.Items.Where(t => t.PutInId != 0).Select(o => o.PutInId).ToList();
            if (items.Count > 0)
            {
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                {
                    MallId = seckill.MallID,
                    PutType = (int)PutTypeEnum.Seckill,
                    PutInIds = items
                });
                if (response.Code != 1)
                {
                    throw new Exception(response.Message);
                }
                var delItems = new List<DeleteItem>();

                foreach (var item in response.Data.PutInProducts)
                {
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
                    MallID = seckill.MallID,
                    PutType = (int)PutTypeEnum.Seckill,
                    ThirdID = seckill.ID + "",
                    ThirdName = seckill.Name,
                    OperateTime = seckill.UpdateTime,
                    Operater = seckill.Updator,
                    OperaterID = seckill.CreatorID,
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

        #region 秒杀二期
        /// <summary>
        /// 秒杀保存 数据验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private Result CheckData(SeckillSaveRequest model)
        {
            Result result = new Result();
            if (model == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数有误";
                return result;
            }

            if (model.ShopID > 0)
            {
                var seckillSetting = SeckillSettingRepository.Get(x => x.MallID == model.MallID) ?? new SeckillSetting();
                if (!seckillSetting.OpenShopSetting)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "当前商场不支持配置商户秒杀，请联系商场工作人员";
                    return result;
                }
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请填写活动名称";
                return result;
            }
            if (model.Name.Length > 20)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "活动名称过长";
                return result;
            }

            if (model.Items == null || model.Items.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择商品";
                return result;
            }

            if (model.ActivityType == SeckillType.TimePeriod && (model.Period < Enum.SeckillPeriod.P0 || model.Period > Enum.SeckillPeriod.P22))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请填写活动时段";
                return result;
            }

            if (model.ActivityType == SeckillType.TimePeriod)
            {
                // 增加活动开始结束时间冗余字段，以便于查询
                model.BeginTime = model.ActivityDate.AddHours((double)model.Period);
                model.EndTime = model.BeginTime.AddHours(2);
            }

            if (model.ActivityType == SeckillType.TimePeriod && (model.ActivityDate < DateTime.Today || DateTime.Now >= model.EndTime))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "活动时间已过期";
                return result;
            }
            if (model.ActivityType == SeckillType.TimePeriod && model.Period < 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择活动时段";
                return result;
            }

            //if (model.ActivityType == SeckillType.ValidityPeriod && model.EndTime < DateTime.Today)
            //{
            //    result.Code = CodeEnum.ParamError;
            //    result.Message = "请选择有效活动日期";
            //    return result;
            //}

            foreach (var item in model.Items)
            {
                var skuMsg = $"{item.ProductName} {item.PropertyValueNames}";
                if (item.Rank < 0 || item.Rank > 9999)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = $"商品权重必须大于等于0且小于等于9999：{skuMsg}";
                    return result;
                }

                if (item.SeckillPrice <= 0 || item.SeckillPrice > 999999)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = $"秒杀价必须大于0且小于等于999999：{skuMsg}";
                    return result;
                }
                //限时秒杀暂不支持积分
                if (model.ActivityType == SeckillType.TimePeriod)
                {
                    item.Price = item.SeckillPrice;
                    item.Points = 0;
                }
            }
            // 检查是否存在重复sku
            var duplicateGroups = model.Items.GroupBy(t => t.SpecID).Where(t => t.Count() > 1);
            if (duplicateGroups.Count() > 0)
            {
                result.Code = CodeEnum.ParamError;
                var skuMsg = duplicateGroups.First().ElementAt(0).ProductName + " " + duplicateGroups.First().ElementAt(0).PropertyValueNames;
                result.Message = $"重复的商品规格：{skuMsg}";
                return result;
            }

            if (model.ID > 0)
            {
                var orgEntity = SeckillRepository.Get(t => t.ID == model.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (orgEntity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该秒杀不存在";
                    return result;
                }
                if (orgEntity.IsOnline)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该秒杀已上线，请下线后再进行编辑";
                    return result;
                }
            }


            // 验证秒杀价是否小于销售价
            var entity = Web.Util.ModelConverter.ConvertObject<SeckillSaveRequest, Seckill>(model);
            try
            {
                ValidateLessThanSumprice(entity);
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.ParamError;
                result.Message = e.Message;
            }


            // 验让sku同一时段是否已存在秒杀
            var specIDs = entity.Items.Select(t => t.SpecID).ToList();
            var dupSpecIDs = SeckillRepository.GetDuplicateSpecIDsByPeriod(entity.ID, entity.MallID, entity.BeginTime, entity.EndTime, specIDs);
            if (dupSpecIDs.Count > 0)
            {
                var existItems = entity.Items.Where(t => dupSpecIDs.Contains(t.SpecID));
                var skuMessage = "";
                foreach (var item in existItems)
                {
                    var productResult = ProductBusiness.GetInstance.GetInfoByID(item.ProductID, entity.MallID);
                    if (productResult.Code == CodeEnum.Success)
                    {
                        skuMessage += $"{productResult.Data.Name} {item.PropertyValueNames},";
                    }
                }
                if (skuMessage.Length > 0)
                {
                    skuMessage.Remove(skuMessage.Length - 1, 1);
                }

                result.Code = CodeEnum.Error;
                result.Message = $"以下sku在同一时段已存在秒杀：{skuMessage}";
                return result;
            }

            if (model.ActivityType != SeckillType.ValidityPeriod)
            {
                return result;
            }

            if (model.BeginTime > model.EndTime)
            {
                result.Code = CodeEnum.Error;
                result.Message = $"活动结束时间必须大于开始时间";
                return result;
            }

            //开始时间集合
            List<TimeSpan> timeBeginDateList = new List<TimeSpan>();
            //结束时间集合
            List<TimeSpan> timeEndDateList = new List<TimeSpan>();
            model.DPTList = model.DPTList.OrderBy(x => x.TimeBegin).ToList();
            for (var i = 0; i < model.DPTList.Count; i++)
            {
                var timeBegin = model.DPTList[i].TimeBegin;
                var timeEnd = model.DPTList[i].TimeEnd;

                var indexDesc = "第" + (i + 1) + "行";

                if (timeBegin >= timeEnd)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"【每日可用时段（{indexDesc}）】输入错误，[起始时间]不能大于等于[结束时间]";
                    return result;
                }
                if ((timeEnd - timeBegin).TotalMilliseconds < 5 * 60 * 1000)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"【每日可用时段（{indexDesc}）】输入错误，开始和结束时间的间隔不能小于5分钟";
                    return result;
                }
                timeBeginDateList.Add(timeBegin);
                timeEndDateList.Add(timeEnd);
            }

            for (var i = 1; i < timeBeginDateList.Count; i++)
            {
                if (timeBeginDateList[i] <= timeEndDateList[i - 1])
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"【每日可用时段】输入错误，两个时段不能重叠";
                    return result;
                }
            }

            return result;
        }

        /// <summary>
        /// 秒杀活动新增
        /// </summary>
        /// <param name="work"></param>
        /// <param name="request"></param>
        private void InsertSeckill(UnitOfWork work, SeckillSaveRequest request)
        {
            Tuple<List<AddItem>, List<UpdateItem>, List<DeleteItem>> putInProductRequest;
            var model = Web.Util.ModelConverter.ConvertObject<SeckillSaveRequest, Seckill>(request);
            //数据重新组装
            SeckillConvert(model, request);
            SeckillRepository.InsertOne(model);
            request.ID = model.ID;
            putInProductRequest = GetRequest(work, request, null);
            var Items = Web.Util.ModelConverter.ConvertObject<List<SeckillItem>, List<SeckillProductSpec>>(request.Items);

            var res = PutInProducts(new PutInProductRequest
            {
                MallID = request.MallID,
                PutType = (int)PutTypeEnum.Seckill,
                ThirdID = request.ID + "",
                ThirdName = request.Name,
                OperateTime = request.UpdateTime,
                Operater = request.Creator,
                OperaterID = request.CreatorID,
                AddCollection = putInProductRequest.Item1,
                UpdCollection = putInProductRequest.Item2,
                DelCollection = putInProductRequest.Item3
            });
            // 库存投放失败
            if (res.Code != CodeEnum.Success)
            {
                PutInProductError(work, res.Data?.ErrorList);
            }
            else
            {
                foreach (var it in Items)
                {
                    var putinproduct = res.Data.putInItems.FirstOrDefault(o => o.ChildItemId == it.Id + "");
                    it.PutInId = putinproduct?.ID ?? 0;
                }
                //更新子集的id 与投放Id
                SeckillRepository.FindOneAndUpdate(x => x.ID == model.ID,
                     u => u.Set(x => x.Items, Items).Set(x => x.Status, Mc.Mall.Enum.Status.Normal));
            }

            SaveSeckillProduct(work, model);
        }

        /// <summary>
        /// 添加 关联表
        /// </summary>
        /// <param name="work"></param>
        /// <param name="model"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void SaveSeckillProduct(UnitOfWork work, Seckill model)
        {
            var seckillProducts = work.SeckillProductRep.GetList(x => x.SeckillID == model.ID).ToList();

            foreach (var item in model.Items)
            {
                var seckillProduct = seckillProducts.FirstOrDefault(x => x.ProductID == item.ProductID && x.SkuID == item.PropertyValueIds);
                if (seckillProduct != null)
                {
                    seckillProducts.Remove(seckillProduct);
                    continue;
                }
                var entity = new SeckillProduct();
                entity.CreateTime = DateTime.Now;
                entity.ProductID = item.ProductID;
                entity.SkuID = item.PropertyValueIds;
                entity.MallID = model.MallID;
                entity.SpecID = item.SpecID;
                entity.SeckillID = model.ID;
                work.SeckillProductRep.Insert(entity);
            }
            if (seckillProducts.Count > 0)
            {
                foreach (var item in seckillProducts)
                {
                    work.SeckillProductRep.Delete(item.ID);
                }
            }
            work.Save();
        }

        /// <summary>
        /// 实体转换
        /// </summary>
        /// <param name="seckill"></param>
        /// <param name="request"></param>
        private void SeckillConvert(Seckill seckill, SeckillSaveRequest request)
        {
            if (seckill.ActivityType == SeckillType.TimePeriod)
            {
                seckill.DPTList = new List<DailyPartTime>();
                seckill.PartTimeList = new List<int>();
                return;
            }

            seckill.Period = SeckillPeriod.PNone;
            seckill.ActivityDate = seckill.BeginTime;
            List<DailyPartTime> dptList = new List<DailyPartTime>();
            foreach (var item in request.DPTList)
            {
                foreach (var week in request.PartTimeList)
                {
                    dptList.Add(new DailyPartTime
                    {
                        Week = week,
                        TimeBegin = new TimeSpan(item.TimeBegin.Hours, item.TimeBegin.Minutes, 0),
                        TimeEnd = new TimeSpan(item.TimeEnd.Hours, item.TimeEnd.Minutes, 0)
                    });
                }
            }
            if (!request.openedDPT)
            {
                request.DPTList = new List<DailyPartTimeItem>();
                seckill.DPTList = new List<DailyPartTime>();
            }

            if (!request.OpenedPT)
            {
                request.PartTimeList = new List<int>();
                seckill.PartTimeList = new List<int>();
            }
            seckill.Classify = SeckillClassify.Mall;
            seckill.AuditStatus = AuditStatusEnum.None;
            if (seckill.ShopID > 0)
            {
                seckill.Classify = SeckillClassify.Shop;
            }

            seckill.DPTList = dptList;

        }

        /// <summary>
        /// 更新秒杀活动
        /// </summary>
        /// <param name="work"></param>
        /// <param name="request"></param>
        private void UpdateSeckill(UnitOfWork work, SeckillSaveRequest request)
        {
            var data = SeckillRepository.Get(o => o.ID == request.ID);
            Tuple<List<AddItem>, List<UpdateItem>, List<DeleteItem>> putInProductRequest = GetRequest(work, request, data);
            var res = PutInProducts(new PutInProductRequest
            {
                MallID = request.MallID,
                PutType = (int)PutTypeEnum.Seckill,
                ThirdID = request.ID + "",
                ThirdName = request.Name,
                OperateTime = request.UpdateTime,
                Operater = request.Creator,
                OperaterID = request.CreatorID,
                AddCollection = putInProductRequest.Item1,
                UpdCollection = putInProductRequest.Item2,
                DelCollection = putInProductRequest.Item3
            });
            if (res.Code != CodeEnum.Success)
            {
                PutInProductError(work, res.Data?.ErrorList);
            }

            var model = Web.Util.ModelConverter.ConvertObject<SeckillSaveRequest, Seckill>(request);
            var Items = Web.Util.ModelConverter.ConvertObject<List<SeckillItem>, List<SeckillProductSpec>>(request.Items);
            foreach (var it in Items)
            {
                var putinproduct = res.Data.putInItems.FirstOrDefault(o => o.ChildItemId == it.Id + "");
                it.PutInId = putinproduct?.ID ?? 0;
            }
            //数据重新组装
            SeckillConvert(model, request);
            // 修改
            SeckillRepository.FindOneAndUpdate(x => x.ID == model.ID,
                 u => u.Set(x => x.Name, model.Name)
                .Set(x => x.ActivityDate, model.ActivityDate)
                .Set(x => x.BeginTime, model.BeginTime)
                .Set(x => x.EndTime, model.EndTime)
                .Set(x => x.Period, model.Period)
                .Set(x => x.StockReleaseType, model.StockReleaseType)
                .Set(x => x.IsRelease, model.IsRelease)
                .Set(x => x.Rank, model.Rank)
                .Set(x => x.Items, Items)
                .Set(x => x.UpdateTime, model.UpdateTime)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.PartTimeList, model.PartTimeList)
                .Set(x => x.DPTList, model.DPTList)
                .Set(x => x.StockReleaseType, model.StockReleaseType)
           );
            SaveSeckillProduct(work, model);
        }


        /// <summary>
        /// 获取秒杀商品选择弹出层列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIDs"></param>
        /// <param name="keyword"></param>
        /// <param name="sTime"></param>
        /// <param name="eTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="isSupportCoupon"></param>
        /// <param name="IsFilterBannedShop"></param>
        /// <returns></returns>
        public Result<SelectProductModel> GetSeckillSelectProduct(long mallId, long shopID, List<long> productIDs, string keyword, DateTime sTime, DateTime eTime, int pageIndex = 1, int pageSize = 10, bool isSupportCoupon = true, bool IsFilterBannedShop = true, bool includeGroup = false)
        {
            var result = new Result<SelectProductModel>();
            result.Data = new SelectProductModel();
            try
            {
                //首先获取活动时间重叠的活动
                var joinSkuIds = SeckillRepository.GetJoinedProductIds(mallId, sTime, eTime);
                var data = GetSelectProductAndSpecList(mallId, shopID, productIDs, keyword, pageIndex, pageSize, isSupportCoupon, IsFilterBannedShop, joinSkuIds, includeGroup: false);
                result.Data = data;
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取商品弹出层列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productIDs"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="isSupportCoupon"></param>
        /// <param name="IsFilterBannedShop"></param>
        /// <param name="SkuIds"></param>
        /// <returns></returns>
        public SelectProductModel GetSelectProductAndSpecList(long mallID, long shopID, List<long> productIDs, string keyword, int pageIndex = 1, int pageSize = 10, bool isSupportCoupon = true, bool IsFilterBannedShop = true, List<string> SkuIds = null, bool includeGroup = false)
        {
            var result = new SelectProductModel();
            var products = new List<Product>();
            var productSpecs = new List<ProductSpec>();
            var productSpecExpenses = new List<ProductSpecExpenses>();
            var shops = new List<ShopInfoModel>();
            var photoUrls = new List<Photo>();
            var mallconfig = MallConfigBusiness.GetInstance.Get(mallID).Data ?? new MallConfig();
            bool isUsePcl = mallconfig.IsUsePCL;
            long groupId = mallconfig.GroupID;
            if (includeGroup)
            {
                includeGroup = mallconfig.IsUseGroup;
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                var tuple = GetProducts(work, mallID, shopID, productIDs, keyword, pageIndex, pageSize, isSupportCoupon, IsFilterBannedShop, isUsePcl, isUseGroup: includeGroup, groupId);
                products = tuple.Item2;
                result.Total = tuple.Item1;

                if (result.Total == 0)
                {
                    return result;
                }
                // 取出所有商品id
                var idlist = products.Select(o => o.ID).Distinct().ToList();
                // 商品规格
                productSpecs = work.ProductSpec.GetList(x => idlist.Contains(x.ProductID) && x.Status == Status.Normal && x.IsSale).ToList();

                var productSpecIDs = productSpecs.Select(x => x.ID).ToList();

                // 商品规格计费
                productSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == mallID && idlist.Contains(x.ProductID) && productSpecIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal).ToList();

                // 商户信息
                shops = MallShopBusiness.GetInstance.GetShopByMallID(mallID, products.Select(s => s.ShopID).Distinct().ToList());

                // 获取商品片
                photoUrls = photoRep.GetPhotoList(idlist, true, ShoppingMall.Enum.PhotoType.ProductPhoto);


            }

            result.Products = FilterProductForSelectProduct(products, productSpecs, productSpecExpenses, shops, photoUrls, SkuIds);
            return result;
        }

        /// <summary>
        /// 装载model
        /// </summary>
        /// <param name="products"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="shops"></param>
        /// <param name="photos"></param>
        /// <param name="SkuIds"></param>
        /// <returns></returns>
        private List<SelectProductItem> FilterProductForSelectProduct(List<Product> products, List<ProductSpec> productSpecs, List<ProductSpecExpenses> productSpecExpenses, List<ShopInfoModel> shops, List<Photo> photos, List<string> SkuIds)
        {
            var data = new List<SelectProductItem>();
            SkuIds = SkuIds ?? new List<string>();
            foreach (var item in productSpecs)
            {
                var product = products.FirstOrDefault(x => x.ID == item.ProductID);
                var pse = productSpecExpenses.FirstOrDefault(x => x.ProductSpecID == item.ID);
                var shop = shops.FirstOrDefault(x => x.ShopID == item.ShopID);
                var photo = photos.FirstOrDefault(x => x.RID == item.ProductID);
                var photoFullUrl = "";
                if (photo != null)
                {
                    photoFullUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                }
                data.Add(new SelectProductItem
                {
                    ProductID = item.ProductID,
                    ProductCode = product?.Code ?? "",
                    ProductName = product?.Name ?? "",
                    PropertyValueIds = item.PropertyValueIds,
                    PropertyValueNames = item.PropertyValueNames,
                    Rank = product?.Rank ?? 0,
                    ShopName = shop?.ShopName ?? "",
                    SpecID = item.ID,
                    SumPrice = pse?.SumPrice ?? 0,
                    StoreCount = item.StoreCount,
                    PhotoUrl = photo?.Url ?? "",
                    PhotoFullUrl = photoFullUrl,
                    IsJoin = SkuIds.Contains(item.PropertyValueIds)
                });
            }

            return data;
        }

        /// <summary>
        /// 获取商品总数量 以及分页数据
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallID"></param>
        /// <param name="productIDs"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="isSupportCoupon"></param>
        /// <param name="IsFilterBannedShop"></param>
        /// <returns></returns>
        public Tuple<int, List<Product>> GetProducts(UnitOfWork work, long mallID, long shopID, List<long> productIDs, string keyword, int pageIndex = 1, int pageSize = 10
            , bool isSupportCoupon = true, bool IsFilterBannedShop = true, bool isUsePcl = false, bool isUseGroup = false, long groupId = 0)
        {
            var predicate = PredicateBuilder.True<Product>();
            // 自建渠道 支持公共渠道
            List<ProductSource3TP> productSource3TPs = new List<ProductSource3TP>();
            if (isUsePcl)
            {
                productSource3TPs = productSyncConfigRep.Get3TPsByMallID(mallID);
            }
            List<long> channelIds = new List<long>();
            if (isUseGroup && groupId > 0)
            {
                channelIds = platformBrokerageConfigRep.GetListByMallID(groupId, mallID)?.Select(x => x.ProductChannelID).ToList() ?? new List<long>();
                predicate = predicate.And(r => r.MallID == mallID || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct && isUsePcl && productSource3TPs.Contains(r.ProductSource3TP)) || (r.GroupID == groupId && channelIds.Contains(r.ChannelID)));
            }
            else
            {
                predicate = predicate.And(r => r.MallID == mallID || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct && isUsePcl && productSource3TPs.Contains(r.ProductSource3TP)));
            }

            if (productIDs != null && productIDs.Count > 0)
            {
                predicate = predicate.And(r => productIDs.Contains(r.ID));
            }
            //if (!string.IsNullOrEmpty(keyword))
            //{
            //    predicate = predicate.And(r => r.Name.Contains(keyword) || r.Code.Contains(keyword));
            //}
            if (isSupportCoupon == false)
            {
                predicate = predicate.And(r => r.ProductPrepaidType != ProductPrepaidType.Coupon);
            }

            //获取商场下被禁用的商户Id,过滤被禁用商户的商品
            var bannedShopIds = ShopShowConfigBusiness.GetInstance.GetBannedShopIdsByMallId(mallID, null);
            //是否过滤禁用的商户商品
            if (IsFilterBannedShop)
            {
                if (bannedShopIds.Count > 0)
                {
                    predicate = predicate.And(r => !bannedShopIds.Contains(r.ShopID));
                }
            }
            if (shopID > 0)
            {

                predicate = predicate.And(t => t.ShopID == shopID);
            }
            predicate = predicate.And(r => r.Status == Mc.Mall.Enum.Status.Normal);
            predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.OnSale);

            // 获取商品列表
            IQueryable<Product> query = work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = from a in work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate)
                        join b in work.ProductSpec.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                         on a.ID equals b.ProductID
                        where a.Name.Contains(keyword) || a.Code == keyword || b.Code == keyword
                        select a;
            }
            var skip = (pageIndex - 1) * pageSize;
            var products = query.OrderByDescending(x => x.Rank).ThenByDescending(x => x.CreateTime).Skip(skip).Take(pageSize).ToList();


            return new Tuple<int, List<Product>>(query.Count(), products);
        }
        #endregion

        /// <summary>
        /// 秒杀列表导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> Export(SeckillsRequestModel request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.SeckillList;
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
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;
        }

        //导入excel
        private void ToExcel(List<SeckillModel> data, string path, string fileName)
        {
            List<SeckillExcelModel> table = new List<SeckillExcelModel>();
            foreach (var item in data)
            {
                SeckillExcelModel m = new SeckillExcelModel();
                string e = string.Empty;
                if (item.ActivityType == ShoppingMall.Enum.SeckillType.TimePeriod)
                {
                    e = item.ActivityDate.ToString("yyyy-MM-dd") + " " + item.Period.GetDescription();
                }
                else if (item.ActivityType == ShoppingMall.Enum.SeckillType.ValidityPeriod)
                {
                    e = item.BeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "至" + item.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                m.ActivityDate = e;
                m.Name = item.Name;
                m.Rank = item.Rank;
                m.TotalSeckillPrice = item.TotalSeckillPrice.ToString("N2");
                m.PayedOrderCount = item.PayedOrderCount;
                m.Status = item.IsOnline ? "已上线" : "已下线";
                table.Add(m);
            }
            new ExcelUtils<SeckillExcelModel>().SetHeader().SetRows(table).WriteToFile(path, fileName);

        }

        #region 商户普通秒杀

        /// <summary>
        /// 商户秒杀活动审批
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isPass"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SeckillAudit(SeckillAuditRequest request, bool isPass, CMSUserSModel user)
        {
            var seckill = SeckillRepository.Get(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.ID == request.SeckillID);
            if (seckill == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定秒杀活动");
            }
            if ((isPass && seckill.AuditStatus == AuditStatusEnum.Pass) || (!isPass && seckill.AuditStatus == AuditStatusEnum.Reject))
            {
                return Result.Success("状态已变更,请刷新页面");
            }
            if (!isPass && string.IsNullOrWhiteSpace(request.RejectReason))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请输入驳回理由");
            }
            SeckillRepository.UpdateAuditStatus(seckill.ID, isPass, request.RejectReason, user.ID, user.NickName);
            if (isPass)
            {
                //添加上线消息通知任务
                shopSeckillMessageTaskRep.Insert(new ShopSeckillMessageTask(seckill.MallID, seckill.ShopID, seckill.ID, user.ID, user.NickName));
            }
            return Result.Success("操作成功");
        }

        #endregion


        #region 秒杀支持商户层刷数据
        public void UpdateSeckill()
        {
            SeckillRepository.UpdateMany(x => x.MallID > 0, x => x.Set(t => t.Classify, SeckillClassify.Mall));
        }
        #endregion
    }
}

