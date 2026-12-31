using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    public class EnterOrExitOpenModel
    {

    }

    public class EnterOrExitOpenRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第三方车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public string InTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public string OutTime { get; set; }
        
        /// <summary>
        /// 流水号
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 入场属性1
        /// </summary>

        public string InAttr1 { get; set; }

        /// <summary>
        /// 出场属性1
        /// </summary>
        public string OutAttr1 { get; set; }

        /// <summary>
        /// 汽车品牌， 非必填（出场有值，覆盖入场值）
        /// </summary>
        public string Brand { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }
    }

    /// <summary>
    /// 入场通知-订阅消息
    /// </summary>
    public class EnterOrExitNotifyPubMsgModel : RequestModel, ISearchKey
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
        public DateTime Time { get; set; }

        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 1|入场 ，2|出场
        /// </summary>
        public int Action { get; set; }

        /// <summary>
        /// 0 | 普通 ，1|纯电 ，2|混动
        /// </summary>
        public int CarType { get; set; }

        /// <summary>
        /// 入场属性1
        /// </summary>
        public string InAttr1 { get; set; } 
        
        /// <summary>
        /// 出场属性1
        /// </summary>
        public string OutAttr1 { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class EnterInfoOpenResponse : ResponseModel<EnterOrExitOpenModel>
    {

    }
}