using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class CommonPlateModel
    {
        /// <summary>
        /// 默认车牌
        /// </summary>
        public string DefaultPlateNo { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public List<string> PlateNoList { get; set; }

        /// <summary>
        /// 缴费说明
        /// </summary>
        public string PayDesc { get; set; }

        /// <summary>
        /// 省市区
        /// </summary>
        public string DefaultProvince { get; set; }

        /// <summary>
        /// 广告
        /// </summary>
        public string Ad { get; set; }
    }

    //public class CommonPlateRequest : RequestModel
    //{
    //    /// <summary>
    //    /// 商场ID
    //    /// </summary>
    //    public long MallID { get; set; }

    //    /// <summary>
    //    ///  OpenId
    //    /// </summary>
    //    public string OpenId { get; set; }

    //    /// <summary>
    //    /// 车牌号
    //    /// </summary>
    //    public string PlateNo { get; set; }
    //}

    //public class CommonPlateResponse : ResponseModel<CommonPlateModel>
    //{

    //}

    public class CommonPlateListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        ///  OpenId
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 车牌号，用于添加时候
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 通过传UID的时候使用
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// UUID
        /// </summary>
        public string UUID { get; set; }
        /// <summary>
        /// 车牌输入类别
        /// </summary>
        public int CarInputType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{OpenId}_{PlateNo}";
        }
    }

    public class CommonPlateListResponse : ResponseModel<CommonPlateModel>
    {

    }
}
