using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 组织架构仓储
    /// </summary>
    public class OrganizationRepository : BaseRepo_SP_Mall_Mongo<Organization, long>
    {

        /// <summary>
        /// 查询所有组织架构信息
        /// </summary>
        /// <returns></returns>
        public List<Organization> GetAllOrgList()
        {
            var filter = Filter.Eq(x => x.IsDel, 0);
            return GetList(filter);
        }

        /// <summary>
        /// 以集团或商场ID查询组织架构信息
        /// </summary>
        /// <param name="codes"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<Organization> GetOrgList(List<long> codes, int type)
        {
            var filter = Filter.In(x => x.Code, codes);
            filter &= Filter.Eq(x => x.Type, type);
            filter &= Filter.Eq(x => x.IsDel, 0);
            return GetList(filter);
        }

        /// <summary>
        /// 以组织ID查询组织架构信息
        /// </summary>
        /// <param name="orgIds"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<Organization> GetOrgListByIds(List<long> orgIds, int type = 0)
        {
            var filter = Filter.In(x => x.ID, orgIds);
            if (type > 0)
            {
                filter &= Filter.Eq(x => x.Type, type);
            }
            filter &= Filter.Eq(x => x.IsDel, 0);
            return GetList(filter);
        }


        /// <summary>
        /// 查询一个集团下商场组织架构信息
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public List<Organization> GetGroupOrgList(long groupId)
        {
            var filter = Filter.Eq(x => x.GroupID, groupId);
            filter &= Filter.Eq(x => x.Type, 3);
            filter &= Filter.Eq(x => x.IsDel, 0);
            return GetList(filter);
        }

        /// <summary>
        /// 查询集团下除商场外的组织信息
        /// </summary>
        /// <param name="groupIds"></param>
        /// <returns></returns>
        public List<Organization> GetGroupOrgListExceptMall(List<long> groupIds)
        {
            var filter = Filter.In(x => x.GroupID, groupIds);
            filter &= Filter.In(x => x.Type, new int[] { 1, 2 });
            filter &= Filter.Eq(x => x.IsDel, 0);
            return GetList(filter);
        }
    }
}
