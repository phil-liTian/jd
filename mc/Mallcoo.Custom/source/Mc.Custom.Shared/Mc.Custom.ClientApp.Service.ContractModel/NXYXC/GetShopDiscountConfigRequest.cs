using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.NXYXC 
{
    /// <summary>
    /// 南翔印象城 根据商户ID 获取 折扣信息
    /// </summary>
    public class GetShopDiscountConfigRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},shopid:{ShopID}";
        }
    }

    /// <summary>
    /// 商户 等级 折扣
    /// </summary>
    public class ShopDiscountInfoResponse : ResponseModel<List<ShopDiscountConfigModel>>
    {

    }

    public class ShopDiscountConfigModel
    {
        public long CardID { get; set; }
        
        /// <summary>
        /// 适用商户ID
        /// </summary>
        public List<ApprovalShop> ShopList { get; set; }

        /// <summary>
        /// 卡标题
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 卡Code
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public int CardLevel { get; set; }

        /// <summary>
        /// 折扣
        /// </summary> 
        public float CardDiscount { get; set; } 
    }

    public class ApprovalShop
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
    }
}
