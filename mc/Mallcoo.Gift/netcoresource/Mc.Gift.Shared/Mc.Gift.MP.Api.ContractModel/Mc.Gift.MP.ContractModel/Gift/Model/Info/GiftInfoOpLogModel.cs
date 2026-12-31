using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class GiftInfoOpLogModel
    {
        /// <summary>
        /// 操作者
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作者姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        // 礼品分类
        public ChangeModelDto GCategory { get; set; }

        // 礼品名称
        public ChangeModelDto GName { get; set; }

        // 礼品编码
        public ChangeModelDto GItemNo { get; set; }

        // 库存
        public ChangeModelDto GStockCount { get; set; }

        // 上线时间
        public ChangeModelDto GOnLineTime { get; set; }

        // 售价
        public ChangeModelDto GBonus { get; set; }

        // 限购设置
        public ChangeModelDto GLimitCount { get; set; }

        // 会员权限
        public ChangeModelDto GCardType { get; set; }

        // 排序权重
        public ChangeModelDto GRank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public ChangeModelDto GStatus { get; set; }

        // 售价
        public ChangeModelDto GPrice { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public OperType OperType { get; set; }

        // 市场价
        public ChangeModelDto GMarketPrice { get; set; }

        // 展示与隐藏
        public ChangeModelDto GShowModel { get; set; }
    }

    /// <summary>
    /// 变更信息Model
    /// </summary>
    public class ChangeModelDto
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
