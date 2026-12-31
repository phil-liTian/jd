using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ClearProductInfoFlushBusiness
    {
        #region GetInstance
        private static Lazy<ClearProductInfoFlushBusiness> _lazy = new Lazy<ClearProductInfoFlushBusiness>(() => { return new ClearProductInfoFlushBusiness(); });
        public static ClearProductInfoFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private ClearProductInfoFlushBusiness() { }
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

        #region 清除指定商场和商户的数据
        /// <summary>
        /// 清除数据
        /// </summary>
        /// <param name="mallID">需要清除数据的商场ID</param>
        /// <param name="shopID">需要清除数据的商户ID</param>
        public void Clear(long mallID, long shopID)
        {
            Console.WriteLine("开始清除流程， 本次需要清除数据的商场ID：{0}，商户ID：{1}", mallID, shopID);

            MallConfigRep.DeleteMany(x => x.MallID == mallID);
            Console.WriteLine("清除商场基础配置 成功，开始 清除商品分组");
            Console.WriteLine("----------------------------------------");

            CustomerCategoryRep.DeleteMany(x => x.MallID == mallID);
            Console.WriteLine("清除商品分组 成功，开始 清除运费模板");
            Console.WriteLine("----------------------------------------");

            DeliverTemplateRep.DeleteMany(x => x.MallID == mallID);
            Console.WriteLine("清除运费模板 成功，开始 清除商品信息");
            Console.WriteLine("----------------------------------------");

            ClearProduct(mallID, shopID);
            Console.WriteLine("清除商品信息 成功，开始 清除精选商品分类");
            Console.WriteLine("----------------------------------------");

            CustomerCategoryChosenRep.DeleteMany(x => x.MallID == mallID);
            Console.WriteLine("清除精选商品分类 成功，开始 清除精选商品");
            Console.WriteLine("----------------------------------------");

            ProductChosenRep.DeleteMany(x => x.MallID == mallID);
            ProductChosenCategoryRep.DeleteMany(x => x.MallID == mallID);
            Console.WriteLine("清除精选商品 成功");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("恭喜，商场ID：{0}，商户ID：{1} 清除数据流程完成", mallID, shopID);
            Console.WriteLine("----------------------------------------");
        }

        #region 清除商品数据
        /// <summary>
        /// 清除商品数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        private void ClearProduct(long mallID, long shopID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var productList = work.ProductRep.GetList(x => x.MallID == mallID && x.ShopID == shopID).ToList();
                if (productList == null || productList.Count == 0) { return; }

                var productIDList = productList.Select(x => x.ID).ToList();

                //清除商品数据
                string productDeleteSql = string.Format("delete from  `product` where MallID = {0} and ShopID = {1}", mallID, shopID);
                int productDeleteResult = work.ExecuteSqlCommand(productDeleteSql);
                work.Save();



                //work.ProductRep.Delete(x => x.MallID == mallID && x.ShopID == shopID);
                //work.Save();

                //work.PropertyRep.Delete(x => productIDList.Contains(x.ProductID));

                //清除商品规格配置
                foreach (var productID in productIDList)
                {
                    string propertyDeleteSql = string.Format("delete from `product_property` where ProductID = {0}", productID);
                    int propertyDeleteResult = work.ExecuteSqlCommand(propertyDeleteSql);
                    work.Save();

                    string propertyValueDeleteSql = string.Format("delete from `product_property_value` where ProductID = {0}", productID);
                    int propertyValueDeleteResult = work.ExecuteSqlCommand(propertyValueDeleteSql);
                    work.Save();

                    string productSpecExpensesDeleteSql = string.Format("delete from `product_spec_expenses` where ProductID = {0}", productID);
                    int productSpecExpnsesDeleteResult = work.ExecuteSqlCommand(productSpecExpensesDeleteSql);
                    work.Save();

                    string productDescDeleteSql = string.Format("delete from `product_desc` where ProductID = {0}", productID);
                    int productDescDeleteResult = work.ExecuteSqlCommand(productDescDeleteSql);
                    work.Save();
                }

                //清除商品规格配置值
                //work.PropertyValueRep.Delete(x => productIDList.Contains(x.ProductID));


                //清除商品规格
                ///work.ProductSpec.Delete(x => x.MallID == mallID);
                string productSpecDeleteSql = string.Format("delete from `product_spec` where MallID = {0}", mallID);
                int productSpecDeleteResult = work.ExecuteSqlCommand(productSpecDeleteSql);
                work.Save();

                //清除商品规格扩展
                //work.ProductSpecExpenses.Delete(x => productIDList.Contains(x.ProductID));
                //work.Save();

                //清除商品描述
                //work.ProductDesc.Delete(x => productIDList.Contains(x.ProductID));
                //work.Save();

                //清除商品图片
                PhotoRep.DeleteMany(x => x.Type == Enum.PhotoType.ProductPhoto && productIDList.Contains(x.RID));

                //清除商品与分组对应关系
                ProductCategoryMapRep.DeleteMany(x => productIDList.Contains(x.ProductID) && x.MallID == mallID);
            }
        }
        #endregion

        #endregion
    }
}
