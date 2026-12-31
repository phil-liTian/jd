using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 
    /// </summary>
    public interface ITuanRefundMQRecordRepository
    {

        void InsertSync(TuanRefundMQRecord entity);
        Task Insert(TuanRefundMQRecord entity);
    }
}
