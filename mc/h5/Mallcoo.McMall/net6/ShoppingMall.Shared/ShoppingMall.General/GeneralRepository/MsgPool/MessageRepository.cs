using MongoDB.Driver;
using ShoppingMall.Entity.MsgPool;
using ShoppingMall.Enum.other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ShoppingMall.General.GeneralRepository.MsgPool
{
    /// <summary>
    /// 消息分发表
    /// </summary>
    public class MessageRepository : ShoppingMallBaseRepository_Mongo<Message, string>
    {

        /// <summary>
        /// 获取消息记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="typeList"></param>
        /// <returns></returns>
        public List<Message> GetList(long mallId, List<SubMessageType> typeList, int limit = 20)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.RequestCount < 7);
            if (typeList?.Count > 0)
            {
                filter &= Filter.Where(x => typeList.Contains(x.Type));
            }
            DateTime startTime = DateTime.Now.AddDays(-10);
            filter &= Filter.Where(x => x.CreateTime > startTime);

            var sort = Sort.Ascending(x => x.CreateTime);
            var project = Projection.Include(x => x.ID).Include(x => x.MsgPoolID)
                .Include(x => x.CreateTime)
                .Include(x => x.Type);
            return GetList(filter, project, sort, limit: limit);

        }

        /// <summary>
        /// 更新请求数量
        /// </summary>
        /// <param name="ids"></param>
        public void UpdateRequestCount(List<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Inc(x => x.RequestCount, 1).Set(x => x.LastRequestTime, DateTime.Now);
            UpdateMany(filter, update);
        }
    }
}
