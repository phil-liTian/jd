using Mc.Custom.Enum.SHHQG;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Custom.Entity.SHHQG
{
    /// <summary>
    /// 上海环球港银联储值卡绑定记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SHHQGVirtualCards : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 猫ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 添加时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 最后更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastUpdateTime { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 账户金额
        /// </summary>
        public string Balance { get; set; }
        /// <summary>
        /// 卡有效期
        /// </summary>
        public string ExpiryDate { get; set; }
        /// <summary>
        /// 状态0正常1注销
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 储值卡类型
        /// </summary>
        public VirtualCardType VirtualCardType { get; set; } = VirtualCardType.Holding;

        /// <summary>
        /// 余额更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BalanceLastUpdateTime { get; set; }

        /// <summary>
        /// 账户初始金额
        /// </summary>
        public string InitialBalance { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class VirtualCardLogsModel
    {
        /// <summary>
        /// 交易金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string transNumCenter { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string cardCode { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        public string tranResult { get; set; }
        /// <summary>
        /// 交易日期（yyyy-MM-dd）
        /// </summary>
        public string transDate { get; set; }
        /// <summary>
        /// 交易时间（HH24:mi:ss）
        /// </summary>
        public string transTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime transDateTime { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string batchNo { get; set; }
        /// <summary>
        /// 凭证号
        /// </summary>
        public string transNoPos { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string terminalCode { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string merchantCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string cName { get; set; }
        /// <summary>
        /// 调用流水号
        /// </summary>
        public string transNumReq { get; set; }
        /// <summary>
        /// 0消费1退还
        /// </summary>
        public string LogType { get; set; } = "0";
    }

    /// <summary>
    /// 
    /// </summary>
    public class VirtualCardInfoModel
    {
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string Balance { get; set; }
        /// <summary>
        /// 到期时间
        /// </summary>
        public string ExpiryDate { get; set; }
        /// <summary>
        /// Status
        /// </summary>
        public string Status { get; set; }

    }
}
