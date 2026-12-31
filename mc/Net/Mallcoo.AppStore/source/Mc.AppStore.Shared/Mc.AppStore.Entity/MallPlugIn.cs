using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.AppStore.Code;

namespace Mc.AppStore.Entity
{
    /// <summary>
    /// 商场应用
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallPlugin : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 插件基础信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 插件ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string PName { get; set; }

        /// <summary>
        /// 插件编号
        /// </summary>
        public string PSerialNo { get; set; }

        /// <summary>
        /// 插件类型ID
        /// </summary>
        public string PPlugInTypeID { get; set; }

        /// <summary>
        /// 插件类型名称
        /// </summary>
        public string PPlugInTypeName { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        ///插件url
        /// </summary>
        public string PUrl { get; set; }

        /// <summary>
        /// 插件图片
        /// </summary>
        public string PPhoto { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string PIntroduction { get; set; }

        /// <summary>
        /// 第三方开发者
        /// </summary>
        public long DeveloperID { get; set; }

        /// <summary>
        /// 第三方开发者
        /// </summary>
        public string DeveloperName { get; set; }

        /// <summary>
        /// 运营层插件状态
        /// </summary>
        public PlugInStatus PlugInStatus { get; set; } = PlugInStatus.Normal;

        #region 操作手册

        /// <summary>
        /// 操作手册标题
        /// </summary>
        public string ManualTitle { get; set; }

        /// <summary>
        /// 操作手册版本时间
        /// </summary>
        public DateTime? ManualVersionTime { get; set; }

        /// <summary>
        /// 操作手册正文
        /// </summary>
        public string ManualContent { get; set; }
        #endregion

        #endregion

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 插件状态
        /// </summary>
        public MallPlugInStatus Status { get; set; }

        /// <summary>
        ///开始日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        ///结束日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否试用
        /// </summary>
        public bool IsFree { get; set; }

        /// <summary>
        /// 是否系统应用
        /// </summary>
        public bool IsSys { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开通者(为最后一个插件订单的开通者)
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 开通者(为最后一个插件订单的开通者)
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
