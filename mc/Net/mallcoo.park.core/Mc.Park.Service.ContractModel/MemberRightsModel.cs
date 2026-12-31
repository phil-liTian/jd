using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class MemberRightsModel
    {
        public bool Success { get; set; }

        public int IsUseRight { get; set; }
    }

    public class MemberRightsRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        ///  券ID
        /// </summary>
        public long CouponID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{Mobile}_{CardNo}";
        }
    }

    public class MemberRightsResponse : ResponseModel<MemberRightsModel>
    {

    }

    public class MemberRightModel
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

    public class GetMemberRightRequest : RequestModel, ISearchKey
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
            return $"{MallID}_{CardNo}_{Mobile}";
        }
    }

    public class GetMemberRightResponse : ResponseModel<MemberRightModel>
    {

    }

    public class UseMemberRightRequest : RequestModel, ISearchKey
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

        public string GetSearchKey()
        {
            return $"{MallID}_{RightID}";
        }
    }

    public class UseMemberRightResponse : ResponseModel
    {

    }
}
