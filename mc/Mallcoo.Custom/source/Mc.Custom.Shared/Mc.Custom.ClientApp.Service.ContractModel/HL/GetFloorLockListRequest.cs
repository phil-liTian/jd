using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetFloorLockListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        public string LockMac { get; set; }
        public string LockName { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }



        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    public class FloorLockListModelResponse : ResponseModel<List<FloorLockListModel>>
    {

    }

    public class FloorLockListModel
    {

        /// <summary>
        /// id
        /// </summary>
        public string id { get; set; }
        /// <summary>
        ///地锁名称
        /// </summary>
        public string name { get; set; }
        public int code { get; set; }
        /// <summary>
        /// 升降状态 1:降 0:升 2:0-90度 3:90-180度 0x88: 运动状态
        /// </summary>
        public int upDownState { get; set; }
        /// <summary>
        /// 蜂鸣器状态 0:关 1:开
        /// </summary>
        public int buzzerState { get; set; }
        /// <summary>
        /// 有⽆车状态 0:⽆车 1:有车 2:有车和⽆车变化中 3:未知
        /// </summary>
        public int csbState { get; set; }
        /// <summary>
        /// 电量等级 0-3 0:不⾜ 3:满
        /// </summary>
        public int eleState { get; set; }
        /// <summary>
        /// 在线状态 0:离线 1:在线
        /// </summary>
        public int onlineState { get; set; }
        public string mac { get; set; }
        public string gatewayId { get; set; }

        public int rank { get; set; }


    }


    public class FloorLockLiftRecordResponse : ResponseModel<List<FloorLockLiftRecordModel>>
    {

    }

    public class FloorLockLiftRecordModel
    {

        /// <summary>
        /// 记录ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }

        /// <summary>
        /// 地锁名称
        /// </summary>
        public string LockName { get; set; }

        /// <summary>
        /// 记录状态 1：降锁成功 2:降锁失败
        /// </summary>
        public int State { get; set; }

        public DateTime CreateTime { get; set; }

    }



}
