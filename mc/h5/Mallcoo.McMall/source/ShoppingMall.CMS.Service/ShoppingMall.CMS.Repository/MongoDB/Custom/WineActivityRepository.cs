using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 酒局活动仓储
    /// </summary>
    public class WineActivityRepository : ShoppingMallCustomBaseRep_Mongo<WineActivity, long>
    {
        /// <summary>
        /// 获取列表分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="actStatus"></param>
        /// <param name="actNo"></param>
        /// <param name="composedTimeStart"></param>
        /// <param name="composedTimeEnd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<WineActivity> GetPage(long mallID, long uid, string mobile, WineActivityStatus actStatus, string actNo, DateTime? composedTimeStart, DateTime? composedTimeEnd, int pageIndex, int pageSize)
        {
            var filter = GetPageFilter(mallID, uid, mobile, actStatus, actNo, composedTimeStart, composedTimeEnd);
            var sort = Sort.Descending(x => x.CreateTime);
            var skipCount = (pageIndex - 1) * pageSize;

            return GetList(filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取列表查询条件的总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="actStatus"></param>
        /// <param name="actNo"></param>
        /// <param name="composedTimeStart"></param>
        /// <param name="composedTimeEnd"></param>
        /// <returns></returns>
        public long GetPageTotalCount(long mallID, long uid, string mobile, WineActivityStatus actStatus, string actNo, DateTime? composedTimeStart, DateTime? composedTimeEnd)
        {
            var filter = GetPageFilter(mallID, uid, mobile, actStatus, actNo, composedTimeStart, composedTimeEnd);

            return Count(filter);
        }

        /// <summary>
        /// 获取列表的查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="actStatus"></param>
        /// <param name="actNo"></param>
        /// <param name="composedTimeStart"></param>
        /// <param name="composedTimeEnd"></param>
        /// <returns></returns>
        private FilterDefinition<WineActivity> GetPageFilter(long mallID, long uid, string mobile, WineActivityStatus actStatus, string actNo, DateTime? composedTimeStart, DateTime? composedTimeEnd)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (uid > 0)
            {
                filter &= Filter.Where(x => x.UID == uid);
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter &= Filter.Where(x => x.Mobile == mobile);
            }
            if (actStatus != WineActivityStatus.None)
            {
                filter &= Filter.Where(x => x.ActStatus == actStatus);
            }
            if (!string.IsNullOrWhiteSpace(actNo))
            {
                filter &= Filter.Where(x => x.ActNo == actNo);
            }

            #region 合成时间
            if (composedTimeStart != null)
            {
                filter &= Filter.Where(x => x.ComposedTime >= composedTimeStart);
            }
            if (composedTimeEnd != null)
            {
                filter &= Filter.Where(x => x.ComposedTime <= composedTimeEnd);
            }
            #endregion

            return filter;
        }


        #region 刷数据专用

        /// <summary>
        /// 获取一批待处理批次号的酒局列表
        /// </summary>
        /// <param name="maxID">当前最大ID</param>
        /// <param name="limit">每批次获取的数据量</param>
        /// <returns></returns>
        public List<WineActivity> GetActNoFlushList(long maxID, int limit)
        {
            var filter = Filter.Where(x => x.ID > maxID);
            var projection = Projection.Include(x => x.ID).Include(x => x.ActNo);
            var sort = Sort.Ascending(x => x.ID);

            return GetList(filter, projection, sort, limit);
        }

        /// <summary>
        /// 获取一批待处理创建数量的酒局列表
        /// </summary>
        /// <param name="maxID">当前最大ID</param>
        /// <param name="limit">每批次获取的数据量</param>
        /// <returns></returns>
        public List<WineActivity> GetLimitCountFlushList(long maxID, int limit)
        {
            var filter = Filter.Where(x => x.ID > maxID && x.ActStatus == WineActivityStatus.Composed);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.UID).Include(x => x.Mobile);
            var sort = Sort.Ascending(x => x.ID);

            return GetList(filter, projection, sort, limit);
        }

        /// <summary>
        /// 批量修改酒局中的活动批次号
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="actNo"></param>
        public void UpdateBatchActNo(IEnumerable<long> ids, string actNo)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.ActNo, actNo);

            UpdateMany(filter, update);
        }
        #endregion
    }
}
