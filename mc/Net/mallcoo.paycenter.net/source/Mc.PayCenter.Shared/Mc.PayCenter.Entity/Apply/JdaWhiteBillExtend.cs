using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Apply
{
    /// <summary>
    /// 京东聚合白条扩展信息
    /// </summary>
    public class JdaWhiteBillExtend
    {
        /// 门店商户名称		 
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 门店所属省市 
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 门店所属城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 门店所属地区 
        /// </summary>
        public string District { get; set; }
        /// <summary>
        /// 店铺地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string MapLng { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string MapLat { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="info"></param>
        public JdaWhiteBillExtend(JdaShopApplyMentsInfo info)
        {
            MerchantName = info.MerchantName;
            Province = info.Province;
            City = info.City;
            District = info.District;
            Address = info.Address;
            MapLat = info.MapLat;
            MapLng = info.MapLng;
        }
    }
}
