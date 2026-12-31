using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DYC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Home
{
    public class InterestTagRepo : CustomBaseRepository_Mongo<InterestTag, long>
    {
        /// <summary>
        /// 获取所有的标签
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<InterestTag> GetInterestTag(long mallID,long UID=0)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID&&x.UID== UID));
        }
        /// <summary>
        /// 保存标签
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task InsertTag(InterestTag tag)
        {
            if (await base.ExistsAsync(Filter.Where(x => x.MallID == tag.MallID && x.UID == tag.UID)))
            {
                await base.FindOneAndUpdateAsync(Filter.Where(x => x.MallID == tag.MallID && x.UID == tag.UID), Builders<InterestTag>.Update.Set(x => x.TagList, tag.TagList));
            }
            else {
                await base.InsertAsync(tag);
            }
          
        }
    }

}
