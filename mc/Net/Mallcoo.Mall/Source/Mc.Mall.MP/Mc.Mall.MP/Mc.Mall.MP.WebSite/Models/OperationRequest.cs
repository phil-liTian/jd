using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 运营管理入参
    /// </summary>
    public class OperationRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }
        
        /// <summary>
        /// 购买的产品
        /// </summary>
        public List<long> Product { get; set; }

        /// <summary>
        /// 签约区域ID
        /// </summary>
        public long? SignAreaID { get; set; }

        /// <summary>
        /// 运营区域
        /// </summary>
        public long? AreaID { get; set;}

        /// <summary>
        /// 服务停用时间-开始
        /// </summary>
        public DateTime? StopStartTime { get; set; }

        /// <summary>
        /// 服务停用时间-结束
        /// </summary>
        public DateTime? StopEndTime { get; set; }

        /// <summary>
        /// 项目分级ID
        /// </summary>
        public long? ProjectTypeID { get; set; }

        /// <summary>
        /// 项目能级ID
        /// </summary>
        public long? ProjectLevelID { get; set; }

        /// <summary>
        /// 流失情况
        /// </summary>
        public long? Loss { get; set; }

        /// <summary>
        /// 流失情况
        /// </summary>
        public string StrFunc { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;

    }

    public class OperationSeniorRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }
        
        /// <summary>
        /// 是否上线
        /// </summary>
        public bool? IsOnline { get; set; }

        /// <summary>
        /// 商场状态
        /// </summary>
        public Enum.Status? MallStatus { get; set; } 

        /// <summary>
        /// 关键词
        /// </summary>
        public string keywords { get; set; }

        /// <summary>
        /// 维保状态
        /// </summary>
        public MaintenanceStatus? MaintenanceStatus { get; set; }
        
        /// <summary>
        /// 维保是否紧急延期
        /// </summary>
        public bool? MaintenanceIsEmergencyDelay { get; set; }

        /// <summary>
        /// 维保区域ID
        /// </summary>
        public long? MaintenanceAreaID { get; set; }

        /// <summary>
        /// 维保续费情况
        /// </summary>
        public string MaintenanceRenewal { get; set; }
        
        /// <summary>
        /// 维保到期时间-开始
        /// </summary>
        public DateTime? MaintenanceStartTime { get; set; }

        /// <summary>
        /// 维保到期时间-结束
        /// </summary>
        public DateTime? MaintenanceEndTime { get; set; }
        
        /// <summary>
        /// 维保系统上线时间-开始
        /// </summary>
        public DateTime? MaintenanceOnlineStartTime { get; set; }

        /// <summary>
        /// 维保系统上线时间-结束
        /// </summary>
        public DateTime? MaintenanceOnlineEndTime { get; set; }

        /// <summary>
        /// 购买的产品
        /// </summary>
        public List<long> Product { get; set; }

        /// <summary>
        /// 运营区域
        /// </summary>
        public long? AreaID { get; set; }

        /// <summary>
        /// 城市片区
        /// </summary>
        public long? CityAreaID { get; set; }

        /// <summary>
        /// 服务停用时间-开始
        /// </summary>
        public DateTime? StopStartTime { get; set; }

        /// <summary>
        /// 服务停用时间-结束
        /// </summary>
        public DateTime? StopEndTime { get; set; }

        /// <summary>
        /// 项目分级ID
        /// </summary>
        public long? ProjectTypeID { get; set; }

        /// <summary>
        /// 项目能级ID
        /// </summary>
        public long? ProjectLevelID { get; set; }

        /// <summary>
        /// 流失情况
        /// </summary>
        public long? Loss { get; set; }

        /// <summary>
        /// 方法
        /// </summary>
        public string StrFunc { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;

    }
}