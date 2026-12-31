using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class PQRSceneRepo : MallSPBaseRepository_Mongo<PQRScene, string>
    {
        /// <summary>
        /// 获取场景列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <param name="keyword">关键字</param>
        /// <param name="businessType">业务类型</param>
        /// <param name="status">场景状态</param>
        /// <returns>场景列表</returns>
        public async Task<IEnumerable<PQRScene>> GetList(long? mallId, int pageIndex, int pageSize, string keyword, PQRBusinessType? businessType, Status? status)
        {
            var filter = GetFilter(mallId, keyword, businessType, status);

            return await GetListAsync(filter, null, Sort.Descending(t => t.UpdateTime), pageSize, (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 获取查询总数
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="businessType">业务类型</param>
        /// <param name="status">场景状态</param>
        /// <returns>查询结果数据总量</returns>
        public async Task<long> GetCount(long? mallId, string keyword, PQRBusinessType? businessType, Status? status)
        {
            var filter = GetFilter(mallId, keyword, businessType, status);
            //var list = await GetListAsync(filter);

            //return list != null && list.Count > 0 ? list.Count : 0;

            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 根据参数组合查询条件
        /// </summary>
        /// <param name="mallId">商场</param>
        /// <param name="keyword">关键字</param>
        /// <param name="businessType">业务类型</param>
        /// <param name="status">场景状态</param>
        /// <returns>查询条件</returns>
        private FilterDefinition<PQRScene> GetFilter(long? mallId, string keyword, PQRBusinessType? businessType, Status? status)
        {
            var list = new List<FilterDefinition<PQRScene>>();

            if (mallId.HasValue)
            {
                list.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                list.Add(Filter.Where(x => x.Scene.Contains(keyword)));
            }
            if (businessType.HasValue && businessType != 0)
            {
                list.Add(Filter.Eq(x => x.BusinessType, businessType.Value));
            }
            if (status.HasValue)
            {
                list.Add(Filter.Eq(x => x.Status, status.Value));
            }

            return Filter.And(list);
        }
    }
}
