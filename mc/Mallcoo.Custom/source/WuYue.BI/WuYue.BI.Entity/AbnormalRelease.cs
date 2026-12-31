using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.Entity
{
    /// <summary>
    /// 异常放行明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AbnormalRelease : BaseParkInfo, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 进场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime InTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OutTime { get; set; }

        /// <summary>
        /// 停车时长(分钟)
        /// </summary>
        public int ParkingTimes { get; set; }


        /// <summary>
        /// 应收金额
        /// </summary>
        public double AccountNeed { get; set; }

        /// <summary>
        /// 实收金额
        /// </summary>
        public double AmountReceived { get; set; }

        /// <summary>
        /// 放行原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 记录日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
