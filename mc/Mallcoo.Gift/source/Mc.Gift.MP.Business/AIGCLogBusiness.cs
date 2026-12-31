using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public  class AIGCLogBusiness
    {
        private static AIGCLogRepo aigcLogRepo = RepositoryContainer.Resolve<AIGCLogRepo>();

        /// <summary>
        /// 添加日志
        /// </summary>
        public static async Task addLog(long mallId,string request,string response,string exception) 
        {
            AIGCLog log = new AIGCLog()
            {
                MallID = mallId,
                Request = request,
                Response = response,
                Exception = exception,
                CreateTime = DateTime.Now
            };
            await aigcLogRepo.InsertAsync(log);
        }
    }
}
