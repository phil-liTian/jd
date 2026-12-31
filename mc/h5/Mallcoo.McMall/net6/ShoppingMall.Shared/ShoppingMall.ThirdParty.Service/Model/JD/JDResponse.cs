using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD
{
    #region JDResponse

    /// <summary>
    /// JD 公共回参模型
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class JDResponse<TData>
    {
        public JDResponse()
        {
            success = true;
            resultCode = "0000";
        }

        /// <summary>
        /// true 成功 false 失败
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 响应码
        /// </summary>
        public string resultCode { get; set; }

        /// <summary>
        /// 响应消息
        /// </summary>
        public string resultMsg { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public TData value { get; set; }

        /// <summary>
        /// 数据页基础信息
        /// </summary>
        public PageBean pageBean { get; set; }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult{get;set; }
    }

    /// <summary>
    /// 数据页基础信息
    /// </summary>
    public class PageBean
    {
        public int pageNo { get; set; }

        public int pageSize { get; set; }

        public int totalRecord { get; set; }

        public int totalPage { get; set; }

        public long lastId { get; set; }

        public bool end { get; set; }

        public string param { get; set; }

        public Params @params { get;set;}
    }

    public class Params
    {
        public string test { get; set; }
    }

    #endregion

    #region JDResponse2
    /// <summary>
    /// JD 公共回参模型
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class JDResponse2<TData>
    {
        public JDResponse2()
        {
            success = true;
            resultCode = "0000";
        }

        /// <summary>
        /// true 成功 false 失败
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 响应码
        /// </summary>
        public string resultCode { get; set; }

        /// <summary>
        /// 响应消息
        /// </summary>
        public string resultMessage { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public TData value { get; set; }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult { get; set; }
    }
    #endregion
}
