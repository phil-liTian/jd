using Mc.ClientUser.Enum;
using System;

namespace Mc.ClientUser.ViewModel
{
    /// <summary>
    /// 消费积分核查导出查询条件（MpExportBusTask BusinessType=7 FilterExp 反序列化依赖，字段名须与 ConsumeBonusCheckExportRequest 过滤字段一致）
    /// </summary>
    public class SearchConsumeBonusCheckViewModel
    {
        public long MallID { get; set; }
        public ConsumeBonusCheckStatus? CheckStatus { get; set; }
        public ConsBonusOrigin? ConsBonusOrigin { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 会员ID筛选（与列表检索一致，导出数据范围须与列表所见一致）
        /// </summary>
        public long UserID { get; set; }
        public string TradeSerialNo { get; set; }
        public string ShopName { get; set; }
        public long ShopID { get; set; }
        public DateTime? TradeTimeStart { get; set; }
        public DateTime? TradeTimeEnd { get; set; }
        public DateTime? CreateTimeStart { get; set; }
        public DateTime? CreateTimeEnd { get; set; }
        public bool ProcessingOnly { get; set; }
        public long Count { get; set; }
    }
}
