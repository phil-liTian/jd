using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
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
        /// 更新第三方商品id
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productID"></param>
        /// <param name="productId"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void UpdateThirdProductID(UnitOfWork work, long productID, string thirdProductId)
        {
            //更新该规格对应的商品的总库存
            string sqlStr = (" update product_delivery_channels set third_product_id=@thirdProductId where product_id = @productId and  channel_type=@channelType and third_product_id !=@thirdProductId and `biz_status`=1;");

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@thirdProductId",thirdProductId),
                new MySqlParameter("@productId",productID),
                new MySqlParameter("@channelType",(int)DeliveryChannelType.TiktokApplet),
           };
            work.context.Database.ExecuteSqlCommand(sqlStr, parms);
        }
    }
}
