using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.WinXin
{
    /// <summary>
    /// 微信会员卡业务配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMemberBusConfig : IAutoIncr<long>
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
        #region 待补录积分提醒配置
        /// <summary>
        /// 是否开启待补录积分提醒
        /// </summary>
        public bool IsWaitRecordBonusRemind { get; set; }
        /// <summary>
        /// 提示页面配置
        /// </summary>
        public List<int> BonusRemindPageList { get; set; }
        /// <summary>
        /// 弹窗图片
        /// </summary>
        public string BonusRemindPopupPhoto { get; set; }
        #endregion
        #region 自动入场功能配置
        /// <summary>
        /// 是否开启自动入场
        /// </summary>
        public bool IsAdmission { get; set; }
        #endregion

        #region 基础字段
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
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
        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public WxMemberBusConfig()
        {
            IsWaitRecordBonusRemind = true;
            BonusRemindPageList = new List<int> { 1,2,3};
            IsAdmission = true;
            BonusRemindPopupPhoto = "sp_mall/75/a6/d0/4c-2a15-4b77-9f65-89f7f4eb8118.png";
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
