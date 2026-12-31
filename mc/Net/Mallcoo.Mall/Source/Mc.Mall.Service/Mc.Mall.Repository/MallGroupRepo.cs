using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 集团商场 仓储
    /// </summary>
    public class MallGroupRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.MallGroup, long>
    {
        /// <summary>
        /// 根据ID列表查询集团列表，只返回基础信息
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<MallGroup>> GetMallGroupSimpleListByIds(List<long> idList)
        {
            var filter = Filter.Where(t => t.Status == Status.Normal && idList.Contains(t.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.ENName)
                .Include(x => x.Telphone).Include(x => x.Logo).Include(x => x.City)
                .Include(x => x.ProjectConfigID).Include(x => x.PrivateCRMGroupID);
            return await this.GetListAsync(filter, projection);
        }

        public async Task<List<MallGroup>> GetAllMallGroup()
        {
            var filter = Filter.Where(t => t.Status != Status.Deleted);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.ENName).Include(x => x.ProjectType).Include(x => x.Status);
            return await GetListAsync(filter, projection);
        }
    }
}
