using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.IMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.IMS
{
    /// <summary>
    /// IMS计划触达记录
    /// </summary>
    public class MarketingTaskRecordRepo : CustomBaseRepository_Mongo<MarketingTaskRecord, long>
    {
    }
}
