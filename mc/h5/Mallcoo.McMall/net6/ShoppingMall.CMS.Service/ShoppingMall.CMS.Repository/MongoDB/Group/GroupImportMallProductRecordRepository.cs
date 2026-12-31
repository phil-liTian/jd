using ShoppingMall.Entity;
using ShoppingMall.Entity.Group;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Group
{
    public class GroupImportMallProductRecordRepository : ShoppingMallBaseRepository_Mongo<GroupImportMallProductRecord, long>
    {

        /// <summary>
        /// 获取记录
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="channelID"></param>
        /// <param name="importStatus"></param>
        /// <param name="importTimeStart"></param>
        /// <param name="importTimeEnd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<long, List<GroupImportMallProductRecord>> GetList(long groupID, long mallID, long channelID, int importStatus, DateTime importTimeStart, DateTime importTimeEnd, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.GroupID == groupID);
            if (mallID > 0)
            {
                filter &= Filter.Where(x => x.MallID == mallID);
            }
            if (channelID > 0)
            {
                filter &= Filter.Where(x => x.ChannelID == channelID);
            }
            if (importStatus > 0)
            {
                var importStatusEnum = (ExecuteStatusEnum)importStatus;
                filter &= Filter.Where(x => x.ExecuteStatus == importStatusEnum);
            }
            if (importTimeStart != default)
            {
                filter &= Filter.Where(x => x.CreateTime >= importTimeStart);
            }
            if (importTimeEnd != default)
            {
                filter &= Filter.Where(x => x.CreateTime <= importTimeEnd);
            }
            long count = this.Count(filter);
            var sort = Sort.Descending(x => x.CreateTime);
            var list = this.GetList(filter: filter, sort: sort, skip: (pageIndex - 1) * pageSize, limit: pageSize);
            return new Tuple<long, List<GroupImportMallProductRecord>>(count, list);
        }
    }
}
