using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 
    /// </summary>
    public interface IInvoiceResultCheckTaskRepository : IMongoRepository<InvoiceResultCheckTask, string>
    {
        Task<InvoiceResultCheckTask> GetOneTask(int timeOfLock);
    }
}
