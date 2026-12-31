using MongoDB.Driver;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 消息推送配置
    /// </summary>
    public class MessageConfigRepository : ShoppingMallBaseRepository_Mongo<MessageConfig, long>
    {
        /// <summary>
        /// 获取商场 消息推送配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public MessageConfig GetByMallId(long mallId)
        {
            var filter = Filter.Where(x => x.MallId == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Exclude(x => x.Status).Exclude(x => x.CreateTime).Exclude(x => x.Creator)
                .Exclude(x => x.CreatorID).Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return base.Get(filter: filter, projection: project);
        }

    }
}
