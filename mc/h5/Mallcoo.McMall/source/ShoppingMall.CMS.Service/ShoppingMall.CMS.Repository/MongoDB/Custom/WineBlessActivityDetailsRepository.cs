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
    /// 祝福详情仓储
    /// </summary>
    public class WineBlessActivityDetailsRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActivityDetails, string>
    {
        public long GetPageTotalCount(long mallID, string roundNo, long uid, int type)
        {
            var filter = GetPageFilter(mallID, roundNo, uid, type);
            return Count(filter);
        }

        public List<WineBlessActivityDetails> GetPage(long mallID, string roundNo, long uid, int type, int pageIndex, int pageSize)
        {
            var filter = GetPageFilter(mallID, roundNo, uid, type);
            var sort = Sort.Descending(x => x.CreateTime);
            var skipCount = (pageIndex - 1) * pageSize;
            return GetList(filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        private FilterDefinition<WineBlessActivityDetails> GetPageFilter(long mallID, string roundNo, long uid, int type)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (type == 1)
            {
                filter &= Filter.Where(x => x.UID == uid);
            }
            else if (type == 2)
            {
                filter &= Filter.Where(x => x.AcceptUID == uid);
            }

            return filter;
        }

        /// <summary>
        /// 导出查询
        /// </summary>
        public long GetPageTotalCount(long mallID, string nickName, string mobile, bool? isDistributor, DateTime? firstTimeStart, DateTime? firstTimeEnd, bool isSend)
        {
            var filter = GetPageFilter(mallID, nickName, mobile, isDistributor, firstTimeStart, firstTimeEnd, isSend);
            return Count(filter);
        }

        /// <summary>
        /// 导出查询
        /// </summary>
        public List<WineBlessActivityDetails> GetPage(long mallID, string nickName, string mobile, bool? isDistributor, DateTime? firstTimeStart, DateTime? firstTimeEnd, bool isSend, int pageIndex, int pageSize)
        {
            var filter = GetPageFilter(mallID, nickName, mobile, isDistributor, firstTimeStart, firstTimeEnd, isSend);
            var sort = Sort.Descending(x => x.CreateTime);
            var skipCount = (pageIndex - 1) * pageSize;
            return GetList(filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        private FilterDefinition<WineBlessActivityDetails> GetPageFilter(long mallID, string nickName, string mobile, bool? isDistributor, DateTime? firstTimeStart, DateTime? firstTimeEnd, bool isSend)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!isSend)
            {
                filter &= Filter.Where(x => x.IsAccetpBless);
            }
            if (!string.IsNullOrWhiteSpace(nickName))
            {
                filter &= Filter.Where(x => x.NickName == nickName);
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter &= Filter.Where(x => x.Mobile == mobile);
            }
            if (firstTimeStart.HasValue)
            {
                filter &= Filter.Where(x => x.FirstTime >= firstTimeStart.Value);
            }
            if (firstTimeEnd.HasValue)
            {
                filter &= Filter.Where(x => x.FirstTime <= firstTimeEnd.Value);
            }
            if (isDistributor.HasValue)
            {
                filter &= Filter.Where(x => x.IsDistributor == isDistributor);
            }

            return filter;
        }
    }
}
