using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 敬酒送祝福活动仓储
    /// </summary>
    public class WineBlessActivityRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActivity, long>
    {
        public long GetPageTotalCount(long mallID, string nickName, string mobile, int? userType, DateTime? firstTimeStart, DateTime? firstTimeEnd)
        {
            var filter = GetPageFilter(mallID, nickName, mobile, userType, firstTimeStart, firstTimeEnd);

            return Count(filter);
        }

        public List<WineBlessActivity> GetPage(long mallID, string nickName, string mobile, int? userType, DateTime? firstTimeStart, DateTime? firstTimeEnd, int pageIndex, int pageSize)
        {
            var filter = GetPageFilter(mallID, nickName, mobile, userType, firstTimeStart, firstTimeEnd);
            var sort = Sort.Descending(x => x.CreateTime);
            var skipCount = (pageIndex - 1) * pageSize;

            return GetList(filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        private FilterDefinition<WineBlessActivity> GetPageFilter(long mallID, string nickName, string mobile, int? userType, DateTime? firstTimeStart, DateTime? firstTimeEnd)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(nickName))
            {
                filter &= Filter.Where(x => x.NickName == nickName);
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter &= Filter.Where(x => x.Mobile == mobile);
            }
            if (userType.HasValue)
            {
                if (userType.Value == 1)
                {
                    filter &= Filter.Where(x => !x.IsDistributor);
                }
                else if (userType.Value == 2)
                {
                    filter &= Filter.Where(x => x.IsDistributor);
                }
            }

            #region 首次发起时间
            if (firstTimeStart != null)
            {
                filter &= Filter.Where(x => x.FirstTime >= firstTimeStart);
            }
            if (firstTimeEnd != null)
            {
                filter &= Filter.Where(x => x.FirstTime <= firstTimeEnd);
            }
            #endregion

            return filter;
        }


    }
}
