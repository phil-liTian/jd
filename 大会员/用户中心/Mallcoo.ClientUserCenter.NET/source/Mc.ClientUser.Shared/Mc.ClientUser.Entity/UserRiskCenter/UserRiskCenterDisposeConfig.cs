using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Bonus
{
    /// <summary>
    /// 风控中心 -处置配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserRiskCenterDisposeConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 场景：1|登陆（短信验证码） 2| 快捷登陆，即登陆（一键授权）
        /// </summary>
        public int Scene {  get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable { get; set; }

        /// <summary>
        /// 启用开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnableStartTime { get; set; }

        /// <summary>
        /// 启用结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnableEndTime { get; set; }

        /// <summary>
        /// 分级处置方式
        /// </summary>
        public List<UserRiskCenterDisposeConfigItem> DispositionRules {  get; set; }

        /// <summary>
        /// 资损金额
        /// </summary>
        public decimal? LossAmount { get; set; }

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public UserRiskCenterDisposeConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }

    public class UserRiskCenterDisposeConfigItem
    {
        /// <summary>
        /// 风险等级
        /// </summary>
        public int RiskLevel;

        /// <summary>
        /// 处置手段  1|通过 2|行为验证码（简单） 3|行为验证码（复杂） 4|拦截 5|不自动登录，跳登录页
        /// </summary>
        public int Action;

    }


}
