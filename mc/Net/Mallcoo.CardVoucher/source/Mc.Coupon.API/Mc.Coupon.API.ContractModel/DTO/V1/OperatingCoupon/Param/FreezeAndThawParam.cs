using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// [券冻结和解冻接口]参数
    /// </summary>
    public class FreezeAndThawParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【选填（填则查询此用户下的，不填则不分用户）】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 事务ID【二者选其一】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 券ID【二者选其一】（此字段优先级最高，一旦有值则只使用此字段并且忽略【事物ID】字段，请谨慎操作）
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 是否冻结【必填】（true：冻结 false：解冻[恢复正常]）
        /// </summary>
        public bool IsFreeze { get; set; }

        /// <summary>
        /// 变更渠道【必填】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必填】
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }

        /// <summary>
        /// 变更人ID【必填】（如果是系统操作这里填写【1】）
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人【必填】（如果是系统操作这里填写【团购系统、券系统...】）
        /// </summary>
        public string ChangePeople { get; set; }
    }
}
