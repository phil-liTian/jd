using EntityFramework.Repository;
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
