using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew.WxResult
{
    public class WxPayNewBaseResult
    {
        //{"code":"INVALID_REQUEST","message":"重复下单且结算信息不一致"}

        /// <summary>
        /// 
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string message { get; set; }

        public bool IsSuccess
        {
            get
            {
                return string.IsNullOrEmpty(code);
            }
        }
    }
}
