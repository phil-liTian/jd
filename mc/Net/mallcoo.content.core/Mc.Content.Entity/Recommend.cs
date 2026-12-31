using Mc.Content.Enum;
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
    /// 推荐位
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Recommend:IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 一级模块id
        /// </summary>
        public ModuleType ModuleID { get; set; }
        /// <summary>
        /// 一级模块名称
        /// </summary>
        public string ModuleName { get; set; }
        /// <summary>
        /// 二级模块id
        /// </summary>
        public ModuleType SubModuleID { get; set; }
        /// <summary>
        /// 二级模块名称
        /// </summary>
        public string SubModuleName { get; set; }
        /// <summary>
        /// 推荐位ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 推荐位名称
        /// </summary>
        public string RefName { get; set; }
        /// <summary>
        /// 展示设置0 单图 1多图
        /// </summary>
        public int ShowType { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 描述1
        /// </summary>
        public string Desc1 { get; set; }
        /// <summary>
        /// 描述2
        /// </summary>
        public string Desc2 { get; set; }
        /// <summary>
        /// 描述3
        /// </summary>
        public string Desc3 { get; set; }
        /// <summary>
        /// 跳转链接id
        /// </summary>
        public long? SysfunctionResID { get; set; }
        /// <summary>
        /// 跳转链接描述
        /// </summary>
        public string ResDesc { get; set; }
        ///// <summary>
        ///// 开启单独推荐位
        ///// </summary>
        //public bool EnablePrivate { get; set; }
        ///// <summary>
        ///// 开启公共推荐位
        ///// </summary>
        //public bool EnablePublic { get; set; }
        /// <summary>
        /// 若设置了单独推荐位，则不使用公共推荐位
        /// </summary>
        public bool DisablePublicForPrivate { get; set; }
        /// <summary>
        /// 推荐位类型
        /// </summary>
        public Enum.RecommendType RecommendType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 更新标志 1|手动插入
        /// </summary>
        public int Flag { get; set; }

        /// <summary>
        /// 支持多图文配置
        /// </summary>
        public List<RecommendPic> ScrollPictureList { get; set; }

        /// <summary>
        /// 版本【1、多图，其他维持原样】
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 是否开启微信广告
        /// </summary>
        public bool IsEnableWechatAd { get; set; } = false;
        /// <summary>
        /// 广告渠道【0、小程序渠道；1、插件渠道】
        /// </summary>
        public int AdvertisingChannel { get; set; } = 0;

        /// <summary>
        /// 广告类型[0、原生模板广告；1、banner广告]
        /// </summary>
        public int WechatAdType { get; set; } = 0;
        /// <summary>
        /// 微信广告ID
        /// </summary>
        public string WechatAdID { get; set; }


        public Recommend()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
    /// <summary>
    /// 多图配置
    /// </summary>
    public class RecommendPic
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 描述1
        /// </summary>
        public string Desc1 { get; set; }
        /// <summary>
        /// 描述2
        /// </summary>
        public string Desc2 { get; set; }
        /// <summary>
        /// 描述3
        /// </summary>
        public string Desc3 { get; set; }
        /// <summary>
        /// 跳转链接id
        /// </summary>
        public long? SysfunctionResID { get; set; }
        /// <summary>
        /// 跳转链接描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
