using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 用户额外参与机会使用记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExtraChanceUseRecord : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 额外参与机会记录主键ID（ExtraChanceInfo._id）
        /// </summary>
        public long ECIID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 满赠订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        #region 对应满赠规格信息
        /// <summary>
        /// 满赠基础规则ID(IncentiveBaseRule._id)
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠高级规则ID(IncentiveAdvancedRule._id)
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 满赠基础规则名称(IncentiveBaseRule.Name)
        /// </summary>
        public string IBRName { get; set; }

        /// <summary>
        /// 满赠高级规则名称(IncentiveAdvancedRule.Name)
        /// </summary>
        public string IARName { get; set; }
        #endregion

        /// <summary>
        /// 使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseTime { get; set; }
    }
}
