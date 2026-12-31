using Mc.OpenPlatform.Client.Auth.Models.Enum;

namespace Mc.OpenPlatform.Client.Auth.Models
{
    /// <summary>
    /// 后台接口结果返回
    /// </summary>
    public class Response<T> 
    {
        /// <summary>
        /// 返回代码
        /// </summary>        
        public RstCode Code { get; set; }

        /// <summary>
        /// 返回描述
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 返回数据
        /// </summary>
        public T Data { get; set; }
        
    }

    /// <summary>
    /// 后台接口结果返回
    /// </summary>
    public class Response 
    {
        /// <summary>
        /// 返回代码
        /// </summary>        
        public RstCode Code { get; set; }

        /// <summary>
        /// 返回描述
        /// </summary>
        public string Message { get; set; }
    }
}
