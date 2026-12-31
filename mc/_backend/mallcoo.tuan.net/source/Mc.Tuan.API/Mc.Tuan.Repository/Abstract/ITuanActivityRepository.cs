using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface ITuanActivityRepository
    {
        /// <summary>
        /// 获取单个营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<TuanActivity> GetActivityById(long mallId, long Id = 0);
        /// <summary>
        /// 获取营销活动列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="IdList"></param>
        /// <returns></returns>
        Task<List<TuanActivity>> GetActivityByIds(long mallId, IEnumerable<long> IdList);

        /// <summary>
        /// 获取商品限购机会活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="paging"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<Dictionary<long, List<TuanActivity>>> GetActivity(long mallID, string name, bool paging, int? pageIndex, int? pageSize);

        /// <summary>
        /// 同步获取进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        TuanActivity GetTuanActivitySync(long mallId, long Id);

        /// <summary>
        /// 根据IDs查询营销活动列表
        /// </summary>
        /// <param name="activityIds"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<TuanActivity>> DoGetActivityListByIDs(List<long> activityIds, long mallId);

        /// <summary>
        /// 获取所有营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<List<TuanActivity>> GetAllActivity(List<long> mallIds);
    }
}
