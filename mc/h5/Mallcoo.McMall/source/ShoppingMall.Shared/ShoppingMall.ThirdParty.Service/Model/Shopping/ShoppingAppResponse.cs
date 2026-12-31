using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.Shopping
{
   public  class ShoppingAppResponse<T>
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        public int m { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public  string e { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        public  T d { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ShoppingAppResponse()
        {
            m = 1;
            e = "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public ShoppingAppResponse(T data)
        {
            m = 1;
            e = "";
            d = data;
        }
    }
}
