using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar
{
    /// <summary>
    /// 寄送接口返回Model
    /// </summary>
    public class CellarDeliveryModel
    {
        /// <summary>
        /// 酒窖当前状态
        /// </summary>
        public CellarStatus CellarStatus { get; set; }

        /// <summary>
        /// 酒窖中剩余商品的数量
        /// </summary>
        public int RemainQuantity { get; set; }
    }
}
