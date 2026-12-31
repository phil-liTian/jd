using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Request
{
    /// <summary>
    /// 生成运单
    /// </summary>
    public class ExpressAddOrderRequest
    {
        /// <summary>
        /// 订单ID，须保证全局唯一，不超过512字节
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// 用户openid，当add_source=2时无需填写（不发送物流服务通知）
        /// </summary>
        public string openid { get; set; }

        /// <summary>
        /// 快递公司ID
        /// </summary>

        public string delivery_id { get; set; }

        /// <summary>
        /// 快递客户编码或者现付编码
        /// </summary>
        public string biz_id { get; set; }

        /// <summary>
        /// 快递备注信息，比如"易碎物品"，不超过1024字节
        /// </summary>
        public string custom_remark { get; set; }

        /// <summary>
        /// 订单来源，0为小程序订单，2为App或H5订单，填2则不发送物流服务通知
        /// </summary>
        public int add_source { get; set; } = 2;

        /// <summary>
        /// App或H5的appid，add_source=2时必填，需和开通了物流助手的小程序绑定同一open账号
        /// </summary>
        public string wx_appid { get; set; }

        /// <summary>
        /// Unix 时间戳, 单位秒，顺丰必须传。 预期的上门揽件时间，0表示已事先约定取件时间；否则请传预期揽件时间戳，需大于当前时间，收件员会在预期时间附近上门。
        /// </summary>
        public long expect_time { get; set; }

        /// <summary>
        /// 发件人信息
        /// </summary>
        public Sender_Receiver sender { get; set; }

        /// <summary>
        /// 收件人信息
        /// </summary>
        public Sender_Receiver receiver { get; set; }


        /// <summary>
        /// 包裹信息，将传递给快递公司
        /// </summary>
        public Cargo cargo { get; set; }

        /// <summary>
        /// 商品信息，会展示到物流服务通知和电子面单中
        /// </summary>
        public Goods shop { get; set; }

        /// <summary>
        /// 保价信息
        /// </summary>
        public Insured insured { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public ExpressService service { get; set; }

        /// <summary>
        /// 订单标签id，用于平台型小程序区分平台上的入驻方，tagid须与入驻方账号一一对应
        /// 暂定为商户ID
        /// </summary>
        public long tagid { get; set; }

   
    }


    /// <summary>
    /// 服务类型 参考文档 https://developers.weixin.qq.com/miniprogram/dev/platform-capabilities/industry/express-old/expressinfo.html
    /// </summary>
    public class ExpressService
    {
        /// <summary>
        /// 服务类型ID
        /// </summary>
        public long service_type { get; set; }

        /// <summary>
        /// 	服务名称
        /// </summary>
        public string service_name { get; set; }
    }

    /// <summary>
    /// 保价信息
    /// </summary>
    public class Insured
    {
        /// <summary>
        /// 	是否保价，0 表示不保价，1 表示保价
        /// </summary>
        public int use_insured { get; set; }

        /// <summary>
        /// 保价金额，单位是分，比如: 10000 表示 100 元
        /// </summary>
        public int insured_value { get; set; }
    }

    /// <summary>
    /// 商品信息，会展示到物流服务通知和电子面单中
    /// </summary>
    public class Goods : GoodsInfo
    {
        public Goods()
        {
            detail_list = new List<GoodsInfo>();
        }

        public List<GoodsInfo> detail_list { get; set; }

    }

    public class GoodsInfo
    {
        /// <summary>
        /// 商品名称, 不超过128字节；shop.detail_list为空则必传，shop.detail_list非空可不传。
        /// </summary>
        public string goods_name { get; set; }

        /// <summary>
        /// 商品描述
        /// </summary>
        public string goods_desc { get; set; }

        /// <summary>
        /// 商品图片地址
        /// </summary>
        public string goods_img_url { get; set; }
    }

    /// <summary>
    /// 包裹信息，将传递给快递公司
    /// </summary>
    public class Cargo
    {
        /// <summary>
        /// 包裹数量, 默认为1
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 货物总重量，比如1.2，单位是千克(kg)
        /// </summary>
        public double weight { get; set; }

        /// <summary>
        /// 货物长度，比如20.0，单位是厘米(cm)
        /// </summary>
        public double space_x { get; set; }

        /// <summary>
        ///货物宽度，比如15.0，单位是厘米(cm)
        /// </summary>
        public double space_y { get; set; }

        /// <summary>
        /// 货物高度，比如10.0，单位是厘米(cm)
        /// </summary>
        public double space_z { get; set; }

        /// <summary>
        /// 货物总重量，单位是千克(kg)
        /// </summary>
        public List<DetailList> detail_list { get; set; }

    }

    /// <summary>
    /// 货物总重量
    /// </summary>
    public class DetailList
    {
        /// <summary>
        /// 商品名，不超过128字节
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 商品数量
        /// </summary>
        public int count { get; set; }
    }


    /// <summary>
    /// 发件人信息
    /// </summary>
    public class Sender_Receiver
    {
        /// <summary>
        /// 发件人姓名，不超过64字节
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 发件人座机号码，若不填写则必须填写 mobile，不超过32字节
        /// </summary>
        public string tel { get; set; }

        /// <summary>
        /// 发件人手机号码，若不填写则必须填写 tel，不超过32字节
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 发件人公司名称，不超过64字节
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 发件人邮编，不超过10字节
        /// </summary>
        public string post_code { get; set; }

        /// <summary>
        /// 发件人国家，不超过64字节
        /// </summary>
        public string country { get; set; }

        /// <summary>
        /// 发件人省份，比如："广东省"，不超过64字节
        /// </summary>
        public string province { get; set; }

        /// <summary>
        /// 发件人市/地区，比如："广州市"，不超过64字节
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// 发件人区/县，比如："海珠区"，不超过64字节
        /// </summary>
        public string area { get; set; }

        /// <summary>
        /// 发件人详细地址，比如："XX路XX号XX大厦XX"，不超过512字节
        /// </summary>
        public string address { get; set; }


    }
}
