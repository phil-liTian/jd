using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动分类实体(新实体：20160314)
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionCategory : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场名字
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        [Obsolete] //废弃掉，新版的活动优惠展示模式改用PromotionDisplayStyle表示
        public bool IsSmallType { get; set; }

        /// <summary>
        /// 优惠活动展示类型
        /// </summary>
        public PromotionDisplayStyle? PromotionDisplayStyle { get; set; }

        /// <summary>
        /// 分类用途
        /// </summary>
        public PromotionUsedForType UsedForType { get; set; }

        /// <summary>
        /// 是否在活动优惠首页和列表页展示往期回顾（True：展示，False：不展示，默认True）（以根结点为准）
        /// </summary>
        public bool IsLookBackShow { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 父分类ID
        /// 根节点的ParentID=-1
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 分类图标
        /// </summary>
        public string TypeIcon { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 日历背景图【小程序】
        /// </summary>
        public string CalendarBGImg { get; set; }
        /// <summary>
        /// 是否开启防刷验证
        /// </summary>
        public bool IsAntiBrushing { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 不在分类列表中展示（true不展示，false才展示）
        /// </summary>
        public bool NotShowInList { get; set; }
        /// <summary>
        /// 分类层级：根节点第0级，一级菜单为1，二级菜单为2
        /// </summary>
        public int Level { get; set; }

        #region 通用字段
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 消息推送类型【0、按活动开始前多少小时；1、按活动开始前多少天】
        /// </summary>
        public int SendTimeType { get; set; } = 0;
        /// <summary>
        /// 提前多少天
        /// </summary>
        public int PreDays { get; set; } = 0;
        /// <summary>
        /// 什么时间推送
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PreTime { get; set; }
        /// <summary>
        /// 提前多少小时推送【默认24小时】
        /// </summary>
        public int PreHours { get; set; } = 24;

        /// <summary>
        /// 首页不展示[隐藏首页分类按钮展示]
        /// </summary>
        public bool IsNotShowInHome { get; set; } = false;
        /// <summary>
        /// 是否支持开票
        /// </summary>
        public bool IsSupportBilling { get; set; } = false;
        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string GoodsClassifyNo { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public long GoodsNo { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        public int GoodsRate { get; set; }
        /// <summary>
        /// 规格名称
        /// </summary>
        public string NormsName { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
        /// <summary>
        /// 头图宽
        /// </summary>
        public int PhotoWidth { get; set; } = 750;
        /// <summary>
        /// 头图高
        /// </summary>
        public int PhotoHeight { get; set; } = 340;
        /// <summary>
        /// 列表中图宽
        /// </summary>
        public int MidPhotoForListWidth { get; set; } = 370;
        /// <summary>
        /// 列表中图高
        /// </summary>
        public int MidPhotoForListHeight { get; set; } = 230;
        /// <summary>
        /// 是否支持商户创建活动
        /// </summary>
        public bool IsSupportMerchantCreation { get; set; } = false;
        /// <summary>
        /// 是否开启商户审核
        /// </summary>
        public bool IsOpenMerchantReview { get; set; } = false;

        /// <summary>
        /// 构造函数
        /// </summary>
        public PromotionCategory()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            //ParentID = 0;
            IsLookBackShow = true;
        }
    }
}
