using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 操作记录
    /// </summary>
    public class CatOperationRecordService
    {
        /// <summary>
        /// 猫管家操作记录仓储
        /// </summary>
        private CatOperationRecordRespository catOperationAsync
        {
            get { return RepositoryContainer.Resolve<CatOperationRecordRespository>(); }
        }

        /// <summary>
        /// 券冻结
        /// </summary>
        private CatOptCouponRespository catOptRes
        {
            get
            {
                return RepositoryContainer.Resolve<CatOptCouponRespository>();
            }
        }

        /// <summary>
        /// 操作记录新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(CatOperationRecord entity)
        {
            return await catOperationAsync.Insert_Async(entity: entity);
        }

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
        public async Task<Tuple<List<CatOperationRecord>, long>> GetList_Async(long mallId,long catSendID, CatOperatorType? opType, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            return await catOperationAsync.GetList_Async(mallId: mallId,catSendID: catSendID, opType: opType, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
        }

    }
}
