using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    public class GetProductDetailDto
    {
        /// <summary>
        /// 商品基础信息
        /// </summary>
        public GoodsDto goods { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public List<SkuDto> goods_sku { get; set; }

        /// <summary>
        /// 门店相关信息
        /// </summary>
        public BusinessDto business { get; set; }

        /// <summary>
        /// 分销相关信息
        /// </summary>
        public DistributionDto distribution { get; set; }
    }

    public class GoodsDto
    {
        /// <summary>
        /// 分销商商品id
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string goods_name { get; set; }

        /// <summary>
        /// 分销商商品状态10可以售卖 20不能售卖（废弃）
        /// </summary>
        public int goods_status { get; set; }

        /// <summary>
        /// 限购选项0不限购1手机号2身份证3订单
        /// </summary>
        public int limit_select { get; set; }

        /// <summary>
        /// 限购天数 暂不处理
        /// </summary>
        public int limit_day { get; set; }

        /// <summary>
        /// 限制购买数量(限制用户购买商品数量)
        /// </summary>
        public int limit_num { get; set; }

        /// <summary>
        /// 限制购买数量(限制用户购买商品数量)
        /// </summary>
        public int start_num { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public string content { get; set; }

        /// <summary>
        /// 购买须知
        /// </summary>
        public string by_know { get; set; }

        /// <summary>
        /// 套餐详情
        /// </summary>
        public string setmeal { get; set; }

        /// <summary>
        /// 有效期开始时间，毫秒
        /// </summary>
        public long validity_start { get; set; }

        /// <summary>
        /// 有效期结束时间，毫秒
        /// </summary>
        public long validity_end { get; set; }

        /// <summary>
        /// 上架时间。毫秒时间戳
        /// </summary>
        public long uppertime { get; set; }

        /// <summary>
        /// 下架时间，毫秒时间戳
        /// </summary>
        public long under_time { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public List<ImageDto> image { get; set; }


    }

    /// <summary>
    /// 图片
    /// </summary>
    public class ImageDto
    {
        /// <summary>
        /// 路径
        /// </summary>
        public string file_path { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string extension { get; set; }
    }
}
