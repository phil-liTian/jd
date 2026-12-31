using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.HT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.HTang
{
    public class HTRechargeLogsRepository: CustomBaseRepository_Mongo<HTRechargeLogs, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public HTRechargeLogsRepository() : base()
        {

        }

        #endregion


    }
}
