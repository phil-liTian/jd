using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 新城集团
    /// 定制商场列表
    /// </summary>
    public class CustomMallPinYin: LBaseMPEntity
    {
        /// <summary>
        /// 是否启用电商
        /// </summary>
        public bool? SearchMall { get; set; }
        /// <summary>
        /// 城市pinyin首字母
        /// </summary>
        public string PinYin { get; set; }

       /// <summary>
       /// 集团id
       /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string MallCityName { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团id
        /// </summary>
        public long SubgroupId { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubgroupName { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// 状态
        /// 1：已上架
        /// 2：已下架
        /// 3：未上架
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 城市id
        /// </summary>
        public long CityID { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }


        #region 
        /// <summary>
        /// 是否跳转小程序
        /// </summary>
        public bool? IsJumpApplet { get; set; }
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
