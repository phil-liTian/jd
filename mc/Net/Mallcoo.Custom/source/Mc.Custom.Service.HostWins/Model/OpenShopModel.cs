using Mc.Custom.Service.HostWins.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Model
{
    public class OpenShopModel
    {
        /// <summary>
        /// 该商家在本开发者中的唯一编号
        /// </summary>
        public string DevShopID { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 该商家在商场CRM系统中的唯一编号
        /// </summary>
        public string CrmShopID { get; set; }
        /// <summary>
        /// 一级业态ID
        /// </summary>
        public string CommercialTypeID { get; set; }
        /// <summary>
        /// 二级业态ID
        /// </summary>
        public string SubCommercialTypeID { get; set; }
        /// <summary>
        /// 商家类型(1：普通,2：餐饮，3：影院,4：KTV,5：冰场)
        /// </summary>
        public string ShopType { get; set; }
        /// <summary>
        /// 商户状态(1:正常 0：冻结) 当商户信息中业态信息没有传入时，商户状态只能是冻结，其他情况下不填写默认为正常。
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 商家楼层信息(同层或跨层多铺位情况)
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }
        /// <summary>
        /// 面积
        /// </summary>
        public double Area { get; set; }
        /// <summary>
        /// 街区ID
        /// </summary>
        public int BlockID { get; set; }
    }
}
