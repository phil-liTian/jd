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
    /// 车牌号修正记录
    /// </summary>
    public class CarNoCorrectRecordRepo : WuYueBIWithIsDelBaseRepository_Mongo<CarNoCorrectRecord, long>
    {
    }
}
