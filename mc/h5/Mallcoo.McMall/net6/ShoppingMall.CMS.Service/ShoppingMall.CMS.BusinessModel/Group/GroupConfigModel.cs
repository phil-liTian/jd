using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.GroupConfig
{
    public class GroupConfigModel
    {

        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 集团对应的虚拟商户名称
        /// </summary>
        public string GroupShopName { get; set; }

        /// <summary>
        /// 集团对应的商户Id
        /// </summary>
        public long GroupShopID { get; set; }
    }
}
