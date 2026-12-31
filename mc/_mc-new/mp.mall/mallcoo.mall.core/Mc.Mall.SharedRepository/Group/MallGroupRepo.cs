using System;
using System.Collections.Generic;
using Mc.Mall.Entity;
using Mc.Mall.Enum;

namespace Mc.Mall.SharedRepository
{
    /// <summary>
    /// 集团仓储
    /// </summary>
    public class MallGroupRepo : SPMallBaseRepository_Mongo<MallGroup, long>
    {

        /// <summary>
        /// 查询用户所属集团列表
        /// </summary>
        /// <param name="groupIDList">用户所属集团ID集合</param>
        /// <returns></returns>
        public List<MallGroup> GetGroup(List<long> groupIDList)
        {
            List<MallGroup> list = new List<MallGroup>();
            if (groupIDList == null || groupIDList.Count == 0)
            {
                return list;
            }
            var filter = Filter.Where(x => x.Status == Status.Normal);
            filter = Filter.Where(x => groupIDList.Contains(x.ID));
            list = GetList(filter: filter);
            return list;
        }

        /// <summary>
        /// 查询用户管理集团列表
        /// </summary>
        /// <param name="groupIDList">用户管理集团列表</param>
        /// <returns></returns>
        public List<MallGroup> GetGroupByCmsUser(List<long> groupIDList)
        {
            List<MallGroup> list = new List<MallGroup>();
            var filter = Filter.Where(x => x.Status == Status.Normal);
            if (groupIDList != null && groupIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => groupIDList.Contains(x.ID));
            }
            list = GetList(filter: filter);
            return list;
        }

        public List<MallGroup> GetList(string name, int pageIndex, int pageSize)
        {
            List<MallGroup> list = new List<MallGroup>();
            var filter = Filter.Where(x => (x.Name.Contains(name) || x.ENName.Contains(name)) && x.Status == Status.Normal);
            var sort = Sort.Ascending(x => x.Name);
            list = GetList(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public List<MallGroup> GetListByIds(List<long> idList)
        {
            List<Entity.MallGroup> list = null;
            var filter = Filter.Where(x => x.Status == Status.Normal && idList.Contains(x.ID));
            list = GetList(filter);
            return list;
        }
    }
}
