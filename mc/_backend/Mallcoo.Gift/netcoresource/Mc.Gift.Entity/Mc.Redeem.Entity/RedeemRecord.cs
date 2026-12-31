using Mc.Redeem.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.Entity
{
    /// <summary>
    /// 兑换码兑换记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RedeemRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
