using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Response
{
    /// <summary>
    /// 获取运力Id接口
    /// </summary>
    public class GetDeliveryListModel : BaseResponse
    {
        /// <summary>
        /// 运力公司列表
        /// </summary>
        public List<DeliveryModel> delivery_list { get; set; }

        /// <summary>
        /// 运力公司个数
        /// </summary>
        public int count { get; set; }
    }


    /// <summary>
    /// 运力公司列表
    /// </summary>
    public class DeliveryModel
    {

        public string delivery_id { get; set; }

        public string delivery_name { get; set; }
    }
}
