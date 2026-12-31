using Mallcoo.Mall.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Repository
{
    /// <summary>
    /// 下载数据
    /// </summary>
    public class ExportExcelRepository : MallSPBaseRepository_Mongo<ExportExcel, long>
    {
        /// <summary>
        /// 查询需要导出的数据
        /// </summary>
        /// <param name="exportExcelType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ExportExcel>> GetList( ExportExcelType exportExcelType,int pageIndex=1,int pageSize=10)
        {
            var filter =Filter.And(Filter.Eq(nameof(ExportExcel.ExportExcelType), exportExcelType), Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue));
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Ascending(x => x.ID);
            return await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);
        }

        /// <summary>
        /// 修改记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="exportExcelStatus"></param>
        /// <param name="desc"></param>
        /// <param name="downLoadUrl"></param>
        /// <returns></returns>
        public async Task ModifyResult(long id, ExportExcelStatus exportExcelStatus,string desc,string downLoadUrl)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ID), id);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus),exportExcelStatus)
                               .Set(nameof(ExportExcel.DownloadUrl),downLoadUrl)
                               .Set(nameof(ExportExcel.Desc),desc);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 判断是否已经执行过
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> CheckExportIn(long id)
        {
            var filter = Filter.And(Filter.Eq(nameof(ExportExcel.ID), id), Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue));
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn).Set(nameof(ExportExcel.ExportInTime),DateTime.Now);
            var findEn= await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }



    }
}
