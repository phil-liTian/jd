using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    ///积分处理结果发布订阅实体
    /// </summary>
    public class MQBonusHandleResult
    {
        /// <summary>
        /// 积分变更记录ID
        /// </summary>
        public long BonusHistoryUserID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }

        #region 消费积分相关
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }
        #endregion
        /// <summary>
        /// 积分类型
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分审核类型
        /// </summary>
        public BonusVerifyStatus BonusVerifyStatus { get; set; }
        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分时间
        /// </summary>
        public DateTime BonusTime { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        public DateTime BonusVerifyTime { get; set; }
        /// <summary>
        /// 期望积分
        /// </summary>
        public double DesiredBonus { get; set; }
        /// <summary>
        /// 处理备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
