using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Bonus
{
    /// <summary>
    /// 积分备注配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusRemarkConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 仅支持选择备注
        /// </summary>
        public bool OnlyBonusRemark { get; set; }

        /// <summary>
        /// 仅支持选择客服备注
        /// </summary>
        public bool OnlyKfRemark { get; set; }

        /// <summary>
        /// 积分备注,最多20条
        /// </summary>
        public List<BonusRemarkConfigItem> BonusRemarkList { get; set; }

        /// <summary>
        /// 积分客服备注，最多20条
        /// </summary>
        public List<BonusRemarkConfigItem> BonusKfRemarkList { get; set; }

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
        public BonusRemarkConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            OnlyBonusRemark = false;
            OnlyKfRemark = false;
            BonusRemarkList = new List<BonusRemarkConfigItem>();
            BonusKfRemarkList = new List<BonusRemarkConfigItem>();
        }
    }

    /// <summary>
    /// 积分备注配置子项
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusRemarkConfigItem : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 是否显示 默认显示
        /// </summary>
        public int IsDisplay { get; set; }

        /// <summary>
        /// 备注内容
        /// </summary>
        public string Content { get; set; }

        public BonusRemarkConfigItem()
        {
            this.IsDisplay = 1;
        }

    }



}
