using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/4/28 9:57:06
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.Entity
{

    /// <summary>
    /// 商场公共设施
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public  class MapFacility : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public string ClassID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 搜索页图标
        /// </summary>
        public string IconForSearch { get; set; }
        /// <summary>
        /// 地图页图标
        /// </summary>
        public string IconForMap { get; set; }

        /// <summary>
        /// 是否是默认
        /// </summary>
        public bool IsDefault { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int SortNum { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 状态 1、启用  0、 禁用
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///    创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///  修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///  创建人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }



    }
}
