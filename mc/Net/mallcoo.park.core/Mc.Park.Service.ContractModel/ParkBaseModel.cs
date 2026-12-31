using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 车场DTO
    /// </summary>
    public class ParkBaseModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 是否隐藏剩余车位数
        /// </summary>
        public bool IsHideVacancy { get; set; }

        /// <summary>
        /// 剩余车位数
        /// </summary>
        public int RemainCount { get; set; }
    }

    public class GetParkIndexListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }


    public class GetParkIndexListResponse : ResponseModel<List<ParkBaseModel>>
    {

    }


    public class ParkSimpleModel
    {
        /// <summary>
        /// 是否显示车位信息
        /// </summary>
        public bool IsShowParkLocation { get; set; }

        /// <summary>
        /// 车场首页Logo
        /// </summary>
        public string ParkIndexLogo { get; set; }

        /// <summary>
        /// Logo跳转地址
        /// </summary>
        public string ParkIndexLogoHref { get; set; }

        /// <summary>
        /// 寻车跳转地址
        /// </summary>
        public string CarLocationUrl { get; set; }

        /// <summary>
        /// 是否显示引导绑车
        /// </summary>
        public bool? IsShowCarBindGuide { get; set; }

        /// <summary>
        /// 默认省市区
        /// </summary>
        public string DefaultProvince { get; set; }

        /// <summary>
        /// 是否支持港澳台
        /// </summary>
        public bool IsSupportSpecailRegion { get; set; }
    }

    public class GetParkSimpleRequest : RequestModel, ISearchKey
    {
        public long ParkID { get; set; }
        public string GetSearchKey()
        {
            return $"{ParkID}";
        }
    }

    public class GetParkSimpleResponse : ResponseModel<ParkSimpleModel>
    {

    }

}
