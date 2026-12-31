using System;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 消费判重检查 请求
    /// </summary>
    public class ConsumeHistoryCheckRequest : BaseRequest
    {
        /// <summary>
        /// 业务关联单号
        /// </summary>
        public string refID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long shopID { get; set; }

        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string shopCode { get; set; }

        /// <summary>
        /// 交易金额
        /// </summary>
        public double amount { get; set; }

        /// <summary>
        /// 消费积分来源
        /// </summary>
        public int consBonusOrigin { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string tradeSerialNo { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string tradeNO { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string deviceID { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }

        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string appChannelID { get; set; }
    }

    /// <summary>
    /// 消费判重检查 响应 Data
    /// </summary>
    public class ConsumeHistoryCheckDTO
    {
        public long projectID { get; set; }
        public long shopID { get; set; }
        public double bonus { get; set; }
        public string remark { get; set; }
        public DateTime createTime { get; set; }
        public string tradeID { get; set; }
        public double amount { get; set; }
        public double realAmount { get; set; }
        public double returnAmount { get; set; }
        public double returnBonus { get; set; }
        public string tradeNo { get; set; }
        public string tradeSerialNo { get; set; }
        public DateTime tradeTime { get; set; }
        public double realBonus { get; set; }
        public long userId { get; set; }
        public string mobile { get; set; }
        public string userRefId { get; set; }
        public string cardNo { get; set; }
    }
}
