using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 酒局活动合成后消息通知任务表 仓储
    /// </summary>
    public class TastingActComposedInformTaskRepository : ShoppingMallCustomBaseRep_Mongo<TastingActComposedInformTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(TastingActComposedInformTask entity)
        {
            Insert(entity);
        }
    }
}
