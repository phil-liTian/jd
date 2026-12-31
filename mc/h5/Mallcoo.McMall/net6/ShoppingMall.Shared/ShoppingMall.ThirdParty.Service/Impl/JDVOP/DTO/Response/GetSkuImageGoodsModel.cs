using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 查询商品图片接口回参DTO
    /// </summary>
    public class GetSkuImageGoodsModel
    {
        /// <summary>
        /// 单商品图片信息列表
        /// </summary>
        public List<SkuImageItemGoodsModel> SkuImageList { get; set; }

        /// <summary>
        /// 商品编号
        /// </summary>
        public long SkuId { get; set; }
    }

    public class SkuImageItemGoodsModel
    {
        /// <summary>
        /// 位置，大部分为空
        /// </summary>
        public int Position { get; set; }
        /// <summary>
        /// 	图片ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 是否主图 1：是 0：否
        /// </summary>
        public int IsPrimary { get; set; }
        /// <summary>
        /// 图片路径 如3.3商品详情页面返回的图片地址一致
        /// </summary>
        public string ShortPath { get; set; }
        /// <summary>
        /// 排序，由小到大
        /// </summary>
        public int OrderSort { get; set; }
        /// <summary>
        /// 类型（0方图 1长图【服装】）
        /// </summary>
        public int ImgType { get; set; }
        /// <summary>
        /// 特征，大部分为空
        /// </summary>
        public string Features { get; set; }
        /// <summary>
        /// 商品编号
        /// </summary>
        public long SkuId { get; set; }
        /// <summary>
        /// 0:不可用;1:可用
        /// </summary>
        public int Yn { get; set; }
        //实际返回的是时间戳，用不到这两个字段就直接注释掉了
        ///// <summary>
        ///// 创建日期
        ///// </summary>
        //public DateTime Created { get; set; }
        ///// <summary>
        ///// 更新时间
        ///// </summary>
        //public DateTime Modified { get; set; }
    }
}
