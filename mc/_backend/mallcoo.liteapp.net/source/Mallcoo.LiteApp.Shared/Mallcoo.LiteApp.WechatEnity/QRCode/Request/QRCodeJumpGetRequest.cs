using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
   public class QRCodeJumpGetRequest:BaseRequest
    {
        /// <summary>
        /// 是否已经打开二维码跳转链接设置
        /// </summary>
        public Boolean qrcodejump_open { get; set; }

        /// <summary>
        ///  本月还可发布的次数
        /// </summary>
        public string qrcodejump_pub_quota { get; set; }

        /// <summary>
        /// 二维码规则数量
        /// </summary>
        public string list_size { get; set; }



        /// <summary>
        /// 测试范围：1为开发版（配置只对开发者生效）2为体验版（配置对管理员、体验者生效）3为线上版本（配置对管理员、开发者和体验者生效）
        /// </summary>
        public string open_version { get; set; }


        /// <summary>
        /// 测试链接（选填）可填写不多于5个用于测试的二维码完整链接，此链接必须符合已填写的二维码规则
        /// </summary>
        public string debug_url { get; set; }

        /// <summary>
        /// 编辑标志位，0表示新增二维码规则，1表示修改已有二维码规则
        /// </summary>
        public string is_edit { get; set; }
    }
}
