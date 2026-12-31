using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD
{
    public class JDCPTResponse2<TData>
    {
        public JDCPTResponse2()
        {
            code = "-1";
        }

        /// <summary>
        /// 0表示成功
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 请求错误码。成功码：200
        /// </summary>
        public TData result { get; set; }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult { get; set; }
    }

    public class JDCPTResponse<TData>
    {
        public JDCPTResponse()
        {
            code = "-1";
        }

        /// <summary>
        /// 0表示成功
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public JDCPTResponseBase<TData> result { get; set; }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult { get; set; }
    }


    public class JDCPTResponseBase<TData>
    {
        public JDCPTResponseBase()
        {
            success = true;
            errCode = 200;
        }

        /// <summary>
        /// true 成功 false 失败
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 请求错误码。成功码：200
        /// </summary>
        public int errCode { get; set; }

        /// <summary>
        /// 错误描述
        /// </summary>
        public string errMsg { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public TData data { get; set; }
    }

    public class JDCPT_Response<TData>
    {
        public JDCPT_Response()
        {
            code = "-1";
        }
        /// <summary>
        /// 0表示成功
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public TData result { get; set; }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult { get; set; }

    }
}
