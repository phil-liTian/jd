using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员权益表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPlusPrivilege : BaseMallCommonEntity
    {
        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubName { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 权益图标
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType PrivilegeType { get; set; }

        #region 详情
        /// <summary>
        /// 权益点击跳转页面
        /// </summary>
        [Obsolete("新版VUE页面废弃了")]
        public PlusPrivilegePageType PageType { get; set; }
        /// <summary>
        /// 权益详情
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 权益详情外部页面地址
        /// </summary>
        [Obsolete("新版VUE页面废弃了")]
        public string ThirdPageUrl { get; set; }
        #endregion

        #region 进度条
        /// <summary>
        /// 是否显示权益领取进度条
        /// </summary>
        public bool ProgressBarVisible { get; set; }
        /// <summary>
        /// 进度条权益次数/月
        /// </summary>
        [Obsolete("新版VUE页面废弃了")]
        public int ProgressBarCount { get; set; }
        #endregion

        #region 底部按钮
        /// <summary>
        /// 底部按钮是否显示
        /// </summary>
        public bool BottomMenuVisible { get; set; }
        /// <summary>
        /// 底部按钮名称
        /// </summary>
        public string BottomMenuName { get; set; }
        /// <summary>
        /// 底部按钮跳转地址
        /// </summary>
        public string BottomMenuUrl { get; set; }
        #endregion

        #region 自动化营销规则/参与资格类规则
        public List<AutoMarketingRule> AutoMarketingRules { get; set; }
        #endregion

        #region 支持的付费会员卡等级

        /// <summary>
        /// 是否包含全部会员卡级
        /// </summary>
        public bool IncludeAllCardConfig { get; set; }

        /// <summary>
        /// 支持切换到的卡ID集合
        /// </summary>
        public string SupportCardList { get; set; }
        #endregion

        #region 展示时间
        /// <summary>
        /// 永久展示
        /// </summary>
        public bool ShowForever { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        /// 展示截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShowEndTime { get; set; }

        #endregion

        public MemberPlusPrivilege()
        {
            //默认永久展示
            ShowForever = true;
        }
    }

    [BsonIgnoreExtraElements]
    public class AutoMarketingRule
    {
        /// <summary>
        /// 自动化营销规则id（来自BI系统）
        /// </summary>
        public string RuleID { get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 发放内容对应价值
        /// </summary>
        public double Cost { get; set; }

        /// <summary>
        /// 第三方地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 参与资格类权益类型
        /// </summary>
        public JoinRightType Type { get; set; }
    }
}
