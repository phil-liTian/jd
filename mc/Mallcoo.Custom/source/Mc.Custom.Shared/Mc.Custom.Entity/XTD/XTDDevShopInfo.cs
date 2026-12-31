using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地商户同步数据
    /// </summary>
    public class XTDDevShopInfo : LBaseMPEntity
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户CrmShopID
        /// </summary>
        public long CrmShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// DevShopID
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public XTDDevShopStatus DevShopStatus { get; set; } = XTDDevShopStatus.UnConfirm;
    }

}
