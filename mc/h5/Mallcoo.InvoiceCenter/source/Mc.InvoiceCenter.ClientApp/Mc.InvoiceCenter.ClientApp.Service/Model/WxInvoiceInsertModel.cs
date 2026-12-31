using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.Model
{
    public class WxInvoiceInsertModel
    {
        /// <summary>
        /// 发票单No
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// 发票cardid(模板ID)
        /// </summary>
        public string card_id { get; set; }

        /// <summary>
        /// 该订单号授权时使用的appid，一般为商户appid
        /// </summary>
        public string appid { get; set; }

        public CardExt card_ext { get; set; }
    }

    public class CardExt
    {
        /// <summary>
        /// 随机字符串，防止重复
        /// </summary>
        public string nonce_str { get; set; }

        public WxUserCard user_card { get; set; }
    }

    public class WxUserCard
    {
        public InvoiceUserData invoice_user_data { get; set; }
    }

    public class InvoiceUserData {
        /// <summary>
        /// 发票的金额，以分为单位
        /// </summary>
        public int fee { get; set; }

        /// <summary>
        /// 发票的抬头
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 发票的开票时间，为10位时间戳（utc+8）
        /// </summary>
        public int billing_time { get; set; }

        /// <summary>
        /// 发票的发票代码
        /// </summary>
        public string billing_no { get; set; }

        /// <summary>
        /// 发票的发票号码
        /// </summary>
        public string billing_code { get; set; }
        /// <summary>
        /// 商品详情结构
        /// </summary>
        public List<Produce> info { get; set; }

        /// <summary>
        /// 不含税金额，以分为单位
        /// </summary>
        public int fee_without_tax { get; set; }

        /// <summary>
        /// 税额，以分为单位
        /// </summary>
        public int tax { get; set; }

        /// <summary>
        /// 发票pdf文件上传到微信发票平台后生成
        /// </summary>
        public string s_pdf_media_id { get; set; }

        /// <summary>
        /// 校验码，发票pdf右上角，开票日期下的校验码
        /// </summary>
        public string check_code { get; set; }
        /// <summary>
        /// 购买方纳税人识别号
        /// </summary>
        public string buyer_number { get; set; }

        /// <summary>
        /// 购买方地址、电话
        /// </summary>
        public string buyer_address_and_phone { get; set; }

        /// <summary>
        /// 购买方开户行及账号
        /// </summary>
        public string buyer_bank_account { get; set; }

        /// <summary>
        /// 销售方纳税人识别号
        /// </summary>
        public string seller_number { get; set; }
        /// <summary>
        /// 销售方地址、电话
        /// </summary>
        public string seller_address_and_phone { get; set; }
        /// <summary>
        /// 销售方开户行及账号
        /// </summary>
        public string seller_bank_account { get; set; }
    }

    public class Produce
    {
        /// <summary>
        /// 项目的名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 项目的数量
        /// </summary>
        public int num { get; set; }
        /// <summary>
        /// 项目的单位，如个
        /// </summary>
        public string unit { get; set; }

        /// <summary>
        /// 单价
        /// </summary>
        public int price { get; set; }
    }
}
