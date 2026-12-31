using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WanDa
{

    public class GoodOriginModel
    {
        /// <summary>
        /// 门店名称
        /// </summary>
        public string storeName { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string goodsName { get; set; }
        /// <summary>
        /// 商品零售价
        /// </summary>
        public float? goodsNormPrice { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public string Price => this.goodsNormPrice.HasValue ? (this.goodsNormPrice.Value > 1 ? this.goodsNormPrice.Value.ToString("#.##") : this.goodsNormPrice.Value.ToString("0.##")) : "0";

        /// <summary>
        /// 会员价
        /// </summary>
        public float? goodsMemPrice { get; set; }
        /// <summary>
        /// 会员价
        /// </summary>
        public string MemberPrice => this.goodsMemPrice.HasValue ? this.goodsMemPrice.Value.ToString("#.##") : this.Price;
        /// <summary>
        /// 会员价开始时间
        /// </summary>
        public object memBgnTime { get; set; }
        /// <summary>
        /// 会员价结束时间
        /// </summary>
        public object memEndTime { get; set; }
        /// <summary>
        /// 商品编号
        /// </summary>
        public string goodsCode { get; set; }
        /// <summary>
        /// 商品条码
        /// </summary>
        public string goodsBarcode { get; set; }
        /// <summary>
        /// 商品二维码
        /// </summary>
        public string goodsQrcode { get; set; }
        /// <summary>
        /// 商品图片（URL）
        /// </summary>
        public string goodsImg { get; set; }
    }

    public class GoodModel
    {
        /// <summary>
        /// 门店名称
        /// </summary>
        public string storeName { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string goodsName { get; set; }
        /// <summary>
        /// 商品零售价
        /// </summary>
        public string Price { get; set; }

        /// <summary>
        /// 会员价
        /// </summary>
        public string MemberPrice { get; set; }

        /// <summary>
        /// 商品图片（URL）
        /// </summary>
        public string goodsImg { get; set; }

        /// <summary>
        /// 预约url
        /// </summary>
        public string url { get; set; }
    }
}
