using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 商场映射关系(用户数据同步商场之间匹配)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallRelationShip: LBaseMPEntity
    {
        /// <summary>
        /// 本地mallid
        /// </summary>
        public long OfflineMallID { get; set; }

        /// <summary>
        /// 第三方mallid
        /// </summary>
        public string CrmMallID { get; set; }

        /// <summary>
        /// 范围
        /// </summary>
        public MallScopeName MallScope { get; set; } = MallScopeName.XTD;

        /// <summary>
        /// 上线时长(首次同步时间)
        /// </summary>
        public int Month { get; set; }
        /// <summary>
        /// 街区关系
        /// </summary>
        public List<BlockRelationShip> BlockRelationShips { get; set; }

        /// <summary>
        /// 是否有默认业态
        /// </summary>
        public bool HasDeafultComm { get; set; } = false;

        /// <summary>
        /// 一级业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>
        /// 二级业态ID
        /// </summary>
        public int? SubCommercialTypeID { get; set; }

        /// <summary>
        /// 私有crm（二级业态）
        /// </summary>
        public string ThirdMallCategoryID { get; set; }

        /// <summary>
        ///业态自动同步
        /// </summary>
        public bool IsOpenCommercialTypeAutoSync { get; set; } = false;


        /// <summary>
        /// 是否启用商户外部ID管理
        /// </summary>
        public bool UseDevShopID { get; set; } = false;

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevelopID { get; set; } = 0;
    }
    /// <summary>
    /// 街区映射
    /// </summary> 
    ///  
    public class BlockRelationShip 
    {
        /// <summary>
        ///   crm街区名称
        /// </summary>
        public string  CrmBlockName { get; set; }

        /// <summary>
        ///   crm街区ID
        /// </summary>
        public string CrmBlockID { get; set; }
        /// <summary>
        /// 猫酷街区名称
        /// </summary>
        public string MallBlockName { get; set; }
        /// <summary>
        /// 猫酷街区ID
        /// </summary>
        public string MallBlockID { get; set; }
    }
}
