using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ITC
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

    //ITC进度条接口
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
        ///  当前会员卡名称
        /// </summary>
        public string CurrentMemberCardName { get; set; }
        /// <summary>
        /// 当前最接近升级条件的规则、 升级条件总值
        /// </summary>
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
        /// 升级会员卡条件集合
        /// </summary>
        public List<GradeConditionModel> GradeConditionList { get; set; }

        /// <summary>
        /// 单笔金额升级规则
        /// </summary>
        public double SingleAmount {get;set;}


    }
 
    //
    // 摘要:
    //     升级会员卡条件
    public class GradeConditionModel
    {
        /// <summary>
        /// 还需升级条件值
        /// </summary>
        public double ConditionValue { get; set; }
        /// <summary>
        /// 当前已获得值
        /// </summary>
        public double CurrentConditionValue { get; set; }
        /// <summary>
        /// 升级条件总值
        /// </summary>
        public double ConditionSumValue { get; set; }
        /// <summary>
        /// 进度值（360）
        /// </summary>
        public double ProgressRate { get; set; }
        /// <summary>
        /// 升级时间条件
        /// </summary>
        public int UpGradeTimeCondition { get; set; }
        public string UpGradeTimeConditionDes { get; set; }

        /// <summary>
        /// 升级条件
        /// </summary>
        public int UpGradeCondition { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int GradeYearCondition { get; set; }
    }


}
