

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{

    public class XKCUNResponse
    {
        /// <summary>
        /// 接口返回状态码 1 表示成功 0表示失败
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// 接口信息
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 日志id，可提供开发人员排错
        /// </summary>
        public string log_id { get; set; }
    }

    /// <summary>
    /// 惠本地 接口返回统一接口
    /// </summary>
    public class XKCUNResponse<T>: XKCUNResponse
    {

       

        /// <summary>
        /// 返回数据
        /// </summary>
        public T data { get; set; }

       

    }
}
