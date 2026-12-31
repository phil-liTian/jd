using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 根据商品的SkuID集合获取商品信息
    /// </summary>
    public class YODGetProductByIdRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID集合
        /// </summary>
        public List<long> ProductIdList { get; set; }

        /// <summary>
        /// skuId集合
        /// </summary>
        public List<string> PropertyValueIdsList { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YODGetProductByIdRequest() {
            ProductIdList = new List<long>();
            PropertyValueIdsList = new List<string>();
        }
    }

     
}
