using Mc.Custom.ClientApp.Service.ContractModel.HL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Test
{
    /// <summary>
    /// 
    /// </summary>
    public class WxScanQRCodeRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 图片地址
        /// </summary>
        public string ImgUrl { get; set; }
    }
    /// <summary>
    /// 小程序的条码/二维码识别的API返回值
    /// </summary>
    public class WxScanQRCodeResult {
        /// <summary>
        /// 返回data
        /// </summary>
        public List<code_result> code_results { get; set; }
    }
    /// <summary>
    /// 返回date-item
    /// </summary>
    public class code_result
    {
        public string type_name { get; set; }

        public string data { get; set; }

    }
    /// <summary>
    /// 获取token返回值
    /// </summary>
    public class AccessTokenResult {
        /// <summary>
        /// 获取到的凭证
        /// </summary>
        public string access_token { get; set; }
        /// <summary>
        /// 凭证有效时间，单位：秒。目前是7200秒之内的值。
        /// </summary>
        public int expires_in { get; set; }
    }
}
