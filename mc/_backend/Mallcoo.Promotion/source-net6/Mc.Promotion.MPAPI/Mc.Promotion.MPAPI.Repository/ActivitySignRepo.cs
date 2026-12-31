using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Repository
{
    /// <summary>
    /// 活动报名
    /// </summary>
    public class ActivitySignRepo : MallSPBaseRepository_Mongo<PromotionSign, long>
    {
        #region 获取活动下的报名记录
        /// <summary>
        /// 获取活动下的报名记录
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<Tuple<List<PromotionSign>,long>> GetMySignList(GetSignListRequest request)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, request.MallID),
                                Filter.Eq(x => x.PromotionID, request.ActID),
                                Filter.Eq(x => x.Status, Mall.Enum.Status.Normal),
                                Filter.Eq(x => x.IsInValidate,false)
                );
            if (!string.IsNullOrEmpty(request.KeyWord))
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.Mobile,request.KeyWord)
                    );
            }
            if(request.SearchType > 0)
            {
                switch (request.SearchType)
                {
                    case 1:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.AuditStatus, Mall.Enum.AuditStatus.NotAudit)
                                );
                        break;
                    case 2:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.IsConsumed, false)
                                );
                        break;
                    case 3:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.IsConsumed, true)
                                );
                        break;
                    default:
                        break;
                }
            }

            var sort = Sort.Descending(x => x.ID);
            var totoalCount = await base.CountAsync(filter: filter);
            if(request.PageID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Lt(x => x.ID, request.PageID)
                    );
                var list = await base.GetListAsync(filter: filter, sort: sort, limit: request.PageSize);
                return new Tuple<List<PromotionSign>, long>(list,totoalCount);
            }
            else
            {
                var skip = (request.PageIndex - 1) * request.PageSize;
                var list = await base.GetListAsync(filter: filter, sort: sort, limit: request.PageSize, skip: skip);
                return new Tuple<List<PromotionSign>, long>(list, totoalCount);
            }

        }
        #endregion
    }
}
