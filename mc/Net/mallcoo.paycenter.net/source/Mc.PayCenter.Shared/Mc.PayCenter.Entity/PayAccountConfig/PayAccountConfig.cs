using System;
using System.Collections.Generic;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayAccountConfig
{
    /// <summary>
    /// 支付账号配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayAccountConfig : IEntity<String>
    {
        /// <summary>
        /// 主键 mallid_appid_ruleid_rulevalue
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 支付账户组
        /// </summary>
        public PayAccountGroup AccountGroup { get; set; }
        /// <summary>
        /// 账户显示的名称
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public AccountType AccountType { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 应用ID
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 创建者ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 创建者姓名
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 参数值 
        /// </summary>
        public List<RouteParamer> Paramers { get; set; }

        public PayAccountVersion ToVersion()
        {
            return new PayAccountVersion
            {
                ID = $"{ID}_{Version}",
                AccountType = AccountType,
                AccountGroup = AccountGroup,
                AppId = AppId,
                CreateTime = CreateTime,
                CreateUserId = CreateUserId,
                Creator = Creator,
                DisplayName = DisplayName,
                MallId = MallId,
                Paramers = Paramers,
                ProjectId = ProjectId,
                RuleId = RuleId,
                Version = Version,
            };
        }
    }

    public class RouteParamer
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string ParamValue { get; set; }
    }
}
