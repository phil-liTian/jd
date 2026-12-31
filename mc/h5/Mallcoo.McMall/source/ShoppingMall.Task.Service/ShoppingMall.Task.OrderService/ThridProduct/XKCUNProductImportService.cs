using Mc.HF.ContractModels;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThridProduct
{

    /// <summary>
    /// 享库存商品导入
    /// </summary>
    public class XKCUNProductImportService: ThridProductImportService
    {

        #region GetInstance

        private static Lazy<XKCUNProductImportService> _instance = new Lazy<XKCUNProductImportService>(() => new XKCUNProductImportService());
        public static XKCUNProductImportService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private ThirdPartyProductRateRepository ThirdPartyProductRateRep => MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();

        private ProductCategoryMapRepository ProductCategoryMapRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductCategoryMapRepository>();

        private PhotoRepository PhotoRepo => MongoDB.Repository.RepositoryContainer.Resolve<PhotoRepository>();

        private JDProductImportTaskRepository JDProductImportTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<JDProductImportTaskRepository>();
        private SuitShopRepository SuitShopRep => MongoDB.Repository.RepositoryContainer.Resolve<SuitShopRepository>();

        private ProductExpandRepository productExpandRep=> MongoDB.Repository.RepositoryContainer.Resolve<ProductExpandRepository>();

        #endregion

        /// <summary>
        /// 享库存 商品导入
        /// </summary>
        /// <param name="task"></param>
        /// <param name="tradeId"></param>
        /// <returns></returns>
        public override async Task<JobResponse<string>> Import(JDProductImportTask task, string tradeId)
        {
            if (task == null || (task.ImportJDProductStatus != Enum.ImportJDProductStatus.Created && task.ImportJDProductStatus != Enum.ImportJDProductStatus.Failed) || task.ExcuteCount > 3 || task.ProductSource3TP != Enum.ProductSource3TP.XKCUN)
            {
                Loger.GetInstance.LogInfo($"[享库存商品导入]ImportProduct：任务状态不可执行", tradeId);
                return JobResponse<string>.Bad($"[享库存商品导入]ImportProduct：任务状态不可执行");
            }
            Loger.GetInstance.LogInfo($"[享库存商品导入]ImportProduct：{task.ID}", tradeId);
            //判断当前商品是否存在
            bool isImported = CheckImported(task);
            if (isImported)
            {
                Loger.GetInstance.LogInfo($"[享库存商品导入]ImportProduct：当前商品已导入-{JsonConvert.SerializeObject(task)}", tradeId);
                UpdateTask(task, true);
                return JobResponse<string>.Ok($"[享库存商品导入]ImportProduct：当前商品已导入"); ;
            }

            //获取调价比例 享库存不做调价处理
            //double raiseRate = ThirdPartyProductRateRep.GetByChannelID(task.ChannelID);
            Loger.GetInstance.LogInfo($"[享库存商品导入]ImportProduct：当前调价比例为-{0}", tradeId);
            //导入公共商品库
            Product product = await ImportPCL(task, tradeId);
            if (product != null)
            {
                Loger.GetInstance.LogInfo($"[享库存商品导入]ImportProduct：同步到商场-{product.ID}", tradeId);
                //同步到各个商场
                SkuSyncBusiness.GetInstance.ConductPublicProduct(product);
                UpdateTask(task, true);
            }
            else
            {
                Loger.GetInstance.LogError($"[享库存商品导入]ImportProduct：导入失败", tradeId);
                UpdateTask(task, false);
                return JobResponse<string>.Bad($"[享库存商品导入]ImportProduct：导入失败");
            }
            return JobResponse<string>.Ok("[享库存商品导入]导入成功");

        }

        /// <summary>
        /// 导入公共商品库
        /// </summary>
        /// <param name="task"></param>
        /// <param name="raiseRate"></param>
        /// <returns></returns>
        private async Task<Product> ImportPCL(JDProductImportTask task, string tradeId)
        {
            string skuId = task.skuIDList.FirstOrDefault();
            Loger.GetInstance.LogInfo($"[享库存商品导入]ImportProduct：当前到商品code-{skuId}", tradeId);
            //获取享库存商品详情
            var res = await GetProductDetailService.GetInstance.Execute(new GetProductDetailRequest { goods_id=skuId},task.MallID, skuId);
            if (res.code != 1)
            {
                Loger.GetInstance.LogError($"[享库存商品导入]ImportProduct：获取享库存接口失败-{res.msg}", tradeId);
                return null;
            }
            try
            {
                //落库
                Product product = SaveData(res.data, task);
                return product;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"[享库存商品导入]ImportProduct：保存商品失败-{ex.Message}", tradeId);
            }
            return null;

        }

        private Product SaveData(GetProductDetailDto data, JDProductImportTask task)
        {

            using (UnitOfWork work = new UnitOfWork())
            {
                //享库存商品不能上浮
                var raisedSkuPrice = data.goods_sku[0].goods_price;

                //Product
                Product product = AddProduct(work, data, raisedSkuPrice, task);

                // 商品属性
                var property = AddProperty(work, data, product.ID, task);

                //商品描述
                AddDescription(work, data, product.ID, task);

                //添加商品图片
                string imgUrl = AddProductphoto(data, product.ID, task);

                //添加商品属性值
                var propertyValue = AddPropertyValue(work, data, property, product.ID, task, imgUrl);

                //添加商品规格
                var productSpec = AddProductSpec(work, data, property, propertyValue, product, task);

                //添加商品规格价格
                AddProductSpecExpenses(work, data, productSpec, raisedSkuPrice, product, task);

                work.Save();
                //商品分组
                AddProductCategoryMap(product, task);

                AddProductExpand(product, data);

                //添加商品适用商户
                AddSuitShop(product, data, task);
                return product;
            }
        }

        /// <summary>
        /// 保存商品拓展信息
        /// </summary>
        /// <param name="product"></param>
        /// <param name="data"></param>
        private void AddProductExpand(Product product, GetProductDetailDto data)
        {
            productExpandRep.Insert(new ProductExpand
            {
                MallId=product.MallID,
                ShopId=product.ShopID,
                ProductId=product.ID,
                StartNum=data.goods.start_num,
                OpenedPreSaleCount=false,
                PreSaleCount=0,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Creator=product.Creator,
                CreatorID=product.CreatorID,
                Updator=product.Updator,
                UpdatorID=product.UpdatorID
            }) ;
        }

        /// <summary>
        /// 添加商品适用商户
        /// </summary>
        /// <param name="product"></param>
        /// <param name="data"></param>
        /// <param name="task"></param>
        private void AddSuitShop(Product product, GetProductDetailDto data, JDProductImportTask task)
        {
            List<SuitShop> suitShops = new List<SuitShop>();
            foreach (var item in data.business.store)
            {
                //string addr = item.detailed_address.Contains(item.address) ? item.detailed_address : item.address + item.detailed_address;
                if (!item.lat.HasValue || !item.lng.HasValue) {
                    continue;
                }
                string addr = item.detailed_address;
                suitShops.Add(new SuitShop
                {
                    TargetType = SuitShopType.XKCUN,
                    Address = addr,
                    Province = item.distribution_prce_str,
                    ProvinceCode = item.distribution_prce,
                    Area = item.distribution_area_str,
                    AreaCode = item.distribution_area,
                    City = item.distribution_city_str,
                    CityCode = item.distribution_city,
                    Mobile = item.mobile,
                    Name = item.name,
                    TargetId = product.ID,
                    Lat = item.lat.Value,
                    Lng = item.lng.Value,
                    CreateTime = task.CreateTime,
                    Creator = task.Creator,
                    CreatorID = task.CreatorID,
                    UpdateTime = task.CreateTime,
                    Updator = task.Creator,
                    UpdatorID = task.CreatorID,
                });
            }

            if (suitShops.Count > 0)
            {
                SuitShopRep.InsertBatch(suitShops);
            }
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
        private void AddProductSpecExpenses(UnitOfWork work, GetProductDetailDto data, ProductSpec productSpec, decimal raisedSkuPrice, Product product, JDProductImportTask task)
        {
            var productSpecExpenses = new ProductSpecExpenses()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ExpensesType = Enum.ExpensesType.Cash,
                CostPrice = data.distribution.supply_price,
                MarketPrice = data.goods_sku[0].line_price,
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
        /// <param name="property"></param>
        /// <param name="propertyValue"></param>
        /// <param name="product"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private ProductSpec AddProductSpec(UnitOfWork work, GetProductDetailDto data, ProductProperty property, ProductPropertyValue propertyValue, Product product, JDProductImportTask task)
        {
            var productSpec = new ProductSpec()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = product.ID,
                MallID = product.MallID,
                ShopID = product.ShopID,
                Code = data.goods.goods_id,
                ProductSource3TP = ProductSource3TP.XKCUN,
                SkuGroupCode = task.SkuGroupCode,
                SaleCount = 0,
                IsDefault = true,
                IsSale = true,
                PropertyIds = property.ID.ToString(),
                PropertyNames = property.Name,
                PropertyValueNames = propertyValue.Name,
                PropertyValueIds = propertyValue.ID.ToString(),
                StoreCount = data.goods_sku[0].stock_num,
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
        /// <param name="property"></param>
        /// <param name="productId"></param>
        /// <param name="task"></param>
        /// <param name="skuImg"></param>
        private ProductPropertyValue AddPropertyValue(UnitOfWork work, GetProductDetailDto data, ProductProperty property, long productId, JDProductImportTask task, string skuImg)
        {
            ProductPropertyValue ProductPropertyValue = new ProductPropertyValue()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                Name = "默认",
                ProductPropertyID = property.ID,
                ProductPropertyName = property.Name,
                ImgUrl = skuImg,
                ProductID = productId,
                IsSale = true
            };
            work.ProductPropertyValueRep.Insert(ProductPropertyValue);
            work.Save();
            return ProductPropertyValue;
        }

        /// <summary>
        /// 添加商品图片
        /// </summary>
        /// <param name="data"></param>
        /// <param name="productId"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private string AddProductphoto(GetProductDetailDto data, long productId, JDProductImportTask task)
        {
            string path = data.goods.image.FirstOrDefault()?.file_path ?? "";
            string skuImg = "mc/ad/f0/dd/48-a7a4-4d80-8080-d98456d8e8aa.png";
            if (string.IsNullOrEmpty(path)) { return skuImg; }
            List<Photo> photos = new List<Photo>();
            foreach (var item in data.goods.image)
            {
                if (photos.Count > 5)
                {
                    break;
                }
                UploadImgResquest uploadImgResquest = new UploadImgResquest()
                {
                    pid = item.file_path,
                    folder = "mc",
                    type = 2,
                };
                var uploadImgResponse = UploadImgService.GetInstance.InvokeUploadImgAPI<UploadImgResponse>(uploadImgResquest);

                if (uploadImgResponse.err == null)
                {
                    skuImg = "mc/" + uploadImgResponse.filePath;
                    photos.Add(new Photo()
                    {
                        IsDefault = false,
                        Rank = 1,
                        Type = Enum.PhotoType.ProductPhoto,
                        Url = skuImg,
                        RID = productId
                    });
                }

            }
            if (photos.Count == 0)
            {
                photos.Add(new Photo()
                {
                    IsDefault = true,
                    Rank = 1,
                    Type = Enum.PhotoType.ProductPhoto,
                    Url = skuImg,
                    RID = productId
                });
            }
            else if (photos.Count > 1)
            {//一般第一个为头图 舍去
                photos.RemoveAt(0);
                photos.FirstOrDefault().IsDefault = true;
            }
            else if (photos.Count == 1) {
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
        private void AddDescription(UnitOfWork work, GetProductDetailDto data, long productId, JDProductImportTask task)
        {
            var productDesc = new ProductDesc();
            productDesc.Creator = task.Creator;
            productDesc.CreatorID = task.CreatorID;
            productDesc.Updator = task.Updator;
            productDesc.Desc = data.goods.setmeal + data.goods.content + data.goods.by_know;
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
        private ProductProperty AddProperty(UnitOfWork work, GetProductDetailDto data, long productId, JDProductImportTask task)
        {
            ProductProperty productProperty = new ProductProperty()
            {
                Creator = task.Creator,
                CreatorID = task.CreatorID,
                Updator = task.Updator,
                UpdatorID = task.UpdatorID,
                ProductID = productId,
                Name = "规格",
            };
            work.ProductPropertyRep.Insert(productProperty);
            work.Save();
            return productProperty;
        }

        /// <summary>
        /// 添加商品
        /// </summary>
        /// <param name="work"></param>
        /// <param name="data"></param>
        /// <param name="raiseRate"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private Product AddProduct(UnitOfWork work, GetProductDetailDto data, decimal raisedSkuPrice, JDProductImportTask task)
        {
            string name = data.goods.goods_name.Length >= 100 ? data.goods.goods_name.Substring(0, 99) : data.goods.goods_name;
            var product = new Product();
            product.Creator = task.Creator;
            product.CreatorID = task.CreatorID;
            product.Updator = task.Updator;
            product.UpdatorID = task.UpdatorID;
            product.ProductSource = ProductSource.PublicProduct;
            product.ProductSource3TP = ProductSource3TP.XKCUN;
            product.MallID = 0;
            product.ShopID = WebConfig.VirtulShopID;
            product.ChannelID = task.ChannelID;
            product.DeliverTemplateID = task.DeliverTemplateID;
            product.DeliverType = DeliverType.Coupon;
            product.Name = name;
            product.MarketPrice = data.goods_sku[0].line_price;
            product.Code = task.skuIDList[0];
            product.Price = raisedSkuPrice;
            product.Bonus = 0;//默认全金额支付
            product.Unit = "件";
            product.StoreCount = data.goods_sku[0].stock_num;
            product.HasQtyLimit = data.goods.limit_select != 0;
            product.QtyLimitType = QtyLimitTypeEnum.TotalLimit;
            product.QtyLimit = data.goods.limit_num;
            product.ExpensesType = ExpensesType.CashAndPoints;
            product.OnSaleStatus = data.distribution.is_distribution_under == 1 ? OnSaleStatus.OnSale : OnSaleStatus.Offline;
            product.OnSaleTime = DateTime.Now;
            product.ProductPrepaidType = ProductPrepaidType.Virtual;
            product.PutawayStartTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(data.goods.uppertime/1000));
            product.PutawayEndTime = TimeStampHelper.GetLocalDateTime(Convert.ToDouble(data.goods.under_time / 1000));

            work.ProductRep.Insert(product);
            work.Save();
            return product;

        }

        /// <summary>
        /// 校验商品是否已经导入
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private bool CheckImported(JDProductImportTask task)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                string code = task.skuIDList[0].ToString();
                var info = work.ProductRep.Get(x => x.ProductSource3TP == task.ProductSource3TP && x.Code == code&& x.Status==Mallcoo.Lib.Enum.Status.Normal);
                return info != null;
            }
        }
    }
}
