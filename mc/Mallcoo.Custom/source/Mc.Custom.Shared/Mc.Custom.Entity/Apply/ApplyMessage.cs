using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Apply
{
    /// <summary>
    /// 自定义会员卡等级折扣率配置 配置——云上方舟
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ApplyMessage : IAutoIncr<long>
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
        ///记录创建时间  报名时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 所参加活动ID
        /// </summary>
        public string ActivityID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        //public string CardNo { get; set; }


        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 创建人 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 性别 0-1-2
        /// </summary>
        public GenderType Gender { get; set; }


        /// <summary>
        /// 出生日期
        /// </summary>
        public string Birthday { get; set; }


        /// <summary>
        /// 关注喜好
        /// </summary>
        public string FocusInfo { get; set; }


        /// <summary>
        /// 小票图片
        /// </summary>
        public string ReceiptImage { get; set; }


        /// <summary>
        /// 小票金额
        /// </summary>
        public string ReceiptAmount { get; set; }


    }

    public class SearchApplyViewModel
    {
        public long MallID { get; set; }
        public string ApplyTimeStart { get; set; }
        public string ApplyTimeEnd { get; set; }
        public string UserID { get; set; }
        public string Mobile { get; set; }
        public string ActivityID { get; set; }
    }

}
