using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Distribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Distribution
{
    /// <summary>
    /// 分销配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DistributionConfig : Repository.IEntity.IAutoIncr<long>
    {
        public DistributionConfig()
        {
            BindingType = DistributionBindingType.NoBinding;
        }

        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分销员与客户绑定关系类别（默认不绑定）
        /// </summary>
        public DistributionBindingType BindingType { get; set; }

        /// <summary>
        /// 分销员自购得佣金（true：支持，false：不支持，默认不支持）
        /// </summary>
        public bool SelfBuyingBrokerage { get; set; }


        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }
}
