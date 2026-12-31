using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 检查Vcode，返回对象实体
    /// </summary>
    public class CouponInfo_CheckVCode
    {
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 核销人
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }


        /// <summary>
        /// 当前是否可用
        /// </summary>
        public bool CurrentState
        {
            get
            {
                if (State == State.Normal && UseState == UseCouponState.Normal)
                {
                    if (DateTime.Now < EnableTime || DateTime.Now > OverdueTime)
                    {
                        return false;
                    }
                }
                return UseState == UseCouponState.Normal;
            }
        }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        #region 增加优惠、减免、补贴字段

        /// <summary>
        /// 单张补贴【元】
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 是否支持优惠金额补差
        /// true：支持，否则不支持
        /// </summary>
        public bool IsCompensation { get; set; }

        /// <summary>
        /// 是否开启按补贴比例配置补差
        /// true：开启，false：关闭
        /// </summary>
        public bool IsCompenScale { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double? DiscountAmount { get; set; }

        /// <summary>
        /// 抵用金额(元)【停车券】
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)【停车券】
        /// </summary>
        public long InsteadTime { get; set; } 

        #endregion

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CouponInfo_CheckVCode()
        {
        }
    }
}
