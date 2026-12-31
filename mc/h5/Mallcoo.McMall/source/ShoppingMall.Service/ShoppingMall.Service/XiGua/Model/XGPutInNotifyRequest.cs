using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.XiGua
{
    /// <summary>
    /// 投放通知
    /// </summary>
    public class XGPutInNotifyRequest
    {
        /// <summary>
        /// 渠道名称，用于区分不同渠道的券模板
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 券模板编号，唯一标识，包含大写字母和数字，最长32位
        /// </summary>
        public string CouponId { get; set; }

        /// <summary>
        /// 券模板名称，用于展示给用户，包含中文字母和数字
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 投放批次号，用于区分不同批次的券，此处填写西瓜券投放批次号，保持唯一
        /// </summary>
        public string BatchId { get; set; }

        /// <summary>
        /// 库存数量，注意stock要等于券码的数量，如果不一致，将会返回校验错误
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// 券码列表，用英文逗号隔开，券码的数量要和stock一致
        /// </summary>
        public string CouponNoList { get; set; }

        /// <summary>
        /// 品牌名称，用于关联优惠券与品牌
        /// </summary>
        public string BrandName { get; set; }

        /// <summary>
        /// 上架位置，用于分类和管理优惠券
        /// </summary>
        public string ShowPosition { get; set; }

        /// <summary>
        /// 券售卖金额，用于显示优惠券的总价值
        /// </summary>
        public string CouponAmount { get; set; }

        /// <summary>
        /// 可核销商场列表，参考“商场代码表”sheet，只传代码不传中文，多个用英文逗号隔开。全部商场传ALL
        /// </summary>
        public string MallCodeList { get; set; }

        /// <summary>
        /// 券面值，最多两位小数
        /// </summary>
        public decimal CouponFaceValue { get; set; }

        /// <summary>
        /// 使用门槛，最多两位小数
        /// </summary>
        public decimal CouponThreshold { get; set; }

        /// <summary>
        /// 单人最多领取数量
        /// </summary>
        public int MaxLimitBuy { get; set; }

        /// <summary>
        /// 单日最多领取数量
        /// </summary>
        public int DailyPurchaseLimit { get; set; }

        /// <summary>
        /// 参与身份限制，参考“卡级代码表”sheet，只传代码不传中文，多个英文逗号隔开。
        /// </summary>
        public string CardList { get; set; }

        /// <summary>
        /// 可上架开始时间，格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string ShowBeginDate { get; set; }

        /// <summary>
        /// 可上架结束时间，格式 yyyy-MM-dd HH:mm:ss，不能小于开始时间和当前时间
        /// </summary>
        public string ShowEndDate { get; set; }

        /// <summary>
        /// 可领取开始时间，格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string SaleBeginDate { get; set; }

        /// <summary>
        /// 可领取结束时间，格式 yyyy-MM-dd HH:mm:ss，不能小于开始时间和当前时间
        /// </summary>
        public string SaleEndDate { get; set; }

        /// <summary>
        /// 到期时间计算：1.固定有效,2.自领取之日起有效
        /// </summary>
        public int UsePeriod { get; set; }


        /// <summary>
        /// 自领取多少小时内有效(单位:小时) ，只能传24的整数倍
        /// </summary>
        public int ExpiredAfterHours { get; set; }

        /// <summary>
        /// 可核销开始时间，格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string ConsumeStartTime { get; set; }

        /// <summary>
        /// 可核销结束时间，格式 yyyy-MM-dd HH:mm:ss，不能小于开始时间和当前时间
        /// </summary>
        public string ConsumeEndTime { get; set; }

        /// <summary>
        /// 温馨提示，用于告知用户券的使用规则
        /// </summary>
        public string Tips { get; set; }

        /// <summary>
        /// 券详情说明，用于描述券的使用场景和注意事项
        /// </summary>
        public string Description { get; set; }


        /// <summary>
        /// 订单退款,券是否自动回退 0 （不退回）1（退回）
        /// </summary>
        public bool AutoRollBack { get; set; }
    }
}
