using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 新订单确认接口
    /// </summary>
    public class ConfirmRequest : RequestModel
    {
        /// <summary>
        ///购物车Id集合 走购物车时有效
        /// </summary>
        public List<long> ShoppingCartIds { get; set; }

        /// <summary>
        /// 保存redis缓存key值
        /// </summary>
        public string UniqueCode { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        ///定制单ID 订单详情 再来一单 
        /// </summary>
        public long? COrderID { get; set; }

        /// <summary>
        /// 分销码
        /// </summary>
        public string DistributCode { get; set; }

        /// <summary>
        /// 经销商自购
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 地址id
        /// </summary>
        public int? AddrId { get; set; }

        #region 创世版商品 

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 选择属性1 属性值Id
        /// </summary>
        public long Property1ValueID { get; set; }

        // /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        public long Property2ValueID { get; set; }

        private string _PropertyValueIds;

        /// <summary>
        /// 属性值ID
        /// </summary>
        public string PropertyValueIds
        {
            get
            {
                if (this.Property1ValueID == 0 && this.Property2ValueID == 0)
                {
                    return this._PropertyValueIds;
                }
                return $"{Property1ValueID},{Property2ValueID}";
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Contains(","))
                {
                    Property1ValueID = long.Parse(value.Split(',')[0]);
                    Property2ValueID = long.Parse(value.Split(',')[1]);
                }
                _PropertyValueIds = value;
            }
        }
        #endregion


        /// <summary>
        /// 分销侧，代下单单号
        /// </summary>
        public string DistributOrderNo { get; set; }


        /// <summary>
        /// 是否为品鉴酒
        /// </summary>
        public bool IsTastWine { get; set; }

    }
}
