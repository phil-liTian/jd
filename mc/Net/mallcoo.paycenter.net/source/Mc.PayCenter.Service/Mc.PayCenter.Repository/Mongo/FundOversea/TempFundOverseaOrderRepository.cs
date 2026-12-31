using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.FundOversea
{

    /// <summary>
    /// 临时出境单仓储
    /// </summary>
    [DependencyIoc(typeof(ITempFundOverseaOrderRepository))]
    public class TempFundOverseaOrderRepository : PayCenterBaseRepository<TempFundOverseaOrder, string>, ITempFundOverseaOrderRepository
    {


        public async Task<TempFundOverseaOrder> UpdateTempState(string id, TempFundOverseaOrderState tempFundOverseaOrderState)
        {
            var filter = Filter.Eq(nameof(TempFundOverseaOrder.ID), id)
                & Filter.Eq(nameof(TempFundOverseaOrder.TempFundOverseaOrderState), TempFundOverseaOrderState.NotUse);
            var update = Update.Set(nameof(TempFundOverseaOrder.TempFundOverseaOrderState), tempFundOverseaOrderState)
                .Set(nameof(TempFundOverseaOrder.UpdateTime), DateTime.Now);
            return await this.FindOneAndUpdateAsync(filter, update, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
        }

    }
}
