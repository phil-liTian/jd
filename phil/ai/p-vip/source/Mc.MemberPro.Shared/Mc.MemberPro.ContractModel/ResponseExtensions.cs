using Mc.MemberPro.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel
{
    /// <summary>
    /// 封装接口返回值扩展方法
    /// </summary>
    public static class ResponseExtensions
    {
        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <typeparam name="T">返回Data类型</typeparam>
        /// <param name="response">当前返回值</param>
        /// <param name="sResponse">需要赋值过来的返回值</param>
        /// <returns></returns>
        public static ResponseModel<T> SetResponse<T>(this ResponseModel<T> response, ResponseModel<int> sResponse)
        {
            response.Code = sResponse.Code;
            response.Message = sResponse.Message;
            return response;
        }

        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <param name="response">当前返回值</param>
        /// <param name="sResponse">需要赋值过来的返回值</param>
        /// <returns></returns>
        public static ResponseModel SetResponse(this ResponseModel response, ResponseModel<int> sResponse)
        {
            response.Code = sResponse.Code;
            response.Message = sResponse.Message;
            return response;
        }

        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <typeparam name="T">返回Data类型</typeparam>
        /// <param name="response">当前返回值</param>
        /// <param name="code">返回Code</param>
        /// <param name="msg">描述信息</param>
        /// <returns></returns>
        public static ResponseModel<T> SetResponse<T>(this ResponseModel<T> response, CodeEnum code, string msg = null)
        {
            response.Code = code.GetValue();
            response.Message = msg != null ? msg : code.GetDesc();
            return response;
        }

        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <param name="response">当前返回值</param>
        /// <param name="code">返回Code</param>
        /// <param name="msg">描述信息</param>
        /// <returns></returns>
        public static ResponseModel SetResponse(this ResponseModel response, CodeEnum code, string msg = null)
        {
            response.Code = code.GetValue();
            response.Message = msg != null ? msg : code.GetDesc();
            return response;
        }
    }
}
