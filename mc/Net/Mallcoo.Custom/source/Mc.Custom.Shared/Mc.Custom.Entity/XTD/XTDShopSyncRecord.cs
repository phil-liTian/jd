using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地商户同步数据
    /// </summary>
    public class XTDShopSyncRecord : LBaseMPEntity
    {
        /// <summary>
        /// 私有商户信息
        /// </summary>
        public OLShopInfo OLShopInfo { get; set; }

        /// <summary>
        /// 猫酷商户信息
        /// </summary>
        public McShopInfo McShopInfo { get; set; }

        /// <summary>
        /// 第三方商户信息
        /// </summary>
        public CrmShopInfo CrmShopInfo { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public ShopSyncApprovalStatus ApprovalStatus { get; set; }

        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApproverTime { get; set; }
        /// <summary>
        /// 审核备注
        /// </summary>
        public string ApproverRemarks { get; set; }
        /// <summary>
        /// 是否绑定第三方
        /// </summary>
        public bool IsBindThirdParty { get; set; } = false;
        /// <summary>
        /// 绑定的第三方数据
        /// </summary>
        public ThirdPartyInfo ThirdPartyInfo { get; set; }
    }

    /// <summary>
    /// 私有crm商户信息
    /// </summary>
    public class OLShopInfo
    {

        /// <summary>
        /// 私有mid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 业态ID（猫酷二级业态）
        /// </summary>
        public string ThirdMallCategoryID { get; set; }
    }


    /// <summary>
    /// 猫酷crm商户信息
    /// </summary>
    public class McShopInfo
    {
        /// <summary>
        /// 猫酷mid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 一级业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>
        /// 二级业态ID
        /// </summary>
        public int? SubCommercialTypeID { get; set; }

        /// <summary>
        /// 商家类型(1：普通,2：餐饮，3：影院,4：KTV,5：冰场)
        /// </summary>
        public string ShopType { get; set; }
    }


    /// <summary>
    /// crm商户信息
    /// </summary>
    public class CrmShopInfo
    {
        public int ShopID { get; set; }
        /// <summary>
        /// 街区
        /// </summary>
        public string MallCode { get; set; }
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
        /// 租户名字，合同内的名称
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
        /// 楼层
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
        /// 联系人手机号
        /// </summary>
        public string ContactPhone { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 猫酷一级业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>
        /// 猫酷二级业态ID
        /// </summary>
        public int? SubCommercialTypeID { get; set; }

        /// <summary>
        /// 猫酷一级业态ID
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 猫酷二级业态ID
        /// </summary>
        public string SubCommercialTypeName { get; set; }
    }
    /// <summary>
    /// 第三方数据
    /// </summary>
    public class ThirdPartyInfo 
    {
        /// <summary>
        ///    第三方类型 1、开发者 2、平台
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// id
        /// </summary>
        public string ID { get; set; }
    }

}
