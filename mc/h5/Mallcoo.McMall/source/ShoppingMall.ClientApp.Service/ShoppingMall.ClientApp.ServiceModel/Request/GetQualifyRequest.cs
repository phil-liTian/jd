using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取资质信息 接口入参
    /// </summary>
    public class GetQualifyRequest
    {

        public long MallId { get; set; }

        public long ShopId { get; set; }
    }
}
