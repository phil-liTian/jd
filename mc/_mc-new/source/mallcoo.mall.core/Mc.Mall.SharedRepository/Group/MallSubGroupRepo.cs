using System;
using System.Collections.Generic;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.SharedRepository
{
    /// <summary>
    /// 子集团仓储
    /// </summary>
    public class MallSubGroupRepo : SPMallBaseRepository_Mongo<MallSubGroup, long>
    {
        /// <summary>
        /// 查询用户所属子集团列表
        /// </summary>
        /// <param name="groupIDList">用户所属子集团ID集合</param>
        public List<MallSubGroup> GetSubGroup(List<long> subGroupIDList, List<long> groupIDList)
        {
            List<MallSubGroup> list = new List<MallSubGroup>();
            var filter = Filter.Where(x => x.Status == Status.Normal);
            if (subGroupIDList != null && subGroupIDList.Count != 0)
            {
                filter = Filter.And(filter, Filter.Where(x => subGroupIDList.Contains(x.ID)));
            }
            if (groupIDList != null && groupIDList.Count != 0)
            {
                filter = Filter.And(filter, Filter.Where(x => groupIDList.Contains(x.GroupID)));
            }
            var projection = Projection
                .Include(x => x.ID)
                .Include(x => x.Name)
                .Include(x => x.GroupID);
            list = GetList(filter: filter, projection: projection);
            return list;
        }
    }
}
