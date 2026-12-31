using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 抖音接口父级基础返回Response
    /// </summary>
    public class BaseDouYinResponse<T>
    {
        public int code { get; set; }

        public string msg { get; set; }

        public string sub_code { get; set; }

        public string sub_msg { get; set; }

        public string log_id { get; set; }

        public T data { get; set; }

        public bool IsSuccess => this.code == 10000;
    }
}
