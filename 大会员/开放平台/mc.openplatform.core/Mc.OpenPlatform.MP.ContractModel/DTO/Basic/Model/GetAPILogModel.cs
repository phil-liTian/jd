using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic.Model
{
    /// <summary>
    /// 接口对象
    /// </summary>
    public class GetAPILogModel
    {
        public string ID { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public string APIName { get; set; }


        /// <summary>
        /// 接口名称
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// 时间戳(格式yyyyMMddHHmmss)
        /// </summary>
        public string TimeStamp { get; set; }

        /// <summary>
        /// 追踪ID【请求进入时生成的日志ID】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// [请求/返回/记录]内容
        /// </summary>
        public string Context { get; set; }

        /// <summary>
        /// 请求接口的域名
        /// </summary>
        public string RequestHost { get; set; }

        /// <summary>
        /// [请求/返回/记录]时间
        /// </summary>
        public DateTime Time { get; set; }

    }
}
