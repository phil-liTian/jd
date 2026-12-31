using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ImportJDProductRequest
    {
        /// <summary>
        /// 商品组ID,如果是开普勒商品，该字段对应到开普勒云交易系统的渠道ID
        /// </summary>
        public long SkuGroupCode { get; set; }

        /// <summary>
        /// 商品组名称
        /// </summary>
        public string SkuGroupName { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public List<long> ProductCategoryMapList { get; set; }

        /// <summary>
        /// 渠道ID。指猫酷的渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// true 默认值 JDProductList中商品不导入，商品组中其它商品全部导入
        /// flase JDProductList中商品导入，商品组中其它商品全部不导入
        /// </summary>
        public bool isAllImport { get; set; }

        /// <summary>
        /// JD商品列表
        /// 如果isAllImport为true, 则skuIDList存入所有未勾选的商品sku，商品组中其它商品全部导入
        /// 如果isAllImport为false, 则skuIDList存入所有已勾选的商品sku，商品组中其它商品全部不导入
        /// </summary>
        public List<string> skuIDList { get; set; }

        /// <summary>
        /// 应导入的sku总数量
        /// </summary>
        public long importSkuCount { get; set; }

        /// <summary>
        /// 商品来源类型，标记商品来自哪里
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        public ImportJDProductRequest()
        {
            ProductCategoryMapList = new List<long>();

            skuIDList = new List<string>();
        }
    }

}
