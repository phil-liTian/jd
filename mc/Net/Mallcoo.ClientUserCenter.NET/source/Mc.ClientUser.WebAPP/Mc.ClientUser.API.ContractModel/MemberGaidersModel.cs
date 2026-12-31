
using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.API.ContractModel
{

    public class MemberGaidersModelResponse : ResponseModel<MemberGaidersModel> { }

    public class MemberGaidersModelRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }
    }

    /// <summary>
    /// 会员攻略
    /// </summary>
    public class MemberGaidersModel
    {
        
    }

    public class GradeMarginConditionCModel
    {
        /// <summary>
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        /// <summary>
        /// 是否开启会员卡自动降级
        /// </summary>
        public bool IsCardAutoDegrade { get; set; }

        /// <summary>
        /// 最近一次等级变更时间
        /// </summary> 
        public DateTime? GradeChangeTime { get; set; }
        /// <summary>
        /// 最近一次等级变更计算时间
        /// </summary> 
        public DateTime? CalculateTime { get; set; }

        /// <summary>
        /// 升级 - 会员卡名称
        /// </summary>
        public string NextMemberCardName { get; set; }

        /// <summary>
        /// 升级 - 升级条件(或)
        /// </summary>
        public List<GradeConditionCModel> GradeConditionList { get; set; }

        /// <summary>
        /// 升级 - 升级条件(且)
        /// </summary>
        public List<List<GradeConditionCModel>> GradeConditionListAnd { get; set; }

        /// <summary>
        /// 保级 - 会员卡名称
        /// </summary>
        public string NextGradingMemberCardName { get; set; }

        /// <summary>
        /// 保级 - 保级条件
        /// </summary>
        public List<GradeConditionCModel> GradingGradeConditionList { get; set; }

        /// <summary>
        /// 保级 - 保级条件且
        /// </summary>
        public List<GradeConditionCModel> GradingGradeConditionListAnd { get; set; }

        /// <summary>
        /// 是否满足全部保级条件
        /// </summary>
        public bool IsGraded { get; set; }

        /// <summary>
        /// 计算执行时间
        /// </summary>
        public DateTime? RunTime { get; set; }
    }

    public class GradeMarginConditionCModelRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }
    }

    public class GradeMarginConditionCModelResponse : ResponseModel<GradeMarginConditionCModel>
    {

    }

    /// <summary>
    /// 升级（保级）会员卡条件
    /// </summary>
    public class GradeConditionCModel
    {
        /// <summary>
        /// 当前值
        /// </summary>
        public string CurrentValue { get; set; }

        /// <summary>
        /// 升级（保级）条件值
        /// </summary>
        public string ConditionValue { get; set; }
        /// <summary>
        /// 升级（保级）条件值【数值】
        /// </summary>
        public double ConditionValueNum { get; set; }

        /// <summary>
        /// 升级（保级）条件数字。
        /// </summary>
        public string ConditionNumberValue { get; set; }

        /// <summary>
        /// 进度值（360）
        /// </summary>
        public double ProgressRate { get; set; }

        public string ConditionTitle { get; set; }

        /// <summary>
        /// 条件类型，1代表“或”，2代表“且”
        /// </summary>
        public int ConditionType { get; set; }

        
        /// <summary>
        ///     降级条件：1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于, 5:最高单日消费金额小于
        /// </summary>
        public int DeGradeCondition { get; set; }

        /// <summary>
        ///     当天消费金额-当降级条是最高单日消费时有用（DeGradeCondition=5）
        /// </summary>
        public decimal ThatDayConsume { get; set; }
        
        /// <summary>
        /// 是否满足保级条件【保级条件使用】
        /// </summary>
        public bool IsGraded { get; set; }
    }

    /// <summary>
    /// 会员权益页面风格
    /// </summary>
    public class MemberPrivilegeStyle
    {
        /// <summary>
        /// 风格类型
        /// </summary>
        public int StyleType { get; set; }

        /// <summary>
        /// 背景图片
        /// </summary>
        public string BgImageUrl { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public string BgColor { get; set; }
    }

    /// <summary>
    /// 升降规则
    /// </summary>
    public class MemberCardGradeChangeRuleModel
    {
        /// <summary>
        /// 升降级显示类型（0:都不显示；1:显示所有；2:显示升级规则；3:显示降级规则）
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 升级规则
        /// </summary>
        public List<string> UpgradeList { get; set; }

        /// <summary>
        /// 降级规则
        /// </summary>
        public List<string> DownGradeList { get; set; }
    }

    public class MemberCardGradeChangeRuleModelRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }
    }

    public class MemberCardGradeChangeRuleModelResponse : ResponseModel<MemberCardGradeChangeRuleModel>
    {

    }

    /// <summary>
    /// 会员升级攻略卡信息
    /// </summary>
    public class MemberRaidersCardModel
    {
        public long MenberCardConfigID { get; set; }

        /// <summary>
        /// 会员卡列表
        /// </summary>
        public List<MemberRaidersCardConfigModel> MemberCardConfigList { get; set; }
    }

    public class MemberRaidersCardV2Model
    {
        /// <summary>
        /// 当前会员等级
        /// </summary>
        public long MemberCardConfigID { get; set; }

        /// <summary>
        /// 会员卡列表
        /// </summary>
        public List<MemberRaidersCardConfigV2Model> MemberCardConfigList { get; set; }

        /// <summary>
        /// 升级到下一等级的会员等级名称
        /// </summary>
        public string NextMemberCardName { get; set; }

        /// <summary>
        /// 升级到下一等级的条件
        /// </summary>
        public List<GradeConditionCModel> GradeConditionList { get; set; }

        /// <summary>
        /// 会员权益页面风格
        /// </summary>
        public MemberPrivilegeStyle MemberPrivilegeStyle { get; set; }
    }

    /// <summary>
    /// 会员攻略卡配置（MemberCardConfig）
    /// </summary>
    public class MemberRaidersCardConfigModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel CardLevel { get; set; }
    }

    public class MemberRaidersCardConfigV2Model
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
    }

    public class MemberRaidersCardModelRequest : RequestModel
    {
        public long MallID { get; set; }
    }

    public class MemberRaidersCardModelResponse : ResponseModel<MemberRaidersCardModel>
    {
        
    }

    public class MemberRaidersCardV2ModelResponse : ResponseModel<MemberRaidersCardV2Model>
    {

    }

    #region V2
    /// <summary>
    /// 升降规则V2
    /// </summary>
    public class MemberCardGradeChangeRuleModelV2
    {
        /// <summary>
        /// 升降级显示类型（0:都不显示；1:显示所有；2:显示升级规则；3:显示降级规则）
        /// </summary>
        public int ShowType { get; set; }
        /// <summary>
        /// 升降规则集合
        /// </summary>
        public List<MCGradeChangeRuleModel> MCGradeChangeRuleList { get; set; }
    }

    /// <summary>
    /// 升降规则集合
    /// </summary>
    public class MCGradeChangeRuleModel
    {
        /// <summary>
        /// 升级规则
        /// </summary>
        public List<string> UpgradeList { get; set; }

        /// <summary>
        /// 降级规则
        /// </summary>
        public List<string> DownGradeList { get; set; }
        /// <summary>
        /// 会员卡名称(目标会员卡)
        /// </summary>
        public string MemberCardName { get; set; }
        /// <summary>
        /// 会员卡卡样图
        /// </summary>
        public string MemberCardPhoto { get; set; }

        /// <summary>
        /// 升级规则(或)
        /// </summary>
        public List<string> UpgradeListOr { get; set; }

        /// <summary>
        /// 升级规则(且)
        /// </summary>
        public List<string> UpgradeListAnd { get; set; }
    }

    public class MemberCardGradeChangeRuleModelRequestV2 : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }
    }

    public class MemberCardGradeChangeRuleModelResponseV2 : ResponseModel<MemberCardGradeChangeRuleModelV2>
    {

    }
    #endregion
}
