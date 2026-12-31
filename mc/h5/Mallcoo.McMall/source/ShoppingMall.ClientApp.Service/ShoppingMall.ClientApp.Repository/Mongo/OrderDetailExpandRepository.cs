using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 订单明细扩展表 仓储
    /// </summary>
    public class OrderDetailExpandRepository : ShoppingMallBaseRepository_Mongo<OrderDetailExpand, long>
    {
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList"></param>
        public void AddBatch(List<OrderDetailExpand> entityList)
        {
            InsertBatch(entityList);
        }

        /// <summary>
        /// 保存渠道码信息
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <param name="channelType"></param>
        /// <param name="channelCode"></param>
        /// <param name="platformLimitType"></param>
        public void UpdateForChannelCode(long orderDetailId, ChannelTypeEnum channelType, string channelCode, PlatformLimitTypeEnum platformLimitType)
        {
            var filter = Filter.Where(x => x.OrderDetailID == orderDetailId);
            var update = Update.Set(x => x.ChannelType, channelType).Set(x => x.ChannelCode, channelCode).Set(x => x.PlatformLimitType, platformLimitType)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 保存第三方商品关联扩展信息
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <param name="channelType"></param>
        /// <param name="channelCode"></param>
        /// <param name="platformLimitType"></param>
        public void UpdateForProductExpand(long orderDetailId, List<ThirdSku> thirdSkuList, string rechargeMobile)
        {
            var filter = Filter.Where(x => x.OrderDetailID == orderDetailId);
            var update = Update.Set(x => x.ThirdSkuList, thirdSkuList).Set(x => x.RechargeMobile, rechargeMobile)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 保存物流模板重要信息
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <param name="deliverTempId"></param>
        /// <param name="shoulderFreightType"></param>
        /// <param name="satisfyPinkageType"></param>
        public void UpdateForDeliverTemp(long orderDetailId, long deliverTempId, ShoulderFreightType shoulderFreightType, SatisfyPinkageType satisfyPinkageType)
        {
            var filter = Filter.Where(x => x.OrderDetailID == orderDetailId);
            var update = Update.Set(x => x.DeliverTemplateID, deliverTempId).Set(x => x.ShoulderFreightType, shoulderFreightType).Set(x => x.SatisfyPinkageType, satisfyPinkageType)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
