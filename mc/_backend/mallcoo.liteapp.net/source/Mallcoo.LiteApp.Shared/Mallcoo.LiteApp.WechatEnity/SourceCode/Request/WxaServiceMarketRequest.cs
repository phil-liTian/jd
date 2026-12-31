using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaServiceMarketRequest : BaseRequest
    {
        /// <summary>
        /// 服务 ID
        /// </summary>
        public string service { get; set; }

        /// <summary>
        /// 接口名
        /// </summary>
        public string api { get; set; }

        /// <summary>
        /// 服务提供方接口定义的 JSON 格式的数据
        /// </summary>
        public object data { get; set; }

        /// <summary>
        /// 随机字符串 ID，调用方请求的唯一标识
        /// </summary>
        public string client_msg_id { get; set; }
    }

    public class DataContent
    {
        ///// <summary>
        ///// 图片（与img_url二选一）
        ///// </summary>
        //public string img_data { get; set; }

        /// <summary>
        /// 图片 与img_data二选一
        /// </summary>
        public string img_url { get; set; }

        /// <summary>
        /// 1：二进制；2：base64字符串；3：图片url
        /// </summary>
        public int data_type { get; set; }

        /// <summary>
        /// 1：身份证；2：银行卡；3：行驶证；4：驾驶证；7：营业执照；8：通用OCR
        /// </summary>
        public int ocr_type { get; set; }
    }
}
