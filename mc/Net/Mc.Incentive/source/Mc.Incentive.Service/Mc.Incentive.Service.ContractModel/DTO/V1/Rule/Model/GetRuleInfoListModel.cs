using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 获取满赠规则基本信息列表回参
    /// </summary>
    public class GetRuleInfoListResponse : ResponseModel<GetRuleInfoListModel> { }

    /// <summary>
    /// 获取满赠规则基本信息列表DTO
    /// </summary>
    public class GetRuleInfoListModel
    {
        /// <summary>
        /// 满赠规则信息集合
        /// </summary>
        public List<GetRuleInfoModel> GetRuleInfoList { get; set; }

        /// <summary>
        /// 满足查询条件的数据总条数
        /// </summary>
        public long Count { get; set; }
    }

    /// <summary>
    /// 获取满赠规则基本信息列表 基础规则信息Model
    /// </summary>
    public class GetRuleInfoModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠基础规则名称
        /// </summary>
        public string IBRName { get; set; }

        #region 支持额外参与机会
        /// <summary>
        /// 是否支持额外参与机会（默认false：不支持）
        /// </summary>
        public bool IsExtraChance { get; set; }
        #endregion

        /// <summary>
        /// 计算规则描述
        /// </summary>
        public string CalcuRuleDesc { get; set; }

        /// <summary>
        /// 计算方式描述
        /// </summary>
        public string CalcuWayDesc { get; set; }

        #region 启用时间
        /// <summary>
        /// 启用时间【开始】
        /// </summary>
        public DateTime EnableBeginTime { get; set; }

        /// <summary>
        /// 启用时间【结束】
        /// </summary>
        public DateTime EnableEndTime { get; set; }
        #endregion

        #region 展示时间
        /// <summary>
        /// 展示时间【开始】
        /// </summary>
        public DateTime ShowBeginTime { get; set; }

        /// <summary>
        /// 展示时间【结束】
        /// </summary>
        public DateTime ShowEndTime { get; set; }
        #endregion

        /// <summary>
        /// 状态
        /// </summary>
        public StateType State { get; set; }

        /// <summary>
        /// 对应子规则集合
        /// </summary>
        public List<GetRuleAdvancedModel> GetRuleAdvancedList { get; set; }
    }

    /// <summary>
    /// 满赠子规则Model
    /// </summary>
    public class GetRuleAdvancedModel
    {
        /// <summary>
        /// 满赠子规则ID
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 满赠子规则名称
        /// </summary>
        public string IARName { get; set; }
    }
}
