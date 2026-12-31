using Mc.MVip.Contract.Model;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.LH
{

    public class LhCouponListRequest : RequestModel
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
        /// 券类型
        /// </summary>
        public int CouponType { get; set; } = -1;

        /// <summary>
        /// 券状态 1 正常 -1 历史
        /// </summary>
        public int CouponStatus { get; set; }
    }

    /// <summary>
    /// 券列表结果
    /// </summary>
    public class LhCouponListResponse : ResponseModel<List<GiftCouponModel>>
    {
    }

    /// <summary>
    /// 龙湖礼品券
    /// </summary>
    public class GiftCouponModel
    {
        public int Bonus { get; set; }//礼品积分价值
        public string GiftDesc { get; set; }//礼品说明

        /// <summary>
        /// 1|未使用, 2|已使用, 3|已失效, 4|已退货
        /// </summary>
        public int GiftStatus { get; set; }//礼品状态
        public string Giftid { get; set; }//礼品编号
        public string Giftname { get; set; }//礼品名称
        public int Qty { get; set; }//数量
        public DateTime ReceiveEndDate { get; set; }//领取有效开始日期
        public DateTime ReceiveStartDate { get; set; }//领取有效结束日期 
        public string ServerExchangeID { get; set; }
        public string Spec { get; set; }//规格 
        public string Unit { get; set; }//单位 
        public float Value { get; set; }//礼品单价
    }


    /// <summary>
    /// 龙湖个人中心
    /// </summary>
    public class PersonalCenterModel : ResponseModel<PersonalCModel>
    {
    }
    /// <summary>
    /// 龙湖个人中心
    /// </summary>
    public class PersonalCModel
    {
        public string CardNo { get; set; }//卡号
        public string Mobile { get; set; }//手机号
        public string QrCode { get; set; }//二维码code
        public string NickName { get; set; }//用户昵称
        public string UserPhoto { get; set; }//用户头像
        public long UID { get; set; }// 用户id
        public string CardTitle { get; set; }//卡名
        public string CardPhoto { get; set; }//卡样 
                                             // public int CardTypeID { get; set; }//卡type id
        public double Bonus { get; set; }//积分

    }


    /// <summary>
    /// 龙湖个人中心 会员特权 卡等级
    /// </summary>
    public class LHCardLevelRequest : RequestModel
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
        public string CheckMemberKey { get; set; }

    }

    /// <summary>
    /// 龙湖个人中心 会员特权 卡等级
    /// </summary>
    public class LHCardLevelModelResponse : ResponseModel<LHCardLevelModel>
    {

    }

    public class LHCardLevelModel
    {
        public float BonusCurr { get; set; }//当前积分
        public Cardclassruleh[] CardClassRuleH { get; set; }//升级主规则结果集<多条记录循环显示>
        public string MembCardId { get; set; }//会员卡号
        public string MemberID { get; set; }//会员号
        public string Message { get; set; }//卡异常信息
        public int Status { get; set; }//是否正常会员
    }

    public class Cardclassruleh
    {
        public Cardclassruled[] CardClassRuleD { get; set; }//升级子规则结果集<多条记录循环显示>
        public int CardClassRuleHID { get; set; }//主规则ID
        public string CardClassRuleHName { get; set; }//主规则名称
        public int Fulfils { get; set; }//需满足子要求个数
        public string IsStore { get; set; }//主规则级别？
        public int SourceCardClassID { get; set; }//原卡级别ID
        public int TargetCardClassID { get; set; }//目标卡级别ID
        public string sCardClassNm { get; set; }//原卡级别名称
        public string tCardClassNm { get; set; }//目标卡级别名称
    }

    public class Cardclassruled
    {
        public int CardClassRuleDID { get; set; }//子规则ID
        public int MembActionTypeID { get; set; }//升级要求ID
        public string MembActionTypeName { get; set; }//升级要求名称
        public float RuleValue { get; set; }//升级要求值
        public int StatisticsTypeID { get; set; }//统计时间类型ID
        public string StatisticsTypeName { get; set; }//统计时间类型名称
        public float Total { get; set; }//升级完成值
        public string UnitName { get; set; }//两词

    }



    /// <summary>
    /// 龙湖 车牌信息
    /// </summary>
    public class LHMemberByCardNoRequest : RequestModel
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
        /// checkmembertype 
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 车牌号 
        /// </summary>
        public string CarNo { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

    }
    /// <summary>
    /// 龙湖  获取车牌信息
    /// </summary>
    public class LHMemberByCardNoModelResponse : ResponseModel<MemberInfoModel>
    {

    }
    public class LHMemberByCardNoModel
    {

    }


    /// <summary>
    /// 龙湖  绑定车牌号
    /// </summary>
    public class LHModifyMemberPlateNumberModelResponse : ResponseModel<LHModifyMemberPlateNumberModel>
    {

    }
    public class LHModifyMemberPlateNumberModel
    {
        public string MemberID { get; set; }
        public string Message { get; set; }
        public int Status { get; set; }
    }


}
