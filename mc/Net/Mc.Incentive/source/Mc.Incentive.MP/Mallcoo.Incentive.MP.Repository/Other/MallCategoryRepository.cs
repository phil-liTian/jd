using Mc.Incentive.Repository.Mongo;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.MP.Repository
{
    public class MallCategoryRepositoryAsync : MallSPBaseRepository_Mongo<MallCategory, long>
    {
        /// <summary>
        /// 根据业态ID集合，获取对应的业态集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<MallCategory>> GetParenList(long mallID)
        {
            //var filter = Filter.Where(x => x.MallID == mallID && codes.Contains(x.Code) && x.Status == Mall.Enum.Status.Normal);
            var filter = Filter.Where(x => x.MallID == mallID && x.ParentID == 0 && x.Status == Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.Code).Include(x => x.Name);
            return await GetListAsync(filter, projection);
        }
    }
}
