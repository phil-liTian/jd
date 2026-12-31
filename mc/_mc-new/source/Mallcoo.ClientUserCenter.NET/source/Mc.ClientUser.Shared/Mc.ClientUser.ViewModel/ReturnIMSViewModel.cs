using Mc.CouponCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    /// <summary>
    /// 退IMS营销视图
    /// </summary>
    public class ReturnIMSViewModel
    {
        /// <summary>
        /// 营销计划ID
        /// </summary>
        public long PlanID { get; set; }
        /// <summary>
        ///营销计划名称
        /// </summary>
        public string PlanName { get; set; }
        /// <summary>
        /// 业务ID
        /// </summary>
        public string BussinessID { get; set; }
        /// <summary>
        /// 奖励类型(1:券；2:积分)
        /// </summary>
        public int RewardType { get; set; }
        /// <summary>
        /// 是否不可以退
        /// </summary>
        public bool IsNotReturn { get; set; }
        /// <summary>
        /// 是否已退
        /// </summary>
        public bool IsReturn { get; set; }
        /// <summary>
        /// IMS事件ID
        /// </summary>
        public string EventSerialNo { get; set; }
        #region 券部分
        //
        // 摘要:
        //     卡券展示码（相对地址，需要自己加上 “m-t.mallcoo.cn/a/home/service/”（示例） 拼接后使用）
        public string CodeUrl { get; set; }
        //
        // 摘要:
        //     券ID
        public long CouponID { get; set; }
        //
        // 摘要:
        //     券名称
        public string Name { get; set; }
        //
        // 摘要:
        //     券码展示类型（二维码、条形码、……）
        public CouponShowType ShowType { get; set; }
        //
        // 摘要:
        //     卡券状态
        public State State { get; set; }
        //
        // 摘要:
        //     券类型
        public CardVoucherType Type { get; set; }
        //
        // 摘要:
        //     使用状态（单券状态）
        public UseCouponState UseState { get; set; }
        //
        // 摘要:
        //     券有效期描述
        public string ValidityPeriodDesc { get; set; }
        //
        // 摘要:
        //     券码
        public string VCode { get; set; }
        #endregion
        #region 积分部分
        public double Bonus { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public int BonusAction { get; set; }
        #endregion
    }
}
