using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model
{
    public class ShopModel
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
        public ShopOperatingStatus OpStatus { get; set; }
    }
}
