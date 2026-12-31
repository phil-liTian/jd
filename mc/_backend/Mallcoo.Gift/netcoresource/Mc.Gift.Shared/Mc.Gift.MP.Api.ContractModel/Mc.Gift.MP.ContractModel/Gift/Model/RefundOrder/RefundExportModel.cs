using MiniExcelLibs.Attributes;

namespace Mc.Gift.MP.ContractModel.Gift.Model.RefundOrder
{
    public class RefundExportModel
    {
        [ExcelColumnName("订单单号")]
        public string OrderNo { get; set; }
        [ExcelColumnName("退款单号")]
        public string RefundNo { get; set; }
        [ExcelColumnName("礼品编号")]
        public string GiftID { get; set; }
        [ExcelColumnName("礼品分类")]
        public string GiftCategoryName { get; set; }
        [ExcelColumnName("礼品名称")]
        public string GiftName { get; set; }
        [ExcelColumnName("用户名")]
        public string UserName { get; set; }
        [ExcelColumnName("手机号")]
        public string Mobile { get; set; }
        [ExcelColumnName("申请时间")]
        public string ApplyTime { get; set; }
        [ExcelColumnName("退款数量")]
        public string Count { get; set; }
        [ExcelColumnName("退款金额(元)")]
        public string RefundAmount { get; set; }
        [ExcelColumnName("退还积分")]
        public string RefundBonus { get; set; }
        [ExcelColumnName("退款时间")]
        public string RefundTime { get; set; }
        [ExcelColumnName("支付渠道")]
        public string PayType { get; set; }
        [ExcelColumnName("退款原因")]
        public string RefundReason { get; set; }
        [ExcelColumnName("退款方式")]
        public string RefundWay { get; set; }
        [ExcelColumnName("状态")]
        public string Status { get; set; }
    }
}
