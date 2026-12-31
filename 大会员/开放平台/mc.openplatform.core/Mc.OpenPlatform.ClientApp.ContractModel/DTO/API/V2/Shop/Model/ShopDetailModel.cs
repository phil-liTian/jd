using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Model
{
    public class ShopDetailModel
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
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        /// CRM 商家ID
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者 商家ID
        /// </summary>
        //public string DevShopID { get; set; }


        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// Logo图片
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        public List<string> TagList { get; set; }

        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType ShopType { get; set; }

        /// <summary>
        /// 品牌ID
        /// </summary>
        public long BrandID;

        /// <summary>
        ///品牌
        /// </summary>
        public string BrandName { get; set; }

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
        /// 楼层ID
        /// </summary>
        public long FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int BlockID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 楼层（跨楼层）
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 人均（￥）
        /// </summary>
        public double PerCost { get; set; }


        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 卡优惠结束时间
        /// </summary>
        public DateTime? PromotionEndTime { get; set; }
        /// <summary>
        /// 卡优惠内容
        /// </summary>
        public string PromotionInfo { get; set; }

        /// <summary>
        /// 营业状态
        /// </summary>
        public ShopOperatingStatus OpStatus { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }

        /// <summary>
        /// 营业面积
        /// </summary>
        public double Area { get; set; }

        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        public string MainShopID { get; set; }

        /// <summary>
        /// 角标
        /// </summary>
        public string Corner { get; set; }


        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }
    }


    public class ShopFloor
    {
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
    }

}
