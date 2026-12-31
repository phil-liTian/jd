using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IAutoFinishSharingCombineOrderTaskRepository : IMongoRepository<AutoFinishSharingCombineOrderTask, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        Task<AutoFinishSharingCombineOrderTask> GetOneTask(int secons);
    }
}
