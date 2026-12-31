using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员权益发放记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PrivilegeRecord : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 幂等校验
        /// <summary>
        /// 请求ID，要求同一渠道下不能重复
        /// </summary>
        public string RequestID { get; set; }

        /// <summary>
        /// 全表唯一（RefID + "_" + UseChannel）（mongodb唯一索引）
        /// </summary>
        public string TraceID { get; set; }
        #endregion

        /// <summary>
        /// 订单ID（Order.ID）（标识当前权益发放的周期）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 付费会员ID（MemberPlus.ID）
        /// </summary>
        public long MemberPlusID { get; set; }

        /// <summary>
        /// 权益ID（通过RuleID查询）
        /// </summary>
        public long PrivilegeID { get; set; }

        /// <summary>
        /// 权益名称（通过PrivilegeID查询）
        /// </summary>
        public string PrivilegeName { get; set; }

        /// <summary>
        /// 智能营销 规则ID
        /// </summary>
        public string RuleID { get; set; }

        #region 用户会员基本信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        #endregion

        /// <summary>
        /// 权益使用渠道
        /// </summary>
        public PrivilegeGrantChannel GrantChannel { get; set; }

        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType Type { get; set; }

        /// <summary>
        /// 权益发放类型
        /// </summary>
        public PrivilegeGrantType GrantType { get; set; }

        /// <summary>
        /// 权益发放详情内容
        /// </summary>
        public string GrantContent { get; set; }

        /// <summary>
        /// 权益价值
        /// </summary>
        public double Cost { get; set; }

        /// <summary>
        /// 发放的营销资源内容
        /// </summary>
        public List<ResourceContent> ResourceContentList { get; set; }

        /// <summary>
        /// 发放/触发时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime GrandTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 逻辑删除
        /// </summary>
        public bool Del { get; set; }


        public PrivilegeRecord()
        {
            CreateTime = DateTime.Now;
        }
    }

    [BsonIgnoreExtraElements]
    public class ResourceContent
    {
        /// <summary>
        /// 营销资源类型
        /// </summary>
        public PrivilegeResourceType Type { get; set; }

        /// <summary>
        /// 资源名称（例：如果是券则显示券名称，如果是积分则无值）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 资源ID（例：如果是券就显示券ID，类型为积分则无值）
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 数量（如果是券就填券数量，如果是积分则填积分数量）
        /// </summary>
        public double Quantity { get; set; }
    }
}
