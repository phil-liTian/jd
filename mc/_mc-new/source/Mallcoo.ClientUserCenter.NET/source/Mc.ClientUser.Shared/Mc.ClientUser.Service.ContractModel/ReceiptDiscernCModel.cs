using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 小票识别
    /// </summary>
    public class ReceiptDiscernCModel
    {
        /// <summary>
        /// 校验码
        /// </summary>
        public string CheckCode { get; set; }
        /// <summary>
        /// 识别状态V2 1:结果准确可提交，2：商场不存在或禁用，3：商场审核配置不存在或禁用，
        /// 4：超过用户单日识别上限，5：超过商场单日识别上限，6：超过用户单日提交上限，
        /// 7：超过商场单日提交上限，8：商场不支持自动审核功能，9：小票识别失败，10：小票识别结果不合法，
        /// 11：小票识别置信度低，12：超过有效期，13：商户积分类型I-自动积分，14：商户积分类型II-人工审核积分，15：商户积分类型III-指派商场积分，
        /// 16：商户积分类型IV-需服务台积分，17：商户积分类型V-需扫码积分，18：商户积分类型VI-不可积分
        /// 19：超过积分有效期，20：超过金额限制-人工审核-I，21：超过金额限制-指派商场-II，22：超过金额限制-服务台积分-III
        /// 23：不超过金额限制-商户审核配置-I-发票不可积分，24：不超过金额限制-商户审核配置-II-需发票积分
        /// 25：不超过金额限制-商户审核配置-III-发票不可自动积分，26：不超过金额限制-商户审核配置-IV-复杂规则
        /// 27：超过金额限制-商户审核配置-I-发票不可积分，28：超过金额限制-商户审核配置-II-需发票积分
        /// 29：超过金额限制-商户审核配置-III-发票不可自动积分，30：超过金额限制-商户审核配置-IV-复杂规则
        /// 31：模板类型--I-不可积分，32：模板类型-II-风险，33：模板类型-III-流水号风险
        /// </summary>
        public int DiscernState { get; set; }
        /// <summary>
        /// OCR识别结果
        /// </summary>
        public List<OcrDataCModel> OcrDataList { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ReceiptDiscernCModel()
        {
            DiscernState = 1;
        }
    }

    /// <summary>
    /// OCR识别结果
    /// </summary>
    public class OcrDataCModel
    {
        /// <summary>
        /// 识别字段置信度
        /// </summary>
        public string Confidence { get; set; }
        /// <summary>
        /// 识别字段描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 识别字段类型
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 识别字段在图片中的坐标位置
        /// </summary>
        public string Position { get; set; }
        /// <summary>
        /// 识别字段结果
        /// </summary>
        public string Value { get; set; }
        /// <summary>
        /// Code (暂时只有商户使用 ShopID)
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// RefID (业务关联ID 暂时只有商户使用 MP-Shop 线上商户ID)
        /// </summary>
        public string RefID { get; set; }
    }

    /// <summary>
    /// 字段 sku 识别结果(名称、数量、金额)集合
    /// </summary>
    public class OcrObjectDataCModel
    {
        /// <summary>
        /// 字段sku
        /// </summary>
        public string ObjectKey { get; set; }
        /// <summary>
        /// 识别字段结果集合
        /// </summary>
        public List<SkuValueCModel> Value { get; set; }
    }

    /// <summary>
    /// 识别字段结果集合
    /// </summary>
    public class SkuValueCModel
    {
        /// <summary>
        /// sku数量
        /// </summary>
        public string Amount { get; set; }
        /// <summary>
        /// sku名称
        /// </summary>
        public string Data { get; set; }
        /// <summary>
        /// sku金额
        /// </summary>
        public string Price { get; set; }
    }

    public class ReceiptDiscernRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// 小票来源(0:拍照积分，1:客服台积分)
        /// </summary>
        public int ReceiptOrigin { get; set; }

        public string GetSearchKey()
        {
            return MallID + "," + UserID;
        }
    }
    public class ReceiptDiscernResponse : ResponseModel<ReceiptDiscernCModel>
    {

    }
}
