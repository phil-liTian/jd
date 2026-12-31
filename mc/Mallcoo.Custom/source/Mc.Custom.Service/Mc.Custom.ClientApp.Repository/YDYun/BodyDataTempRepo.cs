using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    public class BodyDataTempRepo : CustomBaseRepository_Mongo<BodyDataTemp, long>
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(BodyDataTemp entity)
        {
            await base.InsertAsync(entity);
            return true;
        }

        /// <summary>
        /// 查找未处理的墨镜数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public async Task<BodyDataTemp> GetUnDealDataByRefID(long mallID, string refID)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.MirrorID == refID && x.Status == 0), sort:Sort.Descending(e => e.ID));
        }

        /// <summary>
        /// 更新未处理数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public async Task<bool> UpdateUnDealDataByID(long id)
        {
            var updator = Builders<BodyDataTemp>.Update.Set(x=>x.Status,1)
                .Set(x => x.DealTime, DateTime.Now);
            var filter = Builders<BodyDataTemp>.Filter.Where(x => x.ID == id && x.Status == 0);
            var uprel = await base.FindOneAndUpdateAsync(filter, updator);
            return uprel != null;
        }
    }
}
