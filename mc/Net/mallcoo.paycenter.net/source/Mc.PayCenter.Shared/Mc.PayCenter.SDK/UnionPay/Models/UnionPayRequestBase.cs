using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.UnionPay.PayUtils;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.UnionPay
{
    /// <summary>
    /// 银联支付请求公共参数
    /// </summary>
    public  class UnionPayRequestBase
    {
        [HttpParam("version")]
        public string Version { get; set; }
        [HttpParam("encoding")]
        public string Encoding { get; set; }
        [HttpParam("signMethod")]
        public string SignMethod { get; set; }
        [HttpParam("signature",false)]
        public string Sign { get; set; }
        [HttpParam("txnType")]
        public string TxnType { get; set; }
        [HttpParam("txnSubType")]
        public string TxnSubType { get; set; }
        [HttpParam("bizType")]
        public string BizType { get; set; }
        [HttpParam("accessType")]
        public string AccessType { get; set; }
        [HttpParam("merId")]
        public string MerId { get; set; }
        [BsonIgnore]
        public UnionCert Cert{ get; set; }

        public UnionPayRequestBase()
        {
            Version = UnPayConfig.Version;
            Encoding = UnPayConfig.Encoding;
            SignMethod = UnPayConfig.SignMethod;
            TxnSubType = UnPayConfig.TxnSubType;
            AccessType = UnPayConfig.AccessType;
            BizType = UnPayConfig.BizType;
        }

        public  void InitRequest(object order, UnionPayAccount account)
        {
            Cert = UnionPaySecurity.GetCert(account.MerId, account.CertBytes, account.CertPwd,account.Version);
            MerId = account.MerId;
            InitOrder(order,account);
        }
        public virtual void InitOrder(object order, UnionPayAccount account)
        {
        }
    }
}
