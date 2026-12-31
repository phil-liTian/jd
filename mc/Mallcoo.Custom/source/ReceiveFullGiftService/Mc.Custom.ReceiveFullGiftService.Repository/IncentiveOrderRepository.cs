using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ReceiveFullGiftService.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Repository
{
    public class IncentiveOrderRepository : Incentive_ExtBaseRepository_Mongo<IncentiveOrder, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public IncentiveOrderRepository() : base()
        {

        }
        #endregion
    }
}
