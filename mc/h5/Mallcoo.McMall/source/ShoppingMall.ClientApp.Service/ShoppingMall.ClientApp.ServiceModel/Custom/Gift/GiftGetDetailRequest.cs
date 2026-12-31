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
    /// 转赠明细入参
    /// </summary>
    public class GiftGetDetailRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 转赠码
        /// </summary>
        public string GiftCode { get; set; }

        /// <summary>
        /// 酒窖ID 获取处于转赠中的记录
        /// </summary>
        public long? CellarID { get; set; }

        /// <summary>
        /// 按钮类型   1 寄送 2 转库
        /// </summary>
        public int BtnType  { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class GiftBaseRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 转赠ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 酒窖ID 获取处于转赠中的记录
        /// </summary>
        public long? CellarID { get; set; }

    }

}
