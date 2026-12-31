using Raven.Rpc.IContractModel;

namespace Mc.Invite.ClientApp.Service.ContractModel
{
    public class RedisRequest : RequestModel
    {
        /// <summary>
        /// key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 缓存时间（分钟）
        /// </summary>
        public long Minutes { get; set; }
    }
}
