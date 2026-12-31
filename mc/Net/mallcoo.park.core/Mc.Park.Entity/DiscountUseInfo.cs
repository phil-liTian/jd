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
    /// 商场权益
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DiscountUseInfo : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusiType { get; set; }

        /// <summary>
        /// 类型ID（车场：车场ID）
        /// </summary>
        public string BusiID { get; set; }

        /// <summary>
        /// 业务数据ID （车场：订单ID）
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 会员等级 - 第三方卡代码
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 核销详情列表
        /// </summary>
        public List<DeductDetail> DeductDetailList { get; set; }

        /// <summary>
        /// 回滚详情列表
        /// </summary>
        public List<RollBackDetail> RollBackDetailList { get; set; }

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
        /// 初始化
        /// </summary>
        public DiscountUseInfo()
        {
            CreateTime = DateTime.Now;
            DeductDetailList = new List<DeductDetail>();
            RollBackDetailList = new List<RollBackDetail>();
        }
    }
    /// <summary>
    /// 核销详细信息
    /// </summary>
    public class DeductDetail
    {
        /// <summary>
        /// 抵扣字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 核销ID
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 核销结果
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 核销信息，比如出错信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 核销状态（0:失败 1:成功 2:超时）
        /// </summary>
        public int DeductStates { get; set; }

        public DeductDetail()
        {
        }
    }

    public class RollBackDetail
    {
        /// <summary>
        /// 抵扣字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 回滚ID
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 回滚结果
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 回滚信息，比如出错信息
        /// </summary>
        public string Message { get; set; }

        public RollBackDetail()
        {
        }
    }
}
