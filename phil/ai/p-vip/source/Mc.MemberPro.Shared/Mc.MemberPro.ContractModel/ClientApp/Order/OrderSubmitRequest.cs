using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.Order
{
    /// <summary>
    /// 提交订单 入参DTO
    /// </summary>
    public class OrderSubmitRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 购买的规格
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 真实姓名（与“IDNumber”对应）
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 验证码标识（校验用）
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 确认订单页生成的生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 确认订单页生成的过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 兑换码
        /// </summary>
        public string RedeemCode { get; set; }

        /// <summary>
        /// 业务来源ID
        /// 【非必填】
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// 【非必填】
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string RedirectURL { get; set; }

        /// <summary>
        /// 消息订阅授权ID
        /// </summary>
        public string MsgAuthID { get; set; }

        /// <summary>
        /// 多优惠--优惠核心
        /// </summary>
        public List<OrderRightModel> RightsList { get; set; }
    }
    public class OrderRightModel
    {
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 优惠项编号 非必填 该规则下具体优惠项唯一id，核销时使用
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 优惠项名称 必填 优惠项名称如（300积分抵扣xx元）；  缴费、快照页、详情页 优惠名称（如：商场补贴）；
        /// </summary>
        public string RightsName { get; set; }

        /// <summary>
        /// 优惠类型 必填 金额、时长
        /// 0=金额，1=时长
        /// </summary>
        public int RightsType { get; set; }

        /// <summary>
        /// 优惠金额 必填 金额时长至少二选一 金额单位分
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 优惠时长 单位分钟
        /// </summary>
        public int Minutes { get; set; }

        public OrderRightModel()
        {
            RightsID = "";
            RightsName = "";
            RightsType = 0;
            Amount = 0;
            Minutes = 0;
        }
    }

    #region extends
    public class ExtendModel
    {
        /// <summary>
        /// 原始金额
        /// </summary>
        public double TotalPriceOriginal { get; set; }
    }
    #endregion
}
