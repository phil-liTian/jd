using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class BindCarModel
    {
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 授权渠道
        /// </summary>
        public AuthChannel AuthChannel { get; set; }

        /// <summary>
        /// 授权渠道
        /// </summary>
        public List<AuthChannel> AuthChannelList { get; set; }

        /// <summary>
        /// 车牌输入类别  0  标准， 1  港澳台支持
        /// </summary>
        public int CarInputType { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string Tel { get; set; }
    }

    public class GetBindCarRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long UID { get; set; }

        public long ParkID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{ParkID}";
        }
    }

    public class GetBindCarResponse : ResponseModel<List<BindCarModel>>
    {

    }

    public class BindCarRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long ParkID { get; set; }

        public long UID { get; set; }

        public string PlateNo { get; set; }

        public string OpenId { get; set; }

        public string AuthApplyId { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        public string BindTime { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public int OperateType { get; set; }

        /// <summary>
        /// 车牌输入类别  0  标准， 1  港澳台支持
        /// </summary>
        public int CarInputType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{UID}_{PlateNo}_{OpenId}";
        }
    }

    /// <summary>
    /// 绑车牌-订阅消息
    /// </summary>
    public class BindCarPubMsgModel : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 事件发生时间点
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 1|车牌绑定，2|车牌解绑
        /// </summary>
        public int Action { get; set; }

        /// <summary>
        /// 0 | 普通 ，1|纯电 ，2|混动
        /// </summary>
        public int CarType { get; set; }

        /// <summary>
        /// 车牌输入类别  0  标准， 1  港澳台支持
        /// </summary>
        public int CarInputType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}_{UID}_{Action}";
        }
    }

    public class BindCarResponse : ResponseModel<BindCarModel>
    {

    }

    public class UnBindCarRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long UID { get; set; }

        public string PlateNo { get; set; }

        public int carInputType { get; set; }

        public int unbindType { get; set; } = 1;

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}_{UID}";
        }
    }

    public class UnBindCarResponse : ResponseModel
    {

    }


    public class GetUserInfoByPlateNoRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        
        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }
    }
    public class UserInfoByPlateNoModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string UserName { get; set; }

        public string CardNo { get; set; }

        public string Phone { get; set; }
    }

    public class GetUserInfoByPlateNoResponse : ResponseModel<UserInfoByPlateNoModel>
    {

    }
}
