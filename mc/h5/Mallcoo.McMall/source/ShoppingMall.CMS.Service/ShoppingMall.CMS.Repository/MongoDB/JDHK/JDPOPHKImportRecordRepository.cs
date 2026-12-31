using MongoDB.Driver;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.JDHK
{
    /// <summary>
    /// 京东pop店海库商品导入记录
    /// </summary>
    public class JDPOPHKImportRecordRepository : ShoppingMallBaseRepository_Mongo<JDPOPHKImportRecord, string>
    {
        /// <summary>
        /// 获取导入记录列表
        /// </summary>
        /// <param name="skuID"></param>
        /// <param name="importStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<long,List<JDPOPHKImportRecord>> GetList(string skuID, ImportStatusEnum importStatus, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(skuID)) {
                filter &= Filter.Where(x => x.SkuID == skuID);
            }
            if (importStatus != 0) {
                filter &= Filter.Where(x => x.ImportStatus == importStatus);
            }
            var count = this.Count(filter);
            var sort = Sort.Descending(x => x.CreateTime);
            var project = Projection.Exclude(x => x.Status).Exclude(x => x.UpdateTime).Exclude(x => x.CreatorID).Exclude(x => x.CategortIDs);
            var list = this.GetList(filter: filter, sort: sort,projection: project, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<JDPOPHKImportRecord>>(count, list);
        }
    }
}
