using Mc.Gift.Entity;
using Mc.Gift.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public  class AIGCService
    {
        private AIGCLogRepo aigcLogRepo;
        public AIGCService(AIGCLogRepo _aigcLogRepo) {
            aigcLogRepo = _aigcLogRepo;
        }

        /// <summary>
        /// 添加日志
        /// </summary>
        public async Task addLog(long mallId, string request, string response, string exception)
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
