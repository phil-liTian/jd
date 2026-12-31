using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 生成PDF任务表
    /// </summary>
    public class GeneratePDFRepositoryAsync : MallSPBaseRepository_Mongo<GeneratePDF, long>
    {
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="isSuccess">是否下载成功</param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<GeneratePDF>, long>> GetTupleList(long mid, long uid, ExportExcelStatus status, DateTime? startTime, DateTime? endTime, bool? isSuccess, int skip = 0, int limit = 10)
        {
            //取得查询条件
            var filter = GetSelWhere(mid: mid, uid: uid, status: status, startTime: startTime, endTime: endTime, isSuccess: isSuccess);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, skip: skip, limit: limit, sort: Sort.Descending(x => x.ID));
            return new Tuple<List<GeneratePDF>, long>(list, count);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="isSuccess">是否成功</param>
        /// <returns></returns>
        private FilterDefinition<GeneratePDF> GetSelWhere(long mid, long uid, ExportExcelStatus status, DateTime? startTime, DateTime? endTime, bool? isSuccess)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.MallID), mid) & Filter.Eq(nameof(GeneratePDF.UID), uid);
            if (isSuccess.HasValue)
            {
                filter = filter & Filter.Eq(nameof(GeneratePDF.IsDownLoad), isSuccess.Value);
            }
            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(GeneratePDF.DownLoadTime), startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lt(nameof(GeneratePDF.DownLoadTime), endTime.Value.AddDays(1));
            }
            if (status > 0)
            {
                filter = filter & Filter.Gte(nameof(GeneratePDF.Status), status);
            }

            return filter;
        }
    }
}
