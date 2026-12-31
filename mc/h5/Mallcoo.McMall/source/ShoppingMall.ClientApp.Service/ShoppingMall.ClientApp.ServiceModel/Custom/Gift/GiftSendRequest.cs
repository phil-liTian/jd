using Mallcoo.Lib.Enum;
using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 定制订单 赠送入参
    /// </summary>
    public class GiftSendRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long WineCellarID { get; set; }

        /// <summary>
        /// 转赠数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 主标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

    }

    /// <summary>
    /// 赠送出参
    /// </summary>
    public class GiftSendResponse
    {
        /// <summary>
        /// 转赠ID
        /// </summary>
        public long ID;

        /// <summary>
        /// 转赠码
        /// </summary>
        public string GiftCode;
    }


}
