using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 领取单份卡券返回实体
    /// </summary>
    public class GetCouponOneModel
    {
        /// <summary>
        /// 发券记录ID
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 券ID(Coupon_Ext.CardVoucherInfo._id)（发券成功时赋值）
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 发放状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放描述
        /// </summary>
        public string SendMsg { get; set; }
    }

    public class GetCouponOneResponse : ResponseModel<GetCouponOneModel> { }
}
