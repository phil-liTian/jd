using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    /// <summary>
    /// 
    /// </summary>
    public class WxaApiBroadcastGoodsUpdateStatusResponse : BaseResponse
    {
        public List<UpdateStatusGoodsInfo> goods { get; set; }
        public int total { get; set; }
    }

    public class UpdateStatusGoodsInfo
    {
        public long goods_id { get; set; }
        /// <summary>
        /// 填入mediaID（mediaID获取后，三天内有效）图片规则：图片尺寸最大300像素*300像素；
        /// 如"ZuYVNKk9sMP1X4m7FXdcDCKra251KDZTjS502UTV7gwalgLZXcrOhG6oNYX6c7AR"
        /// </summary>
        public string cover_img_url { get; set; }

        /// <summary>
        /// 商品名称，最长17个汉字，1个汉字相当于2个字符
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 价格类型，1：一口价，2：价格区间，3：显示折扣价；
        /// 1：一口价，只需要传入price，price2不传；
        /// 2：价格区间，price字段为左边界，price2字段为右边界，price和price2必传。
        /// 3：折扣价，price字段为原价，price2字段为现价， price和price2必传
        /// </summary>
        public int price_type { get; set; }

        /// <summary>
        /// 数字，最多保留两位小数，单位元
        /// </summary>
        public double price { get; set; }

        /// <summary>
        /// 数字，最多保留两位小数，单位元
        /// </summary>
        public double price2 { get; set; }

        /// <summary>
        /// 商品详情页的小程序路径
        /// </summary>
        public string url { get; set; }

        public int audit_status { get; set; }

        public int third_party_tag { get; set; }
    }
}
