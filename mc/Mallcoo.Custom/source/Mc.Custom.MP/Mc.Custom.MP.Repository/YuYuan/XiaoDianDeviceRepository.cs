using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YuYuan;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.YuYuan
{
    public class XiaoDianDeviceRepository: MLong_CustomRepostory<XiaoDianDevice>
    {
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.YuYuan.XiaoDianDevice")]
        public async Task<bool> UpdateDeviceAsync(long id, UpdateDefinition<XiaoDianDevice> update)
        {
            return (await FindOneAndUpdateAsync(e => e.ID == id, update))!=null;
        }
        /// <summary>
        ///获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<XiaoDianDevice>, long>> GetDeviceList(long mallid, long? shopid, string shopname,string deviceId, int pageIndex, int pageSize) {
            var filter = Builders<XiaoDianDevice>.Filter.Where(x => !x.IsDel && x.MallID == mallid);
            if (shopid.HasValue)
            {
                filter = Builders<XiaoDianDevice>.Filter.And(filter, Builders<XiaoDianDevice>.Filter.Where(x => x.ShopId == shopid));
            }
            if (!string.IsNullOrEmpty(shopname))
            {
                filter = Builders<XiaoDianDevice>.Filter.And(filter, Builders<XiaoDianDevice>.Filter.Where(x => x.ShopName.Contains(shopname) ));
            }
            if (!string.IsNullOrEmpty(deviceId)) {
                filter = Builders<XiaoDianDevice>.Filter.And(filter, Builders<XiaoDianDevice>.Filter.Where(x=>x.DeviceId == deviceId));
            }
            var sort = Builders<XiaoDianDevice>.Sort.Descending(x => x.UpdateTime);
            return await base.TupleList(filter,sort,pageIndex,pageSize);
        }
        /// <summary>
        /// 获取商户id列表
        /// </summary>
        /// <returns></returns>
        public List<long> GetShopIds(long mallid) 
        {
            var list = Database.GetCollection<XiaoDianDevice>("XiaoDianDevice").AsQueryable().Where(x => x.MallID == mallid).GroupBy(x => x.ShopId).Select(x => x.Key).ToList();
            return list;
        }
    }
}
