using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Param
{
    public class AddShopFieldParam : BaseParam
    {
        /// <summary>
        /// 该商户在本开发者中的唯一编号
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号
        /// </summary>
        public string CrmShopID { get; set; }


        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        /// 快速查询号
        /// </summary>
        public string SearchNum { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int? SubCommercialTypeID { get; set; }

        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType? ShopType { get; set; }

        /// <summary>
        /// 商户模式
        /// </summary>
        public ShopMode? ShopMode { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public Status? Status { get; set; }

        /// <summary>
        /// 商家楼层
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        public double? Area { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 商户地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int? BlockID { get; set; }

        /// <summary>
        /// 营业状态
        /// </summary>
        public OperatingStatus? OpStatus { get; set; }

        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        public string MainShopID { get; set; }


    }

    /// <summary>
    /// 商家楼层
    /// </summary>
    public class ShopFloor
    {
        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName;

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo;
    }

    /// <summary>
    /// 电话信息
    /// </summary>
    public class TelPhone
    {
        /// <summary>
        /// 号码说明
        /// </summary>
        public string PhoneRemark { get; set; }
        /// <summary>
        /// 固定电话号码
        /// </summary>
        public string Phone { get; set; }
    }

}
