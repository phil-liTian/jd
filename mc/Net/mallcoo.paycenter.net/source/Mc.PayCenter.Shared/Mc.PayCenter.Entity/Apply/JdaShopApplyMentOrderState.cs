using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 京东聚合支付商户进件工单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JdaShopApplyMentOrderState : IEntity<string>
    {
        /// <summary>
        /// 主键   业务申请编号
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 渠道单号
        /// </summary>
        public string ChannelOrderId { get; set; }

        /// <summary>
        /// 商户号状态
        /// </summary>
        public MerchantState MerchantState { get; set; }
        /// <summary>
        /// 白条验证状态
        /// </summary>
        public JdAVerifyState WhiteBillVerifyState { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public int Channel { get; set; }

        #region 白条专有

        /// <summary>
        /// 签约地址
        /// </summary>
        public string SignUrl { get; set; }
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string SubMchid { get; set; }
        /// <summary>
        /// 合同编码
        /// </summary>
        public string ContractCode { get; set; }
        /// <summary>
        /// 合同名称
        /// </summary>
        public string ContractName { get; set; }

        /// <summary>
        /// 合同签署时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ContractSignTime { get; set; }

        /// <summary>
        /// 合同失效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ContractExpireTime { get; set; }

        /// <summary>
        /// 合同履行状态
        /// </summary>
        public int ContractStatus { get; set; }

        /// <summary>
        /// 合同下载地址
        /// </summary>
        public string ContractDownloadUrl { get; set; }

        #endregion

        /// <summary>
        ///申请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 最后更新时间
        /// </summary>

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 是否验证
        /// </summary>
        public bool? IsNeedEditVerify { get; set; }
        /// <summary>
        /// 账户验证截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime VerifyExpireTime { get; set; }

        #region 合利宝码付专有

        /// <summary>
        /// 合利宝码付申请单流水
        /// </summary>
        public string HeLiQrBatchId { get; set; }
        /// <summary>
        /// 合利宝码付微信商户号
        /// </summary>
        public string HeLiQrMchId { get; set; }

        /// <summary>
        /// 合利宝码付验证状态
        /// </summary>
        public JdAVerifyState HeLiQrVerifyState { get; set; }

        /// <summary>
        /// 合利宝Pos申请单流水
        /// </summary>
        public string HeLiPosBatchId { get; set; }
        /// <summary>
        /// 合利宝Pos商户号
        /// </summary>
        public string HeLiPosMchId { get; set; }

        /// <summary>
        /// 合利宝Pos验证状态
        /// </summary>
        public JdAVerifyState HeLiPosVerifyState { get; set; }

        #endregion

        #region 合利宝签约信息
        /// <summary>
        /// 合利宝签约地址
        /// </summary>
        public string HeLiSignUrl { get; set; }
        /// <summary>
        /// 渠道商编
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// 请求接口
        /// </summary>
        public string InterfaceName { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 手机
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 法人身份证号
        /// </summary>
        public string LegalPersonID { get; set; }

        /// <summary>
        /// 法人姓名
        /// </summary>
        public string LegalPerson { get; set; }
        /// <summary>
        /// 商户签约名 
        /// </summary>
        public string SignName { get; set; }
        /// <summary>
        /// 商户地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 回调地址
        /// </summary>
        public string CallBackUrl { get; set; }
        /// <summary>
        /// 签名数据
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// 数据体
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 请求流水号
        /// </summary>
        public string OrderNo { get; set; }

        #endregion

        #region 合利宝码付二级商编


        /// <summary>
        /// 合利宝码付微信小程序商户号
        /// </summary>
        public string HeLiQrWxMinMchId { get; set; }

        /// <summary>
        /// 合利宝码付支付宝商户号
        /// </summary>
        public string HeLiQrALiMchId { get; set; }

        /// <summary>
        /// 合利宝码付银联商户号
        /// </summary>
        public string HeLiQrUmsMchId { get; set; }

        #endregion

    }
}
