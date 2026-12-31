using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Movie.Model
{
    public class CinemaDetailModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }


        /// <summary>
        /// 楼层ID
        /// </summary>
        public long FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 是否开通第三方API
        /// </summary>
        //public bool EnableThirdPartyAPI { get; set; }

        /// <summary>
        /// 是否开通售票功能
        /// </summary>
        public bool EnableSellTicket { get; set; }

        /// <summary>
        /// 购票地址(跳猫酷轻应用页面)
        /// </summary>
        public string Url { get; set; }

    }
}
