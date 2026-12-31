using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Incentive.Repository.Mongo;

namespace Mc.Incentive.Service.Repository.SP_UserCenter
{
    ///// <summary>
    ///// 消费积分记录表-异步仓储（仅查询）
    ///// </summary>
    //public class ConsBonusHistoryRepositoryAsync
    //{
    //    private _ConsBonusHistoryRepositoryAsync _repository;
    //    public ConsBonusHistoryRepositoryAsync()
    //    {
    //        _repository = new _ConsBonusHistoryRepositoryAsync();
    //    }

    //    ///// <summary>
    //    ///// 根据TradeID获取对应的消费积分记录实体
    //    ///// </summary>
    //    ///// <param name="mid"></param>
    //    ///// <param name="tradeID"></param>
    //    ///// <returns></returns>
    //    //public async Task<ConsBonusHistory> GetByTradeID(long mid, string tradeID)
    //    //{
    //    //    var filter = _ConsBonusHistoryRepositoryAsync.Filter.Where(x => x.TradeID == tradeID);
    //    //    var projection = _ConsBonusHistoryRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.ShopID).Include(x => x.CommercialTypeID);
    //    //    return await _repository.GetAsync(filter: filter, projection: projection);
    //    //}

    //    ///// <summary>
    //    ///// 获取该用户满足基本条件的当前的小票集合（针对当前满赠和当前用户）
    //    ///// </summary>
    //    ///// <param name="mid">MallID</param>
    //    ///// <param name="uid">UserID</param>
    //    ///// <param name="enableStartTime">满赠开始时间</param>
    //    ///// <param name="enableEndTime">满赠结束时间</param>
    //    ///// <returns></returns>
    //    //public async Task<List<ConsBonusHistory>> GetListByMeetIBRID(long mid, long uid, DateTime enableStartTime, DateTime enableEndTime)
    //    //{
    //    //    //注：ClientUser.Enum.ConsRefundType.UnRefund：只有处于未退单状态的小票才可以用
    //    //    var filter = _ConsBonusHistoryRepositoryAsync.Filter.Where(x => x.TradeTime.HasValue && x.TradeTime >= enableStartTime && x.TradeTime <= enableEndTime
    //    //    && x.MallID == mid && x.UserID == uid && x.RealAmount > 0 && x.ShopID.HasValue && x.CommercialTypeID.HasValue
    //    //    && x.ConsRefundType == ClientUser.Enum.ConsRefundType.UnRefund);
    //    //    var projection = _ConsBonusHistoryRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.ShopID).Include(x => x.CommercialTypeID)
    //    //        .Include(x => x.RealAmount).Include(x => x.RealBonus).Include(x => x.TradeTime).Include(x => x.TradeID).Include(x => x.TradeSerialNo);
    //    //    return await _repository.GetListAsync(filter: filter, projection: projection);
    //    //}

    //    ///// <summary>
    //    ///// 根据小票ID集合，获取该用户对应的所有小票信息
    //    ///// </summary>
    //    ///// <param name="mid">MallID</param>
    //    ///// <param name="uid">UserID</param>
    //    ///// <param name="ids">主键集合</param>
    //    ///// <returns></returns>
    //    //public async Task<List<ConsBonusHistory>> GetListByIDs(long mid, long uid, IEnumerable<long> ids)
    //    //{
    //    //    var filter = _ConsBonusHistoryRepositoryAsync.Filter.Where(x => x.MallID == mid && x.UserID == uid && x.RealAmount > 0 && ids.Contains(x.ID));
    //    //    var projection = _ConsBonusHistoryRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.ShopID).Include(x => x.CommercialTypeID)
    //    //        .Include(x => x.RealAmount).Include(x => x.RealBonus).Include(x => x.TradeTime).Include(x => x.TradeID).Include(x => x.TradeSerialNo);
    //    //    return await _repository.GetListAsync(filter: filter, projection: projection);
    //    //}
    //}
    //public class _ConsBonusHistoryRepositoryAsync : ClientUserBaseRepository_Mongo<ConsBonusHistory, long> { }
}
