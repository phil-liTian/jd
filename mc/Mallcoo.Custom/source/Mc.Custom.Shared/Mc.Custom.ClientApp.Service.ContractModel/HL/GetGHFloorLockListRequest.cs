using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetGHFloorLockListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ParkingId { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }

    public class GetGHGetFloorLockUpdownStateRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string RecordNo { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    public class GHFloorLockListModelResponse
    {
        public string errCode { get; set; }
        public string errMsg { get; set; }
        public string nonceStr { get; set; }
        public string timeStamp { get; set; }
        public string sign { get; set; }
        public string appId { get; set; }
        public string parkingSpaceList { get; set; }
    }

    public class GHFloorLockListModel
    {
        public int electric { get; set; }
        public string lockNum { get; set; }
        public int lockState { get; set; }
        public string outDeviceNum { get; set; }
        public int parkingId { get; set; }
        public string parkingName { get; set; }
        public int parkingState { get; set; }
        public int probeHeight { get; set; }
        public string spaceNum { get; set; }


    }



    public class GHGetFloorLockUpdownState
    {
        public string errCode { get; set; }
        public string errMsg { get; set; }
        public string nonceStr { get; set; }
        public string timeStamp { get; set; }
        public string sign { get; set; }
        public string appId { get; set; }
        public string outLiftNum { get; set; }
        public string _event { get; set; }
        public string lockState { get; set; }
        public string parkingState { get; set; }
        public string carNumber { get; set; }
        public string lockNum { get; set; }
        public string outDeviceNum { get; set; }
        public string liftTime { get; set; }
        public bool liftResult { get; set; }
    }






}
