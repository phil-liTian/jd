using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 新城 热门搜索
    /// </summary>
    public class WYHotSearchCustom : LBaseMPEntity
    {
        /// <summary>
        /// 搜索名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        ///排序
        /// </summary>

        public int Rank { get; set; }
    }
    /// <summary>
    /// 历史搜索记录
    /// </summary>
    public class WYSearchHis : GAPIUserinfoEntity
    {
        /// <summary>
        /// 关键字
        /// </summary>
        public string SearchKey { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public virtual bool IsDel { get; set; }
    }
}
