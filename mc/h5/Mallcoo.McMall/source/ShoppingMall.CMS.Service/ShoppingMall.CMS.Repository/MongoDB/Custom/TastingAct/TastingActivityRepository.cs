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
    /// 酉无忌品鉴会用户参与活动仓储
    /// </summary>
    public class TastingActivityRepository : ShoppingMallCustomBaseRep_Mongo<TastingActivity, long>
    {
        /// <summary>
        /// 获取列表分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="actStatus"></param>
        /// <param name="tacID"></param>
        /// <param name="composedTimeStart"></param>
        /// <param name="composedTimeEnd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<TastingActivity> GetPage(long mallID, long uid, string mobile, WineActivityStatus actStatus, string tacID, DateTime? composedTimeStart
            , DateTime? composedTimeEnd, DateTime? composedTimeEnd1, TastingActOrganizerType organizerType, string organizerMobile, string organizerName, int pageIndex, int pageSize)
        {
            var filter = GetPageFilter(mallID, uid, mobile, actStatus, tacID, composedTimeStart, composedTimeEnd, organizerType, organizerMobile, organizerName);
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
        /// <param name="tacID"></param>
        /// <param name="composedTimeStart"></param>
        /// <param name="composedTimeEnd"></param>
        /// <returns></returns>
        public long GetPageTotalCount(long mallID, long uid, string mobile, WineActivityStatus actStatus, string tacID, DateTime? composedTimeStart, DateTime? composedTimeEnd
            , TastingActOrganizerType organizerType, string organizerMobile, string organizerName)
        {
            var filter = GetPageFilter(mallID, uid, mobile, actStatus, tacID, composedTimeStart, composedTimeEnd, organizerType, organizerMobile, organizerName);

            return Count(filter);
        }

        /// <summary>
        /// 获取列表的查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="actStatus"></param>
        /// <param name="tacID"></param>
        /// <param name="composedTimeStart"></param>
        /// <param name="composedTimeEnd"></param>
        /// <returns></returns>
        private FilterDefinition<TastingActivity> GetPageFilter(long mallID, long uid, string mobile, WineActivityStatus actStatus, string tacID, DateTime? composedTimeStart
            , DateTime? composedTimeEnd, TastingActOrganizerType organizerType, string organizerMobile, string organizerName)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status != Mallcoo.Lib.Enum.Status.Deleted);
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
            if (!string.IsNullOrWhiteSpace(tacID))
            {
                filter &= Filter.Where(x => x.TacID == tacID);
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

            if (organizerType > 0)
            {
                filter &= Filter.Where(x => x.OrganizerType == organizerType);
            }
            if (!string.IsNullOrWhiteSpace(organizerMobile))
            {
                filter &= Filter.Where(x => x.OrganizerMobile == organizerMobile);
            }
            if (!string.IsNullOrWhiteSpace(organizerName))
            {
                filter &= Filter.Where(x => x.OrganizerName == organizerName);
            }

            return filter;
        }
    }
}
