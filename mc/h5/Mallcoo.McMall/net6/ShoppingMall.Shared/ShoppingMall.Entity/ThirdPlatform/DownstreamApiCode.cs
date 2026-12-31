using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.ThirdPlatform
{

    /// <summary>
    /// 提供下游接口返回值
    /// </summary>
    public enum DownstreamApiCode
    {
        /// <summary>
        /// 调用成功
        /// </summary>
        Success = 1,

        /// <summary>
        /// 参数异常
        /// </summary>
        ParamError = 1001,

        /// <summary>
        /// 手机号异常
        /// </summary>
        MobileError = 1002,

        /// <summary>
        /// 加油卡卡号不正确
        /// </summary>
        FuelCardNoError = 1003,

        /// <summary>
        /// 手机号未注册（京东plus会员）
        /// </summary>
        MobileNotRegister=1004,

        /// <summary>
        /// 商品不存在
        /// </summary>
        ProductNotExist = 1010,

        /// <summary>
        /// 商品不可销售
        /// </summary>
        ProductNotSale = 1011,

        /// <summary>
        /// 商品价格异常
        /// </summary>
        ProductPriceError = 1012,

        /// <summary>
        /// 商品库存异常
        /// </summary>
        ProductNoStock = 1013,

        /// <summary>
        /// 订单号已存在
        /// </summary>
        OrderNoExist = 1101,

        /// <summary>
        /// 订单不存在
        /// </summary>
        OrderNotExist = 1102,

        /// <summary>
        /// 正在提交中
        /// </summary>
        InSubmitOrder = 1103,

        /// <summary>
        /// 提交商品数量超限
        /// </summary>
        OrderProductOverQuantity = 1104,


        /// <summary>
        /// 余额不足
        /// </summary>
        BalanceNotEnough = 1110,

        /// <summary>
        /// 查询余额失败
        /// </summary>
        BalanceQueryError=1111,


        /// <summary>
        /// 当前订单状态不可退款
        /// </summary>
        RefundFailForOrderStatus=1120,


        /// <summary>
        /// 不可退款
        /// </summary>
        CanNotRefunded = 1122,



        /// <summary>
        /// 系统异常
        /// </summary>
        SystemError = 1200,


    }
}
