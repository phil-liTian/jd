using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Custom.Entity.Upgrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    /// <summary>
    /// 消费记录仓储
    /// </summary>
    public class ConsumptionInfoRepo : CustomBaseRepository_Mongo<ConsumptionInfo, string>
    {
        
    }

    public class UpgradeConfigRepo : CustomBaseRepository_Mongo<UpgradeConfig, long>
    {

    }

    public class SpecialBonusRecordRepo : CustomBaseRepository_Mongo<SpecialBonusRecord, long>
    {

    }
    
}
