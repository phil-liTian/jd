using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    /// <summary>
    /// 无车进出场
    /// </summary>
    public class NoCarNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 停车场 Code
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// 进场和出场 1：进场  2：出场
        /// </summary>
        public int Type { get; set; } = 1;

        /// <summary>
        /// pk:帕克  kt：科拓  jh：济辉
        /// </summary>
        public string Supplier { get; set; } = "pk";

        /// <summary>
        /// 楼幢
        /// </summary>
        public string Building { get; set; } = "";

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardNo { get; set; }

        public string GetSearchKey()
        {
            return string.Format($"MallID:{MallID},ParkID:{ParkCode},OpenID:{OpenID}");
        }
    }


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
