using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository.Custom
{
    /// <summary>
    /// 酒窖单过期提醒
    /// </summary>
    public class CellarNotifyTaskGeneralRepository : ShoppingMallCustomBaseRep_Mongo<WineCellarNotifyTask, long>
    {
    }
}
