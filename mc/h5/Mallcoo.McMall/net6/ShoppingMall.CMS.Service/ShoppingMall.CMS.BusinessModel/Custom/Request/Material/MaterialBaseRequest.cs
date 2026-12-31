using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 素材库公共入参
    /// 仅需传入MallID
    /// ID非必填，由具体接口来判断
    /// </summary>
    public class MaterialBaseRequest
    {
        public long MallID { get; set; }

        public long? ID { get; set; }
    }
}
