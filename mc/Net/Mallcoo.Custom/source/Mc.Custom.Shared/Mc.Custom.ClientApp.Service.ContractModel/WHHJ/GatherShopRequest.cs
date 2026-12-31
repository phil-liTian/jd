using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WHHJ
{
    /// <summary>
    /// 
    /// </summary>
    public class GatherShopRequest : BaseRequest
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class InertGatherShopRequest : GatherShopRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public string LogoDiagram { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string HeadDiagram { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SecondaryName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PinYin { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double PerCost { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<ProductItemModel> Products { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UpdatorID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ProductItemModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string ProductTitle { get; set; }
        /// <summary>
        /// 商品权重
        /// </summary>
        public int ProductWeight { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ProductImg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ProductBigImg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ProductDesc { get; set; }
    }

}
