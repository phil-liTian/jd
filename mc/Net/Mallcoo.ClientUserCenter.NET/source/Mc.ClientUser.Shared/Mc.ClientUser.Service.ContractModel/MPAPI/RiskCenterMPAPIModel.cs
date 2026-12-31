using Mc.Mall.Enum;
using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using MongoDB.Bson.Serialization.Attributes;
using Mc.ClientUser.Service.ContractModel.MPAPI;

namespace Mc.ClientUser.Service.ContractModel
{

    #region 风控中心处置配置

    /// <summary>
    /// 获取处置配置列表 - 请求
    /// </summary>
    public class UserRiskCenterDisposeConfigGetRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    /// <summary>
    /// 获取处置配置列表 - 响应
    /// </summary>
    public class UserRiskCenterDisposeConfigGetResponse : ResponseModel<UserRiskCenterDisposeConfigGetModel>
    {

    }

    /// <summary>
    /// 获取处置配置列表 - 响应数据
    /// </summary>
    public class UserRiskCenterDisposeConfigGetModel
    {
        /// <summary>
        /// 处置配置列表（按场景分组，每个场景一条配置）
        /// </summary>
        public List<UserRiskCenterDisposeConfigDto> Items { get; set; } = new List<UserRiskCenterDisposeConfigDto>();
    }

    /// <summary>
    /// 处置配置项（前端平铺展示用）
    /// </summary>
    public class UserRiskCenterDisposeConfigDto
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        /// <summary>
        /// 场景：1|登陆（短信验证码） 2|登陆（一键授权）
        /// </summary>
        public int Scene { get; set; }
        public bool IsEnable { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnableStartTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnableEndTime { get; set; }
        /// <summary>
        /// 分级处置规则
        /// </summary>
        public List<UserRiskCenterDisposeConfigRuleItem> DispositionRules { get; set; }
        /// <summary>
        /// 资损金额
        /// </summary>
        public decimal? LossAmount { get; set; }
    }

    /// <summary>
    /// 分级处置规则项
    /// </summary>
    public class UserRiskCenterDisposeConfigRuleItem
    {
        /// <summary>
        /// 风险等级 1-5
        /// </summary>
        public int RiskLevel { get; set; }
        /// <summary>
        /// 处置手段 1|通过 2|行为验证码（简单） 3|行为验证码（复杂） 4|拦截 5|不自动登录，跳登录页
        /// </summary>
        public int Action { get; set; }
    }

    /// <summary>
    /// 保存处置配置 - 请求
    /// </summary>
    public class PostUserRiskCenterDisposeConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 场景：
        /// 1| LOGIN_SMS_CODE | 登录（短信验证码） 
        /// 2| LOGIN_ONE_CLICK | 登录 1、一键授权，即快捷登录2、联名卡，如微信会员卡等
        /// 3| REGISTER | 注册
        /// 4| LOGIN_SILENT | 登录（静默自动登录）
        /// </summary>
        public int Scene { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable { get; set; }

        /// <summary>
        /// 启用开始时间
        /// </summary>
        public string EnableStartTime { get; set; }

        /// <summary>
        /// 启用结束时间
        /// </summary>
        public string EnableEndTime { get; set; }

        /// <summary>
        /// 分级处置规则
        /// </summary>
        public List<UserRiskCenterDisposeConfigRuleItem> DispositionRules { get; set; }

        /// <summary>
        /// 资损金额
        /// </summary>
        public decimal LossAmount { get; set; }
    }

    #endregion

}