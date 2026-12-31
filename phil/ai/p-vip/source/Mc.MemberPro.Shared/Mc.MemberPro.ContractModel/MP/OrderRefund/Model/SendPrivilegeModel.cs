using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 发放权益Model
    /// </summary>
    public class SendPrivilegeModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 业务类别
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// 业务类别描述
        /// </summary>
        public string BusinessTypeDesc { get; set; }

        /// <summary>
        /// 营销资源类型
        /// </summary>
        public PrivilegeResourceType ResourceType { get; set; }

        /// <summary>
        /// 营销资源类型描述
        /// </summary>
        public string ResourceTypeDesc { get; set; }

        /// <summary>
        /// 营销资源内容
        /// </summary>
        public string ResourceContent { get; set; }

        /// <summary>
        /// 第三方ID1
        /// </summary>
        public string ThirdPartyID1 { get; set; }

        /// <summary>
        /// 第三方名称1
        /// </summary>
        public string ThirdPartyName1 { get; set; }

        /// <summary>
        /// 第三方ID2
        /// </summary>
        public string ThirdPartyID2 { get; set; }

        /// <summary>
        /// 第三方ID3
        /// </summary>
        public string ThirdPartyID3 { get; set; }

        /// <summary>
        /// 第三方ID4
        /// </summary>
        public string ThirdPartyID4 { get; set; }

        /// <summary>
        /// 第三方ID5
        /// </summary>
        public string ThirdPartyID5 { get; set; }

        /// <summary>
        /// 奖励数量（券：1，积分：积分数）
        /// </summary>
        public double Quantity { get; set; }

        /// <summary>
        /// 是否已作废（true：已作废，false：未作废）
        /// </summary>
        public bool IsInvalid { get; set; }

        /// <summary>
        /// 发放时间
        /// </summary>
        public DateTime SendTime { get; set; }


        /// <summary>
        /// 是否可作废（true：可作废，false：不可作废）
        /// </summary>
        public bool CanInvalid { get; set; }

        #region 券相关信息字段
        /// <summary>
        /// 券码
        /// </summary>
        public string CouponVCode { get; set; }

        /// <summary>
        /// 券使用状态
        /// </summary>
        public int CouponUseState { get; set; }

        /// <summary>
        /// 券使用状态描述
        /// </summary>
        public string CouponUseStateDesc { get; set; }

        /// <summary>
        /// 券状态
        /// </summary>
        public int CouponState { get; set; }

        /// <summary>
        /// 券状态描述
        /// </summary>
        public string CouponStateDesc { get; set; }
        #endregion
    }
}
