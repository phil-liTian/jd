using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Enum;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.Repository;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 积分商城3期 刷数据
    /// </summary>
    public class Phase3FlushBusiness
    {
        #region GetInstance
        private static Lazy<Phase3FlushBusiness> _lazy = new Lazy<Phase3FlushBusiness>(() => { return new Phase3FlushBusiness(); });
        public static Phase3FlushBusiness GetInstance => _lazy.Value;
        private Phase3FlushBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 商品分类 - 仓储
        /// </summary>
        CustomerCategoryRepository CustomerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }
        /// <summary>
        /// 精选商品的类别 - 仓储
        /// </summary>
        ProductChosenCategoryRepository ProductChosenCategoryRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenCategoryRepository>(); }
        }

        /// <summary>
        /// 精选商品 - 仓储
        /// </summary>
        ProductChosenRepository ProductChosenRep => RepositoryContainer.Resolve<ProductChosenRepository>();

        /// <summary>
        /// 商品与商品分组对应关系 - 仓储
        /// </summary>
        ProductCategoryMapRepository ProductCategoryMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        /// <summary>
        /// 商场基础配置 - 仓储
        /// </summary>
        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        /// <summary>
        /// 精选商品分类 - 仓储
        /// </summary>
        CustomerCategoryChosenRepository CustomerCategoryChosenRep => RepositoryContainer.Resolve<CustomerCategoryChosenRepository>();
        #endregion

        /// <summary>
        /// 每次最多获取的数据条数
        /// </summary>
        private const int PAGE_SIZE = 2000;

        /// <summary>
        /// 刷新 积分商城3期 需要处理的数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");

            try
            {
                #region 获取使用积分商城的所有商场
                List<MallConfig> mConfigList = MallConfigRep.GetList(x => x.IsPointMall);
                if (mConfigList == null || mConfigList.Count == 0)
                {
                    Console.WriteLine("未获取到使用 积分商城 的商场");
                    return;
                }
                IEnumerable<long> mallIDs = mConfigList.Select(x => x.MallID);
                #endregion

                //刷新 商品分类 相关数据（第一部分上线）
                //FlushProductChosenRank(mallIDs);
                FlushProductChosenCategoryRank(mallIDs);//精选商品-精选分类，排序数据刷新

                Console.WriteLine("恭喜，全部执行完成，快去看看效果吧！");

            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        /// <summary>
        /// 刷新 积分商城3期 修复数据
        /// </summary>
        public void FixData(long productID=0)
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");

            try
            {
                #region 获取使用积分商城的所有商场
                List<MallConfig> mConfigList = MallConfigRep.GetList(x => x.IsPointMall);
                if (mConfigList == null || mConfigList.Count == 0)
                {
                    Console.WriteLine("未获取到使用 积分商城 的商场");
                    return;
                }
                #endregion

                //刷新 商品分类 相关数据（第一部分上线）
                FixProductSpecExpensesData(mConfigList, productID);

                Console.WriteLine("恭喜，全部执行完成，快去看看效果吧！");

            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        /// <summary>
        /// 刷新 商品分类 相关数据（第二部分上线）
        /// </summary>
        /// <param name="mallIDs">使用积分商城的商场ID集合</param>
        private void CustomerCategoryFlush_II(IEnumerable<long> mallIDs)
        {
            DateTime nowTime = DateTime.Now;

            ProductChosenCategoryRep.UpdateMany(x => mallIDs.Contains(x.MallID) && x.Name == "猫酷精选商品", u => u.Set(x => x.ProductSource, ProductSource.SelfCreated));
            
        }

        /// <summary>
        /// 刷新精选商品的Rank值
        /// 所有Rank=0的值全部更新为分类下最大Rank值+1
        /// </summary>
        /// <param name="mallIDs"></param>
        private void FlushProductChosenRank(IEnumerable<long> mallIDs)
        {
            foreach (long mallID in mallIDs)
            {
                //1.获取该商场下所有的分类
                var productChosenCategory = ProductChosenCategoryRep.GetList(x => x.MallID == mallID).ToList();

                foreach (var category in productChosenCategory)
                {
                    //获取该分类下的所有的精选商品
                    var allProductChosen = ProductChosenRep.GetAllList(mallID, category.ID);

                    if (allProductChosen.Count > 0)
                    {
                        //获取rank最大值
                        long maxRank = allProductChosen.Max(x => x.Rank);

                        //更新所有rank=0的值为maxRank++
                        var target = allProductChosen.Where(x => x.Rank == 0).ToList();

                        long rankToChange = maxRank + 1;
                        foreach (var productChosen in target)
                        {
                            productChosen.Rank = rankToChange;

                            ProductChosenRep.UpdateByEntity(productChosen);
                           
                            rankToChange += 1;

                        }
                    }
                }

            }

        }

        /// <summary>
        /// 刷新精选商品分类的Rank值
        /// 所有重复的Rank值，留一个不变，其它修改为最大rank值+1
        /// </summary>
        /// <param name="mallIDs"></param>
        private void FlushProductChosenCategoryRank(IEnumerable<long> mallIDs)
        {
            foreach (long mallID in mallIDs)
            {
                Console.WriteLine();

                //1.获取该商场下所有的分类
                var productChosenCategory = ProductChosenCategoryRep.GetList(x => x.MallID == mallID).ToList();

                //2. 最大排序值
                var maxRank = productChosenCategory.Max(x => x.Rank);

                var targetRank = maxRank + 1;

                for (int i = 1; i < maxRank+1; i++)
                {
                    var chosenCategorySelectedByRank = productChosenCategory.Where(x => x.Rank == i).Skip(1).ToList();

                    if (chosenCategorySelectedByRank.Count > 0)
                    {
                        foreach (var item in chosenCategorySelectedByRank)
                        {
                            item.Rank = targetRank;
                            
                            Console.WriteLine("当前商场:" + mallID +" "+ item.Name+"的Rank值:"+item.Rank+"->"+targetRank);

                            ProductChosenCategoryRep.UpdateByEntity(item);

                            targetRank += 1;
                        }

                    }

                }
            }

        }


        /// <summary>
        /// 修复公共商品库价格规格同步缺失的问题
        /// 提供接口给PCL=商品列表页面，请不要随意删除或者更改
        /// </summary>
        /// <param name="mallIDs"></param>
        private void FixProductSpecExpensesData(List<MallConfig> mallConfigs,long ProductID=0)
        {
            using (UnitOfWork context = new UnitOfWork())
            {
                var allPublicProductList = new List<Product>();
                if (ProductID >= 0)
                {
                    allPublicProductList = context.ProductRep.GetList(x => x.ProductSource == ProductSource.PublicProduct && x.Status == Status.Normal && x.ID == ProductID).ToList();
                }
                else
                {
                    allPublicProductList = context.ProductRep.GetList(x => x.ProductSource == ProductSource.PublicProduct && x.Status == Status.Normal).ToList();
                }

                foreach (var mallConfig in mallConfigs)
                {
                    foreach (var product in allPublicProductList)
                    {
                        // 商场对应的价格体系处理
                        FixProductSpecExpenses(mallConfig, product, context);
                    }
                }
               
            }
        }

        /// <summary>
        /// 商场对应该公共商品的规格价格处理
        /// </summary>
        /// <param name="mallConfig">商场基础配置</param>
        /// <param name="product">商品实体</param>
        /// <param name="rawSpecList">公共商品拥有的所有规格集合</param>
        /// <param name="rawSpecExpensesList">公共商品规格价格描述</param>
        /// <param name="specExpensesUpdateDic">每个规格价格是否修改的描述（由保存公共商品规格成功后提供）</param>
        /// <param name="context">mysql上下文</param>
        /// <returns>默认规格的价格</returns>
        private bool FixProductSpecExpenses(MallConfig mallConfig, Product product, UnitOfWork context)
        {
            try
            {
                #region 获取公共商品层对应的所有 ProductSpec 和 其下所有的 ProductSpecExpenses
                List<ProductSpec> rawSpecList = context.ProductSpec.GetListByProductID(product.ID).ToList();
                if (rawSpecList == null || rawSpecList.Count == 0) { return true; }

                IEnumerable<long> rawSpecIDs = rawSpecList.Select(x => x.ID);
                List<ProductSpecExpenses> rawSpecExpensesList = context.ProductSpecExpenses.GetListBySpecIDs(0, product.ID, rawSpecIDs).ToList();
                if (rawSpecExpensesList == null || rawSpecExpensesList.Count == 0) { return true; }
                #endregion

                #region 获取商场自己对该公共商品配置的价格体系
                List<ProductSpecExpenses> mallSpecExpensesList = context.ProductSpecExpenses.GetListBySpecIDs(mallConfig.MallID, product.ID, rawSpecIDs).ToList();
                mallSpecExpensesList = (mallSpecExpensesList == null || mallSpecExpensesList.Count == 0) ? new List<ProductSpecExpenses>() : mallSpecExpensesList;
                #endregion

                #region 比对商场对该公共商品规格配置的区别
              
                if (rawSpecList.Count != mallSpecExpensesList.Count)
                {
                    foreach (var rawSpecExpenses in rawSpecExpensesList)
                    {
                        ProductSpecExpenses mallSpecExpenses = mallSpecExpensesList.FirstOrDefault(x => x.TemplateSpecExpensesID == rawSpecExpenses.ID);
                        if (mallSpecExpenses == null)  //公共商品新增了规格，对应商场中没有该规格的价格体系，得新增进去
                        {
                            ProductSpecExpenses mallSpecExpensesInsert = InsertProductSpecExpenses(mallConfig, rawSpecExpenses, context);
                            mallSpecExpensesList.Add(mallSpecExpensesInsert);
                        }
                        //修复价格规格数据，不做更新，仅仅查漏新增
                        //修复价格规格数据，不做删除，仅仅查漏新增
                    }
                }
                #endregion

            }
            catch (Exception)
            {

                throw;
            }
            return true;
        }

        /// <summary>
        /// 新增商场的规格价格
        /// </summary>
        /// <param name="mallConfig">商场基础配置</param>
        /// <param name="rawSpecExpenses">公共商品的规格价格</param>
        /// <param name="context">mysql上下文</param>
        private ProductSpecExpenses InsertProductSpecExpenses(MallConfig mallConfig, ProductSpecExpenses rawSpecExpenses, UnitOfWork context)
        {
            //新增规格下的价格配置
            ProductSpecExpenses mallSpecExpenses = Web.Util.ModelConverter.ConvertObject<ProductSpecExpenses, ProductSpecExpenses>(rawSpecExpenses);
            mallSpecExpenses.ID = 0;
            mallSpecExpenses.MallID = mallConfig.MallID;
            mallSpecExpenses.TemplateSpecExpensesID = rawSpecExpenses.ID;

            mallSpecExpenses.Points = ProductHelper.GetPointByPrice(mallConfig.ProductMoney, mallConfig.ProductBonus, mallSpecExpenses.SumPrice, mallSpecExpenses.Price);

            mallSpecExpenses.UpdateTime = DateTime.Now;
            mallSpecExpenses.CreateTime = DateTime.Now;

            context.ProductSpecExpenses.Insert(mallSpecExpenses);

            context.ProductSpecExpenses.Save();

            return mallSpecExpenses;
        }

        /// <summary>
        /// 刷新 商品分类 相关数据（第一部分上线）
        /// </summary>
        /// <param name="mallIDs">使用积分商城的商场ID集合</param>
        private void CustomerCategoryFlush_I(IEnumerable<long> mallIDs)
        {
            DateTime nowTime = DateTime.Now;

            #region 1. 将原先积分商城所有的 商品分类 相关 全部删除
            Console.WriteLine("将使用积分商城的 所有商场 的 商品分类 全部删除");
            //将使用积分商城的 所有商场 的 商品分类 全部删除
            CustomerCategoryRep.DeleteMany(x => mallIDs.Contains(x.MallID) || x.MallID == 0);

            //将使用积分商城的 所有商场 的 精选商品分类 全部删除
            Console.WriteLine("将使用积分商城的 所有商场 的 精选商品分类 全部删除");
            CustomerCategoryChosenRep.DeleteMany(x => mallIDs.Contains(x.MallID) || x.MallID == 0);

            //将使用积分商城的 所有商场 的 商品分类与商品对应关系 全部删除;
            Console.WriteLine("将使用积分商城的 所有商场 的 商品分类与商品对应关系 全部删除;");
            ProductCategoryMapRep.DeleteMany(x => mallIDs.Contains(x.MallID) || x.MallID == 0);
            #endregion

            #region 2. 在公共库 新增一个 一级分类“其他”并同步
            Console.WriteLine("在公共库 新增一个 一级分类“其他”并同步");
            CustomerCategory pclCustomerCategoryParent = new CustomerCategory()
            {
                MallID = 0,
                ShopID = 0,
                Name = "其他",
                IsParent = true,
                Status = Status.Normal,
                ProductSource = ProductSource.PublicProduct
            };
            CustomerCategoryRep.Insert(pclCustomerCategoryParent);
            //同步至各大商场
            PCLSyncBusiness.GetInstance.ConductCustomerCategory(pclCustomerCategoryParent);
            #endregion

            #region 3. 在公共库 新增一个 二级分类“其他”并同步
            Console.WriteLine("在公共库 新增一个 二级分类“其他”并同步");
            CustomerCategory pclCustomerCategoryChildren = new CustomerCategory()
            {
                MallID = 0,
                ShopID = 0,
                Name = "其他",
                IsParent = false,
                ParentID = pclCustomerCategoryParent.ID,
                ProductSource = ProductSource.PublicProduct,
                Status = Status.Normal
            };
            CustomerCategoryRep.Insert(pclCustomerCategoryChildren);
            //同步至各大商场
            PCLSyncBusiness.GetInstance.ConductCustomerCategory(pclCustomerCategoryChildren);
            #endregion

            #region 4. 将 公共商品 全部对应到 公共库 的 “其他”分类中 并同步
            Console.WriteLine("将 公共商品 全部对应到 公共库 的 “其他”分类中 并同步");
            using (UnitOfWork context = new UnitOfWork())
            {
                //获取所有公共商品
                List<Product> pclProductList = context.ProductRep.GetList(x => x.MallID == 0 && x.ProductSource == ProductSource.PublicProduct).ToList();

                //所有使用积分商城 的商场 所默认生成的 “其他”分类的集合
                List<CustomerCategory> mallCustomerCategoryList = CustomerCategoryRep.GetList(x => mallIDs.Contains(x.MallID) && !x.IsParent && x.ProductSource == ProductSource.SelfCreated && x.Name == "其他");
                Dictionary<long, CustomerCategory> mallCustomerCategoryDic = mallCustomerCategoryList.ToDictionary(x => x.MallID);

                //公共商品 与 公共层“其他”分类的对应关系集合
                List<ProductCategoryMap> pcMapList = new List<ProductCategoryMap>();
                //公共商品 与 商场层“其他”分类的对应关系集合
                List<ProductCategoryMap> mallMapList = new List<ProductCategoryMap>();

                foreach (var pclProduct in pclProductList)
                {
                    #region a. 公共商品 与 公共层“其他”分类的对应关系集合
                    ProductCategoryMap pclPCMap = new ProductCategoryMap()
                    {
                        CreateTIme = nowTime,
                        MallID = 0,
                        ProductID = pclProduct.ID,
                        ProductSource = ProductSource.PublicProduct,
                        IsDisplayOnList = true,
                        CustomerCategoryIDList = new List<long>() { pclCustomerCategoryChildren.ID }
                    };
                    ProductCategoryMapRep.Insert(pclPCMap);
                    #endregion

                    #region b. 公共商品 与 商场层“其他”分类的对应关系集合
                    foreach (var mallID in mallIDs)
                    {
                        CustomerCategory mallCustomerCategory = mallCustomerCategoryDic[mallID];
                        mallMapList.Add(new ProductCategoryMap()
                        {
                            CreateTIme = nowTime,
                            MallID = mallID,
                            ProductID = pclProduct.ID,
                            ProductSource = ProductSource.SelfCreated,
                            IsDisplayOnList = true,
                            LinkedID = pclPCMap.ID,
                            CustomerCategoryIDList = new List<long>() { mallCustomerCategory.ID }
                        });
                    }
                    #endregion
                }
                ProductCategoryMapRep.InsertBatch(mallMapList);
            }
            #endregion

            #region 5. 将 所有商场自建 商品 全部对应到 自己的“其他”分类中
            Console.WriteLine("将 所有商场自建 商品 全部对应到 自己的“其他”分类中");
            using (UnitOfWork context = new UnitOfWork())
            {
                //获取所有商场自建商品
                List<Product> productList = context.ProductRep.GetList(x => mallIDs.Contains(x.MallID) && x.ProductSource == ProductSource.SelfCreated).ToList();

                //所有使用积分商城 的商场 所默认生成的 “其他”分类的集合
                List<CustomerCategory> mallCustomerCategoryList = CustomerCategoryRep.GetList(x => mallIDs.Contains(x.MallID) && !x.IsParent && x.ProductSource == ProductSource.SelfCreated && x.Name == "其他");
                Dictionary<long, CustomerCategory> mallCustomerCategoryDic = mallCustomerCategoryList.ToDictionary(x => x.MallID);

                List<ProductCategoryMap> mallMapList = new List<ProductCategoryMap>();
                foreach (var product in productList)
                {
                    CustomerCategory mallCustomerCategory = mallCustomerCategoryDic[product.MallID];
                    mallMapList.Add(new ProductCategoryMap()
                    {
                        CreateTIme = nowTime,
                        MallID = product.MallID,
                        ProductID = product.ID,
                        ProductSource = ProductSource.SelfCreated,
                        IsDisplayOnList = true,
                        LinkedID = 0,
                        CustomerCategoryIDList = new List<long>() { mallCustomerCategory.ID }
                    });
                }
                //批量新增到数据库中
                ProductCategoryMapRep.InsertBatch(mallMapList);
            }
            #endregion

            #region 6. 将所有 聚合分类 的 首页展示数量设置为“8”
            ProductChosenCategoryRep.UpdateMany(x => mallIDs.Contains(x.MallID), u => u.Set(x => x.DisplayOnIndexCount, 8));
            #endregion
        }
    }
}
