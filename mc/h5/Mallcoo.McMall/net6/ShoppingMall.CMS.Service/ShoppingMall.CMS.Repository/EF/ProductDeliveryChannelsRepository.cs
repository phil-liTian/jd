using EntityFramework.Repository;
using Mc.Mall.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum.ProductDelivery;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF
{
    /// <summary>
    /// 商品投放渠道(支持同个商品投放多个渠道，但当前产品设计一个商品仅投放一个渠道)
    /// 代码逻辑上暂时按照产品设计处理
    /// </summary>
    public class ProductDeliveryChannelsRepository : EFRepository<ProductDeliveryChannels, long>
    {
        public ProductDeliveryChannelsRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 更新是否仅直播间展示
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="onlyLiveBroadcast"></param>
        /// <param name="userName"></param>
        /// <param name="userId"></param>
        public void UpdateEntity(long productId, bool onlyLiveBroadcast, string userName, long userId)
        {
            string sql = $" update `product_delivery_channels` set only_liveBroadcast = @onlyLiveBroadcast" +
                $",update_time=@updateTime " +
                $",update_id=@updateId " +
                $",updator=@updator " +
                $"where product_id = @productId and channel_type=24;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@onlyLiveBroadcast",onlyLiveBroadcast),
                new MySqlParameter("@productId",productId),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updateId",userId),
                new MySqlParameter("@updator",userName),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 更新投放状态
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="offSale"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void UpdateOnSaleStatus(long id, DeliveryChannelStatus status, long userId, string userName)
        {
            string sql = $" update `product_delivery_channels` set sale_status = @saleStatus" +
                $",update_time=@updateTime " +
                $",update_id=@updateId " +
                $",updator=@updator " +
                $"where ID = @id ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@saleStatus",(int)status),
                new MySqlParameter("@id",id),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updateId",userId),
                new MySqlParameter("@updator",userName),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
