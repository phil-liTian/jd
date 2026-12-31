using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 品鉴会活动配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TastingActConfig : BaseEntity, Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 主键Id（自定义规则生成）
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动主办方类型
        /// </summary>
        public TastingActOrganizerType OrganizerType { get; set; }

        /// <summary>
        /// 活动主办方名称
        /// </summary>
        public string OrganizerName { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 活动主办方UID
        /// </summary>
        public long OrganizerUserID { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActEndTime { get; set; }

        /// <summary>
        /// 上下线状态
        /// </summary>
        public TastingActOnlineState OnlineState { get; set; }

        /// <summary>
        /// 企微码ID
        /// </summary>
        public string EnChatCodeID { get; set; }

        /// <summary>
        /// 关联ID（创建来源ID，目前只有WineTasteActivity.ID）
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 是否唯一码（每个二维码只能发起一个酒局，一旦有用户扫码发起酒局，其他用户将不能再扫相同的二维码参与）
        /// </summary>
        public bool IsUniqueCode { get; set; }
    }
}
