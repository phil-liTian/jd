using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD
{
    /// <summary>
    /// JD 同城速配返回参数
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class JDSendResponse<TData>
    {
        /// <summary>
        /// 
        /// </summary>
        public Response<TData> response { get; set; }

        public JDSendResponse()
        {
            response = new Response<TData>();
        }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult{get;set; }
    }

    public class Content<TData>
    {
        /// <summary>
        /// 
        /// </summary>
        public TData data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int statusCode { get; set; }
        /// <summary>
        /// 推送接单管道异常,原因:生产调度异常,生产调度系统接口返回系统异常，错误原因:无可配送的承运商
        /// </summary>
        public string statusMessage { get; set; }
    }

    public class Response<TData>
    {
        /// <summary>
        /// 
        /// </summary>
        public Content<TData> content { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int code { get; set; }

        public Response()
        {
            content = new Content<TData>();
        }
    }

    /// <summary>
    /// JD 同城速配返回参数
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class JDSendResponse2<TData>
    {
        /// <summary>
        /// 
        /// </summary>
        public Response2<TData> response { get; set; }

        public JDSendResponse2()
        {
            response = new Response2<TData>();
        }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult { get; set; }
    }

    public class Content2<TData>
    {
        /// <summary>
        /// 
        /// </summary>
        public TData data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int resultCode { get; set; }
        /// <summary>
        /// 推送接单管道异常,原因:生产调度异常,生产调度系统接口返回系统异常，错误原因:无可配送的承运商
        /// </summary>
        public string resultMsg { get; set; }
    }

    public class Response2<TData>
    {
        /// <summary>
        /// 
        /// </summary>
        public Content2<TData> content { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int code { get; set; }

        public Response2()
        {
            content = new Content2<TData>();
        }
    }
}
