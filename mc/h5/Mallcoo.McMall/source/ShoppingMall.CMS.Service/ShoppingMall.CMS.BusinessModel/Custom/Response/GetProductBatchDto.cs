using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取商品批次号列表
    /// </summary>
    public class GetProductBatchDto
    {
        /// <summary>
        /// 规格
        /// </summary>
        public string Sku { get; set; }

        /// <summary>
        /// 规格编码
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 生成总量
        /// </summary>
        public long Total { get; set; }

        /// <summary>
        /// skuID
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 酒体ID
        /// </summary>
        public long WineBodyID { get; set; }

        /// <summary>
        /// 存酒率
        /// </summary>
        public decimal DepositRate { get; set; }

        /// <summary>
        /// 指导价
        /// </summary>
        public decimal GuidePrice { get; set; }

        public List<GetProductBatchDto> BatchList { get; set; }

    }
}
