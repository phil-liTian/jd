using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Common
{
    public class GetGradeChangeRuleV3ListModel
    {
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }

        /// <summary>
        ///  升降级类型 = ['0', '1', '2']
        /// </summary>
        public int GradeType { get; set; }

        /// <summary>
        /// 当前卡类型
        /// </summary>
        public string CurrentMemberCardConfigID { get; set; }

        /// <summary>
        /// 当前卡类型title
        /// </summary>
        public string CurrentMemberCardConfigTitle { get; set; }

        /// <summary>
        /// 目标卡类型 
        /// </summary>
        public string PositionMemberCardConfigID { get; set; }
        /// <summary>
        /// 目标卡类型title
        /// </summary>
        public string PositionMemberCardConfigTitle { get; set; }

        /// <summary>
        ///  ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '10', '11', '12', '13', '14', '15', '16', '17', '18', '19', '20'] 
        /// </summary>
        public int PositionCardLevel { get; set; }
        /// <summary>
        /// 升降级规则条件集合 
        /// </summary>
        public List<GradeConditionV3Model> GradeConditionList { get; set; }
    }
    /// <summary>
    /// 升降级规则条件
    /// </summary>
    public class GradeConditionV3Model
    {
        /// <summary>
        /// 自定义-年月日，数值 ,
        /// </summary>
        public int CustomNumber { get; set; }

        /// <summary>
        ///升降级时间年条件（变为当前等级之日起n年内） =  ['1', '2', '3', '4', '5', '63', '66', '69', '1000', '1001', '1002']
        /// 1000：自定义年
        ///1001：自定义月
        ///1002：自定义日
        /// </summary>
        public int GradeTimeYearCondition { get; set; }

        /// <summary>
        /// 降级时间条件 = ['1', '2', '3'] 
        /// </summary>
        public int DeGradeTimeCondition { get; set; }

        /// <summary>
        /// 升级时间条件 = ['1', '2', '3', '4', '5', '6', '7', '8', '9', '11']
        /// </summary>
        public int UpGradeTimeCondition { get; set; }

        /// <summary>
        /// 降级条件 = ['1', '2', '3', '4'],
        /// </summary>
        public int DeGradeCondition { get; set; }

        /// <summary>
        /// 升级条件 = ['1', '2', '3']
        /// </summary>
        public int UpGradeCondition { get; set; }

        /// <summary>
        /// 升降级数值
        /// </summary>
        public double ConditionValue { get; set; }
    }
}
