
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.dingzhi
{
    /// <summary>
    /// 金茂权益使用纪录
    /// </summary>
    public class JMRightUseInfo : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 权益码
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 状态（1|未使用，0|已使用）
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 记录创建者用户名
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新用户名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 核销类型  默认0； 1：恒隆；2：丽宝, 3：荟聚 4：加购立享福利, 5：新鸿基, 6:CB 崇邦集团
        /// </summary>
        public int DiscountType { get; set; }

        /// <summary>
        /// 标识字符串
        /// </summary>
        public string Identify { get; set; }

        /// <summary>
        /// 是否排除
        /// </summary>
        public bool IsExclude { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperateName { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateExcludeTime { get; set; }

        /// <summary>
        /// 是否发送
        /// </summary>
        public bool IsSendSuc { get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        public string DiscountName { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public JMRightUseInfo()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now.Date;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 构造
        /// </summary>
        public JMRightUseInfo(long mid, long m, string plateNo)
        {
            MallID = mid;
            UID = m;
            PlateNo = plateNo;
            Status = Status.Normal;
            CreateTime = DateTime.Now.Date;
            UpdateTime = DateTime.Now;
        }
    }
}
