using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 用户领取详细记录表
    /// </summary>
    public class PromotionUserReceiveDetailRepo : MallSPBaseRepository_Mongo<PromotionUserReceiveDetail, long>
    {
        #region 查询用户领取信息
        /// <summary>
        /// 查询用户列表记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="promotionID"></param>
        /// <param name="userID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<PromotionUserReceiveDetail>,long>> GetUserReceiveList(long mallId,long? promotionID,long userID,int? searchType,int pageIndex=1,int pageSize=10)
        {
            var filter = Filter.And(
                                Filter.Eq(x=>x.MallID,mallId),
                                Filter.Eq(x=>x.UserID,userID)
                );
            if(promotionID.HasValue && promotionID.Value>0)
            {
                filter = Filter.And(filter, Filter.Eq(x => x.PromotionID, promotionID.Value));
            }
            if (searchType.HasValue)
            {
                if(searchType.Value == 1)
                {
                    filter = Filter.And(filter,Filter.Eq(x => x.ReceiveStatus, Enum.PromotionExecuteStatus.Success));
                }else if (searchType.Value == 2)
                {
                    filter = Filter.And(filter, Filter.Eq(x => x.ReceiveStatus, Enum.PromotionExecuteStatus.Failure));
                }else if(searchType.Value == 3)
                {
                    var statues = new List<Enum.PromotionExecuteStatus>();
                    statues.Add(Enum.PromotionExecuteStatus.Queue);
                    statues.Add(Enum.PromotionExecuteStatus.Executing);
                    filter = Filter.And(filter,
                                        Filter.In(x => x.ReceiveStatus, statues)
                        );
                }
            }
            var count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return new Tuple<List<PromotionUserReceiveDetail>, long>(list, count);
        }

        #endregion

        #region 查询
        /// <summary>
        /// 查询当天领取数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="promotionID"></param>
        /// <returns></returns>
        public async Task<long> GetReceiveCount(long mallId,long promotionID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Gte(x => x.ReceiveTime,DateTime.Now.Date),
                                Filter.Lt(x => x.ReceiveTime,DateTime.Now.Date.AddDays(1)),
                                Filter.Ne(x => x.ReceiveStatus, Enum.PromotionExecuteStatus.Failure)
                );
            return await base.CountAsync(filter: filter);
        }
        public async Task<long> GetReceiveCount(long mallId, long promotionID,long picmid)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.PICMID, picmid),
                                Filter.Gte(x => x.ReceiveTime, DateTime.Now.Date),
                                Filter.Lt(x => x.ReceiveTime, DateTime.Now.Date.AddDays(1)),
                                Filter.Ne(x => x.ReceiveStatus, Enum.PromotionExecuteStatus.Failure)
                );
            return await base.CountAsync(filter: filter);
        }
        #endregion

        #region 查询
        /// <summary>
        /// 查询用户领取情况
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="mallId"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<List<PromotionUserReceiveDetail>> GetListByOrderID(long orderID,long mallId,long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID,orderID),
                                Filter.Eq(x => x.MallID,mallId),
                                Filter.Eq(x => x.UserID,userID)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion
    }
}
