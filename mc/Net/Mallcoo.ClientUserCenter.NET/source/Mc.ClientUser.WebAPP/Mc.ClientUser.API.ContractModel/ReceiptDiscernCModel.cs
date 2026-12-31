using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// OCR识别结果
    /// </summary>
    public class OcrDataList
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
    public class OcrObjectDataList
    {
        /// <summary>
        /// 字段sku
        /// </summary>
        public string ObjectKey { get; set; }
        /// <summary>
        /// 识别字段结果集合
        /// </summary>
        public List<Value> Value { get; set; }
    }

    /// <summary>
    /// 识别字段结果集合
    /// </summary>
    public class Value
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
    public class ReceiptDiscernCModel
    {
        /// <summary>
        /// 校验码
        /// </summary>
        public string CheckCode { get; set; }
        /// <summary>
        /// 识别状态1：结果准确可提交，2：金额过大，3:超过可积分时间，4：识别失败,5:超过商场单日识别上限，6：超过用户单日识别上限,7:商场不支持自动识别,8:商户不参与积分，9：小票不参与积分，10：小票模板配置不存在,11:小票已存在,12:商户规则未配置或不存在，13：商户不存在
        /// </summary>
        public int DiscernState { get; set; }
        ///// <summary>
        ///// 图片旋转角度（原图经过顺时针旋转该角度后获得正确方向图片）
        ///// </summary>
        //public int ImageAngle { get; set; }
        ///// <summary>
        ///// 旋转后图片宽度
        ///// </summary>
        //public int RotatedImageWidth { get; set; }
        ///// <summary>
        ///// 旋转后图片高度
        ///// </summary>
        //public int RotatedImageHeight { get; set; }
        ///// <summary>
        ///// 模板编号
        ///// </summary>
        //public string TemplateNumber { get; set; }
        ///// <summary>
        ///// 整体阈值置信度
        ///// </summary>
        //public int WholeConfidence { get; set; }
        ///// <summary>
        ///// 小票模板阈值置信度
        ///// </summary>
        //public int ReceiptTemplateConfidence { get; set; }
        /// <summary>
        /// OCR识别结果
        /// </summary>
        public List<OcrDataList> OcrDataList { get; set; }
        /// <summary>
        /// 字段 sku 识别结果(名称、数量、金额)集合
        /// </summary>
        //public List<OcrObjectDataList> OcrObjectDataList { get; set; }
        public ReceiptDiscernCModel()
        {
            DiscernState = 1;
        }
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

        public string GetSearchKey()
        {
            return MallID + "," + UserID;
        }
    }
    public class ReceiptDiscernResponse : ResponseModel<ReceiptDiscernCModel>
    {

    }
}
