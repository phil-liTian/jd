using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using Newtonsoft.Json.Converters;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        /// <summary>
        /// 
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }

        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "d")]
        public override TData Data { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public ResponseModel()
        {
            Code = 1;
            // Header = new Raven.Rpc.IContractModel.Header();
        }
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class RequestModel : Raven.Rpc.IContractModel.RequestModel
    {
        public RequestModel()
        {
            Header = new Raven.Rpc.IContractModel.Header();
        }
        /// <summary>
        /// 项目类型
        /// </summary>
        //[DataMember(Name = "PT")]
        //public long ProjectType { get; set; }
    }

    #region 消费相关

    public class RequestModelConsume : Raven.Rpc.IContractModel.RequestModel
    {
        public RequestModelConsume()
        {
            Header = new Raven.Rpc.IContractModel.Header();
        }
        /// <summary>
        /// 强流水号方式【选填】
        /// </summary>
        public SerialNumberStrong SerialNumberStrong { get; set; }
        /// <summary>
        /// 弱流水号方式【选填】
        /// </summary>
        public SerialNumberWeak SerialNumberWeak { get; set; }

    }
    public class SerialNumberStrong
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID【选填】
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方商户编号【选填】
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 交易单号【必填】
        /// </summary>
        public string TradeNo { get; set; }
    }
    public class SerialNumberWeak
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID【选填】
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方商户编号【选填】
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 消费金额【必填】
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 交易时间【必填】
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        ///设备ID【选填】
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
    }

    #endregion
    /// <summary>
    ///时间序列化设置
    /// </summary>
    public class SimpleDateFormatConvertor : IsoDateTimeConverter
    {
        public SimpleDateFormatConvertor()
        {
            base.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    //public interface IKey
    //{
    //    string GetKey();
    //}
}
