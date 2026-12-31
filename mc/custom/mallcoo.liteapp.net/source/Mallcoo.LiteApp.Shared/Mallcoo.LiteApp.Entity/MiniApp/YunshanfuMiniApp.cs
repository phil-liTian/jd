using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity.MiniApp
{
    /// <summary>
    /// 云闪付小程序
    /// </summary>
    [BsonIgnoreExtraElements]
    public class YunshanfuMiniApp: BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// Icon url
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        /// 冗余当前状态
        /// </summary>
        public ReleaseState CurrentState { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商城的名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 小程序配置
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 小程序绑定商场数据
        /// </summary>
        public List<MallData> Malls { get; set; }

        /// <summary>
        /// 版本类型，定制版，标准版
        /// </summary>
        public VersionType VersionType { get; set; }

        /// <summary>
        /// 发布类型 正式和测试
        /// </summary>
        public ReleaseType ReleaseType { get; set; }
    }
}
