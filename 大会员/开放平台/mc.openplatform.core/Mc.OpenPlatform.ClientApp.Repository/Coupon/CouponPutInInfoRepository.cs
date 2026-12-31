using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 券投放信息--异步仓储
    /// </summary>
    public class CouponPutInInfoRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<CouponPutInInfo, long>
    {
        #region 获取投放ID【分页】
        /// <summary>
        /// 获取投放ID获取投放ID【分页】
        /// </summary>
        /// <param name="appID">应用ID</param>
        /// <param name="picmIDList">投放ID集合</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public async Task<List<long>> GetPICMIDPageByAPPID(string appID, List<long> picmIDList, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.AppID == appID && x.State == Mall.Enum.Status.Normal);
            if (picmIDList != null && picmIDList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => picmIDList.Contains(x.PICMID)));
            }

            var projection = Projection.Include(x => x.ID).Include(x => x.PICMID);
            var skipCount = (pageIndex - 1) * pageSize;

            List<CouponPutInInfo> couponPICMList = await GetListAsync(filter: filter, projection: projection, limit: pageSize, skip: skipCount);
            return couponPICMList.Select(x => x.PICMID).ToList();
        }
        #endregion
    }
}
