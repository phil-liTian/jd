using Mc.Content.Enum;
using Mc.Content.Enum.Ads;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity
{
    /// <summary>
    /// 遮罩广告
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AdsMask : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 展示位置ID
        /// </summary>
        public long RefPageID { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        public string PageName { get; set; }

        /// <summary>
        /// 展示设置
        /// </summary>
        public DisplayType DisPlayType { get; set; }
        
        /// <summary>
        /// 优惠核心ID
        /// </summary>
        public string CommpageID { get; set; }

        /// <summary>
        /// 适用人群
        /// </summary>
        public UserGroupType UserGroup { get; set; }

        /// <summary>
        /// 触发条件
        /// </summary>
        public TriggerType Trigger { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 遮罩图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 滚屏图片
        /// </summary>
        public List<ScrollPicture> ScrollPictureList { get; set; }

        /// <summary>
        /// 跳转链接ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 跳转链接描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///  会员卡ID
        /// </summary>
        public long? CardID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建人ID（上传者）
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 选择标签
        /// </summary>
        public List<string> UserLabelList { get; set; }
        /// <summary>
        /// 判断逻辑【1、有以上任意标签；2、拥有以上全部；3、拥有以上几个时】
        /// </summary>
        public int DeclareType { get; set; } = 0;
        /// <summary>
        /// 拥有几个标签时
        /// </summary>
        public int LabelCount { get; set; } = 0;

        public AdsMask()
        {
            CreateTime = UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
    /// <summary>
    /// 滚屏图片
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ScrollPicture
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 跳转链接ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
