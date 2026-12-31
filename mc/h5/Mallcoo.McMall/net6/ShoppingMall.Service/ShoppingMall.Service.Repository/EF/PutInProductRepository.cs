using EntityFramework.Repository;
using Mc.Mall.Enum;
using Microsoft.Win32;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations.Model;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.Service.Repository
{
    public class PutInProductRepository : EFRepository<PutInProduct, long>
    {
        public PutInProductRepository(DbContext context)
           : base(context)
        {
        }

        /// <summary>
        /// 扣减库存返回库存不足的商品
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="addItems"></param>
        /// <param name="updItems"></param>
        /// <param name="delItems"></param>
        /// <returns></returns>
        public List<PutInProduct> DeuctInventory(long mallid, List<PutInProduct> addItems, List<PutInProduct> updItems, List<PutInProduct> delItems)
        {
            List<PutInProduct> result = new List<PutInProduct>();

            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;

            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                for (int i = 0; i < delItems.Count; i++)
                {
                    var sqlStr = GetDeleteSql(delItems[i]);
                    var res = context.Database.ExecuteSqlCommand(sqlStr, new SqlParameter[0]);//此处一定成功
                    if (res < 3) //小于3表示有表数据更新失败
                    {
                        throw new Exception("换库存失败");
                    }
                }

                for (int i = 0; i < updItems.Count; i++)
                {
                    var sqlStr = GetUpdateSql(updItems[i]);
                    var res = context.Database.ExecuteSqlCommand(sqlStr, new SqlParameter[0]);
                    if (res < 3) //小于3表示有表数据更新失败
                    {
                        result.Add(updItems[i]);
                    }
                }
                for (int i = 0; i < addItems.Count; i++)
                {
                    var sqlStr = GetAddSql(addItems[i]);
                    var res = context.Database.ExecuteSqlCommand(sqlStr, new SqlParameter[0]);
                    if (res < 3) //小于3表示有表数据更新失败
                    {
                        result.Add(addItems[i]);
                    }
                }
                if (result.Count == 0)
                {
                    scope.Complete();
                }

                return result;
            }

        }

      
        private string GetDeleteSql(PutInProduct delItem)
        {
            StringBuilder delSqlBuilder = new StringBuilder();
            //更新product_spec 表
            delSqlBuilder.Append($" update product_spec,putinproduct set product_spec.StoreCount=product_spec.StoreCount+putinproduct.storeovercount ");
            delSqlBuilder.Append($" where product_spec.ID=putinproduct.skuid and product_spec.ProductID= putinproduct.ProductID ");
            delSqlBuilder.Append($" and putinproduct.skuid={delItem.SkuID} and putinproduct.ProductID={delItem.ProductID} and putinproduct.PutType={(int)delItem.PutType} and putinproduct.ThirdID='{delItem.ThirdID}' and putinproduct.ChildItemId='{delItem.ChildItemId}';");
            //更新 product
            delSqlBuilder.Append($" update product,putinproduct set product.StoreCount = product.StoreCount + putinproduct.storeovercount ");
            delSqlBuilder.Append($" where product.ID = putinproduct.ProductID  ");
            delSqlBuilder.Append($" and putinproduct.skuid={delItem.SkuID} and putinproduct.ProductID={delItem.ProductID} and putinproduct.PutType={(int)delItem.PutType} and putinproduct.ThirdID='{delItem.ThirdID}' and putinproduct.ChildItemId='{delItem.ChildItemId}';");
            //更新 putinproduct
            delSqlBuilder.Append($" update putinproduct set StoreCount =StoreCount- storeovercount,storeovercount=0,`Status`={(int)Status.Deleted},`updatorid`={delItem.UpdatorID},`updator`='{RepositoryConfig.GetEnCodeParam(delItem.Updator)}',`updatetime`='{delItem.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")}'");
            delSqlBuilder.Append($" where SkuID={delItem.SkuID} and ProductID={delItem.ProductID} and putinproduct.PutType={(int)delItem.PutType} and putinproduct.ThirdID='{delItem.ThirdID}' and putinproduct.ChildItemId='{delItem.ChildItemId}';");
            return delSqlBuilder.ToString();
        }

        private string GetUpdateSql(PutInProduct updItem) {
            StringBuilder updSqlBuilder = new StringBuilder();
            //更新 product_spec
            updSqlBuilder.Append($"update product_spec set StoreCount=StoreCount-{updItem.StoreCount} where ID={updItem.SkuID} and ProductID={updItem.ProductID}");
            if (updItem.StoreCount > 0)
            {
                updSqlBuilder.Append($" and StoreCount>={updItem.StoreCount}");
            }
            updSqlBuilder.Append($"; ");
            //更新 product
            updSqlBuilder.Append($" update product set StoreCount=StoreCount-{updItem.StoreCount} where ID={updItem.ProductID}");
            if (updItem.StoreCount > 0)
            {
                updSqlBuilder.Append($" and StoreCount>={updItem.StoreCount}");
            }
            updSqlBuilder.Append($"; ");

            //更新 putinproduct
            updSqlBuilder.Append($" update putinproduct set StoreCount = StoreCount+{updItem.StoreCount},storeovercount=storeovercount+{updItem.StoreCount} ,`updatorid`={updItem.UpdatorID},`updator`='{RepositoryConfig.GetEnCodeParam(updItem.Updator)}',`updatetime`='{updItem.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")}'");
            updSqlBuilder.Append($" where SkuID={updItem.SkuID} and ProductID={updItem.ProductID} and putinproduct.PutType={(int)updItem.PutType} and putinproduct.ThirdID='{updItem.ThirdID}' and putinproduct.ChildItemId='{updItem.ChildItemId}'");


            if (updItem.StoreCount < 0)
            {
                updSqlBuilder.Append($" and storeovercount>={-updItem.StoreCount}");
            }
            updSqlBuilder.Append($"; ");
            return updSqlBuilder.ToString();
         
        }

        private string GetAddSql(PutInProduct addItem) {
            StringBuilder addSqlBuilder = new StringBuilder();
            //更新 product_spec
            addSqlBuilder.Append($"update product_spec set StoreCount=StoreCount-{addItem.StoreCount} where ID={addItem.SkuID} and ProductID={addItem.ProductID}");
            addSqlBuilder.Append($" and StoreCount>={addItem.StoreCount};");
            //更新 product
            addSqlBuilder.Append($" update product set StoreCount=StoreCount-{addItem.StoreCount} where ID={addItem.ProductID}");
            addSqlBuilder.Append($" and StoreCount>={addItem.StoreCount};");

            //新增数据 putinproduct
            addSqlBuilder.Append($" INSERT `putinproduct` (`mallid`,`shopid`,`puttype`,`productsource`,`productid`,`skuid`,`storecount`,`storeovercount`,`thirdid`,`thirdname`,`status`,`creatorid`,`creator`,`createtime`,`updatorid`,`updator`,`updatetime`,`ChildItemId`)");
            addSqlBuilder.Append($"  VALUES ({addItem.MallID},{addItem.ShopID},{(int)addItem.PutType},{(int)addItem.ProductSource},{addItem.ProductID},{addItem.SkuID},{addItem.StoreCount},{addItem.StoreCount},'{addItem.ThirdID}','{RepositoryConfig.GetEnCodeParam(addItem.ThirdName)}',1,{addItem.CreatorId},'{RepositoryConfig.GetEnCodeParam(addItem.Creator)}','{addItem.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")}',{addItem.UpdatorID},'{RepositoryConfig.GetEnCodeParam(addItem.Updator)}','{addItem.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")}',{addItem.ChildItemId}); ");
           
            return addSqlBuilder.ToString();
        }
    }
}
