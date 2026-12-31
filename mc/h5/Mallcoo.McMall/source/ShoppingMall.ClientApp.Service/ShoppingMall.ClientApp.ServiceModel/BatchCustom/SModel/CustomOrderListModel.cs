using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Order
{
    /// <summary>
    /// 用于查询批量定制单生成的定制单
    /// </summary>
    public class COrderListModel: CustomOrderListModel
    {
        /// <summary>
        /// 物流信息
        /// </summary>
        public List<BCExpressModel> BCExpressModels;
    }
}
