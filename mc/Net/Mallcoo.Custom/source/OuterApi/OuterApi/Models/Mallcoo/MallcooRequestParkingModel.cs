using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models
{
    /// <summary>
    /// 请求猫酷接口数据类
    /// </summary>
    public abstract class MallcooRequestParkingModel : RequestModel
    {
        /// <summary>
        /// 车厂编号
        /// </summary>
        public string ParkCode { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        [JsonProperty(PropertyName = "TradeID", NullValueHandling = NullValueHandling.Ignore)]
        /// <summary>
        /// 车辆一次进出场的唯一编号
        /// </summary>
        public string TradeID { get; set; }

        public MallcooRequestParkingModel() { }
        /// <summary>
        /// 赋值
        /// </summary>
        /// <param name="parkCode">车场编号</param>
        /// <param name="plateNo">车牌</param>
        /// <param name="time">出/入场时间</param>
        /// <param name="TradeID">车辆一次进出场的唯一编号</param>
        public abstract void SetData(string parkCode, string plateNo, string time, string TradeID, Header header);
    }
    /// <summary>
    /// 猫酷入场接口数据
    /// </summary>
    public class MallcooRequestParkingEnterModel : MallcooRequestParkingModel, ILogModel
    {
        /// <summary>
        /// 入场时间
        /// </summary>
        public string InTime { get; set; }

        public string GetLogTitle()
        {
            return "猫酷开放平台车辆入场接口数据";
        }

        public override void SetData(string parkCode, string plateNo, string time, string tradeID, Header header)
        {
            ParkCode = parkCode;
            PlateNo = HttpUtility.UrlEncode(plateNo.Replace(" ", ""), System.Text.Encoding.UTF8);
            InTime = time;
            if (string.IsNullOrEmpty(tradeID))
            {
                TradeID = null;
            }
            else
            {
                TradeID = tradeID;
            }
            Header = header;
        }

    }
    /// <summary>
    /// 猫酷出场接口数据
    /// </summary>
    public class MallcooRequestParkingExitModel : MallcooRequestParkingModel, ILogModel
    {
        /// <summary>
        /// 出场时间
        /// </summary>
        public string OutTime { get; set; }

        public string GetLogTitle()
        {
            return "猫酷开放平台车辆出场接口数据";
        }

        public override void SetData(string parkCode, string plateNo, string time, string tradeID, Header header)
        {
            ParkCode = parkCode;
            PlateNo = HttpUtility.UrlEncode(plateNo.Replace(" ", ""), System.Text.Encoding.UTF8);
            OutTime = time;
            if (string.IsNullOrEmpty(tradeID))
            {
                TradeID = null;
            }
            else
            {
                TradeID = tradeID;
            }
            Header = header;
        }

    }
}