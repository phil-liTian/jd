using Mc.Redeem.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Model
{
    public  class RedeemRecordModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 兑换码基础信息ID
        /// </summary>
        public long RCID { get; set; }
        /// <summary>
        /// 兑换码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 加密兑换码
        /// </summary>
        public string EncryptionCode { get { return string.IsNullOrEmpty(Code) ? "" : (Code.Substring(0, 1) + "******" + Code.Substring(Code.Length - 1, 1)); } }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 发放方
        /// </summary>
        public string Provider { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 兑换码类型
        /// </summary>
        public RedeemType RedeemType { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// openid   （用于记录游客）
        /// </summary>
        public string OpenId { get; set; }
        #region 券
        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }
        /// <summary>
        /// 生成的券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public VoucherType VoucherType { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string VoucherName { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string VoucherNo { get; set; }
        /// <summary>
        /// 投放券ID
        /// </summary>
        public long PutInVoucherID { get; set; }
        /// <summary>
        /// 投放规则ID
        /// </summary>
        public long VoucherRuleID { get; set; }
        #endregion
        #region 跳转链接  2020 11.24 新增  禅道：7511
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string RedeemLink { get; set; }
        #endregion
        /// <summary>
        /// 状态
        /// </summary>
        public RedeemStatus Status { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
