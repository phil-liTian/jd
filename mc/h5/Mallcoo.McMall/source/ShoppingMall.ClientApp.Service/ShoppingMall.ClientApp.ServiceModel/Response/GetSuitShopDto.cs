using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取适用商户接口返回实体
    /// </summary>
    public class GetSuitShopDto
    {
        /// <summary>
        /// 总数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 适用商户实体
        /// </summary>
        public List<SuitShopDto> SuitShops { get; set; }

        public GetSuitShopDto() {
            SuitShops = new List<SuitShopDto>();
        }
    }

    /// <summary>
    /// 适用商户返回dto
    /// </summary>
    public class SuitShopDto
    {

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户图片
        /// </summary>
        public string ShopPhoto { get; set; }

        /// <summary>
        /// 商户电话
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 商户地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 商户省
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        ///  商户市
        /// </summary>
        public string City { get; set; }


        /// <summary>
        ///   商户区
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double Lng { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double Lat { get; set; }

        /// <summary>
        /// 距离
        /// </summary>
        public double Distance { get; set; }
    }
}
