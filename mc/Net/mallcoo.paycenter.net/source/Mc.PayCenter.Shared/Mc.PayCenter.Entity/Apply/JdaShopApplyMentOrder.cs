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
    public class JdaShopApplyMentOrder : IAutoIncr<long>
    {
        /// <summary>
        ///主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long ShopAccountId { get; set; }

        /// <summary>
        /// 进件申请渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 进件单号
        /// </summary>
        public string ApplyMentOrderId { get; set; }
        /// <summary>
        /// 渠道单号，商户编号
        /// </summary>
        public string ChannelOrderId { get; set; }

        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户简称
        /// </summary>
        public string ShopShortName { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }

        /// <summary>
        /// 结算商户号
        /// </summary>
        public string SettleNum { get; set; }

        /// <summary>
        /// 白条支付商户号
        /// </summary>
        public string WhiteBillMchId { get; set; }

        /// <summary>
        /// 主体类型
        /// </summary>
        public JdACustomerType OrganizationType { get; set; }

        /// <summary>
        /// 商户号状态
        /// </summary>
        public MerchantState JdAMerchantState { get; set; }
        /// <summary>
        /// 商户号状态描述
        /// </summary>
        public string JdAMerchantStateDesc { get; set; }
        /// <summary>
        /// 白条验证状态
        /// </summary>
        public JdAVerifyState WhiteBillVerifyState { get; set; }
        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }
        /// <summary> 
        /// 超级管理员姓名
        /// </summary>
        public string ContactName { get; set; }

        // <summary>
        /// 法人
        /// </summary>
        public string LegalPerson { get; set; }

        /// <summary>
        /// 合同编码
        /// </summary>
        public string ContractCode { get; set; }

        /// 电商平台账号Id
        /// </summary>
        public long PlatformAccountID { get; set; }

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
        ///提交时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 申请者用户ID
        /// </summary>
        public long ApplyUserId { get; set; }
        /// <summary>
        /// 申请者
        /// </summary>
        public string ApplyUserName { get; set; }
        /// <summary>
        ///进件成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplySuccessTime { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        public bool IsDel { get; set; }
        /// <summary>
        /// 修改者用户ID
        /// </summary>
        public long UpdateUserId { get; set; }
        /// <summary>
        /// 修改者
        /// </summary>
        public string Updater { get; set; }
        /// <summary>
        /// 增开渠道
        /// </summary>
        public List<PayChannel> AddtionalChannels { get; set; }

        /// <summary>
        /// 合利宝码付申请单流水
        /// </summary>
        public string HeLiQrBatchId { get; set; }
        /// <summary>
        /// 合利宝码付验证状态
        /// </summary>
        public JdAVerifyState? HeLiQrVerifyState { get; set; }
        /// <summary>
        /// 合利宝码付微信商户号
        /// </summary>
        public string HeLiQrMchId { get; set; }

        /// <summary>
        /// 合利宝Pos申请单流水
        /// </summary>
        public string HeLiPosBatchId { get; set; }
        /// <summary>
        /// 合利宝Pos验证状态
        /// </summary>
        public JdAVerifyState? HeLiPosVerifyState { get; set; }

        /// <summary>
        /// 合利宝Pos商户号
        /// </summary>
        public string HeLiPosMchId { get; set; }

        /// <summary>
        ///白条申请单流水
        /// </summary>
        public string WhiteBillBatchId { get; set; }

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

        #region 提供的快捷方法
        /// <summary>
        /// 获取二级商编
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public string GetMchId(PayChannel channel)
        {
            //二级商编号
            string mchId = "";
            switch (channel)
            {
                case PayChannel.JdaHeLiPosPay:
                    mchId = HeLiPosMchId; 
                    break;
                case PayChannel.JdaWhiteBill:
                    mchId = WhiteBillMchId; 
                    break;
                case PayChannel.JdaWxPay:
                    mchId =HeLiQrMchId; 
                    break;
                case PayChannel.JdaWxMinPay:
                    mchId = HeLiQrWxMinMchId; 
                    break;
                case PayChannel.JdaUmsPay:
                    mchId = HeLiQrUmsMchId; 
                    break;
                case PayChannel.JdaAliPay:
                    mchId = HeLiQrALiMchId; 
                    break;
                default:mchId = "";
                    break;
            }
            return mchId;
        }

        /// <summary>
        /// 获取渠道验证状态
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public JdAVerifyState GetJdAVerifyState(ApplyChannelType channel)
        {
            if (channel == ApplyChannelType.JdaWhiteBill)
            {
                return WhiteBillVerifyState;
            }
            else if (channel == ApplyChannelType.JdaHeLiPosPay)
            {
                return HeLiPosVerifyState.Value;
            }
            else if (channel == ApplyChannelType.JdaHeLiQrPay)
            {
                return HeLiQrVerifyState.Value;
            }
            return JdAVerifyState.WaitApply;
        }

        #endregion

        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType   ApplyChannel { get; set; }
        /// <summary>
        /// 临时调整
        /// </summary>
        public List<ApplyChannelType> AddtionalApplyChannels { get; set; }
        /// <summary>
        /// 进件业务状态
        /// </summary>
        public ApplyBusinessStatus ApplyBusinessStatus { get; set; }
        /// <summary>
        /// 商户进件类型
        /// </summary>
        public ShopApplyType ApplyType { get; set; }

        /// <summary>
        /// 营业执照商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 猫酷店铺名称
        /// </summary>
        public string MallShopName { get; set; }

    }
}
