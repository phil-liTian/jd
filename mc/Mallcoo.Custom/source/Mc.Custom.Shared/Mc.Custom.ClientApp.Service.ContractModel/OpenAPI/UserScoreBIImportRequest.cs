using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.OpenAPI
{
    /// <summary>
    /// 保存消费数据(进BI部分)
    /// </summary>
    public class UserScoreBIImportRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// PosID
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 订单号(唯一)
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime ConsumeTime { get; set; }
        /// <summary>
        /// 是否已退单
        /// </summary>
        public bool IsReturn { get; set; }
        /// <summary>
        /// 录入BI数据
        /// </summary>
        public string BIImportData { get; set; }
    }

    /// <summary>
    /// 获取消费数据(进BI部分)
    /// </summary>
    public class UserScoreGetBIImportDataRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// PosID
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 订单号(唯一)
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime ConsumeTime { get; set; }
    }

    /// <summary>
    /// 退货退积分
    /// </summary>
    public class UserScoreReturnByBIImportDataRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 记录ID
        /// </summary>
        public long RecordID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnTradeID { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 退货时间
        /// </summary>
        public DateTime ReturnTime { get; set; }
    }

}
