using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace Mallcoo.OPService.Entity.WxMini
{
    /// <summary>
    /// 微信公众号或小程序的帐号信息
    /// 备注：与 Mc.WeixinExtensionLib.Entities.AuthorizerInfo 的结构一样
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuthorizerInfo
    {
        /// <summary>
        /// 昵称
        /// </summary>
        public string nick_name { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string head_img { get; set; }

        /// <summary>
        /// 公众号或小程序类型
        /// </summary>
        public service_type_infoData service_type_info { get; set; }
    
        [BsonIgnoreExtraElements]
        public class service_type_infoData
        {
            public int id { get; set; }
        }

        /// <summary>
        /// 公众号或小程序认证类型
        /// </summary>
        public verify_type_infoData verify_type_info { get; set; }

        [BsonIgnoreExtraElements]
        public class verify_type_infoData
        {
            public int id { get; set; }
        }

        /// <summary>
        /// 原始ID
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 主体名称
        /// </summary>
        public string principal_name { get; set; }

        /// <summary>
        /// 用以了解功能的开通状况（0代表未开通，1代表已开通）
        /// </summary>
        public business_infoData business_info { get; set; }

        [BsonIgnoreExtraElements]
        public class business_infoData
        {
            public int open_store { get; set; }

            public int open_scan { get; set; }
            public int open_pay { get; set; }
            public int open_card { get; set; }
            public int open_shake { get; set; }
        }

        /// <summary>
        /// 二维码图片的 URL，开发者最好自行也进行保存
        /// </summary>
        public string qrcode_url { get; set; }

        /// <summary>
        /// 帐号介绍
        /// </summary>
        public string signature { get; set; }

        /// <summary>
        /// 小程序配置，根据这个字段判断是否为小程序类型授权
        /// </summary>
        public MiniProgramInfoData MiniProgramInfo { get; set; }

        [BsonIgnoreExtraElements]
        public class MiniProgramInfoData
        {
            /// <summary>
            /// 小程序配置的合法域名信息
            /// </summary>
            public networkData network { get; set; }
            
            [BsonIgnoreExtraElements]
            public class networkData
            {
                public List<string> RequestDomain { get; set; }
                public List<string> WsRequestDomain { get; set; }
                public List<string> UploadDomain { get; set; }
                public List<string> DownloadDomain { get; set; }
            }
            /// <summary>
            /// 小程序配置的类目信息
            /// </summary>
            public List<categoryData> categories { get; set; }
            
            [BsonIgnoreExtraElements]
            public class categoryData
            {
                public string first { get; set; }
                public string second { get; set; }
            }
            public int visit_status { get; set; }
        }
    }

}
