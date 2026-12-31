using Mc.HF.ContractModels;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.OrderCoupon;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Group;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JiTuan
{

    /// <summary>
    /// 
    /// </summary>
    public class JiTuanProductService
    {
        #region GetInstance
        private static Lazy<JiTuanProductService> _lazy = new Lazy<JiTuanProductService>(() => { return new JiTuanProductService(); });
        public static JiTuanProductService GetInstance => _lazy.Value;
        private JiTuanProductService() { }
        #endregion

        #region 仓储
        private GroupImportMallProductRecordRepository groupImportMallProductRecordRep => RepositoryContainer.Resolve<GroupImportMallProductRecordRepository>();


        private ProductCategoryMapRepository productCategoryMapRep => RepositoryContainer.Resolve<ProductCategoryMapRepository>();
        #endregion

        /// <summary>
        /// 商品导入任务
        /// </summary>
        /// <param name="maxExecuteCount"></param>
        /// <returns></returns>
        public JobResponse<string> ImportJob(int maxExecuteCount = 3)
        {
            var task = groupImportMallProductRecordRep.GetTask(maxExecuteCount);
            if (task == null)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var productCategoryList = productCategoryMapRep.GetList(x => x.GroupID == task.GroupID && task.ProductIDList.Contains(x.ProductID) && x.ProductSource == Enum.ProductSource.GroupPublicProduct);
            try
            {
                using (EFContext context = new EFContext())
                {
                    var productList = context.ProductDB.Where(x => x.MallID == task.MallID && task.ProductIDList.Contains(x.ID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();

                    foreach (var product in productList)
                    {
                        //非物流与自提商品不导入
                        if (product.DeliverType != Enum.DeliverType.Logistics && product.DeliverType != Enum.DeliverType.StorePickup && product.DeliverType != (Enum.DeliverType.StorePickup | Enum.DeliverType.Logistics))
                        {
                            continue;
                        }
                        if (product.ProductSource3TP != Enum.ProductSource3TP.None && product.ProductSource3TP != Enum.ProductSource3TP.MallCoo)
                        {
                            continue;
                        }

                        if (product.ProductPrepaidType != Enum.ProductPrepaidType.Common)
                        {
                            continue;
                        }
                        product.GroupID = task.GroupID;
                        product.ChannelID = task.ChannelID;
                        UpdateToGroupProduct(product, context, task.Creator, task.CreatorID);
                        var productCategory = productCategoryList.FirstOrDefault(x => x.ProductID == product.ID);
                        if (productCategory == null)
                        {
                            productCategory = new ProductCategoryMap();
                            productCategory.MallID = 0;
                            productCategory.GroupID = task.GroupID;
                            productCategory.ProductID = product.ID;
                            productCategory.ProductSource = Enum.ProductSource.GroupPublicProduct;
                            productCategory.CustomerCategoryIDList = task.CategoryIdList;
                            productCategory.IsDisplayOnList = true;
                            productCategoryMapRep.Insert(productCategory);
                        }
                        else
                        {
                            productCategory.CustomerCategoryIDList = task.CategoryIdList;
                            productCategoryMapRep.UpdateOne(x => x.ID == productCategory.ID, productCategory);
                        }
                        SkuSyncBusiness.GetInstance.ConductGroupProduct(product, userId: task.CreatorID, userName: task.Creator);
                    }
                }
            }
            catch (Exception ex)
            {
                groupImportMallProductRecordRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "导入报错：" + ex.Message);
                return JobResponse<string>.Bad("执行报错：" + ex.Message);
            }
            groupImportMallProductRecordRep.UpdTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "导入成功");
            return JobResponse<string>.Ok("执行成功");

        }

        /// <summary>
        /// 将项目商品变成 集团商品
        /// </summary>
        /// <param name="product"></param>
        /// <param name="context"></param>
        /// <param name="userName"></param>
        /// <param name="userId"></param>
        private void UpdateToGroupProduct(Product product, EFContext context, string userName, long userId)
        {
            string sql = "update `product` set groupid=@groupId,channelId=@channelId,UpdateTime=@now,Updator=@userName,UpdatorID=@userId where id=@id and (groupid!=@groupId or channelId!=@channelId)";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@groupId",product.GroupID),
                new MySqlParameter("@channelId",product.ChannelID),
                new MySqlParameter("@now",DateTime.Now),
                new MySqlParameter("@userId",userId),
                new MySqlParameter("@userName",userName),
                new MySqlParameter("@id",product.ID),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
