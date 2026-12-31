using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.OffLineContract.LaKaLa
{
    /// <summary>
    /// 拉卡拉响应
    /// </summary>
    public class LaResponse : ResponseModel<int>
    {
        /// <summary>
        /// .ctor
        /// </summary>
        public LaResponse():this(1,"ok")
        {

        }

        /// <summary>
        /// .ctor
        /// </summary>
        public LaResponse(int code, string msg)
        {
            Code = code;
            Message = msg;
        }
        /// <summary>
        /// 创建错误响应
        /// </summary>
        public static LaResponse Error(int code, string msg)
        {
            return new LaResponse(code, msg);
        }
    }
    /// <summary>
    /// 拉卡拉响应
    /// </summary>
    public class LaResponse<T>: LaResponse
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
        /// <summary>
        /// .ctor
        /// </summary>
        public LaResponse()
        {
        }
        /// <summary>
        /// .ctor
        /// </summary>
        public LaResponse(int code,string msg)
        {
            Code = code;
            Message = msg;
        }
        /// <summary>
        /// .ctor
        /// </summary>
        public LaResponse(T data)
        {
            Code = 1;
            Message = "ok";
            Data = data;
        }
        /// <summary>
        /// 带数据响应
        /// </summary>
        public static LaResponse<T> CreateResponse(T data)
        {
            return new LaResponse<T>(data);
        }
        /// <summary>
        /// 错误响应
        /// </summary>
        public static LaResponse<T> Error(int code, string msg)
        {
            return new LaResponse<T> (code,msg);
        }
        
    }
}
