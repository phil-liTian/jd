using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Kuaidi100.SDK.Request
{
    public  class BaseRequest
    {
        private string _key = "rfVlOUrI4360";
        /// <summary>
        /// 授权码
        /// </summary>
        public string key { get { return _key; } set { _key = value; } }


    }
}
