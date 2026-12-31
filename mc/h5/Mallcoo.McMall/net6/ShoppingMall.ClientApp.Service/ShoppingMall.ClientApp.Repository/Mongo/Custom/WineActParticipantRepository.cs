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
    /// 酒局活动参与人
    /// </summary>
    public class WineActParticipantRepository : ShoppingMallCustomBaseRep_Mongo<WineActParticipant, long>
    {
        /// <summary>
        /// 获取指定一批酒局活动对应的参与人记录集合
        /// </summary>
        /// <param name="waIDs">酒局活动ID集合</param>
        /// <returns></returns>
        public List<WineActParticipant> GetListByWAs(IEnumerable<long> waIDs)
        {
            var filter = Filter.Where(x => waIDs.Contains(x.WaID));
            var sort = Sort.Ascending(x => x.CreateTime);

            return GetList(filter, sort: sort, limit: 1000);
        }

        /// <summary>
        /// 获取指定一个酒局对应的参与人记录集合
        /// </summary>
        /// <param name="waID">酒局活动ID</param>
        /// <returns></returns>
        public List<WineActParticipant> GetListByWA(long waID)
        {
            return GetListByWAs(new List<long>() { waID });
        }

        /// <summary>
        /// 获取指定用户的点亮酒杯参与记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public WineActParticipant GetByUser(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID);
            return Get(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(WineActParticipant entity)
        {
            Insert(entity, MongoDB.Driver.WriteConcern.Acknowledged);
        }
    }
}
