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
    public class CommercialTypeShipRepository : CustomBaseRepository_Mongo<CommercialTypeShip, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public CommercialTypeShipRepository() : base()
        {

        }
        #endregion
    }

    public class CrmShopExtRepository : CustomBaseRepository_Mongo<CrmShopExt, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public CrmShopExtRepository() : base()
        {

        }
        #endregion
    }

    public class CrmShopSyncLogRepository : CustomBaseRepository_Mongo<CrmDataSyncLog, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public CrmShopSyncLogRepository() : base()
        {

        }
        #endregion
    }

    public class SyncRecordRepository : CustomBaseRepository_Mongo<SyncRecord, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public SyncRecordRepository() : base()
        {

        }
        #endregion
    }

    public class ShopFloorShipRepository : CustomBaseRepository_Mongo<ShopFloorShip, long>
    {
    }
}
