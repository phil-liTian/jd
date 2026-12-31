using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.BaseRepository.Mongo;
using MongoDB.Driver;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Repository
{
    public class ConsumeRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<Consume, long>
    {
        /// <summary>
        /// 查询消费数据-消费接口专用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopCode"></param>
        /// <param name="tradeNo"></param>
        /// <param name="amount"></param>
        /// <param name="tradeTime"></param>
        /// <param name="deviceID"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="appChannelID"></param>
        /// <param name="consBonusOrigin"></param>
        /// <param name="isEqConsBonusOrigin">消费来源条件是否等于(true:等于，false:不等于)</param>
        /// <param name="isTradeTimeTwoMinutesAround">消费时间是否前后两分钟查询(true:前后两分钟范围查询，false:等于查询)</param>
        /// <returns></returns>
        public async Task<Consume> GetConsumeToInterface(long? mallID = null, long? userID = null, long? shopID = null, string shopCode = "", string tradeNo = "", double? amount = null, DateTime? tradeTime = null, string deviceID = "", string tradeSerialNo = "", string appChannelID = "", Enum.ConsBonusOrigin? consBonusOrigin = null, bool isEqConsBonusOrigin = true, bool isTradeTimeTwoMinutesAround = false)
        {
            var filter = GetFilterToInterface(mallID, userID, shopID, shopCode, tradeNo, amount, tradeTime, deviceID, tradeSerialNo, appChannelID, consBonusOrigin, isEqConsBonusOrigin, isTradeTimeTwoMinutesAround);

            return await GetAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 查询消费数据条件-消费接口专用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopCode"></param>
        /// <param name="tradeNo"></param>
        /// <param name="amount"></param>
        /// <param name="tradeTime"></param>
        /// <param name="deviceID"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="appChannelID"></param>
        /// <param name="consBonusOrigin"></param>
        /// <param name="isEqConsBonusOrigin">消费来源条件是否等于(true:等于，false:不等于)</param>
        /// <param name="isTradeTimeTwoMinutesAround">消费时间是否前后两分钟查询(true:前后两分钟范围查询，false:等于查询)</param>
        /// <returns></returns>
        private FilterDefinition<Consume> GetFilterToInterface(long? mallID, long? userID, long? shopID, string shopCode, string tradeNo, double? amount, DateTime? tradeTime, string deviceID, string tradeSerialNo, string appChannelID, Enum.ConsBonusOrigin? consBonusOrigin, bool isEqConsBonusOrigin = true, bool isTradeTimeTwoMinutesAround = false)
        {
            List<FilterDefinition<Consume>> filterList = new List<FilterDefinition<Consume>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (userID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID.Value));
            }
            if (shopID.HasValue && shopID.Value > 0)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            else if (!string.IsNullOrEmpty(shopCode))
            {
                filterList.Add(Filter.Eq(x => x.ShopCode, shopCode));
            }
            if (!string.IsNullOrEmpty(tradeNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeNO, tradeNo));
            }
            if (amount.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Amount, amount.Value));
            }
            if (tradeTime.HasValue)
            {
                //是否前后两分钟
                if (isTradeTimeTwoMinutesAround)
                {
                    filterList.Add(Filter.Gte(x => x.TradeTime, tradeTime.Value.AddMinutes(-2)));
                    filterList.Add(Filter.Lte(x => x.TradeTime, tradeTime.Value.AddMinutes(2)));
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.TradeTime, tradeTime.Value));
                }
            }
            if (!string.IsNullOrEmpty(deviceID))
            {
                filterList.Add(Filter.Eq(x => x.DeviceID, deviceID));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }
            if (!string.IsNullOrEmpty(appChannelID))
            {
                filterList.Add(Filter.Ne(x => x.AppChannelID, appChannelID));
            }
            if (consBonusOrigin.HasValue)
            {
                //是否等于
                if (isEqConsBonusOrigin)
                {
                    filterList.Add(Filter.Eq(x => x.ConsBonusOrigin, consBonusOrigin.Value));
                }
                else
                {
                    filterList.Add(Filter.Ne(x => x.ConsBonusOrigin, consBonusOrigin.Value));
                }
            }

            filterList.Add(Filter.Ne(x => x.DataStatus, DataStatus.Invalid));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
