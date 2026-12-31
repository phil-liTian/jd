using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 基础数据字典对应
    /// </summary>
    public enum BasicDataType
    {
        /// <summary>
        /// 区域
        /// </summary>
        [Description("区域")]
        Area=1,

        /// <summary>
        /// 待处理事项
        /// </summary>
        [Description("待处理事项")]
        Todo =2,

        /// <summary>
        /// 业务日志
        /// </summary>
        [Description("业务日志")]
        Bzlog = 3,

        /// <summary>
        /// 公告类型
        /// </summary>
        [Description("公告类型")]
        NewsType = 4,

        /// <summary>
        /// 发布平台
        /// </summary>
        [Description("发布平台")]
        PublishPlatform = 5,

        /// <summary>
        /// 主体类型
        /// </summary>
        [Description("主体类型")]
        OrganizationType =6,

        /// <summary>
        /// 营业期限类型
        /// </summary>
        [Description("营业期限类型")]
        ValidTimeType = 7,

        /// <summary>
        /// 证件类型
        /// </summary>
        [Description("证件类型")]
        IdentificationType = 8,

        /// <summary>
        /// 进账账户类型
        /// </summary>
        [Description("进账账户类型")]
        BankAccountType = 9,

        /// <summary>
        /// 银行类型
        /// </summary>
        [Description("银行类型")]
        BankType = 10,

        /// <summary>
        /// 开户行信息
        /// </summary>
        [Description("开户行信息")]
        BankInfoType = 11,

        /// <summary>
        /// 城市片区
        /// </summary>
        [Description("城市片区")]
        UrbanArea = 12,

        /// <summary>
        /// 项目所属能级1
        /// </summary>
        [Description("项目所属能级1")]
        ProjectLevel1 = 13,

        /// <summary>
        /// 项目所属能级2
        /// </summary>
        [Description("项目所属能级2")]
        ProjectLevel2 = 14,

        /// <summary>
        /// 抽奖活动类型
        /// </summary>
        [Description("抽奖活动类型")]
        LotteryType = 15,


    }
}
