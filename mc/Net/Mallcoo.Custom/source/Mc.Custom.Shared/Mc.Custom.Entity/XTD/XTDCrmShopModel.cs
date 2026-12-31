using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地商户
    /// </summary>
    public class XTDCrmShopModel
    {
        /// <summary>
        /// Id
        /// </summary>
        public string ShopID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int MallID { get; set; }
        /// <summary>
        /// 街区
        /// </summary>
        public string MallCode { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public string MallLotCode { get; set; }
        /// <summary>
        /// 项目编号
        /// </summary>
        public string GroupCode { get; set; }
        /// <summary>
        /// 商户的外部ID，8位编码
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 商户名称，品牌名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户别名
        /// </summary>
        public string ShortName { get; set; }
        /// <summary>
        /// 租户名字，跟商场合同内的名称
        /// </summary>
        public string TenantName { get; set; }
        /// <summary>
        /// 项目的一级业态
        /// </summary>
        public string ShopCategory { get; set; }
        /// <summary>
        /// 项目的二级业态
        /// </summary>
        public string ShopType { get; set; }
        /// <summary>
        ///  楼层
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        ///  猫酷楼层
        /// </summary>
        public string McFloor { get; set; }

        /// <summary>
        ///  猫酷楼层ID
        /// </summary>
        public int? McFloorID { get; set; }

        /// <summary>
        ///  猫酷街区ID
        /// </summary>
        public int? McBlockID { get; set; }

        /// <summary>
        ///  猫酷街区
        /// </summary>
        public string McBlockName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string MallAddress { get; set; }
        /// <summary>
        /// 面积
        /// </summary>
        public float Area { get; set; }
        /// <summary>
        /// 店铺联系人名字
        /// </summary>
        public string Contact { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string ContactPhone { get; set; }
        /// <summary>
        /// 开业时间
        /// </summary>
        public DateTime OpeningTime { get; set; }
        /// <summary>
        /// 是否主力店
        /// </summary>
        public int IsAnchor { get; set; }
        /// <summary>
        /// 是否KPI店铺
        /// </summary>
        public int IsKpi { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 新时间，商户上报系统人工修改的时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }


}
