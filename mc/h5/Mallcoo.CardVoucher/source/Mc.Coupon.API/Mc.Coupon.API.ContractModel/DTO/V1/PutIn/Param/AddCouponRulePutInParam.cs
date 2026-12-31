using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.PutIn
{
    /// <summary>
    /// [新增券模板投放接口]参数
    /// </summary>
    public class AddCouponRulePutInParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID【必填】
        /// </summary>
        public long CouponRuleID { get; set; }

        /// <summary>
        /// 投放渠道ID【必填】【找券系统负责人获取渠道ID】
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)【必填】
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）【必填】
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人无限领取【必填】
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数）【必填】
        /// </summary>
        public int EDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每日无限领取【必填】
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 第三方ID【各个子系统唯一ID(一级渠道ID)】
        /// </summary>
        public object ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 第三方ID子项ID【比如优惠的奖励计划ID(二级渠道ID)】
        /// </summary>
        public object ThirdPartyItemID { get; set; }


    }
}
