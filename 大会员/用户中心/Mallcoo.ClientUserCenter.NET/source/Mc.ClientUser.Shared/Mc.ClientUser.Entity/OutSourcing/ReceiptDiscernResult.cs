using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 小票识别结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReceiptDiscernResult:IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 业务关联ID(PosTicketBonusID)
        /// </summary>
        public long RefID { get; set; }
        /// <summary>
        /// 图片旋转角度（原图经过顺时针旋转该角度后获得正确方向图片）
        /// </summary>
        public int ImageAngle { get; set; }
        /// <summary>
        /// 旋转后图片宽度
        /// </summary>
        public int RotatedImageWidth { get; set; }
        /// <summary>
        /// 旋转后图片高度
        /// </summary>
        public int RotatedImageHeight { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string TemplateNumber { get; set; }
        /// <summary>
        /// 整体阈值置信度
        /// </summary>
        public double WholeConfidence { get; set; }
        /// <summary>
        /// 小票模板阈值置信度
        /// </summary>
        public double ReceiptTemplateConfidence { get; set; }
        /// <summary>
        /// OCR识别结果
        /// </summary>
        public List<OcrDataList> OcrDataList { get; set; }
        /// <summary>
        /// 字段 sku 识别结果(名称、数量、金额)集合
        /// </summary>
        public List<OcrObjectDataList> OcrObjectDataList { get; set; }
        /// <summary>
        /// 小票图片地址
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 小票流水号(小票识别接口使用)
        /// </summary>
        public string ReceiptSerialNo { get; set; }
        /// <summary>
        /// 票据类型--(1|小票，2|发票)
        /// </summary>
        public string TemplateType { get; set; }
        /// <summary>
        /// 识别异常类型
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// 图片评分
        /// </summary>
        public double PicScore { get; set; }
        /// <summary>
        /// 是否本商场小票--(0|不是 1|是)
        /// </summary>
        public string HasMall { get; set; }
        /// <summary>
        /// 不可积分类型-- 1|通用不可积分情况（重打印等）；2|自定义不可积分情况（如预结账单）；3|外卖单；4|储值类；（多个用逗号分隔
        /// </summary>
        public string StopType { get; set; }

        /// <summary>
        /// 校验码mallID+时间戳+随机字符
        /// </summary>
        public string CheckCode { get; set; }
        /// <summary>
        /// 识别状态1：结果准确可提交，2：金额过大，3:超过可积分时间，4：识别失败,5:超过商场单日识别上限，6：超过用户单日识别上限,7:商场不支持自动识别,8:商户不参与积分，9：小票不参与积分，10：小票模板配置不存在
        /// </summary>
        public int DiscernState { get; set; }
        /// <summary>
        /// 小票来源(0:拍照积分，1:客服台积分)
        /// </summary>
        public int ReceiptOrigin { get; set; }
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ReceiptDiscernResult()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }

    /// <summary>
    /// OCR识别结果
    /// </summary>
    [BsonIgnoreExtraElements]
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
    [BsonIgnoreExtraElements]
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
    [BsonIgnoreExtraElements]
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

}
