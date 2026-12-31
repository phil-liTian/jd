using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 券模板表实体
    /// 主键类型从 IAutoIncr 变更为 “IEntity”，为了兼容有线上业务的投放接口还是用老的，并没有使用新版投放接口
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponRule : IEntity<long>
    {
        /// <summary>
        /// 卡券模板ID（主键）
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板编号（券中心）
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券模块的券模板ID
        /// </summary>
        public long PlatformID { get; set; }

        /// <summary>
        /// 卡券模板编号（各券模块自己的编号）
        /// </summary>
        public string PlatformRuleNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID（集团券有值）
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商户ID（商户券有值）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券名称(标题)【临时】
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券平台类别【猫酷券 = 1】
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 券所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券层级创建类别
        /// </summary>
        public CreateLevelType CreateLevelType { get; set; }
    }
}
