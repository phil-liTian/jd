using Mc.PayCenter.Entity.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ISharingOrderReturnTaskRepository :  IMongoRepository<SharingOrderReturnTask, String>
    {
        /// <summary>
        /// 获取单个分账请求数据
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingOrderReturnTask> GetOneTask(int timeOfLock);
    }
}
