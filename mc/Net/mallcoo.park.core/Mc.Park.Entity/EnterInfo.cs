
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 出入场记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class EnterInfo : IEntity<string>
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷车场唯一标识
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 停车场场系统车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 第三方支付中车场ID
        /// </summary>
        public string OutParkID { get; set; }

        /// <summary>
        /// 全局车辆流水号
        /// </summary>
        public string GlobalSerialNumber { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime InTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OutTime { get; set; }

        /// <summary>
        /// 车辆状态(0:未入场/已出场，1：已入场)
        /// </summary>
        public int CarStatus { get; set; }

        /// <summary>
        /// 授权渠道(0:无，1：支付宝)
        /// </summary>
        public AuthChannel AuthChannel { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OutUpdateTime { get; set; }

        /// <summary>
        /// 交易id add by wulefu 2018-03-15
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
        /// 汽车品牌,非必填
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// 第三方入场标识
        /// </summary>
        public string ThirdID { get; set; }

        /// <summary>
        /// 授权渠道详情
        /// </summary>
        public List<AuthDetail> AuthDetail { get; set; }

        /// <summary>
        /// 车辆流水号核销状态
        /// </summary>
        public VerifyStatus verifyStatus { get; set; }

        /// <summary>
        /// 核销更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? VSUpdateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public EnterInfo()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="parkCode"></param>
        /// <param name="outParkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="inTime"></param>
        /// <param name="authChannel"></param>
        /// <param name="updateTime"></param>
        /// <param name="tradeID"></param>
        /// <param name="inAttr1"></param>
        /// <param name="brand"></param>
        public EnterInfo(long mallID, long parkID, string parkCode, string outParkID, string plateNo, DateTime inTime, AuthChannel authChannel
            , DateTime updateTime,string tradeID = "",string inAttr1 = "", string brand = "")
        {
            MallID = mallID;
            ParkID = parkID;
            ParkCode = parkCode;
            OutParkID = outParkID;
            PlateNo = plateNo;
            InTime = inTime;
            AuthChannel = authChannel;
            CarStatus = 1;
            CreateTime = DateTime.Now;
            UpdateTime = updateTime;
            TradeID = tradeID;
            InAttr1 = inAttr1;
            Brand = brand;
            verifyStatus = VerifyStatus.NotVerify;
        }
    }

    /// <summary>
    /// 授权详情
    /// </summary>
    public class AuthDetail
    {
        /// <summary>
        /// 授权渠道(0:无，1：支付宝)
        /// </summary>
        public AuthChannel AuthChannel { get; set; }

        /// <summary>
        /// 第三方入场标识
        /// </summary>
        public string ThirdID { get; set; }

    }
}
