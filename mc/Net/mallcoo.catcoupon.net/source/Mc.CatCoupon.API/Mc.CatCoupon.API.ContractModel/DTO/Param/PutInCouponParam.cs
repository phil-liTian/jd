using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    ///商户投放券参数
    /// </summary>
    public class PutInCouponParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 属性类型（选择商家时显示  默认代发），默认计费
        /// </summary>
        public AttributeType AttributeType { get; set; }

        /// <summary>
        /// 发券方（2：商场 3：商家），默认商家
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 参与商家Id
        /// </summary>
        public long JoinShopId { get; set; }

        /// <summary>
        /// 选择的券
        /// </summary>
        public OptionCoupon OptCoupon { get; set; }

        /// <summary>
        /// 操作用户Id
        /// </summary>
        public long OperateUserId { get; set; }

        /// <summary>
        ///  操作用户名称
        /// </summary>
        public string OperateUserName { get; set; }

        /// <summary>
        /// 商户ID【商户业务必填，其它业务请勿传入】
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PutInCouponParam()
        {
            // 默认商家（户）核销
            Verification = VerificationType.ShopVerification;
            //默认是计费的
            AttributeType = AttributeType.Charging;
        }

    }

    /// <summary>
    /// 选择券信息
    /// </summary>
    public class OptionCoupon
    {
        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// 支持0，提供给猫管家端业务投放
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 每人每天最多领取数量（输入数字正整数）
        /// 支持0，提供给猫管家端业务投放
        /// </summary>
        public int EPEDMaxGet { get; set; }

        /// <summary>
        /// 初始投放量
        /// </summary>
        public int StoreCount { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class JoinShopData
    {
        /// <summary>
        ///商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo
        /// </summary>
        public string Logo { get; set; }
    }
}
