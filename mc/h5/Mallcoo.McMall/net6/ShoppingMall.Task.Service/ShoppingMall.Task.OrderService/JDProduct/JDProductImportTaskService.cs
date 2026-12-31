using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.OrderService
{
    public partial class JDProductImportTaskService
    {

        #region GetInstance
        private static Lazy<JDProductImportTaskService> _instance = new Lazy<JDProductImportTaskService>(() => new JDProductImportTaskService());
        public static JDProductImportTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion



        #region 仓储
        private JDProductImportTaskRepository JDProductImportTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<JDProductImportTaskRepository>();
            }
        }

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();
            }
        }

        private ProductCategoryMapRepository ProductCategoryMapRep
        {
            get
            {
                return RepositoryContainer.Resolve<ProductCategoryMapRepository>();
            }
        }
        private PhotoRepository PhotoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PhotoRepository>();
            }
        }

        private JDCPTSKuRepository JDCPTSKuRep
        {
            get
            {
                return RepositoryContainer.Resolve<JDCPTSKuRepository>();
            }
        }

        #endregion

        public async System.Threading.Tasks.Task JDProductImport()
        {
            JDProductImportTask jdcptTask = JDProductImportTaskRep.GetOneToProcess(ProductSource3TP.JDCPT);
            if (jdcptTask != null)
            {
                JDProductImportTaskRep.UpdateTaskProcessing(jdcptTask.ID);
                await JDImportRun_CPT(jdcptTask);//开普勒商品导入
            }

            JDProductImportTask jdTask = JDProductImportTaskRep.GetOneToProcess(ProductSource3TP.JD);
            if (jdTask != null)
            {
                JDProductImportTaskRep.UpdateTaskProcessing(jdTask.ID);
                JDImportRun(jdTask);//江湖商品导入
            }

            JDProductImportTask rmisTask = JDProductImportTaskRep.GetOneToProcessByMall(ProductSource3TP.RMIS);
            if (rmisTask != null)
            {
                JDProductImportTaskRep.UpdateTaskProcessing(rmisTask.ID);
                RMISImportRun(rmisTask);//昂捷商品导入
            }
        }


        #region 开普勒商品导入
        public async System.Threading.Tasks.Task JDImportRun_CPT(JDProductImportTask findOneImportTask)
        {
            var productIDs = new List<long>();
            //var failedSkuList = findOneImportTask.FailedSkuList;
            var failedSkuList = new List<FailedSku>();

            try
            {
                JDProductImportTaskRep.ClearSpecfiedFailedSkuList(findOneImportTask.ID);

                #region 1.获取调价比例

                double raiseRate = ThirdPartyProductRateRep.GetByChannelID(findOneImportTask.ChannelID);

                #endregion

                #region 2.导入JD商品到公共商品库

                if (findOneImportTask.isAllImport)
                {
                    #region 1.全部导入

                    long totalCount = JDCPTSKuRep.GetCount();//获取总数量
                    int pageSize = 50;
                    long batchCount = (totalCount - 1) / pageSize + 1;
                    for (int i = 0; i < batchCount; i++)
                    {
                        var jdCPTSkuList = JDCPTSKuRep.GetList(1, i, pageSize);
                        var toImportSkuList = jdCPTSkuList.Where(x => !findOneImportTask.skuIDList.Contains(x.skuId)).ToList();//剔除掉用户反选的sku
                        var toImportSkuIDList = toImportSkuList.Select(x => x.skuId).Distinct().ToList();

                        productIDs.AddRange(await StartImport_CPT(toImportSkuIDList, findOneImportTask, raiseRate, failedSkuList));
                    }
                    #endregion
                }

                else
                {
                    productIDs.AddRange(await StartImport_CPT(findOneImportTask.skuIDList, findOneImportTask, raiseRate, failedSkuList));
                }

                #endregion

                #region 3.同步到各个商场
                var products = new List<Product>();
                using (EFContext context = new EFContext())
                {
                    products = context.ProductDB.Where(x => productIDs.Distinct().ToList().Contains(x.ID)).ToList();
                }
                if (products != null && products.Count > 0)
                {
                    #region 并行执行任务
                    ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 10 };
                    Parallel.ForEach(products, parallelOptions, product =>
                    {
                        //同步到各个商场
                        SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
                    });
                    #endregion
                }

                #endregion

            }
            catch (Exception ex)
            {
                UpdateFailedSkuList(failedSkuList, "", true, ex.Message.ToString());
            }

            finally
            {
                JDProductImportTaskRep.SetImportStatus(findOneImportTask.ID, failedSkuList);
            }
        }

        /// <summary>
        /// 开普勒商品开始导入
        /// </summary>
        /// <param name="skuIDs"></param>
        /// <param name="importTask"></param>
        /// <param name="raiseRate"></param>
        /// <param name="failedSkuList"></param>
        /// <returns></returns>
        private async Task<List<long>> StartImport_CPT(List<string> skuIDs, JDProductImportTask importTask, double raiseRate, List<FailedSku> failedSkuList)
        {
            var productIDs = new List<long>();

            #region 批量获取sku价格信息
            CPT_GetSkuPriceInfoListRequest priceInfoRequest = GetSkuPriceInfoListService.GetInstance.GetRequest(skuIDs, ThirdApiType.JDCPT);
            var getSkuPriceInfoResponse = await GetSkuPriceInfoListService.GetInstance.Invoke(priceInfoRequest, 0, "", ThirdApiType.JDCPT);
            if (getSkuPriceInfoResponse.code != "0" || getSkuPriceInfoResponse.result.success == false)
            {
                UpdateFailedSkuList(failedSkuList, "", true, getSkuPriceInfoResponse.code != "0" ? "获取价格详情失败" : getSkuPriceInfoResponse.result.errMsg);
                return productIDs;
            }

            #endregion

            foreach (var skuId in skuIDs)
            {
                SkuPrice skuPrice = getSkuPriceInfoResponse.result.data.skuPriceList.FirstOrDefault(x => x.skuId == skuId);

                if (skuPrice == null || skuPrice.isSuccess == false)
                {
                    UpdateFailedSkuList(failedSkuList, skuId, true, (skuPrice == null || string.IsNullOrEmpty(skuPrice.errorMessage)) ? "未匹配到sku价格信息" : skuPrice.errorMessage);
                    continue;
                }

                #region 获取开普勒商品详情
                CPT_GetSkuDetailRequest request = GetSkuDetailService.GetInstance.GetRequest(new List<string>() { skuId }, ThirdApiType.JDCPT);
                var getSkuDetailResponse = await GetSkuDetailService.GetInstance.Invoke(request, 0, skuId, ThirdApiType.JDCPT);
                #endregion

                if (getSkuDetailResponse.code == "0" && getSkuDetailResponse.result.success)
                {
                    //导入到猫酷数据库
                    var result = await ImportSku_CPT(getSkuDetailResponse.result.data.FirstOrDefault(), importTask, raiseRate, skuPrice.skuPrice);

                    productIDs.Add(result.Item1);
                    UpdateFailedSkuList(failedSkuList, skuId, !result.Item2, result.Item3);

                }
                else
                {
                    UpdateFailedSkuList(failedSkuList, skuId, true, getSkuDetailResponse.code != "0" ? "获取详情失败" : getSkuDetailResponse.result.errMsg);
                }
            }
            return productIDs.Distinct().ToList();
        }

        /// <summary>
        /// 导入开普勒sku
        /// </summary>
        /// <param name="skuInfo"></param>
        /// <param name="importTask"></param>
        /// <param name="raiseRate"></param>
        /// <returns>商品ID, 是否成功，错误原因</returns>
        private async Task<Tuple<long, bool, string>> ImportSku_CPT(CPT_GetSkuDetailResponse skuInfo, JDProductImportTask importTask, double raiseRate, string skuPrice)
        {
            //供货价需要按调价比例上浮，默认20%
            var raisedSkuPrice = Convert.ToDecimal(skuPrice) * (1 + (decimal)raiseRate / 100);

            #region sku校验

            //TODO: 需要拦截掉拥有三个销售属性的sku

            #endregion
            using (EFContext context = new EFContext())
            {
                #region 由兄弟sku，查询已导入的商品信息，用于兄弟sku合并

                CPT_GetBrotherListRequest request = GetBrotherListService.GetInstance.GetRequest(new List<string>() { skuInfo.skuId }, ThirdApiType.JDCPT);
                var getBrotherListResponse = await GetBrotherListService.GetInstance.Invoke(request, 0, skuInfo.skuId, ThirdApiType.JDCPT);
                Tuple<bool, Product> getProductTuple = await GetProduct(skuInfo.skuId, context, ProductSource3TP.JDCPT, getBrotherListResponse);

                if (getProductTuple.Item1 == false)
                {
                    return new Tuple<long, bool, string>(0, false, "获取兄弟sku接口调用失败");
                }

                #endregion

                return SaveProduct(getProductTuple.Item2, skuInfo, importTask, skuPrice, raisedSkuPrice, ProductSource3TP.JDCPT);
            }
        }

        public Tuple<long, bool, string> SaveProduct(Product product, CPT_GetSkuDetailResponse skuInfo, JDProductImportTask importTask, string skuPrice
          , decimal raisedSkuPrice, ProductSource3TP productSource3TP)
        {
            var isFirstSku = false;
            var firstPropertyDefaultName = "规格一";
            var secondPropertyDefaultName = "规格二";
            //商品图片，默认图片
            var skuImg = "mc/ad/f0/dd/48-a7a4-4d80-8080-d98456d8e8aa.png";
            using (EFContext context = new EFContext())
            {

                if (product == null)
                {
                    isFirstSku = true;//第一条sku为该product的默认sku

                    //按空格拆分后取第一个元素，如"得力(deli)3D打印笔 儿童礼物无线低温3D绘画笔 智能打印笔 儿童启蒙创意玩具 可爱粉(附5色耗材) 74860"
                    //获取前90个字符
                    var spuName = skuInfo.skuBaseInfo.skuName.Length <= 90 ? skuInfo.skuBaseInfo.skuName : skuInfo.skuBaseInfo.skuName.Substring(0, 90);

                    #region 新增一个商品
                    string productCode = "0000";
                    if (!string.IsNullOrEmpty(skuInfo.skuBaseInfo.upcCode))
                    {
                        productCode = skuInfo.skuBaseInfo.upcCode.Replace(";", "");
                        productCode = productCode.Length <= 50 ? productCode : productCode.Substring(0, 50);
                    }
                    product = new Product();
                    product.Creator = importTask.Creator;
                    product.CreatorID = importTask.CreatorID;
                    product.Updator = importTask.Updator;
                    product.UpdatorID = importTask.UpdatorID;
                    product.ProductSource = ProductSource.PublicProduct;
                    product.ProductSource3TP = productSource3TP;
                    product.MallID = 0;
                    product.ShopID = WebConfig.VirtulShopID;
                    product.ChannelID = importTask.ChannelID;
                    product.DeliverTemplateID = importTask.DeliverTemplateID;
                    product.DeliverType = DeliverType.Logistics;
                    product.Name = spuName;
                    product.Code = productCode;
                    product.Price = raisedSkuPrice;
                    product.Bonus = 0;//默认全金额支付
                    product.Unit = string.IsNullOrEmpty(skuInfo.skuBaseInfo.unit) ? "个" : skuInfo.skuBaseInfo.unit;
                    product.StoreCount = 0;
                    product.HasQtyLimit = false;
                    product.QtyLimit = 0;
                    product.ExpensesType = ExpensesType.CashAndPoints;
                    //京东全球购商品需要填写清关信息
                    product.HasCustomClear = productSource3TP==ProductSource3TP.JDInternational;

                    context.ProductDB.Add(product);
                    context.SaveChanges();

                    #endregion

                    #region 商品属性
                    List<ProductProperty> ProductPropertyList = new List<ProductProperty>();

                    //仅当处理第一个sku的时候，会按照第一个sku的color 和 size是否有值，来建立属性。后续的兄弟sku如果color和size不符合，将不支持导入
                    //1. 如果没有商品属性color和size，则默认添加一个商品属性:规格一
                    if (string.IsNullOrEmpty(skuInfo.skuBaseInfo.color) && string.IsNullOrEmpty(skuInfo.skuBaseInfo.size))
                    {
                        ProductPropertyList.Add(AddOneDefaultProperty(importTask, product, firstPropertyDefaultName));
                    }
                    else
                    {
                        //2. 如果color有值，则添加属性：规格一
                        if (string.IsNullOrEmpty(skuInfo.skuBaseInfo.color) == false)
                        {
                            ProductPropertyList.Add(AddOneDefaultProperty(importTask, product, firstPropertyDefaultName));
                        }
                        //3. 如果size有值，则添加属性：规格二
                        if (string.IsNullOrEmpty(skuInfo.skuBaseInfo.size) == false)
                        {
                            ProductPropertyList.Add(AddOneDefaultProperty(importTask, product, secondPropertyDefaultName));
                        }
                    }
                    context.ProductPropertyDB.AddRange(ProductPropertyList);
                    context.SaveChanges();
                    #endregion

                    #region 商品描述

                    var desc = skuInfo.skuBigFieldInfo.pcWdis;
                    if (desc.Contains(".ssd-module-wrap"))
                    {
                        //特定无法识别的样式，需要提取价值信息
                        desc = CommonUtil.rebuildJDDesc(desc);
                    }

                    context.ProductDescDB.Add(new ProductDesc()
                    {
                        Creator = importTask.Creator,
                        CreatorID = importTask.CreatorID,
                        Updator = importTask.Updator,
                        Desc = desc,
                        ProductID = product.ID,
                    });

                    context.SaveChanges();
                    #endregion

                    #region 商品分组
                    ProductCategoryMapRep.Insert(new ProductCategoryMap()
                    {
                        ProductID = product.ID,
                        MallID = product.MallID,
                        ProductSource = product.ProductSource,
                        IsDisplayOnList = true,
                        CustomerCategoryIDList = importTask.ProductCategoryMapList
                    });

                    #endregion

                }

                #region 需要校验当前导入sku的属性与由兄弟sku导入的商品属性数量是否一致，如果不一致，不支持导入
                var properties = context.ProductPropertyDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();
                var propertyValues = context.ProductPropertyValueDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();

                if (isFirstSku == false)
                {
                    var expectPropertyCount = 1;
                    if (string.IsNullOrEmpty(skuInfo.skuBaseInfo.color) == false && string.IsNullOrEmpty(skuInfo.skuBaseInfo.size) == false)
                    {
                        expectPropertyCount = 2;
                    }
                    if (expectPropertyCount != properties.Count)
                    {
                        return new Tuple<long, bool, string>(0, true, "sku所拥有属性与已导入spu的属性不一致");
                    }
                }

                #endregion

                #region  如果已存在该skuID对应的规格，则不作处理

                var productSpec = context.ProductSpecDB.Where(x => x.ProductID == product.ID && x.Code == skuInfo.skuId.ToString() && x.Status == Status.Normal).FirstOrDefault();

                if (productSpec != null)
                {
                    return new Tuple<long, bool, string>(0, true, "");
                }

                #endregion

                ///商品图片
                skuImg = SavePhoto(skuInfo, skuImg, isFirstSku, product);

                #region 商品属性值
                List<ProductPropertyValue> ProductPropertyValueList = new List<ProductPropertyValue>();

                if (string.IsNullOrEmpty(skuInfo.skuBaseInfo.color) && string.IsNullOrEmpty(skuInfo.skuBaseInfo.size))
                {
                    //如果不存在color和size，则添加一个默认属性值
                    ProductPropertyValueList.Add(AddOneDefaultPropertyValue(importTask, properties[0], product.ID, skuImg));
                }

                if (string.IsNullOrEmpty(skuInfo.skuBaseInfo.color) == false)
                {
                    var property1 = properties.Where(x => x.Name == firstPropertyDefaultName).FirstOrDefault();

                    string valueName = skuInfo.skuBaseInfo.color.Replace("'", "").Replace("\"", "").Replace(",", "");
                    var propertyValue = propertyValues.Where(x => x.Name == valueName).FirstOrDefault();
                    if (propertyValue == null)
                    {
                        ProductPropertyValueList.Add(new ProductPropertyValue()
                        {
                            Creator = importTask.Creator,
                            CreatorID = importTask.CreatorID,
                            Updator = importTask.Updator,
                            UpdatorID = importTask.UpdatorID,
                            Name = valueName,
                            ProductPropertyID = property1.ID,
                            ProductPropertyName = property1.Name,
                            ImgUrl = skuImg,
                            ProductID = product.ID,
                            IsSale = true
                        });
                    }
                }
                if (string.IsNullOrEmpty(skuInfo.skuBaseInfo.size) == false)
                {
                    var property2 = properties.Where(x => x.Name == secondPropertyDefaultName).FirstOrDefault();

                    string valueName = skuInfo.skuBaseInfo.size.Replace("'", "").Replace("\"", "").Replace(",", "");
                    var propertyValue = propertyValues.Where(x => x.Name == valueName).FirstOrDefault();

                    if (propertyValue == null)
                    {
                        ProductPropertyValueList.Add(new ProductPropertyValue()
                        {
                            Creator = importTask.Creator,
                            CreatorID = importTask.CreatorID,
                            Updator = importTask.Updator,
                            UpdatorID = importTask.UpdatorID,
                            Name = skuInfo.skuBaseInfo.size.Replace("'", "").Replace("\"", "").Replace(",", ""),
                            ProductPropertyID = property2.ID,
                            ProductPropertyName = property2.Name,
                            ImgUrl = skuImg,
                            ProductID = product.ID,
                            IsSale = true
                        });
                    }
                }

                if (ProductPropertyValueList.Count > 0)
                {
                    context.ProductPropertyValueDB.AddRange(ProductPropertyValueList);
                    context.SaveChanges();
                }

                #endregion

                propertyValues = context.ProductPropertyValueDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();

                #region 商品规格
                ///因为目前没有sku得属性值，默认关联全部
                var propertyIds = properties.Select(x => x.ID).ToList();
                var propertyNames = properties.Select(x => x.Name).ToList();

                ///目前默认商品属性的维度为2，并且sku对应的属性值分别放在color和size字段中
                //var skuPropertyValuesList = propertyValues.Where(x => x.Name == skuInfo.skuBaseInfo.color || x.Name == skuInfo.skuBaseInfo.size || x.Name == "默认").ToList();
                var skuPropertyValuesList = new List<ProductPropertyValue>();
                if (propertyValues.FirstOrDefault(x => x.Name == "默认") != null)
                {
                    skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == "默认"));
                }
                if (propertyValues.FirstOrDefault(x => x.Name == skuInfo.skuBaseInfo.color) != null)
                {
                    skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == skuInfo.skuBaseInfo.color));
                }
                if (propertyValues.FirstOrDefault(x => x.Name == skuInfo.skuBaseInfo.size) != null)
                {
                    skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == skuInfo.skuBaseInfo.size));
                }

                var propertyValueIds = skuPropertyValuesList.Select(x => x.ID).ToList();
                var propertyValueNames = skuPropertyValuesList.Select(x => x.Name).ToList();

                productSpec = new ProductSpec()
                {
                    Creator = importTask.Creator,
                    CreatorID = importTask.CreatorID,
                    Updator = importTask.Updator,
                    UpdatorID = importTask.UpdatorID,
                    ProductID = product.ID,
                    MallID = product.MallID,
                    ShopID = product.ShopID,
                    Code = skuInfo.skuId.ToString(),
                    ProductSource3TP = productSource3TP,
                    SkuGroupCode = importTask.SkuGroupCode,
                    SaleCount = 0,
                    IsDefault = isFirstSku,
                    IsSale = skuInfo.skuBaseInfo.skuStatus == 1 ? true : false,
                    PropertyIds = string.Join(",", propertyIds),
                    PropertyNames = string.Join(",", propertyNames),
                    PropertyValueNames = string.Join(",", propertyValueNames),
                    PropertyValueIds = string.Join(",", propertyValueIds),
                    StoreCount = 500,//[JD:目前默认给500，实际应该根据接口返回]
                };
                product.StoreCount += productSpec.StoreCount;
                context.ProductSpecDB.Add(productSpec);
                context.SaveChanges();

                #endregion

                productSpec = context.ProductSpecDB.Where(x => x.ProductID == product.ID && x.Code == skuInfo.skuId.ToString() && x.Status == Status.Normal).FirstOrDefault();


                #region 商品规格价格
                var productSpecExpenses = context.ProductSpecExpensesDB.Where(x => x.MallID == product.MallID && x.ProductID == product.ID && x.ProductSpecID == productSpec.ID && x.Status == Status.Normal).FirstOrDefault();

                if (productSpecExpenses == null)
                {
                    productSpecExpenses = new ProductSpecExpenses()
                    {
                        Creator = importTask.Creator,
                        CreatorID = importTask.CreatorID,
                        Updator = importTask.Updator,
                        UpdatorID = importTask.UpdatorID,
                        ProductID = product.ID,
                        MallID = product.MallID,
                        ExpensesType = Enum.ExpensesType.Cash,
                        CostPrice = Convert.ToDecimal(skuPrice),
                        //MarketPrice = marketPrice,不设置，支持编辑
                        SumPrice = raisedSkuPrice,
                        Price = raisedSkuPrice,
                        Points = 0,
                        ProductSpecID = productSpec.ID,
                    };

                    context.ProductSpecExpensesDB.Add(productSpecExpenses);
                }

                #endregion

                context.SaveChanges();
                return new Tuple<long, bool, string>(product.ID, true, "");
            }
        }

        /// <summary>
        /// 保存商品图片
        /// </summary>
        /// <param name="skuInfo"></param>
        /// <param name="skuImg"></param>
        /// <param name="isFirstSku"></param>
        /// <param name="product"></param>
        public string SavePhoto(CPT_GetSkuDetailResponse skuInfo, string skuImg, bool isFirstSku, Product product)
        {
            var photpRepoList = PhotoRepo.GetList(x => x.RID == product.ID && x.Type == Enum.PhotoType.ProductPhoto);
            int photoCount = photpRepoList.Count;
            var images = skuInfo.imageInfos.Where(x => x.isPrimary != 1).Select(x => x.path).ToList();//默认图片，一般都会带上活动价格信息，所以不能取
            var maxRank = photoCount > 0 ? photpRepoList.Max(x => x.Rank) : 1;
            if (images.Count > 0)
            {
                var photos = new List<Photo>();
                foreach (var image in images)
                {
                    var uploadImgResponse = UploadImgService.GetInstance.InvokeUploadImgAPI<UploadImgResponse>(new UploadImgResquest()
                    {
                        pid = image,
                        folder = "mc",
                        type = 2,
                    });

                    if (uploadImgResponse.err == null)
                    {
                        skuImg = "mc/" + uploadImgResponse.filePath;
                        if (photoCount >= 5) { break; }
                        photos.Add(new Photo
                        {
                            IsDefault = isFirstSku,
                            Rank = maxRank + 1,
                            Type = Enum.PhotoType.ProductPhoto,
                            Url = skuImg,
                            RID = product.ID
                        });
                        if (isFirstSku) { isFirstSku = false; }
                        maxRank++;
                        photoCount++;
                        if (photoCount >= 5) { break; }
                    }
                }
                if (photos.Count > 0)
                {
                    skuImg = photos.FirstOrDefault().Url;//取第一张
                    PhotoRepo.InsertBatch(photos);
                }
            }
            else
            {
                PhotoRepo.Insert(new Photo()
                {
                    IsDefault = isFirstSku,
                    Rank = maxRank + 1,
                    Type = Enum.PhotoType.ProductPhoto,
                    Url = skuImg,
                    RID = product.ID
                });
            }
            return skuImg;
        }

        /// <summary>
        /// 获取已导入的兄弟sku关联的product
        /// </summary>
        /// <param name="skuId"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, Product>> GetProduct(string skuId, EFContext context, ProductSource3TP jDWorldwide, ThirdParty.Service.Model.JD.JDCPT_Response<ThirdParty.Service.Model.JD.JDCPTResponseBase<List<CPT_GetBrotherListResponse>>> getBrotherListResponse)
        {
            #region 批量获取sku价格信息
            if (getBrotherListResponse.code != "0")
            {
                //接口调用失败
                return new Tuple<bool, Product>(false, null);
            }

            if (getBrotherListResponse.result.data.FirstOrDefault().isSuccess == false)
            {
                //接口调用成功，但是提示"渠道下不存在此sku信息"
                return new Tuple<bool, Product>(false, null);
            }

            //兄弟sku列表
            var brotherIdlist = getBrotherListResponse.result.data.FirstOrDefault().brotherSkuIds;
            brotherIdlist.Add(skuId);//接口会出现brotherSkuIds不包含查询skuID的场景
            brotherIdlist = brotherIdlist.Distinct().ToList();
            #endregion

            Product product = null;
            var importedProductSpecList = context.ProductSpecDB.Where(x => x.ProductSource3TP == jDWorldwide && brotherIdlist.Contains(x.Code) && x.Status == Status.Normal).ToList();

            if (importedProductSpecList.Count() > 0)
            {
                var productID = importedProductSpecList.FirstOrDefault().ProductID;

                product = context.ProductDB.FirstOrDefault(t => t.ID == productID);
            }
            return new Tuple<bool, Product>(true, product);
        }

        #endregion

        #region 江湖商品导入

        /// <summary>
        /// 江湖商品导入
        /// </summary>
        /// <param name="findOneImportTask"></param>
        public void JDImportRun(JDProductImportTask findOneImportTask)
        {
            var productIDs = new List<long>();
            var failedSkuList = findOneImportTask.FailedSkuList;

            try
            {
                JDProductImportTaskRep.ClearSpecfiedFailedSkuList(findOneImportTask.ID);

                #region 1.获取调价比例

                double raiseRate = ThirdPartyProductRateRep.GetByChannelID(findOneImportTask.ChannelID);

                #endregion

                #region 2.导入JD商品到公共商品库

                if (findOneImportTask.isAllImport)
                {
                    #region 1. 轮询查询商品组所有商品
                    var perCount = 0;
                    int pageNo = 1;
                    do
                    {
                        #region 获取该商品组下sku集合，每批次获取50条sku

                        FindSkusByGroupCodeRequest request = new FindSkusByGroupCodeRequest()
                        {
                            groupCode = findOneImportTask.SkuGroupCode.ToString(),
                            pageNo = pageNo,
                            pageSize = 50
                        };

                        var findSkusByGroupdCodeResult = JDProductService.GetInstance.InvokeJDAPI<FindSkusByGroupCodeResponse>(request, JDUrlConfig.FindSkusByGroupCode);

                        #endregion

                        //如果该批次商品sku获取失败，则继续执行下下一批次
                        if (findSkusByGroupdCodeResult.success)
                        {
                            perCount = findSkusByGroupdCodeResult.value.skuList.Count();

                            #region 开始导入到猫酷商品库
                            var toImportSkuList = findSkusByGroupdCodeResult.value.skuList.Where(x => !findOneImportTask.skuIDList.Contains(x.skuId)).ToList();
                            var toImportSkuIDList = toImportSkuList.Select(x => x.skuId).Distinct().ToList();

                            productIDs.AddRange(StartImport(toImportSkuIDList, findOneImportTask, raiseRate, failedSkuList));

                            #endregion
                        }
                        else
                        {
                            UpdateFailedSkuList(failedSkuList, "", true, string.Format("获取商品组(groupCode={0},pageNo={1})失败：{2}", findOneImportTask.SkuGroupCode.ToString(), pageNo, findSkusByGroupdCodeResult.resultMsg));
                        }
                        pageNo += 1;

                    } while (perCount == 50);

                    #endregion
                }

                else
                {
                    productIDs.AddRange(StartImport(findOneImportTask.skuIDList, findOneImportTask, raiseRate, failedSkuList));
                }

                #endregion

                #region 3.同步到各个商场
                var products = new List<Product>();
                using (EFContext context = new EFContext())
                {
                    products = context.ProductDB.Where(x => productIDs.Distinct().ToList().Contains(x.ID)).ToList();
                }

                if (products != null && products.Count > 0)
                {
                    #region 并行执行任务
                    ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 10 };
                    Parallel.ForEach(products, parallelOptions, product =>
                    {
                        //同步到各个商场
                        SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
                    });
                    #endregion
                }

                #endregion

            }
            catch (Exception ex)
            {
                UpdateFailedSkuList(failedSkuList, "", true, ex.Message.ToString());
            }

            finally
            {
                JDProductImportTaskRep.SetImportStatus(findOneImportTask.ID, failedSkuList);
            }
        }

        /// <summary>
        /// 江湖商品开始导入
        /// </summary>
        /// <param name="skuIDs"></param>
        /// <param name="importTask"></param>
        /// <param name="raiseRate"></param>
        /// <param name="failedSkuList"></param>
        /// <returns></returns>
        private List<long> StartImport(List<string> skuIDs, JDProductImportTask importTask, double raiseRate, List<FailedSku> failedSkuList)
        {
            var productIDs = new List<long>();

            foreach (var skuId in skuIDs)
            {
                #region 调用sc/sku/read/findSkuInfo接口获取规格明细，因为不支持批量调用，只能循环调用

                FindSkuInfoRequest findSkuInfoRequest = new FindSkuInfoRequest()
                {
                    skuId = skuId.ToString(),
                    groupCode = importTask.SkuGroupCode.ToString()
                };

                var findSkuInfoResponse = JDProductService.GetInstance.InvokeJDAPI<FindSkuInfoResponse>(findSkuInfoRequest, JDUrlConfig.FindSkuInfo);

                if (findSkuInfoResponse.success)
                {
                    //导入到猫酷数据库
                    var result = ImportSku(findSkuInfoResponse.value, importTask, raiseRate);

                    productIDs.Add(result.Item1);
                    UpdateFailedSkuList(failedSkuList, skuId, !result.Item2, result.Item3);

                }
                else
                {
                    UpdateFailedSkuList(failedSkuList, skuId, true, findSkuInfoResponse.resultMsg);
                }
                #endregion
            }
            return productIDs.Distinct().ToList();
        }

        /// <summary>
        /// 导入江湖sku
        /// </summary>
        /// <param name="skuInfo"></param>
        /// <param name="importTask"></param>
        /// <param name="raiseRate"></param>
        /// <returns></returns>
        private Tuple<long, bool, string> ImportSku(FindSkuInfoResponse skuInfo, JDProductImportTask importTask, double raiseRate)
        {
            var isFirstSku = false;
            //供货价需要按调价比例上浮，默认20%
            var raisedSkuPrice = Convert.ToDecimal(skuInfo.distributionPrice) * (1 + (decimal)raiseRate / 100);

            //市场价，对应到JD的建议零售价  [不设置，支持编辑]
            //var marketPrice = Convert.ToDecimal(skuInfo.suggestPrice);

            //商品图片，默认图片
            var skuImg = "mc/ad/f0/dd/48-a7a4-4d80-8080-d98456d8e8aa.png";

            #region SKU校验
            //存在自定义销售属性的暂不支持导入
            if (!string.IsNullOrEmpty(skuInfo.specName) || skuInfo.saleProperty.saleProp.Count >= 3)
            {
                return new Tuple<long, bool, string>(0, false, "自定义销售属性的sku暂不支持导入");
            }
            //有些salePropSeq有值，可是skuinf却没有color和size的情况，我们认为是异常数据，不支持导入。
            if (skuInfo.saleProperty.color.Count > 0 && string.IsNullOrEmpty(skuInfo.color))
            {
                return new Tuple<long, bool, string>(0, false, "规格数据异常，字段color没有数据");
            }

            if (skuInfo.saleProperty.size.Count > 0 && string.IsNullOrEmpty(skuInfo.size))
            {
                return new Tuple<long, bool, string>(0, false, "规格数据异常，字段size没有数据");
            }

            #endregion
            using (EFContext context = new EFContext())
            {
                #region 商品基础信息

                Product product = context.ProductDB.AsNoTracking().Where(x => x.Code == skuInfo.spuId.ToString() && x.ProductSource3TP == ProductSource3TP.JD).FirstOrDefault();

                if (product == null)
                {
                    isFirstSku = true;//第一条sku为该product的默认sku

                    #region 新增一个唯一spuID的商品

                    product = new Product();
                    product.Creator = importTask.Creator;
                    product.CreatorID = importTask.CreatorID;
                    product.Updator = importTask.Updator;
                    product.UpdatorID = importTask.UpdatorID;
                    product.ProductSource = ProductSource.PublicProduct;
                    product.ProductSource3TP = ProductSource3TP.JD;
                    product.MallID = 0;
                    product.ShopID = WebConfig.VirtulShopID;
                    product.ChannelID = importTask.ChannelID;
                    product.DeliverTemplateID = importTask.DeliverTemplateID;
                    product.DeliverType = DeliverType.Logistics;//仅支持物流
                    product.Name = skuInfo.spuName;
                    product.Code = skuInfo.spuId.ToString();
                    product.Price = raisedSkuPrice;
                    //product.MarketPrice = marketPrice; 不设置，支持编辑
                    product.Bonus = 0;//默认全金额支付
                    product.Unit = string.IsNullOrEmpty(skuInfo.saleUnit) ? "个" : skuInfo.saleUnit;
                    product.StoreCount = 0;
                    product.HasQtyLimit = false;
                    product.QtyLimit = 0;
                    product.ExpensesType = ExpensesType.CashAndPoints;

                    context.ProductDB.Add(product);
                    context.SaveChanges();

                    #endregion

                    product = context.ProductDB.Where(x => x.Code == skuInfo.spuId.ToString() && x.ProductSource3TP == ProductSource3TP.JD).FirstOrDefault();

                    #region 商品属性

                    //仅当处理第一个sku，即创建商品spu时，会新增所有商品规格属性ProductProperty,后续的新增，另外提供同步接口

                    List<ProductProperty> ProductPropertyList = new List<ProductProperty>();

                    if (skuInfo.saleProperty.size.Count > 0 || skuInfo.saleProperty.color.Count > 0)
                    {
                        foreach (var item in skuInfo.saleProperty.saleProp)
                        {
                            //1表示color，2表示size,自定义销售属性不支持，也就是如果key=3存在值，是不会写入的
                            if ((item.Key == "1" && skuInfo.saleProperty.color.Count > 0) || (item.Key == "2" && skuInfo.saleProperty.size.Count > 0))
                            {
                                ProductPropertyList.Add(new ProductProperty()
                                {
                                    Creator = importTask.Creator,
                                    CreatorID = importTask.CreatorID,
                                    Updator = importTask.Updator,
                                    UpdatorID = importTask.UpdatorID,
                                    ProductID = product.ID,
                                    ProductTypePropertyID = 0,
                                    Name = item.Value,
                                });
                            }
                        }
                    }
                    else
                    {
                        ProductPropertyList.Add(AddOneDefaultProperty(importTask, product));//如果没有商品属性，则默认添加一个商品属性
                    }

                    context.ProductPropertyDB.AddRange(ProductPropertyList);
                    context.SaveChanges();

                    #endregion

                    #region 商品描述

                    var desc = "暂无简介";

                    #region 调用JD接口

                    FindSkuDetailImgListReqeust findSkuDetailImgListReqeust = new FindSkuDetailImgListReqeust()
                    {
                        skuIds = new List<string>() { skuInfo.skuId.ToString() },
                        groupCode = importTask.SkuGroupCode.ToString()
                    };

                    var findSkuDetailImgListResponse = JDProductService.GetInstance.InvokeJDAPI<List<FindSkuDetailImgListResponse>>(findSkuDetailImgListReqeust, JDUrlConfig.FindSkuDetailImgList);

                    if (findSkuDetailImgListResponse.success && findSkuDetailImgListResponse.value.Count > 0)
                    {
                        try
                        {
                            //如果这种可以解析成功，说明是新格式的简介html， 需要走这种方式
                            var mobileIntroduction = CommonUtil.JsonToObject<MobileIntroduction>(findSkuDetailImgListResponse.value.FirstOrDefault().mobileIntroduction);

                            desc = CommonUtil.rebuildJDDesc(mobileIntroduction.cssContent, mobileIntroduction.htmlContent, mobileIntroduction.jsContent);
                        }
                        catch (Exception ex)
                        {
                            //如果解析失败，则表示可能是老的简介html, 需要走这种方式
                            desc = CommonUtil.rebuildJDDesc(findSkuDetailImgListResponse.value.FirstOrDefault().mobileIntroduction);
                        }
                    }

                    #endregion

                    context.ProductDescDB.Add(new ProductDesc()
                    {
                        Creator = importTask.Creator,
                        CreatorID = importTask.CreatorID,
                        Updator = importTask.Updator,
                        Desc = desc,
                        ProductID = product.ID,
                    });

                    context.SaveChanges();

                    #endregion

                    #region 商品分组

                    ProductCategoryMapRep.Insert(new ProductCategoryMap()
                    {
                        ProductID = product.ID,
                        MallID = product.MallID,
                        ProductSource = product.ProductSource,
                        IsDisplayOnList = true,
                        CustomerCategoryIDList = importTask.ProductCategoryMapList
                    });

                    #endregion
                }

                #endregion

                #region 如果已存在该skuID对应的规格，则不作处理。规格的更新，需要通过对外接口，由JD回调

                var productSpec = context.ProductSpecDB.Where(x => x.ProductID == product.ID && x.Code == skuInfo.skuId.ToString() && x.Status == Status.Normal).FirstOrDefault();

                if (productSpec != null)
                {
                    return new Tuple<long, bool, string>(0, true, "");
                }

                #endregion

                #region 商品图片

                #region 上传sku图片到upload2文件服务器

                UploadImgResquest uploadImgResquest = new UploadImgResquest()
                {
                    pid = (skuInfo.mainImg.StartsWith("https", StringComparison.OrdinalIgnoreCase) || skuInfo.mainImg.StartsWith("http", StringComparison.OrdinalIgnoreCase)) ? skuInfo.mainImg : skuInfo.mainImg.Replace("//", "https://"),
                    folder = "mc",
                    type = 2,
                };

                var uploadImgResponse = UploadImgService.GetInstance.InvokeUploadImgAPI<UploadImgResponse>(uploadImgResquest);

                if (uploadImgResponse.err == null)
                {
                    skuImg = "mc/" + uploadImgResponse.filePath;
                }

                #endregion

                var photpRepoList = PhotoRepo.GetList(x => x.RID == product.ID && x.Type == Enum.PhotoType.ProductPhoto);
                var maxRank = photpRepoList != null && photpRepoList.Count > 0 ? photpRepoList.Max(x => x.Rank) : 1;

                if (photpRepoList.Count < 5)//最多五张图
                {
                    PhotoRepo.Insert(new Photo()
                    {
                        IsDefault = isFirstSku,
                        Rank = maxRank + 1,
                        Type = Enum.PhotoType.ProductPhoto,
                        Url = skuImg,
                        RID = product.ID
                    });
                }

                #endregion


                var properties = context.ProductPropertyDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();
                var propertyValues = context.ProductPropertyValueDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();

                #region 商品属性值

                List<ProductPropertyValue> ProductPropertyValueList = new List<ProductPropertyValue>();

                if (skuInfo.saleProperty.color.Count > 0 || skuInfo.saleProperty.size.Count > 0)
                {
                    foreach (var item in skuInfo.saleProperty.salePropSeq)
                    {
                        var saleProp = skuInfo.saleProperty.saleProp.Where(x => x.Key == item.Key).FirstOrDefault();

                        var property = properties.Where(x => x.Name == saleProp.Value).FirstOrDefault();

                        if (property != null)
                        {
                            foreach (var item_1 in item.Value)
                            {
                                if (item_1 == skuInfo.size || item_1 == skuInfo.color)
                                {
                                    var propertyValue = propertyValues.Where(x => x.Name == item_1).FirstOrDefault();

                                    if (propertyValue != null)
                                    {
                                        continue;
                                    }

                                    ProductPropertyValueList.Add(new ProductPropertyValue()
                                    {
                                        Creator = importTask.Creator,
                                        CreatorID = importTask.CreatorID,
                                        Updator = importTask.Updator,
                                        UpdatorID = importTask.UpdatorID,
                                        Name = item_1,
                                        ProductPropertyID = property.ID,
                                        ProductPropertyName = property.Name,
                                        ImgUrl = skuImg,//【TODOJD】会导致每个属性的图片都一样，都是默认第一个SKU的mainImg
                                        ProductID = product.ID,
                                        IsSale = true
                                    });
                                }
                            }
                        }
                    }
                }
                else
                {
                    ProductPropertyValueList.Add(AddOneDefaultPropertyValue(importTask, properties[0], product.ID, skuImg));//如果不存在，则添加一个默认属性值
                }

                if (ProductPropertyValueList.Count > 0)
                {
                    context.ProductPropertyValueDB.AddRange(ProductPropertyValueList);
                    context.SaveChanges();
                }
                #endregion

                propertyValues = context.ProductPropertyValueDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();

                #region 商品规格

                ///因为目前没有sku得属性值，默认关联全部
                var propertyIds = properties.Select(x => x.ID).ToList();
                var propertyNames = properties.Select(x => x.Name).ToList();

                ///[TODOJD: 目前默认商品属性的维度为2，并且sku对应的属性值分别放在color和size字段中]
                var skuPropertyValuesList = new List<ProductPropertyValue>();
                skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == "默认"));
                skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == skuInfo.color));
                skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == skuInfo.size));

                var propertyValueIds = skuPropertyValuesList.Select(x => x.ID).ToList();
                var propertyValueNames = skuPropertyValuesList.Select(x => x.Name).ToList();

                productSpec = new ProductSpec()
                {
                    Creator = importTask.Creator,
                    CreatorID = importTask.CreatorID,
                    Updator = importTask.Updator,
                    UpdatorID = importTask.UpdatorID,
                    ProductID = product.ID,
                    MallID = product.MallID,
                    ShopID = product.ShopID,
                    Code = skuInfo.skuId.ToString(),
                    ProductSource3TP = ProductSource3TP.JD,
                    SkuGroupCode = importTask.SkuGroupCode,
                    SaleCount = 0,
                    IsDefault = isFirstSku,
                    IsSale = skuInfo.saleStatus == 1 ? true : false,
                    PropertyIds = string.Join(",", propertyIds),
                    PropertyNames = string.Join(",", propertyNames),
                    PropertyValueNames = string.Join(",", propertyValueNames),
                    PropertyValueIds = string.Join(",", propertyValueIds),
                    StoreCount = 50,//[TODOJD:目前默认给500，实际应该根据接口返回]
                };
                product.StoreCount += productSpec.StoreCount;
                context.ProductSpecDB.Add(productSpec);
                context.SaveChanges();

                #endregion

                productSpec = context.ProductSpecDB.Where(x => x.ProductID == product.ID && x.Code == skuInfo.skuId.ToString() && x.Status == Status.Normal).FirstOrDefault();

                #region 商品规格价格

                var productSpecExpenses = context.ProductSpecExpensesDB.Where(x => x.MallID == product.MallID && x.ProductID == product.ID && x.ProductSpecID == productSpec.ID && x.Status == Status.Normal).FirstOrDefault();

                if (productSpecExpenses == null)
                {
                    productSpecExpenses = new ProductSpecExpenses()
                    {
                        Creator = importTask.Creator,
                        CreatorID = importTask.CreatorID,
                        Updator = importTask.Updator,
                        UpdatorID = importTask.UpdatorID,
                        ProductID = product.ID,
                        MallID = product.MallID,
                        ExpensesType = Enum.ExpensesType.Cash,
                        CostPrice = Convert.ToDecimal(skuInfo.distributionPrice),
                        //MarketPrice = marketPrice,不设置，支持编辑
                        SumPrice = raisedSkuPrice,
                        Price = raisedSkuPrice,
                        Points = 0,
                        ProductSpecID = productSpec.ID,
                    };

                    context.ProductSpecExpensesDB.Add(productSpecExpenses);
                }

                #endregion

                context.SaveChanges();

                return new Tuple<long, bool, string>(product.ID, true, "");
            }
        }

        #endregion

        /// <summary>
        /// 更新失败得skuList
        /// </summary>
        /// <param name="failedSkuList"></param>
        /// <param name="skuID"></param>
        /// <param name="isFailed"></param>
        /// <param name="failReason"></param>
        public void UpdateFailedSkuList(List<FailedSku> failedSkuList, string skuID, bool isFailed, string failReason)
        {
            var failedSkuIDs = failedSkuList.Select(x => x.SkuID).ToList();

            if (isFailed == false)
            {
                if (failedSkuIDs.Contains(skuID))
                {
                    var existSku = failedSkuList.Where(x => x.SkuID == skuID).FirstOrDefault();
                    failedSkuList.Remove(existSku);
                }
            }
            else
            {
                if (failedSkuIDs.Contains(skuID) && string.IsNullOrEmpty(skuID) == false)
                {
                    failedSkuList.ForEach(x =>
                    {
                        if (x.SkuID == skuID)
                        {
                            x.FailReason = failReason;
                        }
                    });
                }
                else
                {
                    failedSkuList.Add(new FailedSku()
                    {
                        SkuID = skuID,
                        FailReason = failReason,
                    });
                }
            }
        }

        /// <summary>
        /// 当导入的商品没有规格时，将新增一个默认属性值
        /// </summary>
        /// <param name="importTask"></param>
        /// <param name="product"></param>
        /// <returns></returns>
        public ProductProperty AddOneDefaultProperty(JDProductImportTask importTask, Product product, string propertyName = "规格")
        {
            ProductProperty productProperty = new ProductProperty()
            {
                Creator = importTask.Creator,
                CreatorID = importTask.CreatorID,
                Updator = importTask.Updator,
                UpdatorID = importTask.UpdatorID,
                ProductID = product.ID,
                Name = propertyName,
            };

            return productProperty;
        }

        /// <summary>
        /// 当导入的商品没有规格时，将新增一个默认属性值
        /// </summary>
        /// <param name="importTask"></param>
        /// <param name="property"></param>
        /// <param name="productId"></param>
        /// <param name="skuImg"></param>
        /// <returns></returns>
        public ProductPropertyValue AddOneDefaultPropertyValue(JDProductImportTask importTask, ProductProperty property, long productId, string skuImg, string pValueName = "默认")
        {
            ProductPropertyValue ProductPropertyValue = new ProductPropertyValue()
            {
                Creator = importTask.Creator,
                CreatorID = importTask.CreatorID,
                Updator = importTask.Updator,
                UpdatorID = importTask.UpdatorID,
                Name = pValueName,
                ProductPropertyID = property.ID,
                ProductPropertyName = property.Name,
                ImgUrl = skuImg,
                ProductID = productId,
                IsSale = true
            };

            return ProductPropertyValue;
        }
    }
}
