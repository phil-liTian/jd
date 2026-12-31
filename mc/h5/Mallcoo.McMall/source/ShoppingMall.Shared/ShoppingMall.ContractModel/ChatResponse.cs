using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 会话响应
    /// </summary>
    public class ChatResponse<T> : IResponseModel
    {
        /// <summary>
        /// 1 为正常 其他错误
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 接口数据
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// 接口描述信息
        /// </summary>
        public string Message { get; set; }

        public ChatResponse()
        {
            Code = 1;
        }

        public string GetCode() => Code.ToString();

        public List<KeyValue<string, string>> Extension { get; set; }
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
            response.Data = data;
            response.Message = msg;
            return response;
        }

        /// <summary>
        /// 失败返回结果
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ChatResponse<T> Error(int code, string msg, T data = default(T))
        {
            var response = new ChatResponse<T>();
            response.Code = code;
            response.Message = msg;
            response.Data = data;
            return response;
        }
    }
}
