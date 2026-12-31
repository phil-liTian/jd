using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 创建品鉴会三五好友活动成功后记录 接口入参
    /// </summary>
    public class SaveAddConfigSuccessRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 品鉴会申请单ID
        /// </summary>
        public string WtaID { get; set; }

        /// <summary>
        /// 品鉴会三五好友活动配置ID
        /// </summary>
        public string TacID { get; set; }
    }
}
