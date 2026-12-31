using Mc.HF.ContractModels;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Entity.ProductV2;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Response;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThridProduct
{
    /// <summary>
    /// 福禄商品导入
    /// </summary>
    public class FuluProductImportService : ThridProductImportService
    {
        #region GetInstance

        private static Lazy<FuluProductImportService> _instance = new Lazy<FuluProductImportService>(() => new FuluProductImportService());
        public static FuluProductImportService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }


        #endregion

        #region 仓储

        private FuluAccountConfigRepository fuluAccountConfigRepo => RepositoryContainer.Resolve<FuluAccountConfigRepository>();

        private ProductCategoryMapRepository ProductCategoryMapRep => RepositoryContainer.Resolve<ProductCategoryMapRepository>();

        private PhotoRepository PhotoRepo => MongoDB.Repository.RepositoryContainer.Resolve<PhotoRepository>();

        private ProductExpandRepository productExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductExpandRepository>();

        private ThirdPartyProductRateRepository ThirdPartyProductRateRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();
            }
        }

        #endregion


        //商品图片，默认图片
        private string _SkuImg = "mc/64/wb/cc/79-6362-415f-9d6a-1b47c15e1138.png";

        /// <summary>
        /// 福禄商品导入
        /// </summary>
        /// <param name="task"></param>
        /// <param name="tradeId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override async Task<JobResponse<string>> Import(JDProductImportTask task, string tradeId)
        {
            if (task == null || (task.ImportJDProductStatus != Enum.ImportJDProductStatus.Created && task.ImportJDProductStatus != Enum.ImportJDProductStatus.Failed) || task.ExcuteCount > 3 || task.ProductSource3TP != Enum.ProductSource3TP.Fulu)
            {
                Loger.GetInstance.LogInfo($"[福禄商品导入]ImportProduct：任务状态不可执行", tradeId);
                return JobResponse<string>.Bad($"[福禄商品导入]ImportProduct：任务状态不可执行");
            }
            Loger.GetInstance.LogInfo($"[福禄商品导入]ImportProduct：{task.ID}", tradeId);

            //判断当前商品是否存在
            bool isImported = CheckImported(task);
            if (isImported)
            {
                Loger.GetInstance.LogInfo($"[福禄商品导入]ImportProduct：当前商品已导入-{JsonConvert.SerializeObject(task)}", tradeId);
                UpdateTask(task, true);
                return JobResponse<string>.Ok($"[福禄商品导入]ImportProduct：当前商品已导入"); ;
            }
            var res = await SaveProduct(task, tradeId);
            UpdateTask(task, res.Code == 1, res.Message);
            return res;

        }

        /// <summary>
        /// 保存商品
        /// </summary>
        /// <param name="task"></param>
        /// <param name="tradeId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task<JobResponse<string>> SaveProduct(JDProductImportTask task, string tradeId)
        {
            string productId = task.skuIDList.FirstOrDefault();
            var config = fuluAccountConfigRepo.GetByMallId(task.MallID);
            if (config == null)
            {
                return JobResponse<string>.Bad("福禄账号未配置");
            }
            var res = await FuluGetProductDetailService.GetInstance.Execute(new FuluGetProductDetailRequest
            {
                productId = Convert.ToInt64(productId)
            }, config, task.MallID, productId);
            if (!res.IsSuccess())
            {
                return JobResponse<string>.Bad("获取福禄商品详情失败：" + res.msg);
            }



            var data = res.data;
            Product product;

            //获取调整后的价格
            decimal raisedSkuPrice = GetRaisedSkuPrice(task.MallID, task.ChannelID, data.purchasePrice);

            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //1、添加商品 Product
                    product = AddProduct(work, data, task, raisedSkuPrice);
                    //2、添加商品属性
                    ProductProperty productProperty = AddProductProperty(work, task, product, "规格");
                    //3、添加属性值
                    ProductPropertyValue productPropertyValue = AddProductPropertyValue(work, task, productProperty, product.ID, "", "默认");
                    //4、添加规格
                    ProductSpec productSpec = AddProductSpec(work, task, product, data, productProperty, productPropertyValue);
                    //5、添加规格价格
                    ProductSpecExpenses productSpecExpenses = AddProductSpecExpenses(work, task, data, product, productSpec, raisedSkuPrice);
                    //6、添加商品描述
                    AddProductDesc(work, task, data, product);

                    //7、添加商品渠道（暂无渠道）

                    //8、添加商品分组
                    AddProductCategory(product, task);

                    //9、保存商品图片
                    AddProductImg(product, _SkuImg);

                    //10、添加商品拓展信息
                    AddProductExpand(task, product, data);
                }
            }
            catch (Exception ex)
            {

                return JobResponse<string>.Bad("福禄商品导入失败：" + ex.Message);
            }

            #region 3.同步到各个商场
            if (product != null)
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //同步到各个商场
                    SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
                }
            }

            #endregion

            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 获取调整后的价格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="channelID"></param>
        /// <param name="price"></param>
        /// <returns></returns>
        public decimal GetRaisedSkuPrice(long mallID, long channelID, string price)
        {
            //获取调价比例（公共层同步使用）
            double raiseRate = ThirdPartyProductRateRep.GetByChannelID(channelID);

            decimal raisedSkuPrice;
            if (mallID > 0)
            {
                //商场层导入
                raisedSkuPrice = Convert.ToDecimal(price);
            }
            else
            {
                //公共层导入（供货价需要按调价比例上浮）
                raisedSkuPrice = Convert.ToDecimal(price) * (1 + (decimal)raiseRate / 100);
            }

            return raisedSkuPrice;
        }

        /// <summary>
        /// 保存商品拓展信息
        /// </summary>
        /// <param name="task"></param>
        /// <param name="product"></param>
        /// <param name="data"></param>
        private void AddProductExpand(JDProductImportTask task, Product product, FuluGetProductDetailModel data)
        {
            var expand = productExpandRep.Get(x => x.ProductId == product.ID);
            if (expand != null) { return; }
            productExpandRep.Insert(new ProductExpand
            {
                MallId = product.MallID,
                ShopId = product.ShopID,
                ProductId = product.ID,
                ThirdProductTemplateID = data.templateId,
                ThirdProductType = data.productType,
                OpenedPreSaleCount = false,
                PreSaleCount = 0,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Creator,
                UpdatorID = task.CreatorID
            });
        }

        /// <summary>
        /// 保存商品图片
        /// </summary>
        /// <param name="product"></param>
        /// <param name="skuImg"></param>
        private void AddProductImg(Product product, string skuImg)
        {
            var photpRepoList = PhotoRepo.GetList(x => x.RID == product.ID && x.Type == PhotoType.ProductPhoto);
            if (photpRepoList.Count > 0)
            {
                return;
            }
            var maxRank = photpRepoList != null && photpRepoList.Count > 0 ? photpRepoList.Max(x => x.Rank) : 1;
            PhotoRepo.Insert(new Photo()
            {
                IsDefault = true,
                Rank = maxRank + 1,
                Type = Enum.PhotoType.ProductPhoto,
                Url = skuImg,
                RID = product.ID
            });
        }

        /// <summary>
        /// 保存商品分类
        /// </summary>
        /// <param name="product"></param>
        /// <param name="task"></param>
        private void AddProductCategory(Product product, JDProductImportTask task)
        {
            var info = ProductCategoryMapRep.Get(x => x.ProductID == product.ID);
            if (info != null) { return; }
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
        /// 保存商品详情
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <param name="data"></param>
        /// <param name="product"></param>
        private void AddProductDesc(UnitOfWork work, JDProductImportTask task, FuluGetProductDetailModel data, Product product)
        {
            var desc = work.ProductDescRep.Get(x => x.ProductID == product.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (desc != null)
            {
                return;
            }

            work.ProductDescRep.Insert(new ProductDesc()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                Desc = "",//暂无可用商品需要客户自己编辑
                ProductID = product.ID,
            });
            work.Save();
        }

        /// <summary>
        /// 保存商品价格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <param name="data"></param>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="raisedSkuPrice"></param>
        /// <returns></returns>
        private ProductSpecExpenses AddProductSpecExpenses(UnitOfWork work, JDProductImportTask task, FuluGetProductDetailModel data, Product product
            , ProductSpec productSpec, decimal raisedSkuPrice)
        {
            ProductSpecExpenses productSpecExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == productSpec.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (productSpecExpenses != null)
            {
                return productSpecExpenses;
            }
            productSpecExpenses = new ProductSpecExpenses()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ExpensesType = Enum.ExpensesType.CashAndPoints,
                MarketPrice = Convert.ToDecimal(data.faceValue),
                CostPrice = Convert.ToDecimal(data.purchasePrice),
                SumPrice = raisedSkuPrice,
                Price = raisedSkuPrice,
                Points = 0,
                ProductSpecID = productSpec.ID,
            };
            work.ProductSpecExpenses.Insert(productSpecExpenses);
            work.Save();
            return productSpecExpenses;
        }

        /// <summary>
        /// 保存商品规格信息
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <param name="product"></param>
        /// <param name="data"></param>
        /// <param name="productProperty"></param>
        /// <param name="productPropertyValue"></param>
        /// <returns></returns>
        private ProductSpec AddProductSpec(UnitOfWork work, JDProductImportTask task, Product product, FuluGetProductDetailModel data, ProductProperty productProperty, ProductPropertyValue productPropertyValue)
        {
            ProductSpec productSpec = work.ProductSpec.Get(x => x.ProductID == product.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (productSpec != null)
            {
                return productSpec;
            }
            productSpec = new ProductSpec()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ShopID = product.ShopID,
                Code = data.productId.ToString(),
                ProductSource3TP = ProductSource3TP.Fulu,
                SkuGroupCode = task.SkuGroupCode,
                SaleCount = 0,
                IsDefault = true,
                IsSale = true,
                PropertyIds = string.Join(",", productProperty.ID),
                PropertyNames = string.Join(",", productProperty.Name),
                PropertyValueNames = string.Join(",", productPropertyValue.Name),
                PropertyValueIds = string.Join(",", productPropertyValue.ID),
                StoreCount = 500,
            };
            work.ProductSpec.Insert(productSpec);
            work.Save();
            return productSpec;
        }

        /// <summary>
        /// 保存商品规格值
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <param name="productProperty"></param>
        /// <param name="productId"></param>
        /// <param name="skuImg"></param>
        /// <param name="pValueName"></param>
        /// <returns></returns>
        private ProductPropertyValue AddProductPropertyValue(UnitOfWork work, JDProductImportTask task, ProductProperty productProperty, long productId, string skuImg, string pValueName)
        {
            ProductPropertyValue ProductPropertyValue = work.ProductPropertyValueRep.Get(x => x.ProductPropertyID == productProperty.ID && x.ProductID == productId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (ProductPropertyValue != null)
            {
                return ProductPropertyValue;
            }
            ProductPropertyValue = new ProductPropertyValue()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                Name = pValueName,
                ProductPropertyID = productProperty.ID,
                ProductPropertyName = productProperty.Name,
                ImgUrl = skuImg,
                ProductID = productId,
                IsSale = true
            };
            work.ProductPropertyValueRep.Insert(ProductPropertyValue);
            work.Save();
            return ProductPropertyValue;
        }

        /// <summary>
        /// 保存商品规格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <param name="product"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        private ProductProperty AddProductProperty(UnitOfWork work, JDProductImportTask task, Product product, string propertyName)
        {
            ProductProperty productProperty = work.ProductPropertyRep.Get(x => x.ProductID == product.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (productProperty != null)
            {
                return productProperty;
            }
            productProperty = new ProductProperty()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = product.ID,
                Name = propertyName,
            };
            work.ProductPropertyRep.Insert(productProperty);
            work.Save();
            return productProperty;
        }

        /// <summary>
        /// 保存商品
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="task"></param>
        /// <param name="raisedSkuPrice"></param>
        /// <returns></returns>
        private Product AddProduct(UnitOfWork work, FuluGetProductDetailModel data, JDProductImportTask task, decimal raisedSkuPrice)
        {
            var code = data.productId.ToString();
            var product = work.ProductRep.Get(x => x.ProductSource3TP == ProductSource3TP.Fulu && x.MallID == task.MallID && x.Code == code && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (product != null)
            {
                return product;
            }

            string name = data.productName.Length >= 100 ? data.productName.Substring(0, 99) : data.productName;
            product = new Product();
            product.Creator = task.Creator;
            product.CreatorID = task.CreatorID;
            product.Updator = task.Updator;
            product.UpdatorID = task.UpdatorID;
            if (task.MallID <= 0)
            {
                product.ProductSource = ProductSource.PublicProduct;
                product.MallID = 0;
                product.ShopID = WebConfig.VirtulShopID;
            }
            else
            {
                product.ProductSource = ProductSource.ThirdPartProduct;
                product.MallID = task.MallID;
                product.ShopID = task.ShopID;
            }
            product.ProductSource3TP = ProductSource3TP.Fulu;
            product.ChannelID = task.ChannelID;
            product.DeliverTemplateID = task.DeliverTemplateID;
            product.DeliverType = DeliverType.Virtual;
            product.ProductPrepaidType = ProductPrepaidType.Virtual;
            product.ProductPlatform = ProductPlatformEnum.Fulu;
            product.Name = name;
            product.MarketPrice = Convert.ToDecimal(data.faceValue);
            product.Code = data.productId.ToString();
            product.Price = raisedSkuPrice;
            product.Bonus = 0;//默认全金额支付
            product.Unit = "件";
            product.StoreCount = 500;
            product.HasQtyLimit = false;
            product.QtyLimitType = 0;
            product.QtyLimit = 0;
            product.ExpensesType = ExpensesType.CashAndPoints;
            product.OnSaleStatus = OnSaleStatus.Offline;
            product.OnSaleTime = DateTime.Now;
            work.ProductRep.Insert(product);
            work.Save();
            return product;
        }

        /// <summary>
        /// 检查是否已导入
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool CheckImported(JDProductImportTask task)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                string code = task.skuIDList[0].ToString();
                var info = work.ProductSpec.Get(x => x.ProductSource3TP == task.ProductSource3TP && x.MallID == task.MallID && x.Code == code && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                return info != null;
            }
        }
    }
}
