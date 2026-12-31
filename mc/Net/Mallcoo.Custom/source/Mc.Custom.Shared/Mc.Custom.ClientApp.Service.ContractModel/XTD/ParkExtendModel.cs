using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 新天地车场配置返回值
    /// </summary>
    public class ParkExtendModel
    {
        /// <summary>
        /// 剩余车位
        /// </summary>
        public long RemainCount { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string ParkName { get; set; }
        /// <summary>
        /// 收费规则
        /// </summary>
        public string PaymentRule { get; set; }
        /// <summary>
        /// 收费说明
        /// </summary>
        public string PaymentDes { get; set; }
        /// <summary>
        /// 车场地址
        /// </summary>
        public string ParkAddress { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }
    }

    /// <summary>
    /// 第三方接口fnahui
    /// </summary>
    public class ParkResult
    {

        /// <summary>
        /// 车位总数
        /// </summary>
        public long  count { get; set; }
        /// <summary>
        /// 车位详细信息
        /// </summary>
        public List<ParkInfoModel> list { get; set; }
    }
    /// <summary>
    /// 车场信息详情
    /// </summary>
    public class ParkInfoModel
    {
        /// <summary>
        /// 车场id
        /// </summary>
        public string parkId { get; set; }
        /// <summary>
        /// 车场名字
        /// </summary>
        public string parkName { get; set; }
        /// <summary>
        /// 总车位数
        /// </summary>
        public int totalLots { get; set; }
        /// <summary>
        /// 空闲车位数
        /// </summary>
        public int freeLots { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public double longtitude { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public double latitude { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string address { get; set; }
    }
}
