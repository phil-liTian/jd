using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Service.ContractModel.MPAPI
{
    #region 拍照积分快捷回复
    public class QuickReplyListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class QuickReplyListResponse : ResponseModel<QuickReplyListCModel>
    {
    }

    public class QuickReplyListCModel
    {
        /// <summary>
        /// 快捷回复列表
        /// </summary>
        public List<QuickReply> List { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount { get; set; }
    }

    public class QuickReplySaveRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主键ID，0=新增
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 回复类型
        /// </summary>
        public string ReplyType { get; set; }

        /// <summary>
        /// 回复内容
        /// </summary>
        public string ReplyContent { get; set; }
    }

    public class QuickReplyDelRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }
    }

    public class QuickReplyCheckExistRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主键ID（判重时排除自身）
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 回复类型
        /// </summary>
        public string ReplyType { get; set; }
    }
    #endregion

    #region 小票模板/积分作废原因
    public class ShopReceiptTemplateGetRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }
    }

    public class ShopReceiptTemplateGetResponse : ResponseModel<ShopReceiptTemplateGetCModel>
    {
    }

    public class ShopReceiptTemplateGetCModel
    {
        /// <summary>
        /// 是否已配置模板（false=店铺未配置模板，放行不验真）
        /// </summary>
        public bool HasTemplate { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商家编号（冗余自Shop.ShopCode）
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 是否商场小票（true=商场统一收银，需POS验真）
        /// </summary>
        public bool IsMallReceipt { get; set; }

        /// <summary>
        /// 对内模板图片
        /// </summary>
        public string InnerTemplatePhoto { get; set; }

        /// <summary>
        /// 对内说明
        /// </summary>
        public string InnerRemark { get; set; }

        /// <summary>
        /// 对客模板图片
        /// </summary>
        public string CustomerTemplatePhoto { get; set; }

        /// <summary>
        /// 对客说明/积分说明
        /// </summary>
        public string CustomerRemark { get; set; }
    }

    public class DiscardReasonListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class DiscardReasonListResponse : ResponseModel<DiscardReasonListCModel>
    {
    }

    public class DiscardReasonListCModel
    {
        /// <summary>
        /// 仅支持选择作废原因
        /// </summary>
        public bool OnlySelectReason { get; set; }

        /// <summary>
        /// 作废原因全集（含 IsEnable=false 项，由调用方按 IsEnable 过滤）
        /// </summary>
        public List<BonusDiscardReasonItem> ReasonList { get; set; }
    }
    #endregion

    #region 客服台积分
    public class CsTicketBonusListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public DateTime? ApplyTimeStart { get; set; }
        public DateTime? ApplyTimeEnd { get; set; }
        public PosTicketBonusStatus? Status { get; set; }
        public int? VerifyErrCode { get; set; }
        public bool? IsAIReceiptDiscern { get; set; }
        public Enum.PayType? PayType { get; set; }
        public List<Enum.PayType> ConsumePayList { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    public class CsTicketBonusListResponse : ResponseModel<CsTicketBonusListCModel>
    {
    }

    public class CsTicketBonusListCModel
    {
        public List<CsTicketBonus> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public long TotalCount { get; set; }
        public bool IsOpenCsTicketBonusReceiptDiscern { get; set; }
    }

    public class CsTicketBonusExportRequest : RequestModel
    {
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public DateTime? ApplyTimeStart { get; set; }
        public DateTime? ApplyTimeEnd { get; set; }
        public PosTicketBonusStatus? Status { get; set; }
        public int? VerifyErrCode { get; set; }
        public bool? IsAIReceiptDiscern { get; set; }
        public Enum.PayType? PayType { get; set; }
        public List<Enum.PayType> ConsumePayList { get; set; }
        /// <summary>
        /// 是否开启客服台小票识别(与List壳聚合值一致,导出执行器按此决定是否输出「是否为AI小票识别」列)
        /// </summary>
        public int IsOpenCsTicketBonusReceiptDiscern { get; set; }
        public long ExportCount { get; set; } = 200000;
    }

    public class CsTicketBonusExportResponse : ResponseModel<CsTicketBonusExportCModel>
    {
    }

    public class CsTicketBonusExportCModel
    {
        public long ExportExcelID { get; set; }
    }

    public class CsTicketBonusEditRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class CsTicketBonusEditResponse : ResponseModel<CsTicketBonusEditCModel>
    {
    }

    public class CsTicketBonusEditCModel
    {
        public CsTicketBonus Model { get; set; }
        public bool IsOpenCsTicketBonusReceiptDiscern { get; set; }
        public bool IsGetUserBonusHistory { get; set; }
        public bool IsCsTicketBonusAboveAmountUploadImage { get; set; }
        public double CsTicketBonusAboveAmount { get; set; }
        public double ConsumeAmountRemind { get; set; }
        public bool AmountSupportForeign { get; set; }
        /// <summary>商场是否启用 POS 销售验真（总开关）</summary>
        public bool PosSalesVerifyEnabled { get; set; }
        public List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem> ExchangeRateItems { get; set; }
        public string CurrentUser { get; set; }
    }

    public class CsTicketBonusDetailRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class CsTicketBonusDetailResponse : ResponseModel<CsTicketBonusDetailCModel>
    {
    }

    public class CsTicketBonusDetailCModel
    {
        public CsTicketBonus Model { get; set; }
        public bool AmountSupportForeign { get; set; }
        /// <summary>商场是否启用 POS 销售验真（总开关）</summary>
        public bool PosSalesVerifyEnabled { get; set; }
        public List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem> ExchangeRateItems { get; set; }
        public string CurrentUser { get; set; }
    }

    public class CsTicketBonusDoEditRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        public string CardNoMobile { get; set; }
        public string CheckCode { get; set; }
        public long? ShopID { get; set; }
        public string ShopName { get; set; }
        public double? Amount { get; set; }
        public DateTime? TradeTime { get; set; }
        public string SerialNo { get; set; }
        public string DeviceID { get; set; }
        public string Desc { get; set; }
        public string OpDesc { get; set; }
        public Enum.PayType PayType { get; set; }
        public double OrderTotalAmount { get; set; }
        public double PromotionTotalAmount { get; set; }
        public List<ConsumePayModel> ConsumePayList { get; set; }
        public List<ConsumePromotionModel> ConsumePromotionList { get; set; }
        public string CsTicketPhoto { get; set; }
        public List<string> CsTicketPhotoList { get; set; }
        public Currency? Currency { get; set; }
        public double CurrencyAmount { get; set; }
        public bool ForceSubmit { get; set; }
    }

    public class CsTicketBonusDoEditResponse : ResponseModel<CsTicketBonusDoEditCModel>
    {
    }

    public class CsTicketBonusDoEditCModel
    {
        public int ConsumeCode { get; set; }
        public string Reason { get; set; }
        public string Approver { get; set; }
        public DateTime? ApproverTime { get; set; }
    }

    public class CsTicketBonusReSubmitRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class CsTicketBonusReSubmitResponse : ResponseModel<CsTicketBonusDoEditCModel>
    {
    }

    public class CsTicketBonusBatchReSubmitRequest : RequestModel
    {
        public long MallID { get; set; }
        public List<long> IDList { get; set; }
    }

    public class CsTicketBonusBatchReSubmitResponse : ResponseModel<BatchResultCModel>
    {
    }

    public class BatchResultCModel
    {
        public int Type { get; set; }
        public int SuccessCount { get; set; }
        public int ErrCount { get; set; }
        /// <summary>
        /// 本人猫管家录入、已跳过不处理的条数
        /// </summary>
        public int SkipCount { get; set; }
    }

    public class CsTicketBonusExtSaveRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        public string OpDesc { get; set; }
    }

    public class CsConsumeBonusCheckRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        public string CardNoMobile { get; set; }
        public long? ShopID { get; set; }
        public double Amount { get; set; }
        public DateTime? TradeTime { get; set; }
        public string SerialNo { get; set; }
        public string DeviceID { get; set; }
        public string Desc { get; set; }
        public Enum.PayType PayType { get; set; }
        public double OrderTotalAmount { get; set; }
        public double PromotionTotalAmount { get; set; }
        public List<ConsumePayModel> ConsumePayList { get; set; }
        public List<ConsumePromotionModel> ConsumePromotionList { get; set; }
        public List<string> CsTicketPhotoList { get; set; }
    }

    public class CsConsumeBonusCheckResponse : ResponseModel<CsConsumeBonusCheckCModel>
    {
    }

    public class CsConsumeBonusCheckCModel
    {
        public int CheckCode { get; set; }
        public string CheckMsg { get; set; }
        public double Bonus { get; set; }
    }

    public class ShopSearchRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Name { get; set; }
    }

    public class ShopSearchResponse : ResponseModel<ShopSearchCModel>
    {
    }

    public class ShopSearchCModel
    {
        public List<ShopSearchItemCModel> List { get; set; }
        public long Total { get; set; }
    }

    public class ShopSearchItemCModel
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string ShopCode { get; set; }
        public string Logo { get; set; }
        /// <summary>
        /// 是否参与积分(NotPosTicketBonusShopList 配置的商户为 false)
        /// </summary>
        public bool IsBonusShop { get; set; }
        /// <summary>
        /// 是否强单号商户(交易流水号必填)
        /// </summary>
        public bool IsStrongSerialNumberShop { get; set; }
    }

    public class SameReceiptHistoryRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
        public string SerialNo { get; set; }
    }

    public class SameReceiptHistoryResponse : ResponseModel<SameReceiptHistoryCModel>
    {
    }

    public class SameReceiptHistoryCModel
    {
        /// <summary>
        /// 是否存在同小票积分历史
        /// </summary>
        public bool HasHistory { get; set; }
        /// <summary>
        /// 最近一次录入时间
        /// </summary>
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 最近一次录入审核人
        /// </summary>
        public string Approver { get; set; }
        /// <summary>
        /// 小票照片列表（多图）
        /// </summary>
        public List<string> PhotoList { get; set; }
    }
    #endregion

    #region 拍照积分
    public class PosTicketBonusListRequest : RequestModel
    {
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public DateTime? ApplyTimeStart { get; set; }
        public DateTime? ApplyTimeEnd { get; set; }
        public DateTime? TradeTimeStart { get; set; }
        public DateTime? TradeTimeEnd { get; set; }
        public DateTime? ApprovedTimeStart { get; set; }
        public DateTime? ApprovedTimeEnd { get; set; }
        public PosTicketBonusStatus? Status { get; set; }
        public int? VerifyErrCode { get; set; }
        public string Approver { get; set; }
        /// <summary>审核方式：true 自动审核 / false 人工审核（对齐原站 IsInvoiceAutomaticPass）</summary>
        public bool? IsInvoiceAutomaticPass { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class PosTicketBonusListResponse : ResponseModel<PosTicketBonusListCModel>
    {
    }

    public class PosTicketBonusListCModel
    {
        public List<PosTicketBonus> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public long TotalCount { get; set; }
        public List<QuickReply> QuickReplyList { get; set; }
    }

    public class PosTicketBonusExportRequest : RequestModel
    {
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public DateTime? ApplyTimeStart { get; set; }
        public DateTime? ApplyTimeEnd { get; set; }
        public DateTime? TradeTimeStart { get; set; }
        public DateTime? TradeTimeEnd { get; set; }
        public DateTime? ApprovedTimeStart { get; set; }
        public DateTime? ApprovedTimeEnd { get; set; }
        public PosTicketBonusStatus? Status { get; set; }
        public int? VerifyErrCode { get; set; }
        public string Approver { get; set; }
        /// <summary>审核方式：true 自动审核 / false 人工审核</summary>
        public bool? IsInvoiceAutomaticPass { get; set; }
        public long ExportCount { get; set; } = 200000;
    }

    public class PosTicketBonusExportResponse : ResponseModel<PosTicketBonusExportCModel>
    {
    }

    public class PosTicketBonusExportCModel
    {
        public long ExportExcelID { get; set; }
    }

    public class PosTicketBonusEditRequest : RequestModel
    {
        public long MallID { get; set; }
        public long? ID { get; set; }
    }

    public class PosTicketBonusEditResponse : ResponseModel<PosTicketBonusEditCModel>
    {
    }

    public class PosTicketBonusEditCModel
    {
        public PosTicketBonus PosTicketBonus { get; set; }
        public bool HasNext { get; set; }
        public long NextID { get; set; }
        public Mc.ClientUser.Entity.MallCard MallCard { get; set; }
        public ReceiptDiscernResult ReceiptDiscernResult { get; set; }
        public ShopSearchItemCModel OrcShop { get; set; }
        public bool IsOpenInvoiceDiscern { get; set; }
        public bool AmountSupportForeign { get; set; }
        /// <summary>商场是否启用 POS 销售验真（总开关）</summary>
        public bool PosSalesVerifyEnabled { get; set; }
        public List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem> ExchangeRateItems { get; set; }
        public bool Additional1IsShow { get; set; }
        public string ShowName1 { get; set; }
        public bool Additional2IsShow { get; set; }
        public string ShowName2 { get; set; }
        public List<QuickReply> QuickReplyList { get; set; }
        public string CurrentUser { get; set; }
        public bool IsNotBonusShop { get; set; }
        public bool IsStrongSerialNumberShop { get; set; }
        public double ConsumeAmountRemind { get; set; }
        public bool IsRedirectDetail { get; set; }
        public long DefaultID { get; set; }
        /// <summary>
        /// 打开的单据是本人猫管家录入，已改展示下一条可审核单据
        /// </summary>
        public bool SkippedSelfMlg { get; set; }
    }

    public class PosTicketBonusDetailRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class PosTicketBonusDetailResponse : ResponseModel<PosTicketBonusDetailCModel>
    {
    }

    public class PosTicketBonusDetailCModel
    {
        public PosTicketBonus PosTicketBonus { get; set; }
        public Mc.ClientUser.Entity.MallCard MallCard { get; set; }
        public ReceiptDiscernResult ReceiptDiscernResult { get; set; }
        public bool AmountSupportForeign { get; set; }
        /// <summary>商场是否启用 POS 销售验真（总开关）</summary>
        public bool PosSalesVerifyEnabled { get; set; }
        public List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem> ExchangeRateItems { get; set; }
        public bool Additional1IsShow { get; set; }
        public string ShowName1 { get; set; }
        public bool Additional2IsShow { get; set; }
        public string ShowName2 { get; set; }
        public bool IsOpenInvoiceDiscern { get; set; }
        public string CurrentUser { get; set; }
    }

    public class PosTicketBonusDoEditRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Op { get; set; }
        public long ID { get; set; }
        public long UID { get; set; }
        public DateTime? TradeTime { get; set; }
        public double Amount { get; set; }
        public long? ShopID { get; set; }
        public string ShopName { get; set; }
        public string SerialNo { get; set; }
        public string DeviceID { get; set; }
        public string Desc { get; set; }
        public string OpDesc { get; set; }
        public string Reason { get; set; }
        public Enum.PayType PayType { get; set; }
        public double OrderTotalAmount { get; set; }
        public double PromotionTotalAmount { get; set; }
        public List<ConsumePayModel> ConsumePayList { get; set; }
        public List<ConsumePromotionModel> ConsumePromotionList { get; set; }
        public Currency? Currency { get; set; }
        public double CurrencyAmount { get; set; }
        public bool ForceSubmit { get; set; }
    }

    public class PosTicketBonusDoEditResponse : ResponseModel<PosTicketBonusDoEditCModel>
    {
    }

    public class PosTicketBonusDoEditCModel
    {
        public int ConsumeCode { get; set; }
    }

    public class PosTicketBonusReSubmitRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class PosTicketBonusReSubmitResponse : ResponseModel<PosTicketBonusReSubmitCModel>
    {
    }

    public class PosTicketBonusReSubmitCModel
    {
        public int Type { get; set; }
        public string Reason { get; set; }
        public string Approver { get; set; }
        public string ApproverTime { get; set; }
    }

    public class PosTicketBonusBatchReSubmitRequest : RequestModel
    {
        public long MallID { get; set; }
        public List<long> IDList { get; set; }
    }

    public class PosTicketBonusBatchReSubmitResponse : ResponseModel<BatchResultCModel>
    {
    }

    public class PosTicketBonusBatchRejectRequest : RequestModel
    {
        public long MallID { get; set; }
        public List<long> IDList { get; set; }
        public string Reason { get; set; }
    }

    public class PosTicketBonusBatchRejectResponse : ResponseModel<BatchResultCModel>
    {
    }

    public class PosTicketBonusExtSaveRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        public string OpDesc { get; set; }
    }

    public class ReceiptDiscernRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Photo { get; set; }
    }

    public class ReceiptDiscernResponse : ResponseModel<ReceiptDiscernCModel>
    {
    }

    public class ReceiptDiscernCModel
    {
        public List<OcrDataCModel> OcrDataList { get; set; }
        public string CheckCode { get; set; }
    }
    #endregion

    #region 消费积分核查
    public class ConsumeBonusCheckListRequest : RequestModel
    {
        public long MallID { get; set; }
        public ConsumeBonusCheckStatus? CheckStatus { get; set; }
        public ConsBonusOrigin? ConsBonusOrigin { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public string TradeSerialNo { get; set; }
        public string ShopName { get; set; }
        /// <summary>
        /// 店铺精确筛选（优先于 ShopName）
        /// </summary>
        public long ShopID { get; set; }
        public long UserID { get; set; }
        public DateTime? TradeTimeStart { get; set; }
        public DateTime? TradeTimeEnd { get; set; }
        /// <summary>
        /// 补录时间起（滤 RecordCreateTime）
        /// </summary>
        public DateTime? CreateTimeStart { get; set; }
        /// <summary>
        /// 补录时间止（滤 RecordCreateTime）
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }
        /// <summary>
        /// 仅退货/作废处理中
        /// </summary>
        public bool ProcessingOnly { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class ConsumeBonusCheckListResponse : ResponseModel<ConsumeBonusCheckListCModel>
    {
    }

    public class ConsumeBonusCheckListCModel
    {
        public List<ConsumeBonusCheckRecord> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public long TotalCount { get; set; }
        /// <summary>
        /// 本商场待核查且处理中条数（不受其它筛选项影响）
        /// </summary>
        public long ProcessingCount { get; set; }
    }

    public class ConsumeBonusCheckDetailRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        /// <summary>
        /// 与列表一致的筛选，用于计算 NextID
        /// </summary>
        public ConsumeBonusCheckStatus? CheckStatus { get; set; }
        public ConsBonusOrigin? ConsBonusOrigin { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public string TradeSerialNo { get; set; }
        public string ShopName { get; set; }
        public long ShopID { get; set; }
        public long UserID { get; set; }
        public DateTime? TradeTimeStart { get; set; }
        public DateTime? TradeTimeEnd { get; set; }
        public DateTime? CreateTimeStart { get; set; }
        public DateTime? CreateTimeEnd { get; set; }
        public bool ProcessingOnly { get; set; }
    }

    public class ConsumeBonusCheckDetailResponse : ResponseModel<ConsumeBonusCheckDetailCModel>
    {
    }

    public class ConsumeBonusCheckDetailCModel
    {
        public ConsumeBonusCheckRecord Record { get; set; }
        public string DeviceID { get; set; }

        /// <summary>
        /// 同筛选下一条待核查 ID，0=无
        /// </summary>
        public long NextID { get; set; }

        /// <summary>
        /// 会员当前可用积分（作废弹窗）
        /// </summary>
        public double? CurrentBonus { get; set; }
    }

    public class ConsumeBonusCheckPassRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class ConsumeBonusCheckStartReturnRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class ConsumeBonusCheckResetReturnRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class ConsumeBonusCheckDiscardRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        public long DiscardReasonID { get; set; }
    }

    public class ConsumeBonusCheckExportRequest : RequestModel
    {
        public long MallID { get; set; }
        public ConsumeBonusCheckStatus? CheckStatus { get; set; }
        public ConsBonusOrigin? ConsBonusOrigin { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID筛选（与列表检索一致）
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
        public long ExportCount { get; set; } = 200000;
    }

    public class ConsumeBonusCheckExportResponse : ResponseModel<ConsumeBonusCheckExportCModel>
    {
    }

    public class ConsumeBonusCheckExportCModel
    {
        public long ExportExcelID { get; set; }
    }
    #endregion

    #region 拍照积分登记（后台代录入，源 WebSite PosController.RegisterPosTicketBonus/DoRegisterPosTicketBonus）
    /// <summary>
    /// 登记页装配请求
    /// </summary>
    public class PosTicketBonusRegisterConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class PosTicketBonusRegisterConfigResponse : ResponseModel<PosTicketBonusRegisterConfigCModel>
    {
    }

    public class PosTicketBonusRegisterConfigCModel
    {
        /// <summary>
        /// 附加1是否展示
        /// </summary>
        public bool Additional1IsShow { get; set; }
        /// <summary>
        /// 附加1显示名
        /// </summary>
        public string ShowName1 { get; set; }
        /// <summary>
        /// 附加2是否展示
        /// </summary>
        public bool Additional2IsShow { get; set; }
        /// <summary>
        /// 附加2显示名
        /// </summary>
        public string ShowName2 { get; set; }
        /// <summary>
        /// 是否支持外币
        /// </summary>
        public bool AmountSupportForeign { get; set; }
        /// <summary>商场是否启用 POS 销售验真（总开关）</summary>
        public bool PosSalesVerifyEnabled { get; set; }
        /// <summary>
        /// 汇率列表
        /// </summary>
        public List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem> ExchangeRateItems { get; set; }
        /// <summary>
        /// 消费金额提醒阈值
        /// </summary>
        public double ConsumeAmountRemind { get; set; }
        /// <summary>
        /// 当前操作人
        /// </summary>
        public string CurrentUser { get; set; }
    }

    /// <summary>
    /// 登记提交请求（源 postData 反序列化 PosTicketBonus 字段 + cardNoMobile 单参）
    /// </summary>
    public class PosTicketBonusRegisterRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 会员卡号/手机号
        /// </summary>
        public string CardNoMobile { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 附加1
        /// </summary>
        public string Additional1 { get; set; }
        /// <summary>
        /// 附加2
        /// </summary>
        public string Additional2 { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 操作备注
        /// </summary>
        public string OpDesc { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double OrderTotalAmount { get; set; }
        /// <summary>
        /// 优惠总金额
        /// </summary>
        public double PromotionTotalAmount { get; set; }
        /// <summary>
        /// 支付明细
        /// </summary>
        public List<ConsumePayModel> ConsumePayList { get; set; }
        /// <summary>
        /// 优惠明细
        /// </summary>
        public List<ConsumePromotionModel> ConsumePromotionList { get; set; }
        /// <summary>
        /// 币种
        /// </summary>
        public Currency? Currency { get; set; }
        /// <summary>
        /// 外币金额
        /// </summary>
        public double CurrencyAmount { get; set; }
        /// <summary>
        /// 小票照片（多张）
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }
        /// <summary>
        /// 拍照来源。仅 0 与 3（猫管家代传）有效，其它值按 0 落库。创建人不由此传入
        /// </summary>
        public PosTicketDataSource DataSource { get; set; }
    }

    public class PosTicketBonusRegisterResponse : ResponseModel<PosTicketBonusRegisterCModel>
    {
    }

    public class PosTicketBonusRegisterCModel
    {
        /// <summary>
        /// 新增记录ID（去查看跳详情用）
        /// </summary>
        public long ID { get; set; }
    }
    #endregion
}
