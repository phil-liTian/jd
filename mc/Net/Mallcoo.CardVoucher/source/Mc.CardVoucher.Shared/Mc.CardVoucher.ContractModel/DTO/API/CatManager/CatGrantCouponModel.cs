using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 领取返回数据
    /// </summary>
    public class CatGrantCouponModel
    {
        /// <summary>
        /// 冻结ID
        /// </summary>
        public long FrozenID { get; set; }

        /// <summary>
        /// 成功数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 失败数量
        /// </summary>
        public int FaileCount { get; set; }

        /// <summary>
        /// 成功
        /// </summary>
        public List<ReceiveCouponResult> SuccessList { get; set; }

        /// <summary>
        /// 失败
        /// </summary>
        public List<ReceiveCouponResult> FaileList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CatGrantCouponModel()
        {
            SuccessList = new List<ReceiveCouponResult>();
            FaileList = new List<ReceiveCouponResult>();
        }
    }

    /// <summary>
    /// 发券结果
    /// </summary>
    public class ReceiveCouponResult
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string TermOfValidity { get; set; }

        /// <summary>
        /// 发券张数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 描述对应ID1：已过期  2：已发完  3：领取成功  4：重复领取  5：已被领完
        /// </summary>
        public int DescID { get; set; }

    }

}
