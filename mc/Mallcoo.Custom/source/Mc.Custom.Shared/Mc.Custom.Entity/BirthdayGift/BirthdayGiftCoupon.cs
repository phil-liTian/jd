using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BirthdayGift
{
    /// <summary>
    /// 生日礼 券 配置
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BirthdayGiftCoupon : IAutoIncr<long>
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
        /// 券投放渠道 27：生日礼遇  28：升级礼遇
        /// </summary>
        public long CouponChannel { get; set; }

        ///// <summary>
        ///// 券分组ID
        ///// </summary>
        //public long CouponGroupID { get; set; }

        /// <summary>
        /// 券规则ID 等效 baseid == ThirdPartyID
        /// </summary>
        public long CouponNo { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }


        /// <summary>
        /// 券类型
        /// </summary>
        public string TypeName { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string SubName { get; set; }

        /// <summary>
        /// 券Icon
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }

        [BsonIgnore]
        public int? UpdatePutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 限定月领取数量 0;不限制
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 已领取数量 
        /// </summary>
        public int ReceivedCount { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<GiftCouponRecordLog> Logs { get; set; }

    }

    public class GiftCouponRecordLog
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }

        /// <summary>
        /// 限定月领取数量
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作内容
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }




}
