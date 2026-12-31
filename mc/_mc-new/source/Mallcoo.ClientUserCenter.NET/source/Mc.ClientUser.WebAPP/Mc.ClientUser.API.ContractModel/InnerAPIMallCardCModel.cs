using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 获取会员卡相关信息，及跳转的url地址
    /// </summary>
    public class InnerAPIMallCardCModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否有会员卡
        /// </summary>
        public bool IsHasMallCard { get; set; }

        /// <summary>
        /// 会员卡类型（开卡、绑卡、开/绑卡、换卡）
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 跳转的具体Url
        /// </summary>
        public string Url { get; set; }
    }

    #region Get
    public class InnerAPIMallCardRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class InnerAPIMallCardResponse : ResponseModel<InnerAPIMallCardCModel>
    {

    }
    #endregion
}
