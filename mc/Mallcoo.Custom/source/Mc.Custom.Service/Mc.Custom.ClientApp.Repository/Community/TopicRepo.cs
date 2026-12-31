using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Community
{
    public class TopicRepo : CustomBaseRepository_Mongo<Topic, long>
    {

        public async Task<List<Topic>> GetSelectTopics(long mallID, int pageIndex, int pageSize)
        {
            var now = DateTime.Now;
            var list = await base.GetListAsync(filter: Filter.Where(x => x.MallID == mallID && x.IsDel == false&&x.StartTime<=now&&x.EndTime>now && x.Status != OnLineStatus.OffLine), projection: Projection.Include(x => x.ID).Include(x => x.Name).Include(x=>x.SmallImage), sort: Sort.Descending(x => x.Rank).Descending(x => x.CreateTime).Descending(x => x.JoinCount), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }
    }
}
