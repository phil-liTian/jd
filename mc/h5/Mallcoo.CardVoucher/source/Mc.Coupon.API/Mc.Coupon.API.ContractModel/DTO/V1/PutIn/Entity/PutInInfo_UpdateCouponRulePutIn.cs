using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.PutIn
{
    /// <summary>
    /// 投放信息集合-[更新券模板投放信息接口]
    /// </summary>
    public class PutInInfo_UpdateCouponRulePutIn
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        /// 库存总数(正数加，负数减，0代表不变)【必填】
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 每人最多领取数量(输入正整数代表直接被改变，输入null代表不变)【必填】
        /// </summary>
        public int? EPMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人无限领取(输入null代表不变)【必填】
        /// </summary>
        public bool? IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数，输入null代表不变）【必填】
        /// </summary>
        public int? EDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每日无限领取(输入null代表不变)【必填】
        /// </summary>
        public bool? IsEDMaxGetInfinite { get; set; }
    }
}
