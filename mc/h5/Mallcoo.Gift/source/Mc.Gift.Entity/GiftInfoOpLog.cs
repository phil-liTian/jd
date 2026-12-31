using Mc.Gift.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 礼品信息操作历史记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GiftInfoOpLog : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GID { get; set; }

        /// <summary>
        /// 操作者
        /// </summary>
        public  long OperatorID { get; set; }

        /// <summary>
        /// 操作者姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }

        // 礼品分类
        public ChangeModel GCategory { get; set; }

        // 礼品名称
        public ChangeModel GName { get; set; }

        // 礼品编码
        public ChangeModel GItemNo { get; set; }

        // 库存
        public ChangeModel GStockCount { get; set; }

        // 上线时间
        public ChangeModel GOnLineTime { get; set; }

        // 售价
        public ChangeModel GBonus { get; set; }

        // 限购设置
        public ChangeModel GLimitCount { get; set; }

        // 会员权限
        public ChangeModel GCardType { get; set; }

        // 排序权重
        public ChangeModel GRank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public ChangeModel GStatus { get; set; }

        // 售价
        public ChangeModel GPrice { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public OperType OperType { get; set; }

        // 市场价
        public ChangeModel GMarketPrice { get; set; }

        // 展示与隐藏
        public ChangeModel GShowModel { get; set; }
        #region 库存限制
        /// <summary>
        /// 库存限制
        /// </summary>
        public ChangeModel LimitStockType { get; set; }
        /// <summary>
        /// 限制数量
        /// </summary>
        public ChangeModel LimitCount { get; set; }
        /// <summary>
        /// 限制剩余库存
        /// </summary>
        public ChangeModel LimitStockCount { get; set; }
        /// <summary>
        /// 更新剩余库存的时间
        /// </summary>
        public ChangeModel UpdateLimitStockCountTime { get; set; }
        #endregion
    }

    

    /// <summary>
    /// 变更信息Model
    /// </summary>
    public class ChangeModel
    {
        /// <summary>
        /// 原值
        /// </summary>
        public string OriginValue { get; set; }

        /// <summary>
        /// 当前值
        /// </summary>
        public string CurrentValue { get; set; }
    }
}
