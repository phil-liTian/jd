using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    public class Request<T>
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
    }
}