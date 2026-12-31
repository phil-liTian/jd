using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{

    public class UserAndMallCardListResponse : ResponseModel<UserAndMallCardListModel>
    {

    }

    public class UserAndMallCardListModel
    {
        //
        // 摘要:
        //     头像
        public string Avatar { get; set; }
        //
        // 摘要:
        //     目标会员卡ID 第三方接口直接获取没有该字段
        public long MemberCardID { get; set; }
        //
        // 摘要:
        //     目标会员卡名称
        public string MemberCardName { get; set; }
        //
        // 摘要:
        //     当前会员卡ID 
        public long CurrentMemberCardID { get; set; }
        //
        // 摘要:
        //     当前会员卡ID 
        public long MallCooMemberCardID { get; set; }

        //
        // 摘要:
        //     当前会员卡名称
        public string CurrentMemberCardName { get; set; }
        //
        // 摘要:
        //   当前最接近升级条件的规则、  升级条件值
        public double ConditionValue { get; set; }

        public List<MemberCardLevelModel> MemberCardList { get; set; }

    }

    public class MemberCardLevelModel
    {
        //
        // 摘要:
        //     会员卡等级 [0~10 数字越大等级越高]
        public int CardLevel { get; set; }
        //
        // 摘要:
        //     第三方卡关联代码
        public string Code { get; set; }
        //
        // 摘要:
        //     主键
        public long ID { get; set; }

        public string Photo { get; set; }
        //
        // 摘要:
        //     会员卡名称
        public string Title { get; set; }
    }



    public class UserAndUpConditionResponse : ResponseModel<UserAndUpConditionModel>
    {

    }

    public class UserAndUpConditionModel
    {
        //
        // 摘要:
        //     头像
        public string Avatar { get; set; }
        //
        // 摘要:
        //     目标会员卡ID 第三方接口直接获取没有该字段
        public long MemberCardID { get; set; }
        public int CardLevel { get; set; }
        //
        // 摘要:
        //     目标会员卡名称
        public string MemberCardName { get; set; }
        //
        // 摘要:
        //     当前会员卡ID 
        public long CurrentMemberCardID { get; set; }
        //
        // 摘要:
        //     当前会员卡ID 
        public long MallCooMemberCardID { get; set; }

        //
        // 摘要:
        //     当前会员卡名称
        public string CurrentMemberCardName { get; set; }

        //
        // 摘要:
        //     升级会员卡条件集合
        public List<UserGradeConditionModel> GradeConditionList { get; set; }
    }


    //
    // 摘要:
    //     升级会员卡条件
    public class UserGradeConditionModel
    {
        //
        // 摘要:
        //     升级条件值
        public double ConditionValue { get; set; }
        //
        // 摘要:
        //     当前已获得值
        public double CurrentConditionValue { get; set; }
        //
        // 摘要:
        //     升级条件总值
        public double ConditionSumValue { get; set; }
        //
        // 摘要:
        //     进度值（360）
        public double ProgressRate { get; set; }
        //
        // 摘要:
        //     升级时间条件
        public int UpGradeTimeCondition { get; set; }
        public string UpGradeTimeConditionDes { get; set; }

        //
        // 摘要:
        //     升级条件
        public int UpGradeCondition { get; set; }
        public int GradeYearCondition { get; set; }
    }





}
