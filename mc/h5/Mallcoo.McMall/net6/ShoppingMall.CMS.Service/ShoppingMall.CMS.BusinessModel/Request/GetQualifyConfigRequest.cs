using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取资质配置接口入参
    /// </summary>
    public class GetQualifyConfigRequest
    {

        public long MallId { get; set; }

        public long ShopId { get; set; }

        public QualifyType Type { get; set; }

    }
}
