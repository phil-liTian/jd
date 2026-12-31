using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay
{
    [DataContract]
    public class ChannelResponse<T>
    {
        [DataMember(Name = "m")]
        public int Code { get; set; }
        [DataMember(Name = "d")]
        public T Data { get; set; }
        [DataMember(Name = "e")]
        public string Message { get; set; }

        /// <summary>
        /// 无参构造
        /// </summary>
        public ChannelResponse()
        {
        }
        /// <summary>
        /// 成功响应
        /// </summary>
        /// <param name="t"></param>
        /// <param name="code"></param>
        /// <param name="des"></param>
        public ChannelResponse(T t, int code = 1, string des = "")
        {
            Data = t;
            Code = code;
            Message = des;
        }

        /// <summary>
        /// 错误响应
        /// </summary>
        /// <param name="code"></param>
        /// <param name="des"></param>
        /// <returns></returns>
        public static ChannelResponse<T> Error(int code, string des)
        {
            return new ChannelResponse<T>
            {
                Code = code,
                Message = des,
            };
        }

        /// <summary>
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ChannelResponse<T> Success(T data)
        {
            return new ChannelResponse<T>
            {
                Code = 1,
                Message = "成功",
                Data = data
            };
        }


    }
}
