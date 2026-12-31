using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 验证商品可售性 返回Model
    /// </summary>
    public class CheckSkuSaleGoodsModel
    {
        /// <summary>
        /// 是否京配，0第三方配送、1京东配送、2未知类型
        /// </summary>
        public int LogisticsType { get; set; }
        /// <summary>
        /// 	是否自营
        /// </summary>
        public int SelfType { get; set; }
        /// <summary>
        /// 禁售原因
        /// </summary>
        public string BanCause { get; set; }
        /// <summary>
        /// 是否可开专票，1：支持，0：不支持
        /// </summary>
        public int IsCanVat { get; set; }
        /// <summary>
        /// 商品ID
        /// </summary>
        public long SkuId { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string SkuName { get; set; }
        /// <summary>
        /// 销项税
        /// </summary>
        public string OutputVat { get; set; }
        /// <summary>
        /// 无理由退货文案
        /// </summary>
        public string ReturnRuleStr { get; set; }
        /// <summary>
        /// 是否可售，1：是，0：否
        /// </summary>
        public int SaleState { get; set; }
        /// <summary>
        /// 无理由退货文案类型： null：文案空； 0：文案空； 1：支持7天无理由退货； 2：支持7天无理由退货（拆封后不支持）； 3：支持7天无理由退货（激活后不支持） 
        /// 4：支持7天无理由退货（使用后不支持）； 5：支持7天无理由退货（安装后不支持）； 12：支持15天无理由退货； 13：支持15天无理由退货（拆封后不支持）； 
        /// 14：支持15天无理由退货（激活后不支持）； 15：支持15天无理由退货（使用后不支持）； 16：支持15天无理由退货（安装后不支持）； 22：支持30天无理由退货； 
        /// 23：支持30天无理由退货（安装后不支持）； 24：支持30天无理由退货（拆封后不支持）； 25：支持30天无理由退货（使用后不支持）； 
        /// 26：支持30天无理由退货（激活后不支持）； （提示客户取到其他枚举值，无效）
        /// </summary>
        public int ReturnRuleType { get; set; }
        /// <summary>
        /// 无理由退货类型：0,1,2,3,4,5,6,7,8. 0、3：不支持7天无理由退货； 1、5、8或null：支持7天无理由退货； 2：支持90天无理由退货； 4、7：支持15天无理由退货； 
        /// 6：支持30天无理由退货； （提示客户取到其他枚举值，无效）
        /// </summary>
        public int NoReasonToReturn { get; set; }
        /// <summary>
        /// 商品预售天数
        /// </summary>
        public int PreDays { get; set; }
    }
}
