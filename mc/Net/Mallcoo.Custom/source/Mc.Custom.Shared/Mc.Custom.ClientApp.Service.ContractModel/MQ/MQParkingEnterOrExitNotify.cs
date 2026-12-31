using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 消息订阅 - 车辆进出场通知
    /// </summary>
    public class MQParkingEnterOrExitNotifyRequest : MQBaseRequest<MQParkingEnterOrExitNotifyData>
    {
        public override string GetSearchKey()
        {
            return $"{base.GetSearchKey()},plateNo:{Data.PlateNo}";
        }
    }
    /// <summary>
    /// 入场通知-订阅消息
    /// </summary>
    public class MQParkingEnterOrExitNotifyData : IMQMessageModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 事件发生时间点
        /// </summary>
        public string Time { get; set; }

        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 1|入场 ，2|出场
        /// </summary>
        public int Action { get; set; }

        public long GetMallID()
        {
            return MallID;
        }
        public long GetUID()
        {
            return UID;
        }
    }
}
