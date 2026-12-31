using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Report
{
    public class CustomReportUpdateTaskRepo : CustomBaseRepository_Mongo<CustomReportUpdateTask, long>
    {
        /// <summary>
        /// 标记为失败
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task FailTask(long id)
        {
            await UpdateOneAsync(filter: Filter.Eq(o => o.ID, id), update: Update.Set(o => o.IsFail, true));
        }
    }
}
