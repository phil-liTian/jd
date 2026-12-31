using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.PageBuild
{
    public class RowHtmlRepo : BaseETRepo<RowHtml, long>
    {

        public async Task DeleteAsync(Expression<Func<RowHtml, bool>> filterExp, long userID, string userName)
        {
            var entity = await GetAsync(filterExp);
            if (entity == null)
            {
                return;
            }
            var entityold = entity.ToBsonDocument();

            DateTime now = DateTime.Now;
            entity.Status = Enum.Status.Deleted;
            entity.UpdateTime = now;
            entity.UpdatorID = userID;
            entity.Updator = userName;

            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
