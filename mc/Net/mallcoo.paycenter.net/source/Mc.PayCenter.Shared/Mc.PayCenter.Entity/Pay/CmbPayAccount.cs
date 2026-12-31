using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 招商银行一网通账户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CmbPayAccount : BasePayAccount
    {
        /// <summary>
        /// 分行号
        /// </summary>
        public string BranchNo { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// 支付私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 支付公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 商户结账系统的操作员号
        /// </summary>
        public string OperatorNo { get; set; }

        /// <summary>
        /// 操作员登录密码
        /// </summary>
        public string Pwd { get; set; }

        public override bool Enabled
        {
            get
            {
                return !string.IsNullOrEmpty(BranchNo);
            }
        }

        public override void SetConfigExt(PayAccountConfig.PayAccountConfigExt ext, int channel, ServiceAccount serviceAccount)
        {
            if (ext != null)
            {
                this.PublicKey = ext.AccountExtGroup?.CmbPayAccountExt?.PublicKey;
            }
        }


        public CmbPayAccount Copy(PayChannel channel)
        {
            return new CmbPayAccount
            {
                Channel = (int)channel,
                Description = Description,
                IconUrl = IconUrl,
                PrivateKey = PrivateKey,
                PublicKey = PublicKey,
                Version = Version,
                BranchNo=BranchNo,
                MerchantNo=MerchantNo,
                OperatorNo=OperatorNo,
                Pwd=Pwd,
                PayName=PayName
            };
        }
    }
}
