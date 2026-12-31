using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.LD.V2
{
    /// <summary>
    /// 竞优商户信息
    /// </summary>
    public class JYShopModel
    {
        /// <summary>
        /// 合同id
        /// </summary>
        public string contractid { get; set; }
        /// <summary>
        /// 原合同id
        /// </summary>
        public string oldcontractid { get; set; }
        /// <summary>
        /// 品牌
        /// </summary>
        public string brandname { get; set; }
        /// <summary>
        /// 楼层
        /// </summary>
        public string Floor { get; set; }
        /// <summary>
        /// 铺位
        /// </summary>
        public string unitdesc { get; set; }
        /// <summary>
        /// 客户名称
        /// </summary>
        public string accountname { get; set; }
        public string accountid { get; set; }
        /// <summary>
        /// 合同类型
        /// </summary>
        public string contracttype { get; set; }
        /// <summary>
        /// 状态  termination 已终止； expiry 已到期； noteffective 未执行；signed 执行中；
        /// </summary>
        public string contractstatus { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public string Propertyid { get; set; }

        /// <summary>
        /// 一级业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 二级业态名称
        /// </summary>
        public string SubCommercialTypeName { get; set; }
    }



}
