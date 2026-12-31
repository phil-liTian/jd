using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity._201704
{
    /// <summary>
    /// 大POS盒子扫描积分记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PosPointsRecord : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Money { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseTime { get; set; }

        /// <summary>
        /// 流水号
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// Pos盒子唯一ID
        /// </summary>
        public string POSID { get; set; }

        #region 用户相关信息

        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string WXOpenID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long CardTypeID { get; set; }

        #endregion

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Points { get; set; }

        /// <summary>
        /// 积分增加状态
        /// </summary>
        public int PointsState { get; set; }

        /// <summary>
        /// 二维码唯一ID集合
        /// </summary>
        public List<string> QRIDList { get; set; }

        /// <summary>
        /// 唯一值验证字段
        /// </summary>
        public string Only { get; set; }

        /// <summary>
        /// 是否锁定当前数据（true：表示已经被锁住）
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 锁创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public PosPointsRecord()
        {
            QRIDList = new List<string>();
        }
    }
}
