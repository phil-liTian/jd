using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc
{
    /// <summary>
    /// 会话响应
    /// </summary>
    public class ChatResponse<T>
    {


        /// <summary>
        /// 1 为正常 其他错误
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// 接口数据
        /// </summary>
        public T data { get; set; }

        /// <summary>
        /// 接口描述信息
        /// </summary>
        public string message { get; set; }

        public ChatResponse()
        {
            code = 1;
        }
    }

    public static class ChatResponseUtil<T>
    {

        /// <summary>
        /// 成功返回结果
        /// </summary>
        /// <param name="data"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ChatResponse<T> Success(T data, string msg = "")
        {
            var response = new ChatResponse<T>();
            response.data = data;
            response.message = msg;
            return response;
        }

        /// <summary>
        /// 失败返回结果
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ChatResponse<T> Error(int code, string msg,T data=default(T))
        {
            var response = new ChatResponse<T>();
            response.code = code;
            response.message = msg;
            response.data = data;
            return response;
        }
    }
}
