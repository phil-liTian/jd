using MongoDB.Repository;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class CopyProductInfoFlushBusiness
    {
        #region GetInstance
        private static Lazy<CopyProductInfoFlushBusiness> _lazy = new Lazy<CopyProductInfoFlushBusiness>(() => { return new CopyProductInfoFlushBusiness(); });
        public static CopyProductInfoFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private CopyProductInfoFlushBusiness() { }
        #endregion 

        #region Init
        /// <summary>
        /// 商品分组
        /// </summary>
        CustomerCategoryRepository CustomerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }

        /// <summary>
        /// 运费模板
        /// </summary>
        DeliverTemplateRepository DeliverTemplateRep
        {
            get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); }
        }

        /// <summary>
        /// 商场基础配置
        /// </summary>
        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        /// <summary>
        /// 商品与分组对应关系
        /// </summary>
        ProductCategoryMapRepository ProductCategoryMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        /// <summary>
        /// 图片
        /// </summary>
        PhotoRepository PhotoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        /// <summary>
        /// 精选分类
        /// </summary>
        CustomerCategoryChosenRepository CustomerCategoryChosenRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryChosenRepository>(); }
        }

        /// <summary>
        /// 精选商品的所属分类
        /// </summary>
        ProductChosenCategoryRepository ProductChosenCategoryRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenCategoryRepository>(); }
        }

        /// <summary>
        /// 精选商品关系
        /// </summary>
        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }
        #endregion


        #region 启动 复制商场所有信息流程
        /// <summary>
        /// 启动 复制商场所有信息流程
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="copyShopID">需要复制的商户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        public void Flush(long copyMallID, long copyShopID, long mallID, long shopID)
        {
            Console.WriteLine("开始复制流程， 本次需要添加数据的商场ID：{0}，商户ID：{1}", mallID, shopID);

            ////1. 复制 商场基础配置
            //var mallConfig = CopyMallConfig(copyMallID, mallID);
            //Console.WriteLine("复制商场基础配置 完成，2 秒后开始 复制商品分组");
            //Console.WriteLine("----------------------------------------");
            //Thread.Sleep(2000);

            ////2. 复制 商品分组
            //var customerCategoryList = CopyCustomerCategory(copyMallID, mallID);
            //Console.WriteLine("复制商品分组 完成，2 秒后开始 复制运费模板");
            //Console.WriteLine("----------------------------------------");
            //Thread.Sleep(2000);
            var customerCategoryList = CustomerCategoryRep.GetList(x => x.MallID == copyMallID);

            //3. 复制 运费模板
            var deliverTemplateList = CopyDeliverTemplate(copyMallID, copyShopID, mallID, shopID);
            Console.WriteLine("复制运费模板 完成，2 秒后开始 复制商品信息");
            Console.WriteLine("----------------------------------------");
            Thread.Sleep(2000);

            //4. 复制 商品信息
            var productList = CopyProduct(copyMallID, copyShopID, mallID, shopID, deliverTemplateList, customerCategoryList);
            Console.WriteLine("复制商品信息 完成，2 秒后开始 复制精选商品分类");
            Console.WriteLine("----------------------------------------");
            Thread.Sleep(2000);

            ////5. 复制 精选商品分类
            //var customerCategoryChosen = CopyCustomerCategoryChosen(copyMallID, mallID);
            //Console.WriteLine("复制精选商品分类 完成，2 秒后开始 复制精选商品");
            //Console.WriteLine("----------------------------------------");
            //Thread.Sleep(2000);

            try
            {
                //6. 复制 精选商品
                var productChosenList = CopyProductChosen(copyMallID, mallID, shopID, productList);
                Console.WriteLine("复制精选商品 完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }


            Console.WriteLine("----------------------------------------");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("恭喜，将 商场ID：{0}，商户ID：{1}  复制到 商场ID：{2}，商户ID：{3} 整个流程完成", copyMallID, copyShopID, mallID, shopID);
        }

        #endregion

        #region 复制 商品信息
        /// <summary>
        /// 复制 商品信息
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="copyShopID">需要复制的商户ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <param name="shopID">新的商户ID</param>
        /// <param name="deliverTemplateList">新的商场下所有的运费实体集合</param>
        /// <returns></returns>
        private List<Product> CopyProduct(long copyMallID, long copyShopID, long mallID, long shopID, List<DeliverTemplate> deliverTemplateList
            , List<CustomerCategory> customerCategoryList)
        {
            if (deliverTemplateList == null)
            {
                deliverTemplateList = DeliverTemplateRep.GetList(x => x.MallID == mallID && x.ShopID == shopID);
            }

            List<Product> productList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                //需要复制的商品信息
                productList = work.ProductRep.GetList(x => x.MallID == copyMallID && x.ShopID == copyShopID).ToList();
                //商户中当前已有的商品信息
                var ownProductList = work.ProductRep.GetList(x => x.MallID == mallID && x.ShopID == shopID).ToList();
                if (productList != null && productList.Count > 0 && ownProductList != null && ownProductList.Count > 0)
                {
                    //将没有的商品复制过去
                    productList = productList.Where(x => !(ownProductList.Select(m => m.Name).Contains(x.Name))).ToList();
                }

                if (productList == null || productList.Count == 0)
                {
                    Console.WriteLine("抱歉，商场“{0}”中没有需要复制的商品", copyMallID);
                    return null;
                }

                foreach (var product in productList)
                {
                    var oldProductID = product.ID;

                    product.ID = 0;
                    product.MallID = mallID;
                    product.ShopID = shopID;

                    #region 对应的运费模板ID
                    if (product.DeliverTemplateID > 0)
                    {
                        var oldDeliverTemplate = DeliverTemplateRep.Get(x => x.ID == product.DeliverTemplateID);
                        var newDeliverTemplate = deliverTemplateList.FirstOrDefault(x => x.Name == oldDeliverTemplate.Name);

                        product.DeliverTemplateID = newDeliverTemplate.ID;
                    }
                    #endregion

                    work.ProductRep.Insert(product);
                    work.Save();

                    //复制 商品规格配置 及 值
                    CopyProductProperty(copyMallID, oldProductID, product, work);

                    //复制 商品描述
                    CopyProductDesc(oldProductID, product.ID, work);

                    //复制 商品图片
                    CopyPhoto(oldProductID, product.ID);

                    //复制 商品与分组对应关系
                    CopyProductCategoryMap(copyMallID, mallID, oldProductID, product.ID, customerCategoryList.Select(x => x.ID).ToList());
                }
            }

            return productList;
        }

        #region 复制 商品规格配置
        /// <summary>
        /// 复制 商品规格
        /// </summary>
        /// <param name="oldProductID">需要复制的商品ID</param>
        /// <param name="product">新的商品实体</param>
        /// <param name="work">数据库操作对象</param>
        /// <returns></returns>
        private List<ProductProperty> CopyProductProperty(long copyMallID, long oldProductID, Product product, UnitOfWork work)
        {
            var pPropertyList = work.PropertyRep.GetList(x => x.ProductID == oldProductID).ToList();

            //此商品下所有的商品规格配置集合
            var productPropertyValueList = new List<ProductPropertyValue>();

            foreach (var property in pPropertyList)
            {
                var oldProductPropertyID = property.ID;
                var oldProductPropertyName = property.Name;

                property.ID = 0;
                property.ProductID = product.ID;

                work.PropertyRep.Insert(property);
                work.Save();

                //复制 商品规格配置
                var pPValueList = CopyProductPropertyValue(oldProductID, product.ID, oldProductPropertyID, property.ID, oldProductPropertyName, work);
                productPropertyValueList.AddRange(pPValueList);
            }

            var propertyIds = pPropertyList.Select(x => x.ID).ToList();
            var propertyNames = pPropertyList.Select(x => x.Name).ToList();
            var propertyValueIds = new List<long>();
            var propertyValueNames = new List<string>();

            //Key：name1,name2    value：id1,id2
            Dictionary<string, string> propertyValueIdsAndNamesDic = new Dictionary<string, string>();

            var productPropertyValueDic = productPropertyValueList.GroupBy(x => x.ProductPropertyID).ToDictionary(x => x.Key);

            //注：只有一个大层规格，单次循环，如果有两个大层规格的话，则子循环一次
            if (productPropertyValueDic.Keys.Count == 1)
            {
                foreach (var productPropertyValue1 in productPropertyValueList)
                {
                    propertyValueIdsAndNamesDic.Add(productPropertyValue1.Name, productPropertyValue1.ID.ToString());
                }
            }
            else
            {
                string pvinDicFormat = "{0},{1}";
                foreach (var productPropertyValue1 in productPropertyValueList)
                {
                    foreach (var productPropertyValue2 in productPropertyValueList)
                    {
                        propertyValueIdsAndNamesDic.Add(string.Format(pvinDicFormat, productPropertyValue1.Name, productPropertyValue2.Name), string.Format(pvinDicFormat, productPropertyValue1.ID, productPropertyValue2.ID));
                    }
                }
            }

            //复制 商品规格
            CopyProductSpec(copyMallID, oldProductID, product, propertyIds, propertyNames, propertyValueIdsAndNamesDic, work);

            return pPropertyList;
        }
        #endregion

        #region 复制 商品规格配置值
        /// <summary>
        /// 复制 商品规格值
        /// </summary>
        /// <param name="oldProductID">需要复制的商品ID</param>
        /// <param name="productID">新的商品ID</param>
        /// <param name="oldProductProperty">需要复制的商品规格实体</param>
        /// <param name="work">数据库操作对象</param>
        /// <returns></returns>
        private List<ProductPropertyValue> CopyProductPropertyValue(long oldProductID, long productID, long oldProductPropertyID, long productPropertyID, string oldProductPropertyName, UnitOfWork work)
        {
            var pPValueList = work.PropertyValueRep.GetList(x => x.ProductID == oldProductID && x.ProductPropertyID == oldProductPropertyID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

            foreach (var pPValue in pPValueList)
            {
                pPValue.ID = 0;
                pPValue.ProductPropertyID = productPropertyID;
                pPValue.ProductPropertyName = oldProductPropertyName;
                pPValue.ProductID = productID;

                work.PropertyValueRep.Insert(pPValue);
                work.Save();
            }

            return pPValueList;
        }
        #endregion

        #region 复制 商品规格
        /// <summary>
        /// 复制 商品规格
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="oldProductID">需要复制的商品ID</param>
        /// <param name="product">新的商品实体</param>
        /// <param name="propertyIds">新的商品对应的规格配置ID</param>
        /// <param name="propertyNames">新的商品对应的规格配置名</param>
        /// <param name="propertyValueIdsAndNamesDic">新的商品对应的规格配置值组合字典</param>
        /// <param name="work">数据库操作对象</param>
        /// <returns></returns>
        private List<ProductSpec> CopyProductSpec(long copyMallID, long oldProductID, Product product, List<long> propertyIds, List<string> propertyNames, Dictionary<string, string> propertyValueIdsAndNamesDic, UnitOfWork work)
        {
            var productSpecList = work.ProductSpec.GetListByProductID(copyMallID,oldProductID).ToList();

            foreach (var productSpec in productSpecList)
            {
                var oldProductSpecID = productSpec.ID;

                productSpec.ID = 0;
                productSpec.ProductID = product.ID;
                productSpec.MallID = product.MallID;
                productSpec.ShopID = product.ShopID;
                productSpec.SaleCount = 0;

                productSpec.PropertyIds = string.Join(",", propertyIds);
                productSpec.PropertyNames = string.Join(",", propertyNames);
                productSpec.PropertyValueIds = propertyValueIdsAndNamesDic[productSpec.PropertyValueNames];

                work.ProductSpec.Insert(productSpec);
                work.Save();

                //复制 商品规格价格
                CopyProductSpecExpenses(oldProductID, oldProductSpecID, product.ID, productSpec.ID, work);
            }

            return productSpecList;
        }
        #endregion

        #region 复制 商品规格价格
        /// <summary>
        /// 复制 商品规格价格
        /// </summary>
        /// <param name="oldProductID">需要复制的商品ID</param>
        /// <param name="oldProductSpecID">需要复制的商品规格ID</param>
        /// <param name="productID">新的商品ID</param>
        /// <param name="productSpecID">新的商品规格ID</param>
        /// <param name="work">数据库操作对象</param>
        /// <returns></returns>
        private ProductSpecExpenses CopyProductSpecExpenses(long oldProductID, long oldProductSpecID, long productID, long productSpecID, UnitOfWork work)
        {
            var productSpecExenses = work.ProductSpecExpenses.Get(x => x.ProductID == oldProductID && x.ProductSpecID == oldProductSpecID && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            productSpecExenses.ID = 0;
            productSpecExenses.ProductID = productID;
            productSpecExenses.ProductSpecID = productSpecID;

            work.ProductSpecExpenses.Insert(productSpecExenses);
            work.Save();

            return productSpecExenses;
        }
        #endregion

        #region 复制 商品描述
        /// <summary>
        /// 复制 商品描述
        /// </summary>
        /// <param name="oldProductID">需要复制的商品ID</param>
        /// <param name="productID">新的商品ID</param>
        /// <param name="work">数据库操作对象</param>
        /// <returns></returns>
        private ProductDesc CopyProductDesc(long oldProductID, long productID, UnitOfWork work)
        {
            var productDesc = work.ProductDesc.Get(x => x.ProductID == oldProductID);

            productDesc.ID = 0;
            productDesc.ProductID = productID;

            work.ProductDesc.Insert(productDesc);
            work.ProductDesc.Save();

            return productDesc;
        }
        #endregion

        #region 复制 商品与分组对应关系
        /// <summary>
        /// 复制 商品与分组对应关系
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <param name="oldProductID">需要复制的商品ID</param>
        /// <param name="productID">新的商品ID</param>
        /// <param name="customerCategoryIDList">新的商品对应的分组ID集合</param>
        /// <returns></returns>
        private ProductCategoryMap CopyProductCategoryMap(long copyMallID, long mallID, long oldProductID, long productID, List<long> customerCategoryIDList)
        {
            var oldproductCategoryMap = ProductCategoryMapRep.Get(x => x.ProductID == oldProductID && x.MallID == mallID);
            if (oldproductCategoryMap == null || oldproductCategoryMap.CustomerCategoryIDList == null || oldproductCategoryMap.CustomerCategoryIDList.Count == 0) { return null; }

            //需要复制的商场下所有的商品分组
            var oldCCList = CustomerCategoryRep.GetList(x => x.MallID == copyMallID);
            //新的商场下所有的商品分组
            var cCList = CustomerCategoryRep.GetList(x => x.MallID == mallID);
            if (oldCCList == null || oldCCList.Count == 0 || cCList == null || cCList.Count == 0) { return null; }

            var productCategoryMap = new ProductCategoryMap()
            {
                ProductID = productID,
                MallID = mallID,
                CustomerCategoryIDList = new List<long>()
            };

            foreach (var ccID in oldproductCategoryMap.CustomerCategoryIDList)
            {
                var oldCC = oldCCList.FirstOrDefault(x => x.ID == ccID);
                if (oldCC == null) { continue; }

                var cc = cCList.FirstOrDefault(x => x.Name == oldCC.Name);


                productCategoryMap.CustomerCategoryIDList.Add(cc.ID);
            }

            ProductCategoryMapRep.Insert(productCategoryMap);

            return productCategoryMap;
        }
        #endregion

        #region 复制 商品图片
        /// <summary>
        /// 复制 商品图片
        /// </summary>
        /// <param name="oldProductID">需要复制的商品ID</param>
        /// <param name="productID">新的商品ID</param>
        /// <returns></returns>
        private List<Photo> CopyPhoto(long oldProductID, long productID)
        {
            var photoList = PhotoRep.GetList(x => x.RID == oldProductID && x.Type == Enum.PhotoType.ProductPhoto);
            if (photoList == null || photoList.Count == 0) { return null; }

            foreach (var photo in photoList)
            {
                photo.ID = 0;
                photo.RID = productID;
            }

            PhotoRep.InsertBatch(photoList);

            return photoList;
        }
        #endregion

        #endregion

        #region 复制 商品分组
        /// <summary>
        /// 复制 商品分组
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <returns></returns>
        private List<CustomerCategory> CopyCustomerCategory(long copyMallID, long mallID)
        {
            var cCList = CustomerCategoryRep.GetList(x => x.MallID == copyMallID);

            foreach (var cc in cCList)
            {
                cc.ID = 0;
                cc.MallID = mallID;
                cc.ShopID = 0;
            }

            CustomerCategoryRep.InsertBatch(cCList);

            return cCList;
        }
        #endregion

        #region 复制 运费模板
        /// <summary>
        /// 复制 运费模板
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="copyShopID">需要复制的商户ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <param name="shopID">新的商户ID</param>
        /// <returns></returns>
        private List<DeliverTemplate> CopyDeliverTemplate(long copyMallID, long copyShopID, long mallID, long shopID)
        {
            var dtList = DeliverTemplateRep.GetList(x => x.MallID == copyMallID && x.ShopID == copyShopID);
            var ownDtList = DeliverTemplateRep.GetList(x => x.MallID == mallID && x.ShopID == shopID);
            if (dtList != null && dtList.Count > 0 && ownDtList != null && ownDtList.Count > 0)
            {
                dtList = dtList.Where(x => !(ownDtList.Select(m => m.Name).Contains(x.Name))).ToList();
            }
            if (dtList == null || dtList.Count == 0)
            {
                Console.WriteLine("没有需要复制的 运费模板");
                return null;
            }

            foreach (var dt in dtList)
            {
                dt.ID = 0;
                dt.MallID = mallID;
                dt.ShopID = shopID;
            }

            DeliverTemplateRep.InsertBatch(dtList);

            return dtList;
        }
        #endregion

        #region 复制 商场基础配置
        /// <summary>
        /// 复制 商场基础配置
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <returns></returns>
        private MallConfig CopyMallConfig(long copyMallID, long mallID)
        {
            var mallConfig = MallConfigRep.Get(x => x.MallID == copyMallID);

            mallConfig.ID = 0;
            mallConfig.MallID = mallID;

            MallConfigRep.Insert(mallConfig);

            return mallConfig;
        }
        #endregion

        #region 复制 精选商品分类
        /// <summary>
        /// 复制 精选商品分类 
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <returns></returns>
        private CustomerCategoryChosen CopyCustomerCategoryChosen(long copyMallID, long mallID)
        {
            var oldCustomerCategoryChosen = CustomerCategoryChosenRep.Get(x => x.MallID == copyMallID);
            if (oldCustomerCategoryChosen == null)
            {
                Console.WriteLine("没有找到精选商品分类");
                return null;
            }

            //新的商场下所有的商品分组
            var cCList = CustomerCategoryRep.GetList(x => x.MallID == mallID);
            if (cCList == null || cCList.Count == 0) { return null; }


            CustomerCategoryChosen customerCategoryChosen = new CustomerCategoryChosen()
            {
                CreateTime = oldCustomerCategoryChosen.CreateTime,
                Creator = oldCustomerCategoryChosen.Creator,
                CreatorID = oldCustomerCategoryChosen.CreatorID,
                MallID = mallID,
                UpdatorID = oldCustomerCategoryChosen.UpdatorID,
                UpdateTime = oldCustomerCategoryChosen.UpdateTime,
                Updator = oldCustomerCategoryChosen.Updator,
                ChosenCategoryItemList = new List<CustomerCategoryChosenItem>()
            };

            //通过 Name 去匹配新生成的分组，以得到其ID
            foreach (var oldCC in oldCustomerCategoryChosen.ChosenCategoryItemList)
            {
                var cc = cCList.FirstOrDefault(x => x.Name == oldCC.Name);
                if (cc == null) { continue; }

                customerCategoryChosen.ChosenCategoryItemList.Add(new CustomerCategoryChosenItem()
                {
                    CustomerCategoryID = cc.ID,
                    Name = oldCC.Name,
                    Rank = oldCC.Rank,
                    Photo = oldCC.Photo
                });
            }

            CustomerCategoryChosenRep.Insert(customerCategoryChosen);

            return customerCategoryChosen;
        }
        #endregion

        #region 复制 精选商品
        /// <summary>
        /// 复制 精选商品
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <param name="productList">商品列表</param>
        /// <returns></returns>
        private List<ProductChosen> CopyProductChosen(long copyMallID, long mallID, long shopID, List<Product> productList)
        {
            //先复制 精选商品的分类目录
            CopyProductChosenCategory(copyMallID, mallID);

            Console.WriteLine("精选商品的分类目录复制完成");

            var productChosenList = ProductChosenRep.GetList(x => x.MallID == copyMallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            //商场中已经有的精选商品父类
            var ownProductChosenList = ProductChosenRep.GetList(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            Console.WriteLine("productChosenList.Count：{0}，ownProductChosenList.Count：{1}", productChosenList.Count, ownProductChosenList.Count);
            if (productChosenList != null && productChosenList.Count > 0 && ownProductChosenList != null && ownProductChosenList.Count > 0)
            {
                //只复制没有的
                productChosenList = productChosenList.Where(x => !(ownProductChosenList.Select(m => m.Name).Contains(x.Name))).ToList();
            }
            Console.WriteLine("开始输出productChosenList集合内容了");
            foreach (var productChosen in productChosenList)
            {
                Console.WriteLine("productChosen.ID：{0}，productChosen.Name：{1}", productChosen.ID, productChosen.Name);
            }
            if (productChosenList == null || productChosenList.Count == 0)
            {
                Console.WriteLine("没有需要复制的精选商品");
                return null;
            }
            Thread.Sleep(1000);//防止主从库数据不一致问题
            var productChosenCategoryList = ProductChosenCategoryRep.GetList(x => x.MallID == copyMallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var ownProductChosenCategoryList = ProductChosenCategoryRep.GetList(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            Console.WriteLine("productChosenCategoryList.Count：{0}，ownProductChosenCategoryList.Count：{1}", productChosenCategoryList.Count, ownProductChosenCategoryList.Count);
            //if (productList == null)
            //{
            //    using (UnitOfWork work = new UnitOfWork())
            //    {
            //        productList = work.ProductRep.GetList(x => x.MallID == mallID && x.ShopID == shopID).ToList();
            //    }
            //}
            using (UnitOfWork work = new UnitOfWork())
            {
                productList = work.ProductRep.GetList(x => x.MallID == mallID).ToList();
            }
            Console.WriteLine("productList.count：{0}", productList.Count);
            foreach (var productChosen in productChosenList)
            {
                Console.WriteLine("当前处理的 productChosen.ID：{0}，productChosen.Name：{1}", productChosen.ID, productChosen.Name);
                productChosen.ID = 0;
                productChosen.MallID = mallID;

                productChosen.CategoryID = ownProductChosenCategoryList.FirstOrDefault(x => x.Name == productChosenCategoryList.FirstOrDefault(m => m.ID == productChosen.CategoryID).Name).ID;

                var product = productList.FirstOrDefault(x => x.Name == productChosen.Name);
                Console.WriteLine("找到的productID：{0}，productName：{1}", product.ID, product.Name);
                productChosen.ItemID = product.ID;
            }

            ProductChosenRep.InsertBatch(productChosenList);

            Console.WriteLine("执行完了");

            return productChosenList;
        }

        #region 复制 精选商品的分类
        /// <summary>
        /// 复制 精选商品的分类
        /// </summary>
        /// <param name="copyMallID">需要复制的商场ID</param>
        /// <param name="mallID">新的商场ID</param>
        /// <returns></returns>
        private List<ProductChosenCategory> CopyProductChosenCategory(long copyMallID, long mallID)
        {
            var productChosenCategoryList = ProductChosenCategoryRep.GetList(x => x.MallID == copyMallID);
            //当前已经拥有的精选商品的分类
            var ownProductChosenCategoryList = ProductChosenCategoryRep.GetList(x => x.MallID == mallID);
            if (productChosenCategoryList != null && productChosenCategoryList.Count > 0 && ownProductChosenCategoryList != null && ownProductChosenCategoryList.Count > 0)
            {
                //排除掉已经有的
                productChosenCategoryList = productChosenCategoryList.Where(x => !(ownProductChosenCategoryList.Select(m => m.Name).Contains(x.Name))).ToList();
            }
            if (productChosenCategoryList == null || productChosenCategoryList.Count == 0)
            {
                Console.WriteLine("没有需要复制的精选商品的分类");
                return null;
            }

            foreach (var productChosenCategory in productChosenCategoryList)
            {
                productChosenCategory.ID = 0;
                productChosenCategory.MallID = mallID;
                productChosenCategory.ParentID = 0;
            }

            ProductChosenCategoryRep.InsertBatch(productChosenCategoryList);

            return productChosenCategoryList;
        }
        #endregion

        #endregion
    }
}
