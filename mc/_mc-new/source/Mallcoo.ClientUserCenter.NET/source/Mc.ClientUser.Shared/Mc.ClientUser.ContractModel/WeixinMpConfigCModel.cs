using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ContractModel
{
    /// <summary>
    /// 微信公众平台配置
    /// </summary>
    public class WeixinMpConfigCModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; } 

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信开发接口AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 微信开发接口AppSecret
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status; 
    }
}
