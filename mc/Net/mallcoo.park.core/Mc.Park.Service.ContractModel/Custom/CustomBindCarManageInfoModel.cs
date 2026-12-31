using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class CustomBindCarModel
    {
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PlateNoColor { get; set; }

        /// <summary>
        /// 动力类型
        /// </summary>
        public string PowerType { get; set; }

        /// <summary>
        /// 车辆所属
        /// </summary>
        public string Ownership { get; set; }

        /// <summary>
        /// ETC开通情况 0 未开通  1 已开通
        /// </summary>
        public int ETCStatus { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string Tel { get; set; }
    }

    public class CustomBindCarManageInfoModel
    {
        /// <summary>
        /// 用户绑车信息
        /// </summary>
        public List<CustomBindCarModel> BindCarInfo { get; set; }

        /// <summary>
        /// 绑车数量
        /// </summary>
        public int BindCarNumber { get; set; }

        /// <summary>
        /// 车牌绑定配置
        /// </summary>
        public CustomBindCarSettingModel BindCarSetting { get; set; }

        public long UID { get; set; }
    }

    public class CustomBindCarSettingModel
    {
        /// <summary>
        /// 绑车数量
        /// </summary>
        public int BindCarNumber { get; set; }

        /// <summary>
        /// 已绑数量
        /// </summary>
        public int BindCarCount { get; set; }
    }

    public class CustomBindCarManageInfoRequest : RequestModel, ISearchKey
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
        

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{PlateNo}";
        }
        
    }

    public class CustomBindCarManageInfoResponse : ResponseModel<CustomBindCarManageInfoModel>
    {

    }

    public class CustomBindCarResponse : ResponseModel<CustomBindCarModel>
    {

    }

    public class CustomBindCarRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long ParkID { get; set; }

        public long UID { get; set; }

        public string PlateNo { get; set; }

        public string PlateNoColor { get; set; }

        public string PowerType { get; set; }

        public string Ownership { get; set; }

        public int ETCStatus { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        public string BindTime { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public int OperateType { get; set; }


        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{UID}_{PlateNo}";
        }
    }

}
