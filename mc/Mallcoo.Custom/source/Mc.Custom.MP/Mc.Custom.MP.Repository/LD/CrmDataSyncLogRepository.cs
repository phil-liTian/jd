using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.LD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{

    public class CrmDataSyncLogRepository : CustomBaseRepository_Mongo<CrmDataSyncLog, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public CrmDataSyncLogRepository() : base()
        {

        }
        #endregion
    }
}
