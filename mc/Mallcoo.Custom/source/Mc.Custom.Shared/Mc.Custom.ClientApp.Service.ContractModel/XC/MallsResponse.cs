using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    //public class MallsResponse
    //{
    //    /// <summary>
    //    /// 城市pinyin首字母
    //    /// </summary>
    //    public string PinYin { get; set; }
    //    /// <summary>
    //    /// 城市
    //    /// </summary>
    //    public string MallCityName { get; set; }
    //    /// <summary>
    //    /// 城市id
    //    /// </summary>
    //    public long cityId { get; set; }

    //    /// <summary>
    //    /// 商场id
    //    /// </summary>
    //    public long MallID { get; set; }
    //    /// <summary>
    //    /// 商场名称
    //    /// </summary>
    //    public string MallName { get; set; }
    //    /// <summary>
    //    /// 地址信息
    //    /// </summary>
    //    public string Address { get; set; }
    //    /// <summary>
    //    /// 是否启用电商
    //    /// </summary>
    //    public bool SearchMall { get; set; }
    //    /// <summary>
    //    /// 经度
    //    /// </summary>
    //    public double Longitude { get; set; }
    //    /// <summary>
    //    /// 纬度
    //    /// </summary>
    //    public double Latitude { get; set; }
    //}

    /// <summary>
    /// 集团商场集合
    /// </summary>
    public class MallsResponse
    {
        /// <summary>
        /// 拼音
        /// </summary>
        public string PinYin { get; set; }
        public List<CityMalls> list { get; set; }
    }

    /// <summary>
    /// 城市下的商场
    /// </summary>
    public class CityMalls
    {
        /// <summary>
        /// 城市id
        /// </summary>
        public long cityId { get; set; }
        /// <summary>
        /// 城市名称
        /// </summary>
        public string MallCityName { get; set; }
        public List<Malls> list { get; set; }
    }
    /// <summary>
    /// 商场信息
    /// </summary>
    public class Malls
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 地址信息
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 是否启用电商
        /// </summary>
        public bool SearchMall { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }


        #region 
        /// <summary>
        /// 是否跳转小程序
        /// </summary>
        public bool IsJumpApplet { get; set; }
        /// <summary>
        /// 小程序ID
        /// </summary>
        public string WXAppAppId { get; set; }
        /// <summary>
        /// 小程序path
        /// </summary>
        public string WXAppPath { get; set; }
        /// <summary>
        /// 小程序extraData
        /// </summary>
        public string WXAppExtraData { get; set; }
        #endregion


    }
}
