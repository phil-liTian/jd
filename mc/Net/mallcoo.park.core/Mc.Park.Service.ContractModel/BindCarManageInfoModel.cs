using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class AuthInfo
    {
        public AuthChannel Auth { get; set; }

        public string Name { get; set; }

        public string DiscountDesc { get; set; }
    }

    public class BindCarManageInfoModel
    {
        /// <summary>
        /// 商场免密渠道配置信息
        /// </summary>
        public List<AuthInfo> AuthInfos { get; set; }

        /// <summary>
        /// 用户绑车信息
        /// </summary>
        public List<BindCarModel> BindCarInfo { get; set; }

        /// <summary>
        /// 商场是否支持免密
        /// </summary>
        public bool IsSupportNoPwdPay { get; set; }

        /// <summary>
        /// 商场认证渠道
        /// </summary>
        public List<AuthChannel> AuthChannels { get; set; }

        /// <summary>
        /// 绑车数量
        /// </summary>
        public int BindCarNumber { get; set; }
        #region

        /// <summary>
        /// 用户允许使用的抵扣（适用于线下环境）
        /// </summary>
        public List<DeductionType> UserAllowDeductionTypes { get; set; }

        /// <summary>
        /// 商场配置的抵扣（适用于线下环境）
        /// </summary>
        public List<DeductionType> OfflineDeductionTypes { get; set; }

        /// <summary>
        /// 允许使用的抵扣（商场配置和用户配置的并集）
        /// </summary>
        public List<DeductionType> AllowDeductionTypes { get; set; }

        #endregion

        /// <summary>
        /// 用户允许使用的抵扣（适用于线下环境）
        /// </summary>
        public List<string> UserOrderRecord { get; set; }

        /// <summary>
        ///  商场配置的抵扣（适用于线下环境）
        /// </summary>
        public List<string> OfflineOrderRecord { get; set; }

        /// <summary>
        /// 允许使用的抵扣（商场配置和用户配置的并集）
        /// </summary>
        public List<string> AllowOrderRecord { get; set; }

        /// <summary>
        /// 车牌绑定配置
        /// </summary>
        public BindCarSettingModel BindCarSetting { get; set; }

        /// <summary>
        /// 是否支持权益支付
        /// </summary>
        public bool IsSupportRightsPay { get; set; }


        /// <summary>
        /// WeixinPath
        /// </summary>
        public string WeixinPath { get; set; }

        public long UID { get; set; }
    }

    public class BindCarManageInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }


        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 是否需要进行代扣查询
        /// </summary>
        public bool needQueryState { get; set; }

        /// <summary>
        /// 是否小程序环境
        /// </summary>
        public bool isWXApp { get; set; } = false;

        /// <summary>
        /// 小程序appid
        /// </summary>
        public string wxappID { get; set; }

        /// <summary>
        /// Openid是否要换成公众号Openid
        /// </summary>
        public bool isConvOpenId { get; set; }

        public string subOpenId { get; set; }

        public int auth { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{PlateNo}_{OpenId}";
        }
        ///// <summary>
        ///// 用户ID
        ///// </summary>
        //public long UID { get; set; }
    }

    public class BindCarManageInfoResponse : ResponseModel<BindCarManageInfoModel>
    {

    }
}
