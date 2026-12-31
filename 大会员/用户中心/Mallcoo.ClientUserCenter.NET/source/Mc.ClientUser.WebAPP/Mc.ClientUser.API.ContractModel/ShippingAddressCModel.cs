using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class ShippingAddressCModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        //public long ProjectType { get; set; }

        /// <summary>
        ///// 商场id
        ///// </summary>
        //public long MallID { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 收货人
        /// </summary>
        public string ShippingName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 邮编
        /// </summary>
        public string Post { get; set; }
        /// <summary>
        /// 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
        /// </summary>
        public string ProvincialAreas { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 是否默认地址
        /// </summary>
        public bool IsDefaultAddress { get; set; }

    }

    public class ShippingAddressRequest : RequestModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        //public long ProjectType { get; set; }

        /// <summary>
        ///// 商场id
        ///// </summary>
        //public long MallID { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 收货人
        /// </summary>
        public string ShippingName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 邮编
        /// </summary>
        public string Post { get; set; }
        /// <summary>
        /// 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
        /// </summary>
        public string ProvincialAreas { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 是否默认地址
        /// </summary>
        public bool IsDefaultAddress { get; set; }
    }

    public class ShippingAddressResponse : ResponseModel<List<ShippingAddressCModel>>
    {

    }
}
