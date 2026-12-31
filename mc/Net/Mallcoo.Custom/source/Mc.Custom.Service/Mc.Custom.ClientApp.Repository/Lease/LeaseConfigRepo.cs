using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.Lease;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Lease
{
    /// <summary>
    /// 物品租借全局配置
    /// </summary>
    public class LeaseConfigRepo : CustomBaseRepository_Mongo<LeaseConfig, long>
    {

    }
}
