using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Entity;
using WuYue.BI.Repository.Mongo;

namespace WuYue.BI.Repository
{
    /// <summary>
    /// 进出场明细
    /// </summary>
    public class EntryAndExitRecordRepo : WuYueBIWithIsDelBaseRepository_Mongo<EntryAndExitRecord, long>
    {
    }
}
