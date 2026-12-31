using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product
{
    /// <summary>
    /// 获取渠道商品列表接口入参
    /// </summary>
    public class CPT_GetSkuListRequest:BaseRequest
    {

        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 	业务参数
        /// </summary>
        public ApiSkuListParam apiSkuListParam { get; set; }


        public CPT_GetSkuListRequest()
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

    public class ApiSkuListParam
    {
        /// <summary>
        /// es游标id,如果有游标,分页大小和搜索条件不用填写；第一次获取接口传入查询条件后服务端会返回scollId，第二次查询入参传入第一次返回的scollId进行迭代即可，循环迭代直至数据取完。 特需说明：游标id 过期时间5分钟，每次查询游标id过期时间将会刷新。
        /// </summary>
        public string scrollId { get; set; }

        /// <summary>
        /// sku上下架状态(1 上架,2 下架)
        /// </summary>
        public long skuStatus { get; set; }

        /// <summary>
        /// 分页大小,size小于等于100
        /// </summary>
        public long pageSize { get; set; }

        /// <summary>
        /// 排序方式。格式为column:asc/desc。column可选值:modified(最近修改时间)
        /// </summary>
        public string orderBy { get; set; }

        /// <summary>
        /// 起始的修改时间,非必填
        /// </summary>
        public string startModified { get; set; }

        /// <summary>
        /// 结束的修改时间,非必填
        /// </summary>
        public string endModified { get; set; }
    }

    public class TestResponse
    {
        public JDCPTResponse<CPT_GetSkuListResponse> jingdong_ctp_ware_sku_getSkuList_responce { get; set; }
    }

    /// <summary>
    /// 获取商品组商品回参
    /// </summary>
    public class CPT_GetSkuListResponse
    {
        /// <summary>
        /// 整体总条数
        /// </summary>
        public int total { get; set; }

        /// <summary>
        /// ES游标ID，用于开普勒商品列表
        /// </summary>
        public string scrollId { get; set; }

        /// <summary>
        /// 商品sku列表
        /// </summary>
        public List<SkuEntry> entries { get; set; }
    }

    /// <summary>
    /// 商品sku
    /// </summary>
    public class SkuEntry
    {
        public string skuId { get; set; }
        
        public string skuName { get; set; }

        public string imgUrl { get; set; }

        public string categoryName1 { get; set; }

        public string categoryName2 { get; set; }

        public string categoryName { get; set; }

        public int skuStatus { get; set; }

        /// <summary>
        /// 修改时间戳，狠重要，用于增量导入数据
        /// </summary>
        public string modified { get; set; }
    }
}
