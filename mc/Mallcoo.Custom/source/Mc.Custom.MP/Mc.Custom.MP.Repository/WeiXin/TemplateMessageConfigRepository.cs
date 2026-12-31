using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.WeiXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.WeiXin
{
    public class TemplateMessageConfigRepository : CustomBaseRepository_Mongo<TemplateMessageConfig, long>
    {
        public async Task Save(TemplateMessageConfig entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.Module == entity.Module);
            var old_entity = await GetAsync(filter);
            if (old_entity == null)
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
            else
            {
                entity.Updator = entity.Creator;
                entity.UpdatorID = entity.CreatorID;
                entity.UpdateTime = DateTime.Now;
                entity.Creator = old_entity.Creator;
                entity.CreatorID = old_entity.CreatorID;
                entity.CreateTime = old_entity.CreateTime;
                await UpdateOneAsync(filter, entity);
            }
        }
    }
}
