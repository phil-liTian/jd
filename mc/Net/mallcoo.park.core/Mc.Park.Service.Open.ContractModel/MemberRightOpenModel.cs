using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    public class MemberRightOpenModel
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        public string MemberGrade { get; set; }

        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 权益类型 (0|现金，1|时间)
        /// </summary>
        public int RightType { get; set; }

        /// <summary>
        /// 权益抵扣时间
        /// </summary>
        public double RightTime { get; set; }

        /// <summary>
        /// 权益抵扣金额
        /// </summary>
        public double RightAmount { get; set; }
    }

    public class GetMemberRightRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        public string GetSearchKey()
        {
            return !string.IsNullOrEmpty(Mobile) ? Mobile : CardNo;
        }
    }

    public class GetMemberRightResponse : ResponseModel<MemberRightOpenModel>
    {

    }

    public class UseMemberRightRequest : RequestModel
    {
        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }
    }

    public class UseMemberRightResponse : ResponseModel
    {

    }


    public class GetDzMemberRightRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第三方车场编号
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return !string.IsNullOrEmpty(Mobile) ? Mobile : CardNo;
        }
    }

    public class UseDzMemberRightRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第三方车场编号
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        public string GetSearchKey()
        {
            return !string.IsNullOrEmpty(Mobile) ? Mobile : CardNo;
        }
    }

    public class DzMemberRightOpenModel
    {
        ///// <summary>
        ///// 会员等级
        ///// </summary>
        //public string MemberGrade { get; set; }

        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 权益类型 (0|现金，1|时间)
        /// </summary>
        public int RightType { get; set; }

        /// <summary>
        /// 权益抵扣时间
        /// </summary>
        public double RightTime { get; set; }

        /// <summary>
        /// 权益抵扣金额
        /// </summary>
        public double RightAmount { get; set; }
    }

    public class GetDzMemberRightResponse : ResponseModel<DzMemberRightOpenModel>
    {

    }
}
