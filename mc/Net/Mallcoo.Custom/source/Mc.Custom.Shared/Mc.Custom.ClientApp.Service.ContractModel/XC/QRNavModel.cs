using Mc.Custom.Enum.XC;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{

    public class QRNavigatorConfigRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }

        //
        // 摘要:
        //      楼层ID
        public long FloorID { get; set; }
        public string FloorName { get; set; }
        public string DoorNo { get; set; }

        public int BizType { get; set; }
        public string BizID { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }


    /// <summary>
    /// 报名配置返回参数
    /// </summary>
    public class QRNavigatorConfigResponse : ResponseModel<QRNavModel>
    {

    }

    public class QRNavModel
    {
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        /// <summary>
        /// 找车
        /// </summary>
        public bool IsShowPark { get; set; }
        /// <summary>
        /// 找店
        /// </summary>
        public bool IsShowShop { get; set; }
        /// <summary>
        /// 地图导航
        /// </summary>
        public bool IsShowNav { get; set; }
        /// <summary>
        /// 停车缴费
        /// </summary>
        public bool IsShowParkPay { get; set; }
        /// <summary>
        /// 停车缴费地址
        /// </summary>
        public string ParkPayURL { get; set; }
        /// <summary>
        /// 记录缓存时间
        /// </summary>
        public string CacheDay { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Describe { get; set; }
        /// <summary>
        /// 描述标题
        /// </summary>
        public string DesTitle { get; set; }

    }

    public class MallMapBiz
    {
        public long errorCode { get; set; }
        public MallMapBizModel data { get; set; }
    }
    public class MallMapBizModel
    {
        //
        // 摘要:
        //     商场ID
        public long bid { get; set; }
        /// <summary>
        /// 楼层数
        /// </summary>
        public int floorCount { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 楼层铺位列表
        /// </summary>
        public List<FloorBizInfo> floorList { get; set; }
    }

    public class FloorBizInfo
    {
        public List<BizInfo> bizList { get; set; }
    }

    /// <summary>
    /// 报名配置返回参数
    /// </summary>
    public class BizInfoResponse : ResponseModel<BizInfo>
    {

    }
    public class BizInfo
    {
        /// <summary>
        /// 铺位ID
        /// </summary>
        public long bizId { get; set; }
        /// <summary>
        /// 铺位类型
        /// </summary>
        public long bizType { get; set; }      

        public long floorId { get; set; }

        public string floorName { get; set; }
        public string doorNo { get; set; }
        /// <summary>
        /// 所在地图区域ID
        /// </summary>
        public string mapAreaId { get; set; }
        /// <summary>
        /// name
        /// </summary>
        public string name { get; set; }

        public float dx { get; set; }
        public float dy { get; set; }

    }
}
