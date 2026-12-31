using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product
{
    /// <summary>
    /// 获取商品详情信息API入参
    /// 该接口如果传入多skuID，则必须全部查到数据才会返回成功
    /// </summary>
    public class CPT_GetSkuDetailRequest : BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public SkuDetailParam skuDetailParam { get; set; }


        public CPT_GetSkuDetailRequest()
        {
        }
        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }

    }

    public class SkuDetailParam
    {
        /// <summary>
        /// 商品信息列表
        /// </summary>
        public List<string> skuIdSet { get; set; }

        /// <summary>
        /// 商品详情类型。0：返回sku详情全部信息
        /// </summary>
        public long detailAssemblyType { get; set; }
    }

    /// <summary>
    /// 获取商品详情信息API回参
    /// </summary>
    public class CPT_GetSkuDetailResponse
    {
        /// <summary>
        /// 图片信息
        /// </summary>
        public List<ImageInfo> imageInfos { get; set; }

        /// <summary>
        /// 产品说明。当规格参数、扩展属性都无返回值，才会返回产品说明
        /// </summary>
        public string wReadMe { get; set; }

        /// <summary>
        /// 规格参数
        /// </summary>
        public List<AttrGroup> specifications { get; set; }

        /// <summary>
        /// 京东商品编号
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 扩展属性
        /// </summary>
        public List<Attribute> extAtts { get; set; }

        /// <summary>
        /// 商品基本信息
        /// </summary>
        public SkuBaseInfo skuBaseInfo { get; set; }

        /// <summary>
        /// 大字段信息
        /// </summary>
        public SkuBigFieldInfo skuBigFieldInfo { get; set; }
    }

    /// <summary>
    /// 图片信息
    /// </summary>
    public class ImageInfo
    {
        /// <summary>
        /// 图片路径
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 特征
        /// </summary>
        public string features { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public long orderSort { get; set; }

        /// <summary>
        /// 是否主图 0：否 1：是
        /// </summary>
        public long isPrimary { get; set; }

        /// <summary>
        /// 位置
        /// </summary>
        public long position { get; set; }

        /// <summary>
        /// 类型。0：方图 1：长图（一般服装会使用长图)
        /// </summary>
        public long type { get; set; }

    }

    /// <summary>
    /// 规格参数
    /// </summary>
    public class AttrGroup
    {
        /// <summary>
        /// 组名字
        /// </summary>
        public string groupName { get; set; }

        /// <summary>
        /// 属性信息列表
        /// </summary>
        public List<Attribute> attributes { get; set; }

    }

    /// <summary>
    /// 属性信息列表
    /// </summary>
    public class Attribute {

        /// <summary>
        /// 属性名字
        /// </summary>
        public string attName { get; set; }

        /// <summary>
        /// 属性名字列表
        /// </summary>
        public List<string> valNames { get; set; }
    }

    /// <summary>
    /// 商品基本信息
    /// 只获取部分字段，其它字段请参考https://open.jd.com/home/home#/doc/api?apiCateId=706&apiId=5224&apiName=jingdong.ctp.ware.sku.getSkuDetail
    /// </summary>
    public class SkuBaseInfo
    { 
        /// <summary>
        /// sku名称
        /// </summary>
        public string skuName { get; set; }

        /// <summary>
        /// 颜色
        /// </summary>
        public string color { get; set; }

        /// <summary>
        /// 颜色顺序
        /// </summary>
        public string colorSequence { get; set; }

        /// <summary>
        /// 尺码
        /// </summary>
        public string size { get; set; }

        /// <summary>
        /// 尺码顺序
        /// </summary>
        public string sizeSequence { get; set; }

        /// <summary>
        /// 销售单位
        /// </summary>
        public string unit { get; set; }

        /// <summary>
        /// upc码
        /// </summary>
        public string upcCode { get; set; }

        /// <summary>
        /// 上下架状态。 1 上架 0 下架
        /// </summary>
        public int skuStatus { get; set; }

    }

    /// <summary>
    /// 大字段信息
    /// </summary>
    public class SkuBigFieldInfo
    {
        /// <summary>
        /// PC端商品介绍
        /// </summary>
        public string pcWdis { get; set; }

        /// <summary>
        /// PC HTML标签内容（该字段可能为null，请咨询后使用
        /// </summary>
        public string pcHtmlContent { get; set; }

        /// <summary>
        /// PC css样式内容（该字段可能为null，请咨询后使用）
        /// </summary>
        public string pcCssContent { get; set; }

        /// <summary>
        /// PC js内容（该字段可能为null，请咨询后使用）
        /// </summary>
        public string pcJsContent { get; set; }
    }

}
