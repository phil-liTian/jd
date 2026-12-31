using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YDYun
{
    /// <summary>
    /// 打卡点
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ClockInPoint : IAutoIncr<long>
    {
        /// <summary>
        /// 打卡点ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 赠送积分
        /// </summary>
        public long PresentExp { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 按钮文字
        /// </summary>
        public string ButtonText { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string ButtonUrl { get; set; }

        /// <summary>
        /// 重复打卡描述
        /// </summary>
        public string ReDescription { get; set; }

        /// <summary>
        /// 重复打卡按钮文字
        /// </summary>
        public string ReButtonText { get; set; }

        /// <summary>
        /// 重复打卡链接
        /// </summary>
        public string ReButtonUrl { get; set; }


        /// <summary>
        /// 广告图片
        /// </summary>
        public string ADImage { get; set; }

        /// <summary>
        /// 广告链接
        /// </summary>
        public string ADUrl { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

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

    }
}
