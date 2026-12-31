using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    


    public class QRCodeJumpRulList:BaseResponse
    {
        /// <summary>
        /// 位于rule_list字段内，二维码规则
        /// </summary>
        public String prefix { get; set; }

        /// <summary>
        /// 位于rule_list字段内，是否独占符合二维码前缀匹配规则的所有子规则：1为不占用，2为占用，详细说明：https://mp.weixin.qq.com/debug/wxadoc/introduction/qrcode.html#前缀占用规则
        /// </summary>
        public String permit_sub_rule { get; set; }

        /// <summary>
        /// 位于rule_list字段内，小程序功能页面
        /// </summary>
        public String path { get; set; }

        /// <summary>
        /// 位于rule_list字段内，测试范围：
        ///1为开发版（配置只对开发者生效） 
        ///2为体验版（配置对管理员、体验者生效） 
        ///3为线上版本（配置对管理员、开发者和体验者生效）
        /// </summary>
        public String open_version { get; set; }

        /// <summary>
        /// 位于rule_list字段内，发布标志位，1表示未发布，2表示已发布
        /// </summary>
        public String state { get; set; }


        /// <summary>
        /// 位于rule_list字段内，测试链接（选填）可填写不多于5个用于测试的二维码完整链接，此链接必须符合已填写的二维码规则。
        /// </summary>
        
        public Array DebugRule_List { get; set; }
    }
    


    public class QRCodeJumpGetResponse : BaseResponse
    {
        /// <summary>
        /// 二维码规则详情，数组形式
        /// </summary>
        public List<QRCodeJumpRulList> Rule_List { get; set; }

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
    }
}
