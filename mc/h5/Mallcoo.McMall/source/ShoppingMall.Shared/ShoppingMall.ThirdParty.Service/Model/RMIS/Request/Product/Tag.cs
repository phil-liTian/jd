using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 
    /// </summary>
    public class Tag
    {
        /// <summary>
        /// 结构编码
        /// </summary>
        public string StoreId { get; set; }

        /// <summary>
        /// 商品编码（多个用逗号隔开）
        /// </summary>
        public string GdsCode { get; set; }

        /// <summary>
        /// 品类编码（支持根据大分类查询下级小分类）
        /// </summary>
        public string ClassCode { get; set; }

        /// <summary>
        /// 商品名称（支持模糊查询）
        /// </summary>
        public string GdsName { get; set; }

        /// <summary>
        /// 品类名称（支持模糊查询）
        /// </summary>
        public string ClassName { get; set; }

        /// <summary>
        /// 商品品牌（支持模糊查询）
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// SkuId
        /// </summary>
        public string SkuId { get; set; }

        /// <summary>
        /// 整箱箱码
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 查询开始时间（时间格式）
        /// </summary>
        public string Modifydt { get; set; }
    }
}
