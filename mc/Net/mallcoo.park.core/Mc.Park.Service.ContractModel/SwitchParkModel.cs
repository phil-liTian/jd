using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class SwitchParkModel
    {
        /// <summary>
        /// 是否支持免密支付
        /// </summary>
        public bool IsSupportNoPwdPay { get; set; }

        /// <summary>
        /// 认证渠道集合
        /// </summary>
        public List<AuthChannel> AuthChannels { get; set; }

        public List<CarListViewModel> CarList { get; set; }

        public List<string> PlateNoList { get; set; }


        public string DefaultProvince { get; set; }

        public bool IsShowParkLocation { get; set; }

        public string CarLocationUrl { get; set; }

        public bool isShowCardBind { get; set; }

        public string ParkIndexLogo { get; set; }
        public string ParkIndexLogoHref { get; set; }  
        public bool IsSupportSpecailRegion { get; set; }
    }

    public class CarListViewModel
    {

        public long ParkID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车辆状态(0:未入场/已出场，1：已入场)
        /// </summary>
        public int CarStatus { get; set; }

        /// <summary>
        /// 授权渠道
        /// </summary>
        public AuthChannel AuthChannel { get; set; }

        public bool IsShowCarSpace { get; set; }

        public string CarSpace { get; set; }

        /// <summary>
        /// 车牌输入类别  0  标准， 1  港澳台支持
        /// </summary>
        public int CarInputType { get; set; }
    }


    public class GetSwitchParkRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long PID { get; set; }

        public long UID { get; set; }

        public string OpenID { get; set; }

        public string UUID { get; set; }

        public int CarInputType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PID}_{UID}";
        }
    }

    public class GetSwitchParkResponse : ResponseModel<SwitchParkModel>
    {

    }
}
