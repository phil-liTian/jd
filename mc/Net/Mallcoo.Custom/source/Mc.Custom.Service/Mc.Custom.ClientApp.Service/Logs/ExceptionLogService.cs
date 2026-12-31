using Mc.Custom.ClientApp.Repository.Logs;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Logs
{
    public static class ExceptionLogService
    {
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();

        public static async Task<long> ClearExceptionLog(int saveMonth)
        {
            var tagDate = DateTime.Now.Date.AddMonths(-saveMonth);
            var res = await exceptionLogRepo.DeleteManyAsync(o => o.CreateTime < tagDate);
            return res.DeletedCount;
        }
    }
}
