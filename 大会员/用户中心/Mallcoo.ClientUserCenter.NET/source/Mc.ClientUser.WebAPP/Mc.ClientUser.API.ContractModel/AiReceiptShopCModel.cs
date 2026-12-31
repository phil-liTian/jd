using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// AI小票审核商户实体
    /// </summary>
   public class AiReceiptShopCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 街区ID
        /// </summary>
        public int BlockID { get; set; }
        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }
        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }
        /// <summary>
        /// 业态名称 二级
        /// </summary>

        public string SubCommercialTypeName { get; set; }
        /// <summary>
        /// AI小票审核商户积分类型
        /// </summary>
        public Enum.ShopBonusType ReceiptShopBonusType { get; set; }
    }

    public class GetReceiptShopListResponse : ResponseModel<List<AiReceiptShopCModel>>
    { 
    
    }

    public class GetReceiptShopListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
    }
}
