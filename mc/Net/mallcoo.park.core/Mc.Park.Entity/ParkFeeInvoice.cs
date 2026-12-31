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
    /// 停车费发票
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkFeeInvoice : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }    
        
        ///// <summary>
        ///// 停车场ID
        ///// </summary>
        //public long ParkID { get; set; }

        ///// <summary>
        ///// 停车场名称
        ///// </summary>
        //public string ParkName { get; set; }

        /// <summary>
        /// 订单ID 列表
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 订单编号 列表
        /// </summary>
        public List<string> OrderNos { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 发票金额(分)
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 是否领取过发票
        /// </summary>
        public bool IsGetInvoice { get; set; }

        /// <summary>
        /// 申请人UUID
        /// </summary>
        public string ApplyUUID { get; set; }

        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplicantID { get; set; }

        /// <summary>
        /// 申请人手机号
        /// </summary>
        public string ApplicantMobile { get; set; }

        /// <summary>
        /// 申请人卡号
        /// </summary>
        public string ApplicantCardNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 拿发票时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? GetInvoiceTime { get; set; }

        /// <summary>
        /// 经办人id
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>
        public string Operator { get; set; }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public ParkFeeInvoice()
        {
            CreateTime = DateTime.Now;
            IsGetInvoice = false;
        }
    }
}
