using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.QCRG
{
    /// <summary>
    /// 省
    /// </summary>
    public class ProvinceModel
    {
        /// <summary>
        /// 首字母缩写
        /// </summary>
        public string ProvinceInitials { get; set; }
        /// <summary>
        /// 首字母拼音
        /// </summary>
        public string ProvinceInitialsPinyin { get; set; }
        /// <summary>
        /// 省code
        /// </summary>
        public long ProvinceCode { get; set; }
        /// <summary>
        /// 拼音
        /// </summary>
        public string ProvincePinyin { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string ProvinceName { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public List<CityModel> City { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public List<DistrictModel> District { get; set; }
    }
    /// <summary>
    /// 市
    /// </summary>
    public class CityModel
    {
        /// <summary>
        /// 首字母缩写
        /// </summary>
        public string CityInitials { get; set; }
        /// <summary>
        /// 市code
        /// </summary>
        public long CityCode { get; set; }
        /// <summary>
        /// 拼音
        /// </summary>
        public string CityPinyin { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string CityName { get; set; }
        /// <summary>
        /// 首字母拼音
        /// </summary>
        public string CityInitialsPinyin { get; set; }

    }
    /// <summary>
    /// 区
    /// </summary>
    public class DistrictModel 
    {
        /// <summary>
        /// 首字母缩写
        /// </summary>
        public string DistrictInitials { get; set; }
        /// <summary>
        /// 市code
        /// </summary>
        public long DistrictCode { get; set; }
        /// <summary>
        /// 拼音
        /// </summary>
        public string DistrictPinyin { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string DistrictName { get; set; }
        /// <summary>
        /// 首字母拼音
        /// </summary>
        public string DistrictInitialsPinyin { get; set; }
    }
}
