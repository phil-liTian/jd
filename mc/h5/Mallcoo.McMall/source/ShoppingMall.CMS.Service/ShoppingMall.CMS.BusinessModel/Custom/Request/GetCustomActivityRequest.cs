using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取定制商品活动接口入参
    /// </summary>
    public class GetCustomActivityRequest
    {

        public long MallID { get; set; }

        public long ID { get; set; }
    }
}
