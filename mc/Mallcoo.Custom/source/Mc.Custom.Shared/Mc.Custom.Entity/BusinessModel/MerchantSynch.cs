using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BusinessModel
{
    /// <summary>
    /// 第三方商户信息
    /// </summary>
    public class MerchantSynch
    {
        /// <summary>
        /// 商铺 ID
        /// </summary>
        public string storeID { get; set; }
        /// <summary>
        /// 项目编号
        /// </summary>
        public string mallCode { get; set; }
        /// <summary>
        /// 商铺编码
        /// </summary>
        public string storeCode { get; set; }
        /// <summary>
        /// 商铺名称
        /// </summary>
        public string storeName { get; set; }
        /// <summary>
        /// 楼栋
        /// </summary>
        public string building { get; set; }
        /// <summary>
        /// 楼层
        /// </summary>
        public string floor { get; set; }
        /// <summary>
        /// 末级业态，酷酷猫忽略
        /// </summary>
        public string operationType2 { get; set; }
        /// <summary>
        /// 面积
        /// </summary>
        public decimal area { get; set; }
        /// <summary>
        /// 状态 0 无效 1 有效
        /// </summary>
        public int status { get; set; }
    }
}
