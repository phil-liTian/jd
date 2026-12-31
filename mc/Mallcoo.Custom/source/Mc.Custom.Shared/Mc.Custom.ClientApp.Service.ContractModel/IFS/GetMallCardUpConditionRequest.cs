using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.IFS
{
    /// <summary>
    /// IFS 进度条接口
    /// </summary>
    public class GetMallCardUpConditionRequest : RequestModel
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

        //
        // 摘要:
        //     OauthID(OpenID)
        public string OpenID { get; set; }


    }

    //IFS进度条接口
    public class GetMallCardUpConditionResponse : ResponseModel<GetMallCardUpConditionModel>
    {

    }

    public class GetMallCardUpConditionModel
    {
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
        //     当前会员卡ID 第三方接口直接获取没有该字段
        public long CurrentMemberCardID { get; set; }
        //
        // 摘要:
        //     当前会员卡名称
        public string CurrentMemberCardName { get; set; }
        //
        // 摘要:
        //     升级条件总值
        public double ConditionSumValue { get; set; }
        //
        // 摘要:
        //     升级条件值
        public double ConditionValue { get; set; }
        //
        // 摘要:
        //     当前已获得值
        public double CurrentConditionValue { get; set; }

        //ifs 接口 新增值
        public int Type { get; set; }// 会员升降级类型 Int 是
        public int Cycle { get; set; } // 会员升降级周期 Int 是
        public double TotalMoney { get; set; } //会员升降级所需金额   Double 是
        public double Consumemoney { get; set; } // 会员周期内消费金额   Double 是


    }

    //IFS进度条接口 第三方接口返回值
    public class IFSMemberModel
    {
        public Data data { get; set; }
        public Status status { get; set; }
    }

    public class Data
    {
        public double totalSalesamount { get; set; }
        public Memberdetail[] memberDetails { get; set; }
    }

    public class Memberdetail
    {
        public double consumemoney { get; set; }
        public double salesSum { get; set; }
        public int cycle { get; set; }
        public int totalIntegral { get; set; }
        public double totalMoney { get; set; }
        public string upDownGrade { get; set; }
        public string upDownGradeName { get; set; }
        public int type { get; set; }
        public string typeName { get; set; }
    }

    public class Status
    {
        public string code { get; set; }
        public string msg { get; set; }
        public object debugMsg { get; set; }
        public object url { get; set; }
    }



    ////IFS进度条接口 第三方接口返回值
    //public class IFSMemberModel
    //{
    //    public int totalSalesamount { get; set; }
    //    public MemberDetails[] memberDetails { get; set; }
    //}

    //public class MemberDetails
    //{
    //    public int type { get; set; }// 会员升降级类型 Int 是
    //    public string typeName { get; set; } //会员升降级类型名称   String 是
    //    public string upDownGrade { get; set; } // 会员升降级等级编号   String 是
    //    public string upDownGradeName { get; set; } // 会员升降级等级名称   String 是
    //    public string cycle { get; set; } // 会员升降级周期 Int 是
    //    public int totalIntegral { get; set; } // 会员升降级所需积分   Int 是
    //    public double totalMoney { get; set; } //会员升降级所需金额   Double 是
    //    public double consumemoney { get; set; } // 会员周期内消费金额   Double 是
    //    public double salesSum { get; set; } // 会员周期内消费积分   Double 是
    //}


    /// <summary>
    /// IFS 更新会员卡信息接口
    /// </summary>
    public class UpdateMemberRequest : BusinessSourceModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; } //

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public string Pwd { get; set; }

        //
        // 摘要:
        //     微信OpenID
        public string OauthID { get; set; }
        /// <summary>
        /// 用户验证码
        /// </summary>
        //public string Code { get; set; }

        /// <summary>
        /// 会员vip号
        /// </summary>
        public string vipCode { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string userName { get; set; } //

        /// <summary>
        /// 用户性别
        /// </summary>
        public string sex { get; set; } //:

        /// <summary>
        /// 用户出生日期
        /// </summary>
        public string birthTime { get; set; }

        /// <summary>
        /// 用户公司名称
        /// </summary>
        public string COMPANY_NAME { get; set; }

        /// <summary>
        /// 楼栋/楼层
        /// </summary>
        public string BUILDING_NO { get; set; }

        /// <summary>
        /// 公司性质
        /// </summary>
        public string BUSINESS_TYPE { get; set; }

        /// <summary>
        /// 兴趣
        /// </summary>
        public string INTEREST { get; set; }
        /// <summary>
        /// SNS网站类型
        /// </summary>
        public Mc.Mall.Enum.SNSType SNSType { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public Mc.Mall.Enum.DataSource DataSource { get; set; }

    }


    //IFS进度条接口
    public class UpdateMemberResponse : ResponseModel<UpdateMemberModel>
    {

    }
    public class UpdateMemberModel
    {

    }

    //IFS进度条接口
    public class GetMemberResponse : ResponseModel<GetMemberModel>
    {

    }
    public class GetMemberModel
    {
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; } //

        /// <summary>
        /// 用户性别
        /// </summary>
        public int? Gender_New { get; set; } //:

        //
        // 摘要:
        //     生日
        public string Birthday { get; set; }

        /// <summary>
        /// 用户公司名称
        /// </summary>
        public string COMPANYNAME { get; set; }

        /// <summary>
        /// 楼栋/楼层
        /// </summary>
        public string BUILDINGNO { get; set; }

        /// <summary>
        /// 公司性质
        /// </summary>
        public string BUSINESSTYPE { get; set; }

        /// <summary>
        /// 兴趣
        /// </summary>
        public string INTEREST { get; set; }
    }






    public class GetMemberByMobileInner
    {
        public GetMemberByMobileInnerData data { get; set; }
        public GetMemberByMobileInnerStatus status { get; set; }
    }

    public class GetMemberByMobileInnerData
    {
        public int income { get; set; }
        public object idCard { get; set; }
        public string cardTypeName { get; set; }
        public string companyName { get; set; }
        public string typeName { get; set; }
        public object description { get; set; }
        public string birthTime { get; set; }
        public string type { get; set; }
        public object password { get; set; }
        public string buildingNo { get; set; }
        public string interest { get; set; }
        public float credit { get; set; }
        public object email { get; set; }
        public string gradeName { get; set; }
        public object address { get; set; }
        public object resource { get; set; }
        public string registerTime { get; set; }
        public string cardCode { get; set; }
        public int sex { get; set; }
        public int cardType { get; set; }
        public string userName { get; set; }
        public object cardSample { get; set; }
        public object degress { get; set; }
        public object carNumber { get; set; }
        public string phone { get; set; }
        public string grade { get; set; }
        public object postCode { get; set; }
        public string vipCode { get; set; }
        public string businessType { get; set; }
    }

    public class GetMemberByMobileInnerStatus
    {
        public string code { get; set; }
        public string msg { get; set; }
        public object debugMsg { get; set; }
        public object url { get; set; }
    }

}
