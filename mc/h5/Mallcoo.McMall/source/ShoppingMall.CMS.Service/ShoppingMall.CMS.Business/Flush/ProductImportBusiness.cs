using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SharpCompress.Common;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Text;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 商品导入
    /// </summary>
    public class ProductImportBusiness
    {
        #region GetInstance
        private static Lazy<ProductImportBusiness> _lazy = new Lazy<ProductImportBusiness>(() => { return new ProductImportBusiness(); });
        public static ProductImportBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private ProductImportBusiness() { }
        #endregion

        PhotoRepository PhotoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        ProductCategoryMapRepository ProductCategoryMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        CustomerCategoryRepository customerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }

        public void Import(string filePath, long mallId)
        {

            var dtos = GetExcelData(filePath);
            int count = dtos.Count();
            foreach (var dto in dtos)
            {
                var index = dtos.IndexOf(dto) + 1;
                try
                {
                    ImportProduct(mallId, dto);
                    Console.WriteLine($"第{index}/{count}商品导入成功  \n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"第{index}/{count}商品导入失败：{ex.Message}  \n");
                }

            }
        }

        /// <summary>
        /// 商品导入
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result Import(Stream fs, long mallId, bool isXlsx = false, bool isUpdProperty = false)
        {
            List<ProductDto> dtos = new List<ProductDto>();

            try
            {
                dtos = GetExcelData(fs, isXlsx);
            }
            catch (Exception ex)
            {
                return Result.Error(CodeEnum.Error, "数据格式不对:" + ex.Message);
            }

            StringBuilder msg = new StringBuilder();
            foreach (var dto in dtos)
            {
                var index = dtos.IndexOf(dto) + 1;
                try
                {
                    ImportProduct(mallId, dto, isUpdProperty);
                }
                catch (Exception ex)
                {
                    return Result.Error(CodeEnum.Error, $"第{index}商品导入失败：{ex.Message}");
                }
            }

            return Result.Success(msg.ToString());
        }

        /// <summary>
        /// 商品倒入
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="dto"></param>
        private void ImportProduct(long mallId, ProductDto dto, bool isUpdProperty = false)
        {
            long shopId = Convert.ToInt64(dto.ShopId);
            using (UnitOfWork work = new UnitOfWork())
            {
                Product product = AddProduct(work, mallId, shopId, dto);
                List<ProductProperty> productProperties = AddProperty(work, product.ID, dto.SkuList, isUpdProperty);
                List<ProductPropertyValue> productPropertyValues = AddPropertyValue(work, product.ID, dto.SkuList, productProperties, isUpdProperty);
                List<ProductSpec> productSpecs = AddSpecs(work, mallId, product, dto.SkuList, productProperties, productPropertyValues, isUpdProperty);
                AddSpecExpenses(work, mallId, product, dto.SkuList, productSpecs, isUpdProperty);
                AddProductDesc(work, product);
                AddPhoto(product);
                AddCategory(product, dto);
            }
        }

        /// <summary>
        /// 添加商品关联的分类
        /// </summary>
        /// <param name="product"></param>
        /// <param name="dto"></param>
        private void AddCategory(Product product, ProductDto dto)
        {
            var info = this.ProductCategoryMapRep.Get(x => x.MallID == product.MallID && x.ProductID == product.ID);
            if (info != null) return;

            var customerCategory = customerCategoryRep.Get(x => x.MallID == product.MallID && x.Name == dto.Cagetory2 && !x.IsParent);
            if (customerCategory == null) return;
            this.ProductCategoryMapRep.Insert(new ProductCategoryMap()
            {
                ProductID = product.ID,
                MallID = product.MallID,
                ProductSource = product.ProductSource,
                IsDisplayOnList = true,
                CustomerCategoryIDList = new List<long> {
                customerCategory.ID
                }
            });
        }

        /// <summary>
        /// 添加商品图片
        /// </summary>
        /// <param name="product"></param>
        private void AddPhoto(Product product)
        {
            var info = this.PhotoRep.Get(x => x.Type == PhotoType.ProductPhoto && x.RID == product.ID);
            if (info != null)
            {
                return;
            }
            this.PhotoRep.Insert(new Entity.Photo()
            {
                IsDefault = true,
                Rank = 1,
                Type = Enum.PhotoType.ProductPhoto,
                Url = "mc/64/wb/cc/79-6362-415f-9d6a-1b47c15e1138.png",
                RID = product.ID
            });
        }

        /// <summary>
        /// 添加商品描述
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="product"></param>
        /// <param name=""></param>
        private void AddProductDesc(UnitOfWork work, Product product)
        {
            var info = work.ProductDesc.Get(x => x.ProductID == product.ID);
            if (info != null)
            {
                return;
            }

            work.ProductDesc.Insert(new ProductDesc()
            {
                Creator = "Excel导入",
                CreatorID = 0,
                Updator = "Excel导入",
                UpdatorID = 0,
                Desc = "",
                ShareTitle = "",
                ProductID = product.ID,
            });
            work.Save();
        }

        /// <summary>
        /// 商品sku价格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="product"></param>
        /// <param name="skuList"></param>
        /// <param name="productSpecs"></param>
        /// <returns></returns>
        private void AddSpecExpenses(UnitOfWork work, long mallId, Product product, List<SkuDto> skuList, List<ProductSpec> productSpecs, bool isUpdProperty)
        {
            var list = work.ProductSpecExpenses.GetList(x => x.MallID == mallId && x.ProductID == product.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            if (isUpdProperty)
            {
                foreach (var item in list)
                {
                    work.ProductSpecExpenses.Delete(item);
                }
                list = new List<ProductSpecExpenses>();
            }
            foreach (var item in skuList)
            {
                var PropertyValueNames = new List<string> {
                item.PropertyValue1+","+item.PropertyValue2,
                item.PropertyValue2+","+item.PropertyValue1,
                };
                if (string.IsNullOrWhiteSpace(item.PropertyValue1))
                {
                    PropertyValueNames = new List<string>
                    {
                        item.PropertyValue2
                    };
                }
                if (string.IsNullOrWhiteSpace(item.PropertyValue2))
                {
                    PropertyValueNames = new List<string>
                    {
                        item.PropertyValue1
                    };
                }
                var info = productSpecs.FirstOrDefault(x => PropertyValueNames.Contains(x.PropertyValueNames));
                var _m = list.FirstOrDefault(x => x.ProductSpecID == info.ID);
                if (_m != null)
                {
                    continue;
                }
                var sepcExpenses = new ProductSpecExpenses()
                {
                    Creator = "Excel导入",
                    CreatorID = 0,
                    Updator = "Excel导入",
                    UpdatorID = 0,
                    ProductID = product.ID,
                    MallID = mallId,
                    ExpensesType = Enum.ExpensesType.Cash,
                    MarketPrice = string.IsNullOrWhiteSpace(item.MarketPrice) ? 0 : Convert.ToDecimal(item.MarketPrice),
                    SumPrice = Convert.ToDecimal(item.SalePrice),
                    Price = Convert.ToDecimal(item.SalePrice),
                    Points = 0,
                    ProductSpecID = info.ID,
                    CostPrice = 0
                };

                work.ProductSpecExpenses.Insert(sepcExpenses);
                work.Save();
            }
        }

        /// <summary>
        /// 添加商品sku 规格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="iD"></param>
        /// <param name="skuList"></param>
        /// <param name="productProperties"></param>
        /// <param name="productPropertyValues"></param>
        /// <returns></returns>
        private List<ProductSpec> AddSpecs(UnitOfWork work, long mallId, Product product, List<SkuDto> skuList, List<ProductProperty> productProperties, List<ProductPropertyValue> productPropertyValues, bool isUpdProperty)
        {
            string propertyName1 = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyName1)).Select(x => x.PropertyName1).FirstOrDefault();
            string propertyName2 = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyName2)).Select(x => x.PropertyName2).FirstOrDefault();
            var _productProperties = productProperties.Where(x => x.Name == propertyName1 || x.Name == propertyName2).OrderBy(x => x.ID).ToList();
            var propertyIds = _productProperties.Select(x => x.ID).ToList();
            var propertyNames = _productProperties.Select(x => x.Name).ToList();
            List<ProductSpec> productSpecs = new List<ProductSpec>();
            var _productSpecs = work.ProductSpec.GetListByProductID(mallId, product.ID).ToList();
            if (isUpdProperty)
            {
                foreach (var item in _productSpecs)
                {
                    work.ProductSpec.Delete(item);
                }
                _productSpecs = new List<ProductSpec>();
            }
            foreach (var item in skuList)
            {
                int index = skuList.IndexOf(item);
                var _propertyNameValues = productPropertyValues.Where(x => x.Name == item.PropertyValue1 || x.Name == item.PropertyValue2).OrderBy(x => x.ID).ToList();
                var propertyValueNames = _propertyNameValues.Select(x => x.Name).Distinct().ToList();
                var propertyValueIds = _propertyNameValues.Select(x => x.ID).Distinct().ToList();
                var strPropertyValueIds = string.Join(",", propertyValueIds);
                var _m = _productSpecs.FirstOrDefault(x => x.PropertyValueIds == strPropertyValueIds);
                if (_m != null)
                {
                    productSpecs.Add(_m);
                    continue;
                }

                var spec = new ProductSpec()
                {
                    Creator = "Excel导入",
                    CreatorID = 0,
                    Updator = "Excel导入",
                    UpdatorID = 0,
                    ProductID = product.ID,
                    MallID = mallId,
                    ShopID = product.ShopID,
                    ProductSource3TP = product.ProductSource3TP,
                    Code = item.Code,
                    SaleCount = 0,
                    BasePropertyIds = "",
                    BasePropertyValueIds = "",
                    IsDefault = index == 0,
                    IsSale = true,
                    PropertyIds = string.Join(",", propertyIds),
                    PropertyNames = string.Join(",", propertyNames),
                    PropertyValueNames = string.Join(",", propertyValueNames),
                    PropertyValueIds = string.Join(",", propertyValueIds),
                    StoreCount = item.Store,
                };
                work.ProductSpec.Insert(spec);
                work.Save();
                productSpecs.Add(spec);
            }
            return productSpecs;
        }



        /// <summary>
        /// 添加规格值
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productId"></param>
        /// <param name="skuList"></param>
        /// <param name="productProperties"></param>
        /// <returns></returns>
        private List<ProductPropertyValue> AddPropertyValue(UnitOfWork work, long productId, List<SkuDto> skuList, List<ProductProperty> productProperties, bool isUpdProperty)
        {
            List<ProductPropertyValue> data = new List<ProductPropertyValue>();
            string propertyName = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyName1)).Select(x => x.PropertyName1).FirstOrDefault();
            var propertyName1List = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyValue1)).Select(x => x.PropertyValue1).Distinct().ToList();
            var propertyValues = work.PropertyValueRep.GetList(x => x.ProductID == productId && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            if (isUpdProperty)
            {

                foreach (var item in propertyValues)
                {
                    work.PropertyValueRep.Delete(item);
                }
                propertyValues = new List<ProductPropertyValue>();
            }
            foreach (var item in propertyName1List)
            {
                var property = productProperties.FirstOrDefault(x => x.Name == propertyName);
                var _m = propertyValues.FirstOrDefault(x => x.ProductPropertyID == property.ID && x.Name == item);
                if (_m != null)
                {
                    data.Add(_m);
                    continue;
                }
                var info = new ProductPropertyValue()
                {
                    Creator = "Excel导入",
                    CreatorID = 0,
                    Updator = "Excel导入",
                    UpdatorID = 0,
                    Name = item,
                    ProductPropertyID = property.ID,
                    ProductPropertyName = property.Name,
                    ImgUrl = "",
                    ProductID = productId,
                    IsSale = true
                };
                work.PropertyValueRep.Insert(info);
                work.Save();
                data.Add(info);
            }

            propertyName = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyName2)).Select(x => x.PropertyName2).FirstOrDefault();
            propertyName1List = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyValue2)).Select(x => x.PropertyValue2).Distinct().ToList();
            foreach (var item in propertyName1List)
            {
                var property = productProperties.FirstOrDefault(x => x.Name == propertyName);
                var _m = propertyValues.FirstOrDefault(x => x.ProductPropertyID == property.ID && x.Name == item);
                if (_m != null)
                {
                    data.Add(_m);
                    continue;
                }
                var info = new ProductPropertyValue()
                {
                    Creator = "Excel导入",
                    CreatorID = 0,
                    Updator = "Excel导入",
                    UpdatorID = 0,
                    Name = item,
                    ProductPropertyID = property.ID,
                    ProductPropertyName = property.Name,
                    ImgUrl = "",
                    ProductID = productId,
                    IsSale = true
                };
                work.PropertyValueRep.Insert(info);
                work.Save();
                data.Add(info);
            }

            return data;
        }

        /// <summary>
        /// 添加规格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productId"></param>
        /// <param name="skuList"></param>
        /// <returns></returns>
        private List<ProductProperty> AddProperty(UnitOfWork work, long productId, List<SkuDto> skuList, bool isUpdProperty)
        {
            List<ProductProperty> productProperties = new List<ProductProperty>();
            var totalPropertys = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyName1)).Select(x => x.PropertyName1).ToList();
            var propertys = skuList.Where(x => !string.IsNullOrWhiteSpace(x.PropertyName2)).Select(x => x.PropertyName2).ToList();
            totalPropertys.AddRange(propertys);
            var propertyList = work.PropertyRep.GetList(x => x.ProductID == productId).ToList();
            if (isUpdProperty)
            {
                foreach (var item in propertyList)
                {
                    work.PropertyRep.Delete(item);
                }
            }
            else
            {
                productProperties.AddRange(propertyList);
            }
            foreach (var item in totalPropertys)
            {
                var it = item.Trim();
                var p = productProperties.FirstOrDefault(x => x.Name == it);
                if (p != null)
                {
                    continue;
                }
                var propery = new ProductProperty()
                {
                    Creator = "Excel导入",
                    CreatorID = 0,
                    Updator = "Excel导入",
                    UpdatorID = 0,
                    Name = it,
                    ProductID = productId,
                    ProductTypePropertyID = 0,
                };
                work.PropertyRep.Insert(propery);
                work.Save();
                productProperties.Add(propery);
            }
            return productProperties;
        }

        private Product AddProduct(UnitOfWork work, long mallId, long shopId, ProductDto dto)
        {
            var product = work.ProductRep.Get(x => x.MallID == mallId && x.ShopID == shopId && x.Code == dto.Code && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (product != null)
            {
                return product;
            }
            product = new Product();
            product.ProductPrepaidType = ProductPrepaidType.Common;
            product.ProductSource = ProductSource.SelfCreated;
            product.ProductSource3TP = ProductSource3TP.MallCoo;
            product.Creator = "Excel导入";
            product.CreatorID = 0;
            product.Updator = "Excel导入";
            product.UpdatorID = 0;
            product.Name = dto.Name;
            product.Code = dto.Code;
            product.DeliverType = 0;//物流方式不填，用户自行选择
            product.DeliverTemplateID = 0;
            product.Unit = "件";
            product.StoreCount = dto.SkuList.Sum(x => x.Store);
            product.ShopID = Convert.ToInt64(dto.ShopId);
            product.MallID = mallId;
            product.MarketPrice = string.IsNullOrWhiteSpace(dto.SkuList[0].MarketPrice) ? 0 : Convert.ToDecimal(dto.SkuList[0].MarketPrice);
            product.Price = Convert.ToDecimal(dto.SkuList[0].SalePrice);
            work.ProductRep.Insert(product);
            work.Save();
            return product;
        }

        private List<ProductDto> GetExcelData(string filePath)
        {
            var data = new List<ProductDto>();
            try
            {
                FileStream fs = File.OpenRead(filePath);
                data = GetExcelData(fs);
                fs.Close();
            }
            catch (Exception ex)
            {

                throw;
            }

            return data;
        }

        private List<ProductDto> GetExcelData(Stream fs, bool isXlsx = false)
        {
            var data = new List<ProductDto>();
            IWorkbook wk = null;
            if (isXlsx)
            {
                wk = new XSSFWorkbook(fs);
            }
            else
            {
                wk = new HSSFWorkbook(fs);
            }
            //读取当前表数据
            ISheet sheet = wk.GetSheetAt(0);

            IRow row = sheet.GetRow(0);  //读取当前行数据
                                         //LastRowNum 是当前表的总行数-1（注意）
            string offset = string.Empty;

            for (int i = 1; i <= sheet.LastRowNum; i++)
            {
                row = sheet.GetRow(i);  //读取当前行数据
                if (row != null)
                {
                    string code = row.GetCell(2)?.ToString() ?? "";
                    if (string.IsNullOrWhiteSpace(code))
                    {
                        break;
                    }
                    ProductDto dto = data.FirstOrDefault(x => x.Code == code);
                    if (dto == null)
                    {
                        dto = new ProductDto();
                        dto.Name = row.GetCell(1).ToString();
                        dto.Code = row.GetCell(2).ToString();
                        dto.ShopId = row.GetCell(4).ToString();
                        dto.DeliverType = (row.GetCell(15)?.StringCellValue ?? "") == "物流" ? DeliverType.Logistics : DeliverType.Logistics;
                        dto.Cagetory1 = row.GetCell(5).ToString();
                        dto.Cagetory2 = row.GetCell(6).ToString();
                        data.Add(dto);
                    }

                    SkuDto sku = new SkuDto();
                    sku.MarketPrice = row.GetCell(7)?.ToString() ?? "";
                    sku.SalePrice = row.GetCell(8).ToString();
                    sku.Store = Convert.ToInt64(Convert.ToDecimal(row.GetCell(9).ToString()));
                    sku.PropertyName1 = row.GetCell(10)?.StringCellValue ?? "";
                    sku.PropertyValue1 = row.GetCell(11)?.StringCellValue ?? "";
                    if (sku.PropertyValue1.Length > 40)
                    {
                        sku.PropertyValue1 = sku.PropertyValue1.Substring(0, 40);
                    }
                    sku.PropertyValue1 = sku.PropertyValue1.Trim();
                    sku.PropertyName2 = row.GetCell(12)?.ToString() ?? "";
                    sku.PropertyValue2 = row.GetCell(13)?.ToString() ?? "";
                    if (sku.PropertyName1 == sku.PropertyName2)
                    {
                        sku.PropertyName2 = sku.PropertyName2 + "1";
                    }
                    sku.PropertyValue2 = sku.PropertyValue2.Trim();
                    sku.Code = row.GetCell(14).ToString();
                    dto.SkuList.Add(sku);
                    Console.WriteLine($"第{i}条数据成功从excel中获取  \n");
                }
            }

            return data;
        }

    }




    public class ProductDto
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string ShopId { get; set; }
        public string Cagetory1 { get; set; }
        public string Cagetory2 { get; set; }

        public DeliverType DeliverType { get; set; }

        public List<SkuDto> SkuList { get; set; }

        public ProductDto()
        {
            SkuList = new List<SkuDto>();
        }

    }


    public class SkuDto
    {
        public string Code { get; set; }
        public string MarketPrice { get; set; }
        public string SalePrice { get; set; }

        public long Store { get; set; }

        public string PropertyName1 { get; set; }
        public string PropertyValue1 { get; set; }
        public string PropertyName2 { get; set; }
        public string PropertyValue2 { get; set; }

    }
}
