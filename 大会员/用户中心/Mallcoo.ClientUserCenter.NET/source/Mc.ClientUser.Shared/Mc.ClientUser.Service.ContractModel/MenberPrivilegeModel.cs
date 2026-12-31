using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 权益
    /// </summary>
    public class MenberPrivilegeModeResponse : ResponseModel<MenberPrivilegeModel> { }

    /// <summary>
    /// 会员权益
    /// </summary>
    public class MenberPrivilegeModel
    {
        /// <summary>
        /// 特权模版（1列表；2详细）
        /// </summary>
        public int PrivilegeTemplate { get; set; }

        /// <summary>
        /// 当前用户卡等级
        /// </summary>
        public long MenberCardConfigID { get; set; }

        /// <summary>
        /// 当前用户等级权益列表
        /// </summary>
        public List<PrivilegeModel> MenberPrivilegeList { get; set; }

        /// <summary>
        /// 下一等级权益列表
        /// </summary>
        public List<PrivilegeModel> NextMenberPrivilegeList { get; set; }

        /// <summary>
        /// 所有级权益列表
        /// </summary>
        public List<PrivilegeModel> AllNextMenberPrivilegeList { get; set; }

        /// <summary>
        /// 会员卡列表
        /// </summary>
        public List<MemberCardConfigModel> MemberCardConfigList { get; set; }

        /// <summary>
        /// 详细列表
        /// </summary>
        public List<string> DetailList { get; set; }

    }

    /// <summary>
    /// 会员权益列表
    /// </summary>
    public class PrivilegeModel
    {
        /// <summary>
        /// 主标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 会员卡特权
        /// </summary>
        public List<CardTypePrivilege> CardTypePrivilegeList { get; set; }
    }

    public class MenberCardConfigResponse : ResponseModel<MenberCardConfigList> { }

    public class MenberCardConfigList
    {
        public List<MenberCardConfig> MenberCardList { get; set; }
    }

    /// <summary>
    /// 会员卡等级
    /// </summary>
    public class MenberCardConfig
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
        public int CardLevel { get; set; }
    }

    public class GradeChangeRuleModelResponse : ResponseModel<GradeChangeRuleModel> { }

    /// <summary>
    /// 升降规则
    /// </summary>
    public class GradeChangeRuleModel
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


}
