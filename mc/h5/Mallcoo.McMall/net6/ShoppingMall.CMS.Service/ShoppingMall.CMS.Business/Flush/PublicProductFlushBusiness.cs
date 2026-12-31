using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 公共商品刷数据
    /// </summary>
    public class PublicProductFlushBusiness
    {
        #region GetInstance
        private static Lazy<PublicProductFlushBusiness> _lazy = new Lazy<PublicProductFlushBusiness>(() => { return new PublicProductFlushBusiness(); });
        public static PublicProductFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private PublicProductFlushBusiness() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 商品分组 - 仓储
        /// </summary>
        CustomerCategoryRepository CustomerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }
        /// <summary>
        /// 精选分类 - 仓储
        /// </summary>
        ProductChosenCategoryRepository ProductChosenCategoryRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenCategoryRepository>(); }
        }

        /// <summary>
        /// 商品与商品分组对应关系 - 仓储
        /// </summary>
        ProductCategoryMapRepository ProductCategoryMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        /// <summary>
        /// 商场基础配置
        /// </summary>
        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        /// <summary>
        /// 运费模板 - 仓储
        /// </summary>
        DeliverTemplateRepository DeliverTemplateRep
        {
            get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); }
        }
        #endregion

        /// <summary>
        /// 每次最多获取的数据条数
        /// </summary>
        private const int PAGE_SIZE = 500;

        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");

            try
            {
                using (UnitOfWork context = new UnitOfWork())
                {
                    ////清除之前的 公共商品模板 数据
                    //ClearPublicTemplate(context);
                    ////给商品规格的价格，新加的MallID做关联
                    //SetSpecExpenses(context, 1);
                    //商品与商品分组对应关系 数据处理
                    SetProductCategoryMap(context, 1);
                }

                ////运费模板 数据处理
                //SetDeliverTemplate();
                
                ////商品分组 数据处理
                //SetCustomerCategory();
                ////精选分组 数据处理
                //SetProductChosenCategory();
                ////商场配置 数据处理
                //SetMallConfig();

                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        #region 清除之前的 公共商品模板 数据
        /// <summary>
        /// 清除之前的 公共商品模板 数据
        /// </summary>
        private void ClearPublicTemplate(UnitOfWork context)
        {
            Console.WriteLine("开始清除之前公共商品模板的无用数据");

            //将原先冗余的数据全部刷为一致
            List<Product> updateProductList = context.ProductRep.GetList(x => x.ProductSource == Enum.ProductSource.None || x.ProductSource == (Enum.ProductSource)2).ToList();
            if (updateProductList == null || updateProductList.Count == 0)
            {
                Console.WriteLine("未找到“x.ProductSource == Enum.ProductSource.None || x.ProductSource == (Enum.ProductSource)2”的数据");
            }
            else
            {
                foreach (var product in updateProductList)
                {
                    product.ProductSource = Enum.ProductSource.SelfCreated;
                    context.ProductRep.Update(product);
                }
                context.ProductRep.Save();
            }

            #region 将原先 公共商品模板 数据去掉
            //获取所有公共商品模板
            List<Product> productList = context.ProductRep.GetList(x => x.ProductSource == ((Enum.ProductSource)3)).ToList();
            if (productList == null || productList.Count == 0) { Console.WriteLine("未找到x.ProductSource == ((Enum.ProductSource)3)的数据"); return; }
            IEnumerable<long> productIDs = productList.Select(x => x.ID);

            /**
             * 注：报错，错误信息：
             * You have an error in your SQL syntax; check the manual that corresponds to your MySQL server version for the right syntax to use near '[dbo].[product_spec]
                FROM [dbo].[product_spec] AS j0 INNER JOIN (
                SELECT
                1 AS' at line 1
             */
            //int specDeleteCount = context.ProductSpec.Delete(x => productIDs.Contains(x.ProductID));
            //int specExpensesCount = context.ProductSpecExpenses.Delete(x => productIDs.Contains(x.ProductID));
            //int productCount = context.ProductRep.Delete(x => productIDs.Contains(x.ID));

            string productIDsString = string.Join(",", productIDs.ToArray());
            int specDeleteCount = context.ExecuteSqlCommand(string.Format("delete from `product_spec` where `ProductID` in ({0})", productIDsString), new System.Data.SqlClient.SqlParameter[0]);
            int specExpensesCount = context.ExecuteSqlCommand(string.Format("delete from `product_spec_expenses` where `ProductID` in ({0})", productIDsString), new System.Data.SqlClient.SqlParameter[0]);
            int productCount = context.ExecuteSqlCommand(string.Format("delete from `product` where `ID` in ({0})", productIDsString), new System.Data.SqlClient.SqlParameter[0]);

            Console.WriteLine("共删除product表数据{0}条，product_spec表数据{1}条，product_spec_expenses表数据{2}条", productCount, specDeleteCount, specExpensesCount);

            #region 将原先公共商品模板上的 “ChannelID”全部改为“0”
            int updateChannelIDCount = context.ExecuteSqlCommand("UPDATE `product` SET ChannelID = 0 WHERE `ProductSource` IN (1,2,3);", new System.Data.SqlClient.SqlParameter[0]);
            Console.WriteLine("共修改 Product 表上 ChannelID 为 0 的数据 {0} 条", updateChannelIDCount);
            #endregion

            context.Save();
            #endregion

            Console.WriteLine("公共商品模板的无用数据清除完成");
        }
        #endregion

        #region 给商品规格的价格，新加的MallID做关联
        /// <summary>
        /// 给商品规格的价格，新加的MallID做关联
        /// </summary>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="context">mysql对象</param>
        private void SetSpecExpenses(UnitOfWork context, int pageIndex)
        {
            Console.WriteLine("开始给商品的价格做MallID关联（第{0}页的{1}条数据）", pageIndex, PAGE_SIZE);

            List<ProductSpecExpenses> specExpensesList = context.ProductSpecExpenses.GetList(x => x.Status == Mc.Mall.Enum.Status.Normal, o => o.OrderBy(m => m.ID), pageIndex: pageIndex, pageSize: PAGE_SIZE).ToList();
            if (specExpensesList == null || specExpensesList.Count == 0) { Console.WriteLine("未获取到商品规格的价格数据"); return; }

            IEnumerable<long> productIDs = specExpensesList.Select(x => x.ProductID);
            List<Product> productList = context.ProductRep.GetList(x => productIDs.Contains(x.ID)).ToList();
            Dictionary<long, Product> productDic = null;
            if (productList != null && productList.Count > 0) { productDic = productList.ToDictionary(x => x.ID); }
            if (productDic == null) { productDic = new Dictionary<long, Product>(); }

            foreach (var specExpenses in specExpensesList)
            {
                //注：在product中有对应则将MallID改成一致，没有则直接删除（表示垃圾数据）
                if (productDic.ContainsKey(specExpenses.ProductID))
                {
                    specExpenses.MallID = productDic[specExpenses.ProductID].MallID;
                    context.ProductSpecExpenses.Update(specExpenses);
                }
                else
                {
                    context.ProductSpecExpenses.Delete(specExpenses.ID);
                    Console.WriteLine("ProductSpecExpensesID为“{0}”规格价格的ProductID“{1}”在product中没有找到对应数据，已删除", specExpenses.ID, specExpenses.ProductID);
                }
            }
            context.ProductSpecExpenses.Save();

            Console.WriteLine("本批次商品的价格做MallID关联完成");

            #region 开始下一批次的数据处理
            if (specExpensesList.Count >= PAGE_SIZE)
            {
                pageIndex += 1;
                SetSpecExpenses(context, pageIndex);
            }
            #endregion
        }
        #endregion

        #region 运费模板 数据处理
        /// <summary>
        /// 运费模板 数据处理
        /// </summary>
        private void SetDeliverTemplate()
        {
            var update = DeliverTemplateRepository.Update.Set(x => x.TierType, Enum.TierType.Self);
            var updateResult = DeliverTemplateRep.UpdateMany(x => x.TierType != Enum.TierType.Public, update, writeConcern: WriteConcern.Acknowledged);

            Console.WriteLine("运费模板（DeliverTemplate表）将之前所有的 数据的 “TierType” 刷成 1 完成，共修改了“{0}”条数据", updateResult.ModifiedCount);
            Console.WriteLine("---------------------------------------------------------------------");
        }
        #endregion

        #region 商品分组 数据处理
        /// <summary>
        /// 商品分组 数据处理
        /// </summary>
        private void SetCustomerCategory()
        {
            var update = CustomerCategoryRepository.Update.Set(x => x.ProductSource, Enum.ProductSource.SelfCreated);
            var updateResult = CustomerCategoryRep.UpdateMany(x => true, update, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

            Console.WriteLine("商品分组（CustomerCategory表）将之前所有数据加的 ProductSource 刷成 1 完成，共修改了“{0}”条数据", updateResult.ModifiedCount);
            Console.WriteLine("---------------------------------------------------------------------");
        }
        #endregion

        #region 精选分组 数据处理
        /// <summary>
        /// 精选分组 数据处理
        /// </summary>
        private void SetProductChosenCategory()
        {
            var update = ProductChosenCategoryRepository.Update.Set(x => x.ProductSource, Enum.ProductSource.SelfCreated).Set(x => x.IsDisplayOnIndex, true);
            var updateResult = ProductChosenCategoryRep.UpdateMany(x => true, update, writeConcern: WriteConcern.Acknowledged);

            Console.WriteLine("精选分组（ProductChosenCategory表）将之前所有的 ProductSource 刷成 1 和 将 IsDisplayOnIndex 刷成 true 完成，共修改了“{0}”条数据", updateResult.ModifiedCount);
            Console.WriteLine("---------------------------------------------------------------------");
        }
        #endregion

        #region 商品与商品分组对应关系 数据处理
        /// <summary>
        /// 商品与商品分组对应关系 数据处理
        /// </summary>
        /// <param name="context">mysql对象</param>
        /// <param name="pageIndex">当前页码</param>
        private void SetProductCategoryMap(UnitOfWork context, int pageIndex)
        {
            Console.WriteLine("开始给商品与商品分组的关系做MallID关联（第{0}页的{1}条数据）", pageIndex, PAGE_SIZE);

            //获取对应商品与分组对应关系
            int skipCount = (pageIndex - 1) * PAGE_SIZE;
            List<ProductCategoryMap> pcMapList = ProductCategoryMapRep.GetList(x => true, limit: PAGE_SIZE, skip: skipCount);
            if (pcMapList == null || pcMapList.Count == 0) { Console.WriteLine("未找到商品与商品分组对应关系数据"); return; }

            //获取对应的商品数据
            IEnumerable<long> productIDs = pcMapList.Select(x => x.ProductID);
            List<Product> productList = context.ProductRep.GetList(x => productIDs.Contains(x.ID)).ToList();
            if (productList != null && productList.Count > 0)
            {
                Dictionary<long, Product> productDic = null;
                if (productList != null && productList.Count > 0) { productDic = productList.ToDictionary(x => x.ID); }
                if (productDic == null) { productDic = new Dictionary<long, Product>(); }

                #region 将 MallID 写入 商品与商品分组对应关系 中
                foreach (var pcMap in pcMapList)
                {
                    if (!productDic.ContainsKey(pcMap.ProductID)) { continue; }

                    ProductCategoryMapRep.UpdateOne(x => x.ID == pcMap.ID, u => u.Set(m => m.MallID, productDic[pcMap.ProductID].MallID));
                }
                #endregion
            }
            else
            {
                if (productList == null || productList.Count == 0) { Console.WriteLine("根据商品分组对应关系中的商品ID，在商品表中未找到对应的商品"); }
            }
            
            #region 开始执行下一批次数据
            if (pcMapList.Count >= PAGE_SIZE)
            {
                pageIndex++;
                SetProductCategoryMap(context, pageIndex);
            }
            #endregion

            Console.WriteLine("本批次商品与商品关系做MallID关联完成");
            Console.WriteLine("---------------------------------------------------------------------");
        }
        #endregion

        #region 商场配置 数据处理
        private void SetMallConfig()
        {
            #region 获取所有需要处理的MallID的配置
            string mallConfigMallIDs = System.Configuration.ConfigurationManager.AppSettings["MallConfigMallIDs"];
            if (string.IsNullOrWhiteSpace(mallConfigMallIDs)) { Console.WriteLine("未找到MallConfigMallIDs的配置，无法对商场配置做数据处理"); return; }
            List<long> mcMallIDList = mallConfigMallIDs.Split(',').Select(x => Convert.ToInt64(x)).ToList();
            #endregion

            #region 将对应的所有配置的“IsPointMall”置为“true”，表示这些是在积分商城中使用的商场，与良食局中区别开
            foreach (var mallID in mcMallIDList)
            {
                MallConfigRep.UpdateOne(x => x.MallID == mallID, u => u.Set(m => m.IsPointMall, true));
            }
            #endregion

            Console.WriteLine("商场配置 数据处理，共处理了“{0}”个商场的配置", mcMallIDList.Count);
            Console.WriteLine("---------------------------------------------------------------------");
        }
        #endregion
    }
}
