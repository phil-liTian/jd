using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.ClientApp.Service.ContractModel.NoCarNotify
{
    public class NoCarNotifyResponse : ResponseModel<VirtualCarModel>
    {

    }

    public class VirtualCarModel
    {
        public long ParkID { get; set; }
        /// <summary>
        /// 停车场 id
        /// </summary>
        public string ParkCode { get; set; }
        /// <summary>
        /// 虚拟车牌
        /// </summary>
        public string Plate { get; set; }

        /// <summary>
        /// 进出场记录 id
        /// </summary>
        public long RecordID { get; set; }

        /// <summary>
        /// 进出场时间
        /// </summary>
        public DateTime RecordTime { get; set; }

        /// <summary>
        /// 是否直接放行
        /// </summary>
        public bool IsFree { get; set; } = false;

        /// <summary>
        /// 车牌类型 2：无牌车 1：有牌车
        /// </summary>
        public int LicenseType { get; set; } = 2;

        /// <summary>
        /// 是否需要登录
        /// </summary>
        public bool NeedLogin { get; set; } = false;

        /// <summary>
        /// 是否使用barcode字段
        /// </summary>
        public bool UseBarCode { get; set; } = false;
    }
}
