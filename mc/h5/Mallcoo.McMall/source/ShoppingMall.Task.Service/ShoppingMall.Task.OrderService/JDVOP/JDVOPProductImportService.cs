using Mallcoo.Lib.Enum;
using Mc.HF.ContractModels;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP
{
    /// <summary>
    /// 导入JDVOP商品
    /// </summary>
    public class JDVOPProductImportService
    {
        #region GetInstance
        private static Lazy<JDVOPProductImportService> _instance = new Lazy<JDVOPProductImportService>(() => new JDVOPProductImportService());
        public static JDVOPProductImportService GetInstance => _instance.Value;
        #endregion


        #region 仓储
        private JDProductImportTaskRepository JDProductImportTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<JDProductImportTaskRepository>();

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep => MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();

        private ProductCategoryMapRepository ProductCategoryMapRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductCategoryMapRepository>();

        private PhotoRepository PhotoRepo => MongoDB.Repository.RepositoryContainer.Resolve<PhotoRepository>();

        private SuitShopRepository SuitShopRep => MongoDB.Repository.RepositoryContainer.Resolve<SuitShopRepository>();

        private ProductExpandRepository productExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductExpandRepository>();
        #endregion



        private const string firstPropertyDefaultName = "规格一";
        private const string secondPropertyDefaultName = "规格二";

        /// <summary>
        /// 日志描述前缀
        /// </summary>
        private const string LOGINFO_PREFIX_DESC = "[JDVOP商品导入]ImportProduct：";

        /// <summary>
        /// 第三方商品导入
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> ImportProduct()
        {
            JDProductImportTask findOneImportTask = JDProductImportTaskRep.GetOneToProcess(Enum.ProductSource3TP.JDVOP);
            if (findOneImportTask == null) return JobResponse.Ok(null, "未获取到待处理任务");
            JDProductImportTaskRep.UpdateTaskProcessing(findOneImportTask.ID);
            string traceId = Loger.GetInstance.GetTraceId();
            Loger.GetInstance.LogInfo($"{LOGINFO_PREFIX_DESC}{findOneImportTask.ID}", traceId);
            Import(findOneImportTask, traceId);

            return JobResponse.Ok(null, "处理结束");
        }


        /// <summary>
        /// JDVOP 商品导入
        /// </summary>
        /// <param name="task"></param>
        /// <param name="traceId"></param>
        /// <returns></returns>
        public void Import(JDProductImportTask task, string traceId)
        {
            if (task == null || (task.ImportJDProductStatus != Enum.ImportJDProductStatus.Created && task.ImportJDProductStatus != Enum.ImportJDProductStatus.Failed) || task.ExcuteCount > 3 || task.ProductSource3TP != Enum.ProductSource3TP.JDVOP)
            {
                Loger.GetInstance.LogInfo($"{LOGINFO_PREFIX_DESC}任务状态不可执行", traceId);
                return;
            }

            //获取调价比例 JDVOP不做调价处理
            //double raiseRate = ThirdPartyProductRateRep.GetByChannelID(task.ChannelID);
            //Loger.GetInstance.LogInfo($"{LOGINFO_PREFIX_DESC}当前调价比例为-{0}", traceId);
            //导入公共商品库
            var tuple = ImportPCL(task, traceId);
            Product product = tuple.Item1;
            if (product != null)
            {
                //先将任务执行成功，是因为目前VOP的任务执行失败后重试会有问题（不支持重试）
                JDProductImportTaskRep.SetImportStatus(task.ID, null);
                Loger.GetInstance.LogInfo($"{LOGINFO_PREFIX_DESC}同步到商场-{product.ID}", traceId);
                //同步到各个商场
                SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
            }
            else
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}导入失败", traceId);
                JDProductImportTaskRep.SetImportStatus(task.ID, new List<FailedSku>() { new FailedSku() { SkuID = task.skuIDList.First(), FailReason = "导入失败" } }, tuple.Item2);
            }


        }

        /// <summary>
        /// 导入公共商品库
        /// </summary>
        /// <param name="task"></param>
        /// <param name="traceId"></param>
        /// <returns></returns>
        private Tuple<Product, string> ImportPCL(JDProductImportTask task, string traceId)
        {
            string skuId = task.skuIDList.FirstOrDefault();
            Loger.GetInstance.LogInfo($"{LOGINFO_PREFIX_DESC}当前到商品code-{skuId}", traceId);
            //获取JDVOP商品详情
            var res = JDVOPService.GetInstance.GetSkuDetailInfo(task.MallID, skuId);
            if (!res.Success)
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}获取JDVOP接口失败-{res.ResultMessage}", traceId);
                return new Tuple<Product, string>(null, $"{LOGINFO_PREFIX_DESC}获取JDVOP接口失败-{res.ResultMessage}");
            }
            //获取商品售价
            JDVOPRpcResult<List<GetSellPriceGoodsModel>> sellPriceResult = JDVOPService.GetInstance.GetSellPrice(task.MallID, new List<string>() { skuId });
            if (!sellPriceResult.Success)
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}获取JDVOP接口失败-{sellPriceResult.ResultMessage}", traceId);
                return new Tuple<Product, string>(null, $"{LOGINFO_PREFIX_DESC}获取JDVOP接口失败-{sellPriceResult.ResultMessage}");
            }

            //获取商品图片
            JDVOPRpcResult<List<GetSkuImageGoodsModel>> skuImageResult = JDVOPService.GetInstance.GetSkuImageList(task.MallID, new List<string>() { skuId });
            if (!skuImageResult.Success)
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}获取JDVOP接口失败-{skuImageResult.ResultMessage}", traceId);
                return new Tuple<Product, string>(null, $"{LOGINFO_PREFIX_DESC}获取JDVOP接口失败-{skuImageResult.ResultMessage}");
            }

            #region 由兄弟sku，查询已导入的商品信息，用于兄弟sku合并
            Tuple<bool, Product> getProductTuple = GetProduct(skuId, traceId);
            if (getProductTuple.Item1 == false)
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}获取兄弟sku接口调用失败", traceId);
                return new Tuple<Product, string>(null, $"{LOGINFO_PREFIX_DESC}获取兄弟sku接口调用失败");
            }
            #endregion

            try
            {
                //落库
                Product product = SaveData(res.Result, sellPriceResult.Result.FirstOrDefault(), skuImageResult.Result.FirstOrDefault(), getProductTuple.Item2, task, traceId);
                return new Tuple<Product, string>(product, $"导入成功"); ;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}保存商品失败-{ex.Message}", traceId);
                return new Tuple<Product, string>(null, $"{LOGINFO_PREFIX_DESC}保存商品失败-{ex.Message}");
            }
        }


        /// <summary>
        /// 获取已导入的兄弟sku关联的product
        /// </summary>
        /// <param name="skuId"></param>
        /// <returns></returns>
        private Tuple<bool, Product> GetProduct(string skuId, string traceId)
        {
            //获取其对应的兄弟商品集合
            JDVOPRpcResult<List<GetSimilarSkuGoodsModel>> similarSkuResult = JDVOPService.GetInstance.GetSimilarSkuList(0, skuId);
            if (!similarSkuResult.Success)
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}获取JDVOP接口失败-{similarSkuResult.ResultMessage}", traceId);
                return new Tuple<bool, Product>(false, null);
            }
            if (similarSkuResult.Result == null || similarSkuResult.Result.Count == 0)
            {
                Loger.GetInstance.LogInfo($"{LOGINFO_PREFIX_DESC}未获取到任何兄弟商品-{similarSkuResult.ResultMessage}", traceId);
                return new Tuple<bool, Product>(true, null);
            }
            List<string> brotherSkuIDList = new List<string>();
            foreach (GetSimilarSkuGoodsModel similarModel in similarSkuResult.Result)
            {
                brotherSkuIDList.AddRange(similarModel.SaleLabelMap.Values.SelectMany(x => x.SkuIdSet));
            }

            Product product = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                var importedProductSpecList = work.context.ProductSpecDB.Where(x => x.ProductSource3TP == ProductSource3TP.JDVOP && brotherSkuIDList.Contains(x.Code) && x.Status == Status.Normal).ToList();

                if (importedProductSpecList.Count() > 0)
                {
                    var productID = importedProductSpecList.FirstOrDefault().ProductID;

                    product = work.context.ProductDB.FirstOrDefault(t => t.ID == productID);
                }
            }

            return new Tuple<bool, Product>(true, product);
        }

        private Product SaveData(GetSkuPoolInfoGoodsModel data, GetSellPriceGoodsModel priceModel, GetSkuImageGoodsModel skuImageModel
            , Product existsProduct, JDProductImportTask task, string traceId)
        {
            double raiseRate = ThirdPartyProductRateRep.GetByChannelID(task.ChannelID);//获取调价比例

            using (UnitOfWork work = new UnitOfWork())
            {
                bool isFirstSku = false;

                Product product = null;

                //JDVOP
                var raisedSkuPrice = decimal.Parse(priceModel.SalePrice) * (1 + (decimal)raiseRate / 100);
                var marketPrice = decimal.Parse(priceModel?.MarketPrice ?? "0");
                if (existsProduct == null)
                {
                    isFirstSku = true;//第一条sku为该product的默认sku

                    //Product
                    product = AddProduct(work, data, raisedSkuPrice, marketPrice, task);

                    // 商品属性
                    var propertys = AddProperty(work, data, product.ID, task);

                    //商品描述
                    AddDescription(work, data, product.ID, task);

                    //商品分组
                    AddProductCategoryMap(product, task);
                }
                else
                {
                    product = existsProduct;
                }

                Tuple<List<ProductProperty>, List<ProductPropertyValue>> getPropertyAndCheckTup = GetPropertyAndCheck(data, traceId, work, isFirstSku, product);
                if (getPropertyAndCheckTup == null) { return null; }
                //添加商品图片
                string imgUrl = AddProductPhoto(skuImageModel, product.ID, task, isFirstSku);

                //添加商品属性值
                var addPropertyValueList = AddPropertyValue(work, data, getPropertyAndCheckTup.Item1, getPropertyAndCheckTup.Item2, product.ID, task, imgUrl);

                //添加商品规格
                List<ProductPropertyValue> newPropertyValueList = new List<ProductPropertyValue>();
                newPropertyValueList.AddRange(getPropertyAndCheckTup.Item2);
                newPropertyValueList.AddRange(addPropertyValueList);
                var productSpec = AddProductSpec(work, data, getPropertyAndCheckTup.Item1, newPropertyValueList, product, task, isFirstSku);

                //添加商品规格价格
                AddProductSpecExpenses(work, priceModel, productSpec, raisedSkuPrice, product, task);

                work.Save();

                AddProductExpand(product, data);

                return product;
            }
        }

        /// <summary>
        /// 获取商品在数据库中的已有属性以及对其做相关校验
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traceId"></param>
        /// <param name="work"></param>
        /// <param name="isFirstSku"></param>
        /// <param name="product"></param>
        /// <returns></returns>
        private Tuple<List<ProductProperty>, List<ProductPropertyValue>> GetPropertyAndCheck(GetSkuPoolInfoGoodsModel data, string traceId, UnitOfWork work, bool isFirstSku, Product product)
        {
            #region 需要校验当前导入sku的属性与由兄弟sku导入的商品属性数量是否一致，如果不一致，不支持导入
            var properties = work.context.ProductPropertyDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();
            var propertyValues = work.context.ProductPropertyValueDB.Where(x => x.ProductID == product.ID && x.Status == Status.Normal).ToList();
            if (isFirstSku == false)
            {
                var expectPropertyCount = 1;
                if (!string.IsNullOrEmpty(data.Color) && !string.IsNullOrEmpty(data.Size))
                {
                    expectPropertyCount = 2;
                }
                if (expectPropertyCount != properties.Count)
                {
                    Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}sku所拥有属性与已导入spu的属性不一致", traceId);
                    return null;
                }
            }

            #region  如果已存在该skuID对应的规格，则不作处理
            var productSpec = work.context.ProductSpecDB.Where(x => x.ProductID == product.ID && x.Code == data.SkuId.ToString() && x.Status == Mallcoo.Lib.Enum.Status.Normal).FirstOrDefault();
            if (productSpec != null)
            {
                Loger.GetInstance.LogError($"{LOGINFO_PREFIX_DESC}已存在该skuID对应的规格，不作处理", traceId);
                return null;
            }
            #endregion

            #endregion

            return new Tuple<List<ProductProperty>, List<ProductPropertyValue>>(properties, propertyValues);
        }

        /// <summary>
        /// 保存商品拓展信息
        /// </summary>
        /// <param name="product"></param>
        /// <param name="data"></param>
        private void AddProductExpand(Product product, GetSkuPoolInfoGoodsModel data)
        {
            productExpandRep.Insert(new ProductExpand
            {
                MallId = product.MallID,
                ShopId = product.ShopID,
                ProductId = product.ID,
                StartNum = data.LowestBuy,
                OpenedPreSaleCount = false,
                PreSaleCount = 0,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Creator = product.Creator,
                CreatorID = product.CreatorID,
                Updator = product.Updator,
                UpdatorID = product.UpdatorID,
                Tax=Convert.ToDecimal(string.IsNullOrWhiteSpace(data.TaxRatePercentage)?"0":data.TaxRatePercentage),
                TaxCategoryCode=data.TaxCode
            });
        }

        /// <summary>
        /// 添加商品规格价格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="productSpec"></param>
        /// <param name="raisedSkuPrice"></param>
        /// <param name="product"></param>
        /// <param name="task"></param>
        private void AddProductSpecExpenses(UnitOfWork work, GetSellPriceGoodsModel priceModel, ProductSpec productSpec, decimal raisedSkuPrice, Product product, JDProductImportTask task)
        {
            var productSpecExpenses = work.context.ProductSpecExpensesDB.Where(x => x.MallID == product.MallID && x.ProductID == product.ID && x.ProductSpecID == productSpec.ID && x.Status == Status.Normal).FirstOrDefault();
            if (productSpecExpenses != null)
            {
                return;
            }

            productSpecExpenses = new ProductSpecExpenses()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ExpensesType = Enum.ExpensesType.Cash,
                CostPrice = Convert.ToDecimal(priceModel.SalePrice),
                MarketPrice = Convert.ToDecimal(priceModel.MarketPrice),
                SumPrice = raisedSkuPrice,
                Price = raisedSkuPrice,
                Points = 0,
                ProductSpecID = productSpec.ID,
            };
            work.ProductSpecExpenses.Insert(productSpecExpenses);
            work.Save();

        }

        /// <summary>
        /// 添加商品规格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="properties"></param>
        /// <param name="propertyValues"></param>
        /// <param name="product"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private ProductSpec AddProductSpec(UnitOfWork work, GetSkuPoolInfoGoodsModel data, List<ProductProperty> properties, List<ProductPropertyValue> propertyValues
            , Product product, JDProductImportTask task, bool isFirstSku)
        {
            ///因为目前没有sku得属性值，默认关联全部
            var propertyIds = properties.Select(x => x.ID).ToList();
            var propertyNames = properties.Select(x => x.Name).ToList();

            ///目前默认商品属性的维度为2，并且sku对应的属性值分别放在color和size字段中
            var skuPropertyValuesList = new List<ProductPropertyValue>();
            if (propertyValues.FirstOrDefault(x => x.Name == "默认") != null)
            {
                skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == "默认"));
            }
            if (propertyValues.FirstOrDefault(x => x.Name == data.Color) != null)
            {
                skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == data.Color));
            }
            if (propertyValues.FirstOrDefault(x => x.Name == data.Size) != null)
            {
                skuPropertyValuesList.Add(propertyValues.FirstOrDefault(x => x.Name == data.Size));
            }

            var propertyValueIds = skuPropertyValuesList.Select(x => x.ID).ToList();
            var propertyValueNames = skuPropertyValuesList.Select(x => x.Name).ToList();

            var productSpec = new ProductSpec()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ShopID = product.ShopID,
                Code = data.SkuId.ToString(),
                ProductSource3TP = ProductSource3TP.JDVOP,
                SkuGroupCode = task.SkuGroupCode,
                SaleCount = 0,
                IsDefault = isFirstSku,
                IsSale = data.SkuState == 1,
                PropertyIds = string.Join(",", propertyIds),
                PropertyNames = string.Join(",", propertyNames),
                PropertyValueNames = string.Join(",", propertyValueNames),
                PropertyValueIds = string.Join(",", propertyValueIds),
                StoreCount = 500, //实际库存是根据区域来的，所以此处固定为 500
            };
            work.ProductSpec.Insert(productSpec);
            work.Save();
            return productSpec;
        }

        /// <summary>
        /// 商品规格属性值
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="propertyList"></param>
        /// <param name="productId"></param>
        /// <param name="task"></param>
        /// <param name="skuImg"></param>
        private List<ProductPropertyValue> AddPropertyValue(UnitOfWork work, GetSkuPoolInfoGoodsModel data, List<ProductProperty> propertyList
            , List<ProductPropertyValue> propertyValueList, long productId, JDProductImportTask task, string skuImg)
        {
            List<ProductPropertyValue> productPropertyValueList = new List<ProductPropertyValue>();
            if (string.IsNullOrEmpty(data.Color) && string.IsNullOrEmpty(data.Size))
            {
                //如果不存在color和size，则添加一个默认属性值
                productPropertyValueList.Add(GetPropertyValue(productId, task, propertyList[0], skuImg, "默认"));
            }

            if (!string.IsNullOrEmpty(data.Color))
            {
                var property1 = propertyList.Where(x => x.Name == firstPropertyDefaultName).FirstOrDefault();

                string valueName = data.Color;
                var propertyValue = propertyValueList.Where(x => x.Name == valueName).FirstOrDefault();
                if (propertyValue == null)
                {
                    productPropertyValueList.Add(GetPropertyValue(productId, task, property1, skuImg, valueName));
                }
            }
            if (!string.IsNullOrEmpty(data.Size))
            {
                var property2 = propertyList.Where(x => x.Name == secondPropertyDefaultName).FirstOrDefault();

                string valueName = data.Size;
                var propertyValue = propertyValueList.Where(x => x.Name == valueName).FirstOrDefault();
                if (propertyValue == null)
                {
                    productPropertyValueList.Add(GetPropertyValue(productId, task, property2, skuImg, valueName));
                }
            }

            if (productPropertyValueList.Count == 0)
            {
                return productPropertyValueList;
            }

            work.ProductPropertyValueRep.InsertBatch(productPropertyValueList);
            work.Save();
            return productPropertyValueList;
        }

        private static ProductPropertyValue GetPropertyValue(long productId, JDProductImportTask task, ProductProperty property, string skuImg, string name)
        {
            return new ProductPropertyValue()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                Name = name,
                ProductPropertyID = property.ID,
                ProductPropertyName = property.Name,
                ImgUrl = skuImg,
                ProductID = productId,
                IsSale = true
            };
        }

        /// <summary>
        /// 添加商品图片
        /// </summary>
        /// <param name="skuImageModel"></param>
        /// <param name="productId"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private string AddProductPhoto(GetSkuImageGoodsModel skuImageModel, long productId, JDProductImportTask task, bool isFirstSku)
        {
            string defaultSkuImg = "mc/ad/f0/dd/48-a7a4-4d80-8080-d98456d8e8aa.png";

            if (skuImageModel == null || skuImageModel.SkuImageList == null || skuImageModel.SkuImageList.Count == 0)
            {
                return defaultSkuImg;
            }

            var photpRepoList = PhotoRepo.GetList(x => x.RID == productId && x.Type == PhotoType.ProductPhoto);
            int photoCount = photpRepoList.Count;

            List<SkuImageItemGoodsModel> usableImageModelList = skuImageModel.SkuImageList.Where(x => x.IsPrimary != 1 && x.Yn == 1).ToList();
            //防止仅有一张图片
            if (usableImageModelList.Count == 0)
            {
                usableImageModelList = skuImageModel.SkuImageList.Where(x => x.Yn == 1).ToList();
            }
            string path = usableImageModelList.FirstOrDefault()?.ShortPath ?? "";
            if (string.IsNullOrEmpty(path)) { return defaultSkuImg; }
            List<Photo> photos = new List<Photo>();
            foreach (var item in usableImageModelList)
            {
                if (photos.Count > 5)
                {
                    break;
                }
                UploadImgResquest uploadImgResquest = new UploadImgResquest()
                {
                    pid = $"{JDVOPConstant.IMAGE_BASE_URL}{JDVOPConstant.IMAGE_BASE_URL_N4}/{JDVOPConstant.IMAGE_BASE_URL_PRODUCT_IMAGE}{item.ShortPath}",
                    folder = "mc",
                    type = 2,
                };
                var uploadImgResponse = UploadImgService.GetInstance.InvokeUploadImgAPI<UploadImgResponse>(uploadImgResquest);

                if (uploadImgResponse.err == null)
                {
                    defaultSkuImg = "mc/" + uploadImgResponse.filePath;
                    photos.Add(new Photo()
                    {
                        IsDefault = isFirstSku,
                        Rank = 1,
                        Type = Enum.PhotoType.ProductPhoto,
                        Url = defaultSkuImg,
                        RID = productId
                    });
                    if (isFirstSku) { isFirstSku = false; }
                    if (photoCount >= 5) { break; }
                }

            }
            if (photos.Count == 0)
            {
                photos.Add(new Photo()
                {
                    IsDefault = isFirstSku,
                    Rank = 1,
                    Type = PhotoType.ProductPhoto,
                    Url = defaultSkuImg,
                    RID = productId
                });
            }
            else if (photos.Count > 1)
            {
                photos.FirstOrDefault().IsDefault = true;
            }
            else if (photos.Count == 1)
            {
                photos.FirstOrDefault().IsDefault = true;
            }
            PhotoRepo.InsertBatch(photos);

            return photos.FirstOrDefault().Url;
        }

        private void AddProductCategoryMap(Product product, JDProductImportTask task)
        {
            ProductCategoryMapRep.Insert(new ProductCategoryMap()
            {
                ProductID = product.ID,
                MallID = product.MallID,
                ProductSource = product.ProductSource,
                IsDisplayOnList = true,
                CustomerCategoryIDList = task.ProductCategoryMapList
            });
        }

        /// <summary>
        /// 商品描述
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="productId"></param>
        /// <param name="task"></param>
        private void AddDescription(UnitOfWork work, GetSkuPoolInfoGoodsModel data, long productId, JDProductImportTask task)
        {
            var productDesc = new ProductDesc();
            productDesc.Creator = task.Creator;
            productDesc.CreatorID = task.CreatorID;
            productDesc.Updator = task.Updator;
            //productDesc.Desc = data.WarrantDesc;
            productDesc.Desc = CommonUtil.rebuildJDDesc(data.Introduce);
            productDesc.ProductID = productId;
            work.ProductDescRep.Insert(productDesc);
            work.Save();
        }

        /// <summary>
        /// 商品属性
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="productId"></param>
        /// <param name="task"></param>
        private List<ProductProperty> AddProperty(UnitOfWork work, GetSkuPoolInfoGoodsModel data, long productId, JDProductImportTask task)
        {
            List<ProductProperty> productPropertyList = new List<ProductProperty>();
            //仅当处理第一个sku的时候，会按照第一个sku的color 和 size是否有值，来建立属性。后续的兄弟sku如果color和size不符合，将不支持导入
            //1. 如果没有商品属性color和size，则默认添加一个商品属性:规格一
            if (string.IsNullOrEmpty(data.Color) && string.IsNullOrEmpty(data.Size))
            {
                productPropertyList.Add(GetProductProperty(productId, task, firstPropertyDefaultName));
            }
            else
            {
                //2. 如果color有值，则添加属性：规格一
                if (!string.IsNullOrEmpty(data.Color))
                {
                    productPropertyList.Add(GetProductProperty(productId, task, firstPropertyDefaultName));
                }
                //3. 如果size有值，则添加属性：规格二
                if (!string.IsNullOrEmpty(data.Size))
                {
                    productPropertyList.Add(GetProductProperty(productId, task, secondPropertyDefaultName));
                }
            }
            work.ProductPropertyRep.InsertBatch(productPropertyList);
            work.Save();
            return productPropertyList;
        }

        private ProductProperty GetProductProperty(long productId, JDProductImportTask task, string name)
        {
            ProductProperty productProperty = new ProductProperty()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = productId,
                Name = name,
            };
            return productProperty;
        }

        /// <summary>
        /// 添加商品
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="raisedSkuPrice"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private Product AddProduct(UnitOfWork work, GetSkuPoolInfoGoodsModel data, decimal raisedSkuPrice, decimal marketPrice, JDProductImportTask task)
        {
            string name = data.SpuName.Length >= 100 ? data.SpuName.Substring(0, 99) : data.SpuName;
            var product = new Product();
            product.Creator = task.Creator;
            product.CreatorID = task.CreatorID;
            product.Updator = task.Updator;
            product.UpdatorID = task.UpdatorID;
            product.ProductSource = ProductSource.PublicProduct;
            product.ProductSource3TP = ProductSource3TP.JDVOP;
            product.MallID = 0;
            product.ShopID = WebConfig.VirtulShopID;
            product.ChannelID = task.ChannelID;
            product.DeliverTemplateID = task.DeliverTemplateID;
            product.DeliverType = DeliverType.Logistics;
            product.Name = name;
            product.MarketPrice = marketPrice;
            product.Code = data.SpuId.ToString();
            product.Price = raisedSkuPrice;
            product.Bonus = 0;//默认全金额支付
            product.Unit = data.SaleUnit;
            product.StoreCount = 500; //JDVOP的库存是根据区域来的，所以此处固定 500
            product.HasQtyLimit = false;
            product.QtyLimit = 0;
            product.ExpensesType = ExpensesType.CashAndPoints;
            product.OnSaleStatus = data.SkuState == 1 ? OnSaleStatus.OnSale : OnSaleStatus.Offline;
            product.OnSaleTime = DateTime.Now;
            product.ProductPrepaidType = ProductPrepaidType.Common;
            /*product.PutawayStartTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(data.goods.uppertime / 1000));
            product.PutawayEndTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(data.goods.under_time / 1000));*/

            work.ProductRep.Insert(product);
            work.Save();

            return product;
        }
    }
}
