using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 第三方接口日志出参
    /// </summary>
    public class ThirdApiLogDTO
    {

        public string ID { get; set; }

        /// <summary>
        /// 接口类型
        /// </summary>
        public ThirdApiType ApiType { get; set; }

        /// <summary>
        /// 接口类型 名称
        /// </summary>
        public string ApiTypeName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 追踪ID（与tracing调用链中一致）
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 访问url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 接口名
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 查询标识
        /// </summary>
        public string SearchID { get; set; }

        /// <summary>
        /// 请求入参（json字符串）
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 请求回参
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 返回状态码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 接口请求耗时（单位：毫秒）
        /// </summary>
        public double Time { get; set; }

        /// <summary>
        /// 请求异常（true：异常，false：正常）
        /// </summary>
        public bool IsError { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
