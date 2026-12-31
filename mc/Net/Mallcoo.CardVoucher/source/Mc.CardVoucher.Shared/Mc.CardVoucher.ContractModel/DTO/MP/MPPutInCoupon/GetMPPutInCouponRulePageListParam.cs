using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 后台发券模板分页查询接口参数
    /// </summary>
    public class GetMPPutInCouponRulePageListParam : BasePageListParam
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 投放状态
        /// </summary>
        public MPPutInState PutInState { get; set; }

        /// <summary>
        /// 卡券推送类型（后台发券的渠道分类）
        /// </summary>
        public MpPutInCouponType ThirdType { get; set; }

        /// <summary>
        /// 投放结束时间[开始]
        /// </summary>
        public DateTime PutInTimeEnd_Begin { get; set; }

        /// <summary>
        /// 投放结束时间[结束]
        /// </summary>
        public DateTime PutInTimeEnd_End { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetMPPutInCouponRulePageListParam()
        {
            PutInTimeEnd_Begin = DateTime.MinValue;
            PutInTimeEnd_End = DateTime.MinValue;
        }
    }
}
