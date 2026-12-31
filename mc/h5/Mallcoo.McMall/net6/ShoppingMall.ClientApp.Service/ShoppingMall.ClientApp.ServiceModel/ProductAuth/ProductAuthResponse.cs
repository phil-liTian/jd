using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class ProductAuthResponse
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        [DataMember(Name ="pid")]
        public long ProductID { get; set; }

        /// <summary>
        /// 商场会员卡限制
        /// </summary>
        [DataMember(Name = "mcs")]
        public List<CardSModel> MallCards { get; set; }

        /// <summary>
        /// 付费会员卡限制
        /// </summary>
        [DataMember(Name = "vcs")]
        public List<CardSModel> VipCards { get; set; }

        /// <summary>
        /// 是否存在会员限制
        /// </summary>
        [DataMember(Name = "hal")]
        public bool HasAuthLimit { get; set; }

        /// <summary>
        /// 会员权限限制描述
        /// </summary>
        [DataMember(Name = "ld")]
        public string LimitDesc { get; set; }
    }

    /// <summary>
    /// 卡模型
    /// </summary>
    public class CardSModel
    {
        public long CardID { get; set; }

        public string CardName { get; set; }
    }

}
