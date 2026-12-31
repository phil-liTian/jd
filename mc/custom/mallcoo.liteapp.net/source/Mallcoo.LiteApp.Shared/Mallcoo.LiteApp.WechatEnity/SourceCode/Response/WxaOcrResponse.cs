using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaOcrResponse : BaseResponse
    {
        public string data { get; set; }
    }

    public class OcrResponseData
    {
        public BankCardResponseData bankcard_res { get; set; }

        public IdCardResponseData idcard_res { get; set; }

        public BusinessLicenseResponseData biz_license_res {get;set;}
    }

    public class BusinessLicenseResponseData
    {
        /// <summary>
        /// 注册号
        /// </summary>
        public TextContent reg_num { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public TextContent serial { get; set; }

        /// <summary>
        /// 法定代表人姓名
        /// </summary>
        public TextContent legal_representative { get; set; }

        /// <summary>
        /// 企业名称
        /// </summary>
        public TextContent enterprise_name { get; set; }

        /// <summary>
        /// 组成形式
        /// </summary>
        public TextContent type_of_organization { get; set; }

        /// <summary>
        /// 经营场所/企业住所
        /// </summary>
        public TextContent address { get; set; }

        /// <summary>
        /// 公司类型
        /// </summary>
        public TextContent type_of_enterprise { get; set; }

        /// <summary>
        /// 经营范围
        /// </summary>
        public TextContent business_scope { get; set; }

        /// <summary>
        /// 注册资本
        /// </summary>
        public TextContent registered_capital { get; set; }

        /// <summary>
        /// 实收资本
        /// </summary>
        public TextContent paid_in_capital { get; set; }

        /// <summary>
        /// 营业期限
        /// </summary>
        public TextContent valid_period { get; set; }

        /// <summary>
        /// 注册日期/成立日期
        /// </summary>
        public TextContent registered_date { get; set; }
    }

    public class IdCardResponseData
    {
        /// <summary>
        /// 0为正面，1为反面
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public TextContent name { get; set; }

        /// <summary>
        /// 身份证号码
        /// </summary>
        public TextContent id { get; set; }

        /// <summary>
        /// 住址
        /// </summary>
        public TextContent address { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public TextContent gender { get; set; }

        /// <summary>
        /// 民族
        /// </summary>
        public TextContent nationality { get; set; }

        /// <summary>
        /// 有效期，type为1（反面）时候，才有该值，上边都是正面的数据
        /// </summary>
        public TextContent valid_date { get; set; }
    }

    public class BankCardResponseData
    {
        public TextContent number { get; set; }
        public int image_width { get; set; }
        public int image_height { get; set; }
    }

    public class TextContent
    {
        public string text { get; set; }
    }
}
