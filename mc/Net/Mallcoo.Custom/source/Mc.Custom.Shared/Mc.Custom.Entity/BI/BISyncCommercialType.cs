using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BI
{
    /// <summary>
    /// BI同步业态
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BISyncCommercialType : LBaseMPEntity
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }

        #region MP内容
        /// <summary>
        /// 商户名称(MP)
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 一级业态(MP)
        /// </summary>
        public string CommercialType { get; set; }
        /// <summary>
        /// 二级业态(MP)
        /// </summary>
        public string SubCommercialType { get; set; }
        /// <summary>
        /// 楼层铺位号(MP)
        /// </summary>
        public string FloorPlan { get; set; }
        /// <summary>
        /// 店铺状态 1.正常，0.冻结
        /// </summary>
        public int ShopStatus { get; set; }
        #endregion

        #region BI内容
        /// <summary>
        /// 商户名称(BI)
        /// </summary>
        public string BIShopName { get; set; }
        /// <summary>
        /// 一级业态(BI)
        /// </summary>
        public string BICommercialType { get; set; }
        /// <summary>
        /// 二级业态(BI)
        /// </summary>
        public string BISubCommercialType { get; set; }
        /// <summary>
        /// 三级业态(BI)
        /// </summary>
        public string BIThirdCommercialType { get; set; }
        #endregion

        /// <summary>
        /// 同步状态 1.已同步，0.未同步
        /// </summary>
        public int SyncStatus { get; set; }
    }
}
