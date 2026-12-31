using Mc.HF.ContractModels;
using Mc.HF.Staging.Client.Factories;
using Mc.HF.Staging;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.GeneralService;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.DouYin;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Service;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Org.BouncyCastle.Asn1.Ocsp;
using Amazon.Runtime.Internal.Transform;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Request;

namespace ShoppingMall.Task.OrderService.DouYin
{
    /// <summary>
    /// 抖音相关任务
    /// </summary>
    public class TTProductSyncService
    {
        #region GetInstance

        private static Lazy<TTProductSyncService> _instance = new Lazy<TTProductSyncService>(() => new TTProductSyncService());

        public static TTProductSyncService GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 商场抖音小程序配置
        /// </summary>
        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();

        /// <summary>
        /// 抖音商品同步任务
        /// </summary>
        private TTProductTaskRepository ttProductTaskRep => RepositoryContainer.Resolve<TTProductTaskRepository>();
        private ShopShowConfigRepository showConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        private SpecCouponRepository specCouponRep => RepositoryContainer.Resolve<SpecCouponRepository>();

        /// <summary>
        /// 商品拓展表
        /// </summary>
        private ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        #endregion


        /// <summary>
        /// 刷新抖音token
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> RefreshClientToken(int limit)
        {
            var tasks = TiktokAppletGeneralService.GetInstance.GetList(limit);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行数据");
            }
            var error = "";
            var nowTime = DateTime.Now;
            foreach (var task in tasks)
            {
                var res = await GetClientTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.TiktokApplet.Request.GetClientTokenRequest
                {
                    AppId = task.AppID,
                    Secret = task.AppSecret
                }, task.MallID, "", task.MallID.ToString());
                if (!res.Data.IsSuccess())
                {
                    error += $"商场{task.MallID}获取token失败：{res.Data.ErrorCode}-{res.Data.Description};";
                    continue;
                }
                //过期前5分钟刷新
                tiktokAppletConfigRep.UpdateClientToken(task.ID, res.Data.AccessToken, nowTime.AddSeconds(res.Data.ExpiresIn).AddMinutes(-5));
            }
            if (!string.IsNullOrWhiteSpace(error))
            {
                return JobResponse<string>.Bad("执行失败：" + error);
            }
            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 抖音商品同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> ProductSync(int limit)
        {
            var tasks = ttProductTaskRep.GetList(1, limit);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行数据");
            }
            var appID = WebConfig.TSPAppID;
            var traceId = Loger.GetInstance.GetTraceId();
            var taskIds = tasks.Select(x => x.ID).ToList();
            ttProductTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                    .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.Executing)
                    .Inc(t => t.ExecuteCount, 1)
                    .Set(t => t.ExecuteTime, DateTime.Now));
            try
            {
                var request = tasks.Select(x => new StagingRequestString
                {
                    AppID = appID,
                    MallID = x.MallID,
                    Data = x.ID,
                    RouteUrl = "/TiktokApplet/ProductSync/item",
                    Suffix = "TiktokApplet_ProductSync",
                    TraceID = traceId,
                }).ToList();
                var result = StagingServiceFactory.Instance.SendBatch(request);
                if (!result.IsSuccess)
                {
                    ttProductTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                        .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                        .Inc(t => t.ExecuteCount, -1)
                        .Set(t => t.ExecuteTime, DateTime.Now));
                    return JobResponse<string>.Bad($"执行错误");
                }

            }
            catch (Exception ex)
            {
                ttProductTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                       .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                       .Inc(t => t.ExecuteCount, -1)
                       .Set(t => t.ExecuteTime, DateTime.Now));
                return JobResponse<string>.Bad($"执行错误:{ex.Message}");
            }

            return JobResponse<string>.Ok("执行成功");
        }


        /// <summary>
        /// 单个商品同步任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> ProductSync(JobRequestString request)
        {
            var task = ttProductTaskRep.Get(x => x.ID == request.Data && x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing);
            if (task == null)
            {
                return JobResponse<string>.Bad("未查到可执行任务");
            }
            Product product;
            ProductDeliveryChannels productDeliveryChannel;
            List<ProductSpec> productSpecs;
            List<ProductSpecExpenses> productSpecExpenseLsit;

            using (UnitOfWork work = new UnitOfWork())
            {
                productDeliveryChannel = work.ProductDeliveryChannels.Get(x => x.ProductID == task.ProductID && x.ChannelType == Enum.DeliveryChannelType.TiktokApplet && x.Status == Status.Normal && !x.IsDeleted);
                product = work.ProductRep.Get(x => x.ID == task.ProductID);
                productSpecs = work.ProductSpec.GetList(x => x.ProductID == task.ProductID && x.Status == Status.Normal).ToList();
                productSpecExpenseLsit = work.ProductSpecExpenses.GetList(x => x.ProductID == task.ProductID && x.Status == Status.Normal).ToList();
            }

            var config = tiktokAppletConfigRep.Get(x => x.MallID == task.MallID && x.Status == Status.Normal);
            var photoList = photoRep.GetList(x => x.RID == task.ProductID && x.Type == Enum.PhotoType.ProductPhoto && x.Status == Status.Normal);
            Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsModel coupon = new Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsModel();
            var productExpand = productExpandRep.Get(x => x.ProductId == task.ProductID);
            List<string> thirdShopCodeList = new List<string>();
            //不是抖音码 走老逻辑
            if (product.ProductPlatform != ProductPlatformEnum.TiktokCode)
            {
                var specCouponList = specCouponRep.GetList(x => x.ProductID == task.ProductID && x.Status == Status.Normal);
                var couponRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleByPutIDs(new Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsParam
                {
                    MallID = task.MallID,
                    PICMIDList = specCouponList.Select(x => x.PutInID).ToList()
                });
                if (couponRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return JobResponse<string>.Bad("获取券数据失败：" + couponRes.Message);
                }
                coupon = couponRes.Data.FirstOrDefault();
            }
            if (config.OpenSubAccount)
            {
                var thirdRes = await GetThirdCodeByShopIDsService.GetInstance.Execute(new GetThirdCodeByShopIDsRequest(task.MallID, productExpand.TiktokShopIdList, "tiktokads", 2), task.MallID);
                if (thirdRes.Code != 1)
                {
                    return JobResponse<string>.Bad("获取抖音门店id失败：" + thirdRes.Message);
                }
                var thirdShopList = thirdRes.Data?.Where(x => productExpand.TiktokShopIdList.Contains(x.ShopID)).Select(x => x.ShopCode).ToList() ?? new List<string>();
                thirdShopCodeList.AddRange(thirdShopList);
                if (thirdShopList.Count < productExpand.TiktokShopIdList.Count)
                {
                    var allShopIds = thirdRes.Data?.Select(x => x.ShopID).ToList() ?? new List<long>();
                    var notExistShopIds = productExpand.TiktokShopIdList.Where(x => !allShopIds.Contains(x)).ToList();
                    string msg = string.Join(", ", notExistShopIds);
                    ProductReject(task, product, productDeliveryChannel, $"存在商户未配置抖音poiid：{msg}");
                    ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"存在商户未配置抖音poiid：{msg}", 1);
                    return JobResponse<string>.Bad($"{product.ID}存在商户未配置抖音poiid：{msg}");
                }
            }

            // 先注释等分店结束可以了后再考虑是否释放该能力
            //if (coupon.Verification != 0 && config.OpenSubAccount)
            //{
            //    var thirdRes = await GetThirdShopServicee.GetInstance.Execute(new ThirdParty.Service.Impl.McOpenService.Request.GetThirdShopRequest(task.MallID), task.MallID);
            //    if (thirdRes.Code != 1)
            //    {
            //        return JobResponse<string>.Bad("获取抖音门店id失败：" + thirdRes.Message);
            //    }
            //    if (coupon.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
            //    {
            //        var joinShopIdList = coupon.JoinShopList?.Select(x => x.ID).ToList() ?? new List<long>();
            //        var thirdShopList = thirdRes.Data?.Where(x => joinShopIdList.Contains(x.ShopID)).Select(x => x.ShopCode).ToList() ?? new List<string>();
            //        thirdShopCodeList.AddRange(thirdShopList);
            //    }
            //    else
            //    {
            //        var thirdShopList = thirdRes.Data?.Select(x => x.ShopCode).ToList() ?? new List<string>();
            //        thirdShopCodeList.AddRange(thirdShopList);
            //    }
            //}
            if (thirdShopCodeList.Count == 0)
            {
                thirdShopCodeList.Add(config.ThirdShopID);
            }


            var shopId = product.ShopID;
            var shopConfig = showConfigRep.GetShopConfigByShopID(task.MallID, product.ShopID);

            if (config == null)
            {
                ProductReject(task, product, productDeliveryChannel, "未配置抖音AppID");
                ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"商场未配置抖音AppID：{task.MallID};", 1);
                return JobResponse<string>.Bad($"商场未配置抖音AppID：{task.MallID};");
            }
            if (productDeliveryChannel == null)
            {
                ProductReject(task, product, null, "未获取到商品的相关数据错误");
                ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"未获取到商品的DeliveryChannel数据：{task.ProductID};", 1);
                return JobResponse<string>.Bad($"未获取到商品的DeliveryChannel数据：{task.ProductID};");
            }
            if (productDeliveryChannel.SaleStatus != Enum.ProductDelivery.DeliveryChannelStatus.Delivering)
            {
                ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"当前商品的状态不是待审核中：{task.ProductID}-{productDeliveryChannel.SaleStatus.ToString()};", 1);
                return JobResponse<string>.Bad($"当前商品的状态不是待审核中：{task.ProductID}-{productDeliveryChannel.SaleStatus.ToString()};");
            }
            //var thirdShopRes = await GetThirdCodeByShopIDService.GetInstance.Execute(new ThirdParty.Service.Impl.McOpenService.Request.GetThirdCodeByShopIDRequest(task.MallID, product.ShopID, "tiktokads", 2), task.MallID, product.ShopID.ToString());
            //if (thirdShopRes.Code != 1)
            //{
            //    ProductReject(work, task, product, productDeliveryChannel, $"获取门店ID失败：{thirdShopRes.Message};");
            //    ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"获取门店ID失败：{thirdShopRes.Message};", 1);
            //    return JobResponse<string>.Bad($"获取门店ID失败：{thirdShopRes.Message};");
            //}
            //string thirdShopCode = thirdShopRes.Data?.FirstOrDefault(x => x.ShopID == product.ShopID)?.ShopCode ?? "";
            //if (string.IsNullOrWhiteSpace(thirdShopCode))
            //{
            //    ProductReject(work, task, product, productDeliveryChannel, $"商户未绑定抖音门店;");
            //    ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"商户未绑定抖音门店;", 1);
            //    return JobResponse<string>.Bad($"商户未绑定抖音门店;");
            //}

            var productSpec = productSpecs.FirstOrDefault(x => x.ProductID == task.ProductID);
            var productSpecExpense = productSpecExpenseLsit.FirstOrDefault(x => x.ProductSpecID == productSpec.ID);

            TTProductSaveRequest req = GetRequest(product, productSpec, productSpecExpense, coupon, productExpand, shopConfig, photoList, config, task, thirdShopCodeList);
            req.AccountId = config.AccountID;
            var res = await TTProductSaveService.GetInstance.Execute(req, config.MallID, config.ClientToken, task.ProductID.ToString());
            if (res.Data == null)
            {
                ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(3), $"同步商品接口异常：{task.ProductID};", 0);
                return JobResponse<string>.Bad($"同步商品接口异常：{task.ProductID};");
            }
            if (!res.Data.IsSuccess())
            {
                ProductReject(task, product, productDeliveryChannel, res.Data.Description);
                ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"同步商品失败：{task.ProductID}-{res.Data.Description};", 0);
                return JobResponse<string>.Ok($"同步商品失败：{task.ProductID}-{res.Data.Description};");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                work.ProductDeliveryChannels.UpdateThirdProductID(work, task.ProductID, res.Data.ProductId);
                work.Save();
            }

            ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"执行完成", 0);
            return JobResponse<string>.Ok("执行成功");
        }



        /// <summary>
        /// 商品驳回
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <param name="product"></param>
        /// <param name="productDeliveryChannel"></param>
        /// <param name="rejectDesc"></param>
        private void ProductReject(TiktokProductTask task, Product product, ProductDeliveryChannels productDeliveryChannel, string rejectDesc)
        {
            if (productDeliveryChannel != null)
            {
                productDeliveryChannel.SaleStatus = Enum.ProductDelivery.DeliveryChannelStatus.ApprovalFail;
                product.OnSaleStatus = OnSaleStatus.RejectOnSale;
                product.RejctOnSaleTime = DateTime.Now;
                product.UpdateTime = DateTime.Now;
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.ProductRep.Update(product);
                    work.ProductDeliveryChannels.Update(productDeliveryChannel);
                    work.Save();
                }
            }
            SaveRejectReson(rejectDesc, product);
        }

        /// <summary>
        /// 添加驳回原因
        /// </summary>
        /// <param name="rejectReson"></param>
        /// <param name="product"></param>
        private void SaveRejectReson(string rejectReson, Product product)
        {
            if (string.IsNullOrWhiteSpace(rejectReson)) { return; }
            var productExpand = productExpandRep.Get(x => x.ProductId == product.ID);
            if (productExpand != null)
            {
                productExpandRep.UpdateOne(x => x.ID == productExpand.ID, x => x.Set(t => t.RejectReson, rejectReson)
                .Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                productExpand = new ProductExpand();
                productExpand.CreateTime = DateTime.Now;
                productExpand.Creator = product.Updator;
                productExpand.CreatorID = product.UpdatorID;
                productExpand.UpdateTime = DateTime.Now;
                productExpand.Updator = product.Updator;
                productExpand.UpdatorID = product.UpdatorID;
                productExpand.ProductId = product.ID;
                productExpand.MallId = product.MallID;
                productExpand.ShopId = product.ShopID;
                productExpand.RejectReson = rejectReson;
                productExpandRep.Insert(productExpand);
            }
        }

        /// <summary>
        /// 同步商品组装request
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="shopConfig"></param>
        /// <param name="config"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private TTProductSaveRequest GetRequest(Product product, ProductSpec productSpec, ProductSpecExpenses productSpecExpense, Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsModel coupon, ProductExpand productExpand, Entity.Other.ShopShowConfig shopConfig, List<Photo> photos, TiktokAppletConfig config, TiktokProductTask task, List<string> thirdShopCodeList)
        {
            var request = new TTProductSaveRequest();
            var outUrl = new OutUrlModel();
            outUrl.AppID = config.AppID;
            outUrl.Params = "{\"id\":\"" + task.ProductID + "\"}";
            outUrl.Path = "v/shopping/detail/detail";
            request.AccountId = config.AccountID;
            request.Product.OutId = task.ProductID.ToString();
            request.Product.OutUrl = JsonConvert.SerializeObject(outUrl);
            request.Product.CategoryFullName = "";
            request.Product.CategoryId = 5002001;// 产品给的 --
            request.Product.AccountName = shopConfig.ShopName;
            if (productExpand.TiktokProductType != TiktokProductTypeEnum.None)
            {
                request.Product.ProductType = (int)productExpand.TiktokProductType;
            }

            request.Product.Pois = thirdShopCodeList.Select(x => new PoiStruct
            {
                PoiID = x
            }).ToList();

            request.Product.ProductName = product.Name;
            request.Product.ProductSubType = 0;
            request.Product.SoldStartTime = TimeStampHelper.GetTimeStampByDT(product.PutawayStartTime.Value);
            request.Product.SoldEndTime = TimeStampHelper.GetTimeStampByDT(product.PutawayEndTime.Value);
            request.Product.ProductExt.TestExtra = new TestExtraModel
            {
                //Uids = new List<string> { "65132652040", "13355340996", "109932040252", "74600038901", "3839972027678012" },
                //TestFlag = true
            };
            request.Sku.SkuName = productSpec.PropertyValueNames;
            request.Sku.OutSkuId = productSpec.ID.ToString();
            request.Sku.Stock.LimitType = 1;
            request.Sku.Stock.StockQty = (int)productSpec.StoreCount;
            request.Sku.OriginAmount = Convert.ToInt32(productSpecExpense.MarketPrice * 100);
            request.Sku.ActualAmount = Convert.ToInt32(productSpecExpense.SumPrice * 100);
            var photoList = new List<ImageModel>();

            foreach (var photo in photos)
            {
                var imageUrl = ImageUtility.GetPhotoByUrl(photo.Url, 640, 640, ShoppingMall.Web.Util.PhotoResizeTypeEnum.WidthBase);
                if (!imageUrl.StartsWith("https:"))
                {
                    imageUrl = "https:" + imageUrl;
                }
                photoList.Add(new ImageModel
                {
                    Url = imageUrl
                });
            }

            request.Product.AttrKeyValueMap = new Dictionary<string, string>();

            request.Product.AttrKeyValueMap.Add("EntryType", "2");//入口类型 选填， 小程序商品必填，value=2

            request.Product.AttrKeyValueMap.Add("code_source_type", product.ProductPlatform == ProductPlatformEnum.TiktokCode ? "1" : "2");//券码生成方式  "必填，抖音码 value=1 三方码 value= 2"

            //1-总店结算 2-分店结算 3-区域结算
            //总店结算：即商品的结算资金统一结算到商家（不是开发者）的收款账户
            //分店结算：按核销POI将资金结算到对应的POI的收款账户，如果POI没有设置收款账户，会将对应的POI的结算资金打款到总店账户；
            //区域结算：按核销POI将资金结算到对应的区域账户，如未绑定区域账户，默认打款到总店账户（团购、代金券可用，次卡综合餐饮行业可用）
            //收款方式 必填
            int settleType = GetSettleType(config, productExpand);
            request.Product.AttrKeyValueMap.Add("settle_type", settleType.ToString());

            //投放渠道 必填， 1-不限制渠道展示， 2-仅直播间展示
            string showChannel = "1";
            if (productExpand.OnlyLiveBroadcast)
            {
                showChannel = "2";
            }
            request.Product.AttrKeyValueMap.Add("show_channel", showChannel);//投放渠道 必填， 1-不限制渠道展示， 2-仅直播间展示
            request.Product.AttrKeyValueMap.Add("image_list", JsonConvert.SerializeObject(photoList));// 封面图 图片比例：375:280 
            //request.Product.AttrKeyValueMap.Add("detail_image_list", "2");// 长图
            request.Product.AttrKeyValueMap.Add("use_type", "1");// 团购使用方式  "1-到店核销",默认值
            request.Product.AttrKeyValueMap.Add("Description", "[]");// 商品描述  如果不需要，传"[]"
            request.Product.AttrKeyValueMap.Add("refund_need_merchant_confirm", "true");//  退款是否需商家审核

            request.Product.AttrKeyValueMap.Add("RefundPolicy", "1");// 退款政策   "1-允许退款 2-不可退款 3-有条件退",
            request.Product.AttrKeyValueMap.Add("auto_renew", "false");//   是否开启自动延期(只有闭环商品生效)
            request.Product.AttrKeyValueMap.Add("appointment", "{\"need_appointment\":false}");//   是否需要预约；提前X天；提前X小时；第三方预约入口；第三方已预约订单查看入口；需预约日期类型（1-指定周期、2-指定日期）；需周几；需预约日期

            request.Product.AttrKeyValueMap.Add("Notification", "[{\"title\":\"\",\"content\":\"\"}]");//标题；内容

            if (productExpand.TiktokProductType == TiktokProductTypeEnum.Voucher)
            {
                request.Product.AttrKeyValueMap.Add("limit_use_rule", "{\"is_limit_use\":false}");//代金券使用限制，不限制
            }

            if (product.ProductPlatform == ProductPlatformEnum.TiktokCode)
            {
                if (productExpand.TiktokCodeTimeType == 1)
                {
                    request.Product.AttrKeyValueMap.Add("use_date", JsonConvert.SerializeObject(new UseDateStruct(1, 0, productExpand.TiktokCodeSTime!.Value.ToString("yyyy-MM-dd"), productExpand.TiktokCodeETime!.Value.ToString("yyyy-MM-dd"))));//券码的可以核销日期，履约核销强依赖
                }
                else
                {
                    request.Product.AttrKeyValueMap.Add("use_date", JsonConvert.SerializeObject(new UseDateStruct(2, productExpand.TiktokCodeValidDay - 1, "", "")));//券码的可以核销日期，履约核销强依赖
                }
                request.Product.AttrKeyValueMap.Add("use_time", "{\"use_time_type\":1}");

                request.Product.AttrKeyValueMap.Add("can_no_use_date", "{\"enable\": false}");
            }
            else
            {
                //固定时间
                if (coupon.IndateType == Mc.CouponCenter.Enum.IndateType.Fixed)
                {
                    request.Product.AttrKeyValueMap.Add("use_date", JsonConvert.SerializeObject(new UseDateStruct(1, 0, coupon.FixedDateBegin.ToString("yyyy-MM-dd"), coupon.FixedDateEnd.ToString("yyyy-MM-dd"))));//券码的可以核销日期，履约核销强依赖
                }
                //相对有效期
                else if (coupon.IndateType == Mc.CouponCenter.Enum.IndateType.RelativeDays)
                {
                    request.Product.AttrKeyValueMap.Add("use_date", JsonConvert.SerializeObject(new UseDateStruct(2, coupon.EffectiveDays == 0 ? 1 : coupon.EffectiveDays, "", "")));//券码的可以核销日期，履约核销强依赖
                }
                // use_time_type  1 全天  2 指定时间 time_period_list( list<TimePeriodStruct>, TimePeriodStruct {
                //required string use_start_time                 // 开始时间 00:00:00
                //required string use_end_time                   // 结束时间 00:00:00
                //optional bool end_time_is_next_day             // 是否跨天
                //})
                //  用户可使用时间
                if (coupon.DPTList != null && coupon.DPTList.Count > 0)
                {
                    List<TimePeriodStruct> timePeriodList = new List<TimePeriodStruct>();
                    int week = coupon.DPTList.FirstOrDefault().Week;
                    coupon.DPTList = coupon.DPTList.Where(x => week == x.Week).ToList();
                    foreach (var timePeriod in coupon.DPTList)
                    {
                        timePeriodList.Add(new TimePeriodStruct(TimeHelper.TimeSpan2Str(timePeriod.TimeBegin), TimeHelper.TimeSpan2Str(timePeriod.TimeEnd)));
                    }
                    request.Product.AttrKeyValueMap.Add("use_time", "{\"use_time_type\":2,\"time_period_list\":" + JsonConvert.SerializeObject(timePeriodList) + "}");//  用户可使用时间
                }
                else
                {
                    request.Product.AttrKeyValueMap.Add("use_time", "{\"use_time_type\":1}");
                }

                //    不可使用日期  消费提示里注明的不可使用日期，可以天、星期和节日
                if (coupon.PartTimeList != null && coupon.PartTimeList.Count < 7)
                {
                    var weekList = new List<int> { 1, 2, 3, 4, 5, 6, 7 };
                    var partTimeList = weekList.Except(coupon.PartTimeList).ToList();
                    request.Product.AttrKeyValueMap.Add("can_no_use_date", "{\"enable\": true,\"days_of_week \":" + JsonConvert.SerializeObject(partTimeList) + "}");//    不可使用日期  消费提示里注明的不可使用日期，可以天、星期和节日
                }
                else
                {
                    request.Product.AttrKeyValueMap.Add("can_no_use_date", "{\"enable\": false}");
                }
            }

            //限购仅支持 总限购
            var limitModel = new LimitRuleModel();
            limitModel.IsLimit = false;
            int startBuy = productExpand?.StartNum ?? 1;
            if (startBuy == 0) { startBuy = 1; }
            if (product.HasQtyLimit && product.QtyLimitType == Enum.QtyLimitTypeEnum.TotalLimit)
            {
                limitModel.IsLimit = true;
                limitModel.TotalBuyNum = product.QtyLimit;
            }
            var tradeUrl = new OutUrlModel();
            tradeUrl.AppID = config.AppID;
            tradeUrl.Params = "{\"use_template\":false,\"is_phone_necessary\":false,\"min_limits\":" + startBuy + ",\"id\":\"" + task.ProductID + "\"}";
            tradeUrl.Path = "v/shopping/detail/detail";
            request.Product.AttrKeyValueMap.Add("trade_url", JsonConvert.SerializeObject(tradeUrl));// 小程序提单页跳转  提单页URL，直播间下单会使用
            request.Product.AttrKeyValueMap.Add("limit_rule", JsonConvert.SerializeObject(limitModel));// 限制购买 
            return request;
        }

        /// <summary>
        ///1-总店结算 2-分店结算 3-区域结算
        ///总店结算：即商品的结算资金统一结算到商家（不是开发者）的收款账户
        ///分店结算：按核销POI将资金结算到对应的POI的收款账户，如果POI没有设置收款账户，会将对应的POI的结算资金打款到总店账户；
        ///区域结算：按核销POI将资金结算到对应的区域账户，如未绑定区域账户，默认打款到总店账户（团购、代金券可用，次卡综合餐饮行业可用）
        /// </summary>
        /// <param name="config"></param>
        /// <param name="productExpand"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private int GetSettleType(TiktokAppletConfig config, ProductExpand productExpand)
        {
            if (!config.OpenSubAccount)
            {
                //总店结算
                return 1;
            }

            //区域结算
            if (productExpand.TiktokSettleType == Enum.Tiktok.TiktokSettleTypeEnum.Region)
            {

                return 3;
            }
            //分店结算
            if (productExpand.TiktokSettleType == Enum.Tiktok.TiktokSettleTypeEnum.Store)
            {
                return 2;
            }
            //总店结算
            return 1;
        }



        /// <summary>
        /// 抖音商品库存同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> StockSync(int limit)
        {
            var tasks = ttProductTaskRep.GetList(2, limit);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行数据");
            }
            var mallIds = tasks.Select(x => x.MallID).Distinct().ToList();
            var configs = tiktokAppletConfigRep.GetList(x => mallIds.Contains(x.MallID) && x.Status == Status.Normal);
            var productIds = tasks.Select(x => x.ProductID).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var productDeliveryChannels = work.ProductDeliveryChannels.GetList(x => productIds.Contains(x.ProductID) && x.ChannelType == Enum.DeliveryChannelType.TiktokApplet && x.Status == Status.Normal && !x.IsDeleted).ToList();
                var products = work.ProductRep.GetList(x => productIds.Contains(x.ID)).ToList();
                var productSpecs = work.ProductSpec.GetList(x => productIds.Contains(x.ID) && x.Status == Status.Normal).ToList();
                foreach (var task in tasks)
                {
                    var productDeliveryChannel = productDeliveryChannels.FirstOrDefault(x => x.ProductID == task.ProductID);
                    if (productDeliveryChannel == null)
                    {
                        ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"未获取到商品的DeliveryChannel数据：{task.ProductID};", 1);
                        continue;
                    }
                    var config = configs.FirstOrDefault(x => x.MallID == task.MallID);
                    if (config == null)
                    {
                        ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(5), $"商场未配置抖音AppID：{task.MallID};", 1);
                        continue;
                    }


                    ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.Executing, DateTime.Now, $"执行中", 1);
                    //同步商品到抖音
                    var product = products.FirstOrDefault(x => x.ID == task.ProductID);
                    var res = await StockSyncService.GetInstance.Execute(new StockSyncRequest
                    {
                        AccountId = config.AccountID,
                        OutId = product.ID.ToString(),
                        Stock = new StockStruct
                        {
                            LimitType = 1,
                            StockQty = (int)product.StoreCount
                        }
                    }, product.MallID, config.ClientToken, product.ID.ToString());
                    if (!res.Data.IsSuccess())
                    {
                        ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(5), $"同步商库存失败：{task.ProductID}-{res.Data.Description};", 0);
                        continue;
                    }
                    ttProductTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, $"执行完成", 0);
                }
            }
            return JobResponse<string>.Ok("执行成功");

        }
    }
}
