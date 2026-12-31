using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.GIS
{
    /// <summary>
    /// 腾讯地址api 接口 出参基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class GISBase<T>
    {
        public int status { get; set; }

        public string message { get; set; }

        public T result { get; set; }
    }
}
