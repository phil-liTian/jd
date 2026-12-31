using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.PutIn
{
    /// <summary>
    /// 卡券投放Entity
    /// </summary>
    public class PutInCouponEntity
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        [Obsolete("务须传入，接口中会自动赋值")]
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券、10：积分换礼、11：问卷调查、
        /// 12：开放平台、13：兑换码、14：满赠、15：礼品卡促销、16：自动化营销、17：运动云勋章、18：邀请、19：生日礼、20：升级礼
        /// 21：开卡、22：IMS主动、23：IMS自动实时、24：IMS自动定时、25：电商
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 新增时传投放库存，修改的时候传修改库存量（+为加，-为减），删除的时候不需要传入
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 每人每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EPEDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人每日无限领取
        /// </summary>
        public bool? IsEPEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 第三方ID【各个子系统唯一ID】
        /// </summary>
        public object ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)
        /// </summary>
        public object ThirdPartyItemID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public PutInCouponEntity()
        {
            IsEDMaxGetInfinite = false;
            IsEPMaxGetInfinite = false;
        }
    }
}
