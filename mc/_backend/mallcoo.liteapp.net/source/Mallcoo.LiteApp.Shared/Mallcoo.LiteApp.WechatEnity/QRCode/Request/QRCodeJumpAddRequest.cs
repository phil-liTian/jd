using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 namespace Mallcoo.LiteApp.WechatEnity
{
    public class QRCodeJumpAddRequest:BaseRequest
    {
        /// <summary>
        /// 二维码规则
        /// </summary>
        public string prefix { get; set; }

        /// <summary>
        /// 是否独占符合二维码前缀匹配规则的所有子规1为不占用，2为占用详细说明 ：https://mp.weixin.qq.com/debug/wxadoc/introduction/qrcode.html#前缀占用规则
        /// </summary>
        public string permit_sub_rule { get; set; }

        /// <summary>
        /// 小程序功能页面
        /// </summary>
        public string path { get; set; }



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
