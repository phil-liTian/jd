using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{
    /// <summary>
    /// 升级规则接口
    /// </summary>
    public class GetMallCardUpConditionRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }

    }

    //IFS进度条接口
    public class GetMallCardUpConditionResponse : ResponseModel<GetMallCardUpConditionModel>
    {

    }

    public class GetMallCardUpConditionModel
    {
        /// <summary>
        /// 目标会员卡ID 第三方接口直接获取没有该字段
        /// </summary>
        public long MemberCardID { get; set; }

        /// <summary>
        /// 目标会员卡名称
        /// </summary>
        public string MemberCardName { get; set; }
        /// <summary>
        /// 当前会员卡ID 第三方接口直接获取没有该字段
        /// </summary>
        public long CurrentMemberCardID { get; set; }

        /// <summary>
        /// 当前卡类型title
        /// </summary>
        public int CurrentMemberCardLevel { get; set; }
        /// <summary>
        /// 当前会员卡名称
        /// </summary>
        public string CurrentMemberCardName { get; set; }
         /// <summary>
			///    当前最接近升级条件的规则、 升级条件总值
        public double ConditionSumValue { get; set; }
        /// <summary>
        /// 当前最接近升级条件的规则、  升级条件值
        /// </summary>
        public double ConditionValue { get; set; }
        /// <summary>
        /// 当前最接近升级条件的规则、  当前已获得值
        /// </summary>
        public double CurrentConditionValue { get; set; }

        /// <summary>
        /// 降级
        /// </summary>
        public GradeChangeRuleModel DeGradeCondition { get; set; }


        /// <summary>
        /// 升级会员卡条件集合
        /// </summary>
        public List<GradeConditionModel> GradeConditionList { get; set; }

    }
    /// <summary>
    /// 降级
    /// </summary>
    public class GradeChangeRuleModel
    {
        /// <summary>
        /// 当前卡类型
        /// </summary>
        public long CurrentMemberCardConfigID { get; set; }
        /// <summary>
        /// 当前卡类型title
        /// </summary>
        public string CurrentMemberCardConfigTitle { get; set; }

        /// <summary>
        /// 当前卡类型title
        /// </summary>
        public int CurrentMemberCardLevel { get; set; }

        ////
        //// 摘要:
        ////     降级时间条件
        //public ClientUser.Enum.DeGradeTimeCondition DeGradeTimeCondition { get; set; }

        ////
        //// 摘要:
        ////     降级积分条件
        //public ClientUser.Enum.DeGradeCondition DeGradeCondition { get; set; }

        /// <summary>
        /// 降级 所需达标 积分值
        /// </summary>
        public double BonusCondition { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpirationDate { get; set; }

        /// <summary>
        /// 降级时间条件描述
        /// </summary>
        public string DeGradeTimeConditionDes { get; set; }

        /// <summary>
        /// 当前等级消费积分总
        /// </summary>
        public double TotalAmountBonus { get; set; }
    }


    /// <summary>
    /// 升级会员卡条件
    /// </summary>
    public class GradeConditionModel
    {
        /// <summary>
        /// 升级条件值
        /// </summary>
        public double ConditionValue { get; set; }
        /// <summary>
        /// 当前已获得值
        /// </summary>
        public double CurrentConditionValue { get; set; }
        /// <summary>
        ///     升级条件总值
        /// </summary>
        public double ConditionSumValue { get; set; }
        /// <summary>
        ///     进度值（360）
        /// </summary>
        public double ProgressRate { get; set; }
        /// <summary>
        ///     升级时间条件
        /// </summary>
        public int UpGradeTimeCondition { get; set; }
        public string UpGradeTimeConditionDes { get; set; }

        /// <summary>
        ///     升级条件
        /// </summary>
        public int UpGradeCondition { get; set; }
        public int GradeYearCondition { get; set; }
    }


}
