using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Other
{
    /// <summary>
    /// 平台佣金配置表 仓储
    /// </summary>
    public class PlatformBrokerageConfigRepository : ShoppingMallBaseRepository_Mongo<PlatformBrokerageConfig, long>
    {
        /// <summary>
        /// 获取指定商场和渠道对应的平台分账商场配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="channelID"></param>
        /// <returns></returns>
        public PlatformBrokerageConfig GetByMallAndChannel(long mallID, long channelID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductChannelID == channelID && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return Get(filter);
        }
    }
}
