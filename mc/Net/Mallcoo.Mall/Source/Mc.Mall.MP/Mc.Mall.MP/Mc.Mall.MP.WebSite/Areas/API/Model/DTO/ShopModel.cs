using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;
using Mc.Mall.Entity;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class ShopModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        ///楼层铺位号 FloorName/DoorNo
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        ///Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 状态 1|启用  0| 禁用  -1|删除
        /// </summary>
        public Status Status { get; set; }

    }
}