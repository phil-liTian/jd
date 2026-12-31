using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Shop.Model
{
    /// <summary>
    /// 定制商家列表。专门为香港置地定制。
    /// 楼层只通过 ShopFloorList 返回，不包含商家级 FloorID、FloorName、DoorNo。
    /// </summary>
    public class CustomShopListModel
    {
        /// <summary>
        /// 猫酷商家ID
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// CRM 商家ID
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Logo图片
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商家类型
        /// </summary>
        public ShopType ShopType { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int SubCommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 全部楼层铺位。每一项都有 FloorID、FloorName、DoorNo。
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 商户模式
        /// </summary>
        public Mc.Mall.Enum.ShopMode ShopMode { get; set; }

        /// <summary>
        /// 商户是否有活动
        /// </summary>
        public bool HasActivity { get; set; }

        /// <summary>
        /// 商户是否有团购
        /// </summary>
        public bool HasGroupon { get; set; }

        /// <summary>
        /// 商户是否有活动or优惠
        /// </summary>
        public bool HasPromotion { get; set; }

        /// <summary>
        /// 卡优惠内容
        /// </summary>
        public string PromotionInfo { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int BlockID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        public string MainShopID { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 营业状态
        /// </summary>
        public Mc.Mall.Service.ContractModel.ShopOperatingStatus OpStatus { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 简介，最长 2000 个字符
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }
    }
}
