using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class ReturnConsumeRequest : BaseRequest
    {
        /**
         * 强流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
         */
        public SerialNumberStrong serialNumberStrong;
        /**
         * 弱流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
         */
        public SerialNumberWeak serialNumberWeak;
        /**
         * 用户外部编号
         */
        public string userRefId;
        /**
         * 退货金额
         */
        public double returnAmount;
        /**
         * 消费积分记录关联Id
         */
        public long consumeBonusHistoryId;
        /**
         * 积分差价
         */
        public double bonusAmountDifference;
        /**
         * 是否已经补差价
         */
        public bool isAmountDifference;
        /**
         * 当前处理的退单ID
         */
        public long currentReturnId;
        /**
         * 修改人ID
         */
        public long updatorId;
        /**
         * 修改人
         */
        public string updator;
        /**
         * 外部退货单号
         */
        public string returnSerialNo;
        /**
         * 渠道(1代表后台，2代表开放接口，3代表支付宝口碑)
         */
        public int channel;
        /**
         * 第三方Id
         */
        public string thirdPartyId;
        /**
         * 第三方名称
         */
        public string thirdPartyName;
        /**
         * 是否只检查(预计算)
         */
        public bool IsOnlyCheck;
        /**
         * 备注
         */
        public string Remarks;

        /**
         * 判断是否在需要补差价时允许退：true代表是，false代表不是
         */
        public bool IsDifferenceReturn;
        /// <summary>
        /// 支付明细
        /// </summary>
        public List<ConsumePayCModel> consumePay { get; set; }
    }
    public class SerialNumberStrong
    {
        /**
         * 项目Id
         */
        public long projectId;
        /**
         * 商户ID ShopID和ShopCode必须填写一个
         */
        public long shopId;
        /**
     * 第三方商户编号 ShopID和ShopCode必须填写一个
     */
        public string shopCode;
        /**
         * 交易单号
         */
        public string tradeNo;
    }
    public class SerialNumberWeak
    {

        public long projectId;
        /**
     * 商户ID ShopID和ShopCode必须填写一个
     */
        public long shopId;
        /**
         * 第三方商户编号 ShopID和ShopCode必须填写一个
         */
        public string shopCode;
        /**
         * 消费金额
         */
        public double amount;
        /**
         * 交易时间
         */
        public DateTime tradeTime;
        /**
         * 设备ID
         */
        public string deviceId;
        /**
         * 交易流水号
         */
        public string tradeSerialNo;
    }

    public class SerialNumberWeakNew
    {

        public long projectId;
        /**
     * 商户ID ShopID和ShopCode必须填写一个
     */
        public long shopId;
        /**
         * 第三方商户编号 ShopID和ShopCode必须填写一个
         */
        public string shopCode;
        /**
         * 消费金额
         */
        public double amount;
        /**
         * 交易时间
         */
        public string tradeTime;
        /**
         * 设备ID
         */
        public string deviceId;
        /**
         * 交易流水号
         */
        public string tradeSerialNo;
    }
    public class ReturnConsumeDTO
    {
        /**
         * 整单异步处理状态
         */
        public int syncState;
        /**
         * 单据异常提示
         */
        public string errMsg;

        /**
         * 当前处理的退单ID
         */
        public long currentReturnId;

        /**
         * 积分异步处理状态
         */
        public int bonusSyncState;
        /**
         * 积分差值
         */
        public double bonusDifference;
        /**
         * 退积分异常提示
         */
        public string bonusErrMsg;

        /**
         * 实际扣除积分
         */
        public double realBonus;
        /**
         * 扣除消费积分(应扣积分)
         */
        public double consumeBonus;

        /**
         * 当前卡级Id
         */
        public long cardTypeId;
    }
}
