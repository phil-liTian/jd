using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Open.Business
{
    public class Kuaidi100Response
    {
        /// <summary>
        /// 
        /// </summary>
        public bool result { get; set; }

        /// <summary>
        /// 200: 提交成功
	    ///500: 服务器错误
        /// </summary>
        public string returnCode { get; set; }

             
        /// <summary>
        /// 
        /// </summary>
        public string message { get; set; }
    }
}