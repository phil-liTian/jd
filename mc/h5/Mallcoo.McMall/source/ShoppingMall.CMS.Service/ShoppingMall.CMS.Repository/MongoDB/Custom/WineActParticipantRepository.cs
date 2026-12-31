using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 酒局活动参与人 仓储
    /// </summary>
    public class WineActParticipantRepository : ShoppingMallCustomBaseRep_Mongo<WineActParticipant, long>
    {
        /// <summary>
        /// 获取指定酒局活动对应的全部参与人列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="waID"></param>
        /// <returns></returns>
        public List<WineActParticipant> GetListByWa(long mallID, long waID)
        {
            var filter = Filter.Where(x => x.WaID == waID && x.MallID == mallID);
            var sort = Sort.Ascending(x => x.CreateTime);

            return GetList(filter, sort: sort, limit: 500);
        }

        /// <summary>
        /// 获取酒局集合对应的参与人集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="waIDs"></param>
        /// <returns></returns>
        public List<WineActParticipant> GetListByWas(long mallID, IEnumerable<long> waIDs)
        {
            var filter = Filter.Where(x => waIDs.Contains(x.WaID) && x.MallID == mallID);
            var sort = Sort.Ascending(x => x.CreateTime);

            return GetList(filter, sort: sort);
        }
    }
}
