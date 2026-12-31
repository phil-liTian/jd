using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取 第三方接口日志 请求参数
    /// </summary>
    public class ThidApiLogRequest
    {
        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long? MallId { get; set; }

        /// <summary>
        /// 接口类型
        /// </summary>
        public ThirdApiType ApiType { get; set; }

        /// <summary>
        /// 追踪ID（与tracing调用链中一致）
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 接口名
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 查询标识
        /// </summary>
        public string SearchID { get; set; }

        /// <summary>
        /// 返回状态码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 起始时间
        /// </summary>
        public DateTime SDate { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EDate { get; set; }

        /// <summary>
        /// 请求异常（true：异常，false：正常）
        /// </summary>
        public bool IsError { get; set; }

        /// <summary>
        /// 接口请求耗时（单位：毫秒）
        /// </summary>
        public double? STime { get; set; }

        /// <summary>
        /// 接口请求耗时（单位：毫秒）
        /// </summary>
        public double? ETime { get; set; }

    }
}
