using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DYC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.DYC
{
    public class InterestTagRepository : CustomBaseRepository_Mongo<InterestTag, long>
    {

        /// <summary>
        /// 根据mallID获取兴趣标签
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<InterestTag> GetTagByMallID(long mallID)
        {
            return await base.GetAsync(e => e.MallID == mallID&&e.UID==0);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateInterestTag(InterestTag model)
        {
            var filter = Filter.Where(x => x.MallID == model.MallID && x.UID == 0);
            var update = Builders<InterestTag>.Update
                .Set(x => x.TagList, model.TagList)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertInterestTag (InterestTag model)
        {
            await base.InsertAsync(model);
        }

    }
}
