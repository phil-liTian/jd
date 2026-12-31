using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.MP.Repository
{
    /// <summary>
    /// 操作记录(发券方名称与增减数量)
    /// </summary>
    [DependencyIoc(typeof(CatOperationRecordRespository))]
    public class CatOperationRecordRespository : CatCouponBaseRepositoryAsync_Mongo<CatOperationRecord, long>
    {
        #region 操作记录新增

        /// <summary>
        /// 操作记录新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(CatOperationRecord entity)
        {
            await base.InsertAsync(entity: entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }
        #endregion

        #region 操作记录列表
        /// <summary>
        /// 操作记录列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="opType">操作类型</param>
        /// <param name="startTime">操作开始时间</param>
        /// <param name="endTime">操作结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatOperationRecord>,long>> GetList_Async(long mallId,long catSendID, CatOperatorType? opType,DateTime? startTime,DateTime? endTime,int pageIndex=1,int pageSize = 10)
        {
            var filter = Filter.Eq(nameof(CatOperationRecord.MallID), mallId);
            if (catSendID > 0)
            {
                filter = filter & Filter.Eq(nameof(CatOperationRecord.CatSendID), catSendID);
            }
            if (opType.HasValue && (int)opType.Value>0)
            {
                filter = filter & Filter.Eq(nameof(CatOperationRecord.OperatorType), opType.Value);
            }
            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(CatOperationRecord.OperatTime), startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lt(nameof(CatOperationRecord.OperatTime), endTime.Value.AddSeconds(1));
            }
            var _skip = (pageIndex - 1) * pageSize;
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: _skip);
            return new Tuple<List<CatOperationRecord>, long>(list, count);
        }
        #endregion

        #region 数据导入

        ///// <summary>
        ///// 获取ID大于等于55177的数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task<List<CatOperationRecord>> GetImportData()
        //{
        //    var filter = Filter.Gte(nameof(CatOperationRecord.ID), 55177);
        //    var list = await base.GetListAsync(filter: filter);
        //    return list;
        //}
        #endregion
    }
}
