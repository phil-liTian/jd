using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.OpenAPI.ContractModel
{
    public class CommonRequestModel : RequestModel
    {
        /// <summary>
        /// 时间戳 1970-01-01 08:00:00 GMT至当前时间的毫秒值
        /// </summary>
        public long Timestamp { get; set; }

        /// <summary>
        /// 随机整数
        /// </summary>
        public int Nonce { get; set; }

        /// <summary>
        /// 签名字符串(MD5 (timestamp||nonce||key) key值是固定值，目前暂定yueworld, key会定期修改)
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// 合作方英文或拼音名称
        /// </summary>
        public string Partner { get; set; }
    }
}
