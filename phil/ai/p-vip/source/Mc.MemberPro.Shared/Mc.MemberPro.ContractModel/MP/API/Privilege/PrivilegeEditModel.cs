
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.API.Privilege
{
    public class PrivilegeEditModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 通用字段
        /// <summary>
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        public bool Del { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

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
        public PlusPrivilegePageType PageType { get; set; }
        /// <summary>
        /// 权益详情
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 权益详情外部页面地址
        /// </summary>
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

        #region 自动化营销规则、参与资格类权益规则
        public List<AutoMarketingRuleModel> AutoMarketingRules { get; set; }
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
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        /// 展示截止时间
        /// </summary>
        public DateTime? ShowEndTime { get; set; }

        #endregion

        /// <summary>
        /// 所有卡级信息
        /// </summary>

        public List<CardLevel> CardLevelList { get;set; }

        public PrivilegeEditModel()
        {
            ID = 0;
        }

    }

    public class AutoMarketingRuleModel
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

    /// <summary>
    /// 付费会员编辑 入参DTO
    /// </summary>
    public class PrivilegeEditRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///ID
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool? IsDel { get; set; }

        public PrivilegeEditRequest()
        {
            ID = 0;
            IsDel = false;
        }

    }
}
