using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace OuterApi.Models.HengLong
{

    public class HengLongFloorLockRequest
    {

        /// <summary>
        /// 请求AppID
        /// </summary>
        [APISign("appId")]
        public string AppID { get; set; }

        /// <summary>
        /// 通知事件
        /// </summary>
        [APISign("event")]
        public string Event { get; set; }

        /// <summary>
        /// 地锁状态
        /// </summary>
        [APISign("lockState")]
        public string LockState { get; set; }

        /// <summary>
        /// 车位状态
        /// </summary>
        [APISign("parkingState")]
        public string ParkingState { get; set; }


        /// <summary>
        /// 车牌号
        /// </summary>
        [APISign("carNumber")]
        public string CarNumber { get; set; }


        /// <summary>
        /// 地锁编号
        /// </summary>
        [APISign("lockNum")]
        public string LockNum { get; set; }


        /// <summary>
        /// 商户设备编号（枪编号）
        /// </summary>
        [APISign("outDeviceNum")]
        public string OutDeviceNum { get; set; }


        /// <summary>
        /// 是否商户降锁
        /// </summary>
        [APISign("isOutLift")]
        public string IsOutLift { get; set; }


        /// <summary>
        /// 商户升降锁编号
        /// </summary>
        [APISign("outLiftNum")]
        public string OutLiftNum { get; set; }


        /// <summary>
        /// 地锁升降时间
        /// </summary>
        [APISign("liftTime")]
        public string LiftTime { get; set; }


        /// <summary>
        /// 时间戳
        /// </summary>
        [APISign("timeStamp")]
        public string Timestamp { get; set; }

        /// <summary>
        /// 随机字符串
        /// </summary>
        [APISign("nonceStr")]
        public string NonceStr { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        [IgnoreAPISign]
        public string Sign { get; set; }

        public virtual bool CheckSign(string appSecret)
        {
            //基础签名参数验证
            if (string.IsNullOrEmpty(AppID) || string.IsNullOrEmpty(Timestamp) || string.IsNullOrEmpty(Sign))
            {
                return false;
            }

            //            //时间戳验证 十分钟有效
            //            long timestamp;
            //            long.TryParse(Timestamp, out timestamp);
            //            timestamp = Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - timestamp);
            //            if (timestamp > 600)
            //            {
            //#if !DEBUG
            //                return false;
            //#endif
            //            }

            //验证签名结果
            var sign = Util.SignHelper.GHHengLongSign(this, appSecret).ToUpper();
            if (sign.Equals(Sign, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }


            return false;
        }
    }
}