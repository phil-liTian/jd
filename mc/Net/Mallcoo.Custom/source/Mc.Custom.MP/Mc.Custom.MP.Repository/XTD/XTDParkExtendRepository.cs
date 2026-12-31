using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using Mc.Custom.Enum.XTD;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.XTD
{
    public class XTDParkExtendRepository : MLong_CustomRepostory<XTDParkExtend>
    {
        public async Task<Tuple<List<XTDParkExtend>, long>> GetParkList(long mallid, string parkName, Status? status, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.MallID == mallid&&x.IsDel==false);
            if (!string.IsNullOrEmpty(parkName))
            {

                filter = Filter.And(filter, Filter.Where(x => x.ParkName.Contains(parkName) || x.ParkAddress.Contains(parkName)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Status == status.Value));
            }
            return await base.TupleList(filter: filter, sort: Sort.Descending(x => x.Rank), pageIndex: pageIndex, pageSize: pageSize);
        }
        /// <summary>
        ///更新
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(
               BzType = 37,
               ConnName = "MongoDB_SP_Mall",
               DBName = "SP_Custom",
               EntityName = "Mc.Custom.Entity.XTD.XTDParkExtend")]
        public async Task<bool> UpdateExtend(long id, XTDParkExtend extend)
        {
            return await base.FindOneAndUpdateAsync(x => x.ID == id&&x.MallID== extend.MallID, Builders<XTDParkExtend>.Update.Set(x => x.ParkCode, extend.ParkCode).Set(x => x.ParkName, extend.ParkName).Set(x => x.PaymentRule, extend.PaymentRule).Set(x => x.PaymentDes, extend.PaymentDes).Set(x => x.ParkAddress, extend.ParkAddress).Set(x => x.Latitude, extend.Latitude).Set(x => x.Longitude, extend.Longitude).Set(x=>x.Rank,extend.Rank)) != null;
        }
        /// <summary>
        /// 判断是否存在，如果是编辑判断是否存在，并判断是否是自己
        /// </summary>
        /// <param name="id"></param>
        /// <param name="parkCode"></param>
        /// <returns></returns>
        public async Task<bool> GetExists(long id,string parkCode)
        {
            var filter = Filter.Where(x => x.ParkCode == parkCode);
            if (id>0) {
                filter = Filter.And(filter, Filter.Where(x => x.ID != id));
            }
            return await base.ExistsAsync(filter);
        }
        /// <summary>
        ///更新
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(
               BzType = 37,
               ConnName = "MongoDB_SP_Mall",
               DBName = "SP_Custom",
               EntityName = "Mc.Custom.Entity.XTD.XTDParkExtend")]
        public async Task<bool> UpdateParkExtendStatus(long id,long mallid, UpdateDefinition<XTDParkExtend> update) 
        {
            return await base.FindOneAndUpdateAsync(x => x.ID == id && x.MallID == mallid, update) != null;
        }
    }
}
