using Mc.Content.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity.Survey
{
    /// <summary>
    /// 问卷详情
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SurveyItem : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 问卷ID
        /// </summary>
        [JsonProperty(PropertyName = "proj_id")]
        public string WenJuanID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// 问卷用户名
        /// </summary>
        [JsonProperty(PropertyName = "user")]
        public string WenJuanUserName { get; set; }

        /// <summary>
        /// 答题数
        /// </summary>
        [JsonProperty(PropertyName = "respondent_count")]
        public int RespondentCount { get; set; }

        /// <summary>
        /// 状态：0:未发布, 1:收集中, 2:已结束, 3:暂停中,99:敏感词审核中，100：敏感词审核不通过, -2:已删除,-1:永久删除
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 答题地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 编辑地址
        /// </summary>
        public string EditUrl { get; set; }
        /// <summary>
        /// 统计地址
        /// </summary>
        public string StatisticsUrl { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [JsonProperty(PropertyName = "ctime")]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [JsonProperty(PropertyName = "updated_time")]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        #region 奖励
        public bool HasBonus { get; set; }
        public double Bonus { get; set; }
        public bool HasLottery { get; set; }
        //public Lottery Lottery { get; set; }
        public Lottery Lottery { get; set; }
        public bool HasVoucher { get; set; }
        public Voucher Voucher { get; set; }
        #endregion
    }

    //public class Lottery
    //{
    //    /// <summary>
    //    /// 类型
    //    /// </summary>
    //    public string Type { get; set; }
    //    /// <summary>
    //    /// 编号
    //    /// </summary>
    //    public string SerialNumber { get; set; }
    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    public string Name { get; set; }
    //    /// <summary>
    //    /// 有效期
    //    /// </summary>
    //    public string Date { get; set; }
    //    /// <summary>
    //    /// 次数
    //    /// </summary>
    //    public int Chance { get; set; }
    //    /// <summary>
    //    /// 状态
    //    /// </summary>
    //    public string Status { get; set; }
    //    /// <summary>
    //    /// 创建人ID
    //    /// </summary>
    //    public long CreatorID { get; set; }
    //    /// <summary>
    //    /// 创建人
    //    /// </summary>
    //    public string Creator { get; set; }
    //    /// <summary>
    //    /// 最后更新人ID
    //    /// </summary>
    //    public long UpdaterID { get; set; }
    //    /// <summary>
    //    /// 最后更新人
    //    /// </summary>
    //    public string Updater { get; set; }
    //}


    public class Lottery
    {
        public string Name { get; set; }
        /// <summary>
        /// 游戏链接
        /// </summary>
        public string URL { get; set; }
        /// <summary>
        /// 游戏次数
        /// </summary>
        public string Chance { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 最后更新人ID
        /// </summary>
        public long UpdaterID { get; set; }
        /// <summary>
        /// 最后更新人
        /// </summary>
        public string Updater { get; set; }
    }

    public class Voucher
    {
        /// <summary>
        /// 投放券规则ID
        /// </summary>
        public long VoucherRuleID { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutInVoucherID { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string VoucherNo { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public VoucherType VoucherType { get; set; }
        /// <summary>
        /// 券类型名称
        /// </summary>
        public string VoucherTypeName { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string EffectiveTips { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public int EffectiveDays { get; set; } 
        /// <summary>
        /// 券名称
        /// </summary>
        public string VorcherName { get; set; }
        /// <summary>
        /// 库存量
        /// </summary>
        public int StoreCount { get; set; }
        /// <summary>
        /// 可用数量
        /// </summary>
        public int AvailableCount { get; set; }
        /// <summary>
        /// 卡券系统返回的投放数量
        /// </summary>
        public int PutInCount { get; set; }
        /// <summary>
        /// 预投放的数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public int RemainCount { get; set; }
        /// <summary>
        /// 每人领取数量
        /// </summary>
        public int CountPerPerson { get; set; }
        /// <summary>
        /// 券发放方
        /// </summary>
        public string Provider { get; set; }
        /// <summary>
        /// 是否能口令核销
        /// </summary>
        public bool IsVerification { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 最后更新人ID
        /// </summary>
        public long UpdaterID { get; set; }
        /// <summary>
        /// 最后更新人
        /// </summary>
        public string Updater { get; set; }
    }
}
