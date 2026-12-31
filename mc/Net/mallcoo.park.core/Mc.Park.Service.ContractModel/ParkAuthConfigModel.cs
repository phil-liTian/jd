using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class ParkAuthConfigModel
    {
        /// <summary>
        /// 商场免密渠道配置信息
        /// </summary>
        public List<AuthInfo> AuthInfos { get; set; }

        /// <summary>
        /// 是否支持免密支付
        /// </summary>
        public bool IsSupportNoPwdPay { get; set; }

        /// <summary>
        /// 认证渠道集合
        /// </summary>
        public List<AuthChannel> AuthChannels { get; set; }
        
        /// <summary>
        /// 是否支持权益支付
        /// </summary>
        public bool IsSupportRightsPay { get; set; }
        /// <summary>
        /// 车场ParikID集合
        /// </summary>
        public List<long> pidList { get; set; }
        /// <summary>
        /// 是否支持港澳台
        /// </summary>
        public bool IsSupportSpecailRegion { get; set; }
    }

    public class ParkAuthConfigRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long ParkID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}";
        }
    }

    public class ParkAuthConfigResponse : ResponseModel<ParkAuthConfigModel>
    {

    }

    public class ParkAuthConfigSimpleModel
    {
        /// <summary>
        /// 是否支持免密支付
        /// </summary>
        public bool IsSupportNoPwdPay { get; set; }

        /// <summary>
        /// 认证渠道集合
        /// </summary>
        public List<AuthChannel> AuthChannels { get; set; }

        /// <summary>
        /// 是否支持权益支付
        /// </summary>
        public bool IsSupportRightsPay { get; set; }

    }

    public class ParkAuthConfigSimpleRespose : ResponseModel<ParkAuthConfigSimpleModel> { }

}
