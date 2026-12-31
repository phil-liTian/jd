using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.WeiXin;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class WeiXinPayGiveMemberRepository : CustomBaseRepository_Mongo<WeiXinPayGiveMember, long>
    {
        public async Task<UpdateResult> UpdateOne(Mc.Custom.Entity.WeiXin.WeiXinPayGiveMember model)
        {
            var filter = Filter.Where(o => o.ID == model.ID && o.MallID == model.MallID);

            return await UpdateOneAsync(filter, model);

        }

        public async Task InsertOne(Mc.Custom.Entity.WeiXin.WeiXinPayGiveMember model)
        {
            await InsertAsync(model);
        }
    }
}
